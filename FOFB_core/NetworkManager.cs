using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace FOFB_core
{
    public static class NetworkManager
    {
        private static AnomaliesHandler Handler = new AnomaliesHandler();
        public static MonitorSupervisor Supervisor = new MonitorSupervisor();
        public static class State
        {
            public static bool running = false;
        }



        public static void Start()
        {
            LogsHandler.Write("MAIN PAGE - App started");
            State.running = true;
            SwitchNetwork(1);
            SocketServer.Start();
            Supervisor.Start();
            if (!Supervisor.State)
            {
                Stop();
            }
            else
            {
                if (AppConfig.currentConfig.Failover)
                {
                    Handler.OverseerStart();
                }
            }
        }

        public static void Stop()
        {

            Handler.OverseerStop();
            Supervisor.Stop();
            SocketServer.Stop();
            LogsHandler.Write("MAIN PAGE - App Terminated");
            State.running = false;
        }
        

        public static void SwitchNetwork(int desiredLink = 2, bool waitForExit = false) //true = main; false = backup
        {
            string args = null;
            string path = AppConfig.GetScriptPath("network_manager.py");
            AppConfig config = AppConfig.currentConfig;

            if (config.MlType == true && config.BlType == true) //if both links are wifi
            {
                // MODE 1 - ssid switch
                string ssid, nl;
                if (desiredLink == 2)
                {
                    ssid = config.BlSsid;
                    nl = config.BlName;
                }
                else
                {
                    ssid = config.MlSsid;
                    nl = config.MlName;
                }
                args = $"-u \"{path}\" -m 1 -s \"{ssid}\" -nl \"{nl}\"";
            }
            else
            {
                // MODE 2 - interface switch
                string ol, nl = null;
                if (desiredLink == 2)
                {
                    ol = config.MlName;
                    nl = config.BlName;
                }
                else
                {
                    ol = config.BlName;
                    nl = config.MlName;
                }
                args = $"-u \"{path}\" -m 2 -ol \"{ol}\" -nl \"{nl}\"";
            }
            //string pythonExecutable = "py";

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = AppConfig.pythonInterpreter,
                Arguments = args,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            Process process = Process.Start(startInfo);
            if (process != null)
            {
                if (waitForExit) process.WaitForExit();

                if (desiredLink == 2)
                {
                    LogsHandler.Write("NETWORK MANAGER - Switched to backup link");
                    AppConfig.activeLink = 2;
                }
                else
                {
                    LogsHandler.Write("NETWORK MANAGER - Switched to main link");
                    AppConfig.activeLink = 1;
                }
            }
            else
            {
                LogsHandler.Write("ERROR: NETWORK MANAGER - cannot switch networks");
            }


        }




    }
}
