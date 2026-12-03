using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Linq;

namespace FOFB_core
{
    public class LogsHandler
    {
        public readonly static string LogsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");
        private static readonly object logsLock = new object();
        public static void Check()
        {
            // Creating new file

            if (!File.Exists(LogsPath))
            {
                Clear();
            }
        }
        public static void Clear()
        {
            File.WriteAllText(LogsPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] New log file created.\n");

        }
        public static void Write(string message, bool notification = false, char type = 'C')
        {
            lock (logsLock)
            {
                Check();
                File.AppendAllText(LogsPath, $"{type}[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message} \n");
            }

            if (notification && NetworkManager.State.running)
            {
                Notification.Send(message);
            }
        }

        public static string Read(bool showMonitoringLogs = false)
        {
            Check();
            string path = global::FOFB_core.LogsHandler.LogsPath;

            lock (logsLock)
            {
                if (showMonitoringLogs)
                {
                    return File.ReadAllText(path);
                }
            }
            var filteredLines = File.ReadLines(path)
                    .Where(line => !line.StartsWith("M[", StringComparison.Ordinal));
            return string.Join(Environment.NewLine, filteredLines);

        }
    }
}
