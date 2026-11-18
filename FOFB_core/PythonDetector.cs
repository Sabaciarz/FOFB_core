using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace FOFB_core
{
    public static class PythonDetector
    {

        public static string GetPythonExecutable()
        {
            string foundPythonPath = null;

            // 1. Szukamy w prawdziwych folderach instalacyjnych użytkownika (AppData\Local\Programs\Python)
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                try
                {
                    string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    string defaultWinPath = Path.Combine(localAppData, @"Programs\Python");

                    if (Directory.Exists(defaultWinPath))
                    {
                        var subfolders = Directory.GetDirectories(defaultWinPath, "Python*");
                        if (subfolders.Length > 0)
                        {
                            Array.Sort(subfolders);
                            string newestPythonPath = Path.Combine(subfolders[subfolders.Length - 1], "python.exe");

                            if (File.Exists(newestPythonPath))
                            {
                                foundPythonPath = newestPythonPath;
                            }
                        }
                    }
                }
                catch { }
            }

            // 2. Szukamy przez systemowe 'where', ale IGNORUJEMY fałszywe skróty z WindowsApps
            try
            {
                bool isWindows = RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
                string commandTool = isWindows ? @"C:\Windows\System32\where.exe" : "/usr/bin/which";
                string argument = isWindows ? "python.exe" : "python3";

                if (File.Exists(commandTool) || !isWindows)
                {
                    using (var process = new System.Diagnostics.Process())
                    {
                        process.StartInfo.FileName = commandTool;
                        process.StartInfo.Arguments = argument;
                        process.StartInfo.RedirectStandardOutput = true;
                        process.StartInfo.UseShellExecute = false;
                        process.StartInfo.CreateNoWindow = true;
                        process.Start();

                        // Przeszukujemy wszystkie ścieżki zwrócone przez system
                        string line;
                        while ((line = process.StandardOutput.ReadLine()) != null)
                        {
                            string cleanPath = line.Trim();
                            // KLUCZOWE: Ignorujemy pusty skrót z Microsoft Store
                            if (!cleanPath.Contains("WindowsApps", StringComparison.OrdinalIgnoreCase) && File.Exists(cleanPath))
                            {
                                foundPythonPath = cleanPath;
                                break;
                            }
                        }
                        process.WaitForExit();
                    }
                }
            }
            catch { }

            if (foundPythonPath != null)
            {
                LogsHandler.Write($"PYTHON DETECTOR - Found path for python executable: {foundPythonPath}");
                if (EnsurePythonPingInstalled(foundPythonPath)) return foundPythonPath;
            }
            // Didn't find anything
            return null;
        }
        private static bool EnsurePythonPingInstalled(string pythonPath)
        {
            try
            {
                using (var process = new Process())
                {
                    process.StartInfo.FileName = pythonPath;
                    process.StartInfo.Arguments = "-m pip install pythonping --quiet --disable-pip-version-check";
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true;
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true;

                    process.Start();

                    // Odczytujemy ewentualne błędy, żeby bufor się nie zapchał
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit(30000); // Maksymalnie 30 sekund na instalację

                    if (process.ExitCode == 0)
                    {
                        LogsHandler.Write("PYTHON DETECTOR - Library 'pythonping' is ready.");
                        return true;
                    }
                    else
                    {
                        LogsHandler.Write($"PYTHON DETECTOR - Failed to install 'pythonping': {error}");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogsHandler.Write($"PYTHON DETECTOR - Error running pip: {ex.Message}");
                return false;
            }
        }
    }

}
