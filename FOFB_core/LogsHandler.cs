using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FOFB_core
{
    public class LogsHandler
    {
        public readonly static string LogsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs.txt");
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
        public static void Write(string name) {
            Check();
            File.AppendAllText(LogsPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {name} \n");
        }           
        public static string Read()
        {
            Check();
            string logsText = File.ReadAllText(global::FOFB_core.LogsHandler.LogsPath);
            return logsText;
        }
    }
}
