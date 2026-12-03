using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using System.Text.Json;
using System.Windows.Forms;

namespace FOFB_core
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// 
        [STAThread]
        static void Main()
        {
            AppConfig.admin = true;
            if (!IsRunAsAdmin())
            {
                // NO ADMIN WARNING
                DialogResult result = MessageBox.Show(
                    "This app requires administrator privilages! Do you want to continue without them?\n" +
                    "If you wish to continue only monitoring mode will be usable. Failover and failback modes will be disabled.",
                    "NO ADMIN PRIVILAGES!",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (result == DialogResult.No)
                {
                    Environment.Exit(0);
                }
                else
                {
                    AppConfig.admin = false;
                    AppConfig.currentConfig.Failback = false;
                    AppConfig.currentConfig.Failover = false;
                }

                    return;
            }
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            AppConfig.pythonInterpreter = PythonDetector.GetPythonExecutable();
            if (AppConfig.pythonInterpreter == null)
            {
                MessageBox.Show("Couldn't find Python Interpreter. Exiting.", "Python interpreter required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Environment.Exit(0);
            }
            if (IsRunAsAdmin())
            {
                DisableWCM();
            }
            // Create default anomalies configuration if missing
            string anomaliesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anomalies.json");

            if (!File.Exists(anomaliesFilePath))
            {
                var config = new anomalies_list();
                config.Rules.Add(new AnomalyRowModel
                {
                    Id = 1,
                    Type = 1,
                    Value = 100,
                    Within = 20
                });

                File.WriteAllText(anomaliesFilePath,
                    JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
            }
            Application.Run(new FOFB());
        }
        private static bool IsRunAsAdmin()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }

        private static void DisableWCM()
        {
            string path = AppConfig.GetScriptPath("wcm_disable.py");
            
            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = AppConfig.pythonInterpreter,
                Arguments = $"-u \"{path}\"",
                UseShellExecute = false,
                CreateNoWindow = true
            };
            using (Process process = Process.Start(startInfo))
            {
                if (process != null)
                {
                    process.WaitForExit(); 
                }
            }

            


        }

    }
}