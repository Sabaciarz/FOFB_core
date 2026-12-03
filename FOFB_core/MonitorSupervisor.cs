using ScottPlot.Colormaps;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace FOFB_core
{
    public class MonitorSupervisor
    {
        private Process MLMonitor, BLMonitor, UMonitor;
        private  AppConfig config = AppConfig.currentConfig;
        public bool State = false; // is supervisor running?
        private bool MLMonitorState, BLMonitorState, UMonitorState = false; // are monitors suppose to be running?
        private static System.Windows.Forms.Timer supervisorTimer;
        public static string lastMIDchecked, lastBIDchecked = "s";
        private bool timerState;



        public void Start()
        {
            State = true;
            supervisorTimer = new System.Windows.Forms.Timer();

            if (!(config.MlType == true && config.BlType == true))
            {
                LogsHandler.Write("MONITOR SUPERVISOR - Initializing monitoring for 2 interfaces mode.");
                if (CheckLink(1) && CheckLink(2))
                {
                    MLMonitorState = true;
                    BLMonitorState = true;
                    MLMonitor = StartMonitor(1);
                    BLMonitor = StartMonitor(2);
                    supervisorTimer.Interval = AppConfig.currentConfig.Timeout * 10;
                    supervisorTimer.Tick += SupervisorTimer_Tick; // Action on tick
                    supervisorTimer.Start();
                    timerState = true;

                }
                else
                {
                    LogsHandler.Write("ERROR: APPSTART - Couldn't connect to both links.");
                    MessageBox.Show("Couldn't connect to both links.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Stop();
                }
            }
            else
            {
                //2 wifi obsługa
                LogsHandler.Write("MONITOR SUPERVISOR - Initializing monitoring for 2 SSIDs mode.");
                LogsHandler.Write("MONITOR SUPERVISOR - Checking main link");

                if (CheckLink(0))
                {
                    NetworkManager.SwitchNetwork(2, true);
                    Thread.Sleep(5000);
                    LogsHandler.Write("MONITOR SUPERVISOR - Checking backup link");
                    if (CheckLink(0))
                    {
                        Thread.Sleep(5000);
                        NetworkManager.SwitchNetwork(1, true);
                        UMonitorState = true;
                        UMonitor = StartMonitor(0);
                        supervisorTimer.Interval = AppConfig.currentConfig.Timeout * 10;
                        supervisorTimer.Tick += SupervisorTimer_Tick; // Action on tick
                        supervisorTimer.Start();
                        
                    }
                    else
                    {
                        LogsHandler.Write("MONITOR SUPERVISOR - Backup link check failed.");
                        Stop();
                    }

                }
                else
                {
                    LogsHandler.Write("MONITOR SUPERVISOR - Main link check failed.");
                    Stop();
                }

            }

        }
        public void Stop()
        {
            KillMonitors();
            State = false;
            if (timerState)
            {
                supervisorTimer.Stop();
            }
        }

        private void SupervisorTimer_Tick(object sender, EventArgs e)
        {
            // Checking if monitor scripts are sending new data, if not rerunning the script
            if (MLMonitorState)
            {
                if (SocketServer.lastMID == lastMIDchecked)
                {
                    Rerun(1);
                }
                lastMIDchecked = SocketServer.lastMID;
            }
            if (BLMonitorState)
            {
                if (SocketServer.lastBID == lastBIDchecked)
                {
                    Rerun(2);
                }
                lastBIDchecked = SocketServer.lastBID;
            }
            if (UMonitorState)
            {
                if((SocketServer.lastBID == lastBIDchecked) && (SocketServer.lastMID == lastMIDchecked))
                {
                    Rerun(0);
                }
                lastMIDchecked = SocketServer.lastMID;
                lastBIDchecked = SocketServer.lastBID;
            }
        }

        private string GetIp(string ifname)
        {
            string ip = "ERROR";

            string path = AppConfig.GetScriptPath("ip_fetcher.py");
            //string pythonExecutable = "py";

            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = AppConfig.pythonInterpreter,
                Arguments = $"-u \"{path}\" -n \"{ifname}\"",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using (Process process = Process.Start(startInfo))
            {
                if (process != null)
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string errors = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(errors))
                    {
                        LogsHandler.Write($"ERROR: MONITOR SUPERVIRSOR - IP fetcher crashed: {errors}");
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(output))
                        {
                            LogsHandler.Write($"ERROR: MONITOR SUPERVISOR - cannot find IP tied to interface {ifname}");
                            ip = "ERROR";
                        }
                        else
                        {
                            LogsHandler.Write($"MONITOR SUPERVISOR - IP found for interface {ifname}: {output.Trim()}.");
                            ip = output;
                        }
                    }
                }
            }


            return ip;
        }

        private Process StartMonitor(int link) //true = main link, false = backup link
        {
            string dest1 = config.PingIp1;
            string dest2 = config.PingIp2;
            string dest3 = config.PingIp3;
            int timeout = config.Timeout;
            string path = AppConfig.GetScriptPath("monitor.py");
            string args = "";
            if (link == 1)
            {
                if (MLMonitor != null) MLMonitor.Kill();
                args = $"-u \"{path}\" -m \"Monitor\" -d1 \"{dest1}\" -d2 \"{dest2}\" -d3 \"{dest3}\" -s \"{GetIp(config.MlName)}\" -t {timeout} -l \"{link}\"";
            }
            else if (link == 2)
            {
                if (BLMonitor != null) BLMonitor.Kill();
                args = $"-u \"{path}\" -m \"Monitor\" -d1 \"{dest1}\" -d2 \"{dest2}\" -d3 \"{dest3}\" -s \"{GetIp(config.BlName)}\" -t {timeout} -l \"{link}\"";

            }
            else if (link == 0)
            {
                if (UMonitor != null) UMonitor.Kill();
                args = $"-u \"{path}\" -m \"Monitor\" -d1 \"{dest1}\" -d2 \"{dest2}\" -d3 \"{dest3}\" -t {timeout} -l \"{link}\"";
            }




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
                if (link == 1)
                {
                    LogsHandler.Write("MONITOR SUPERVISOR - Main link monitor initialized");
                }
                else if (link == 2)
                {
                    LogsHandler.Write("MONITOR SUPERVISOR - Backup link monitor initialized");
                }
                else
                {
                    LogsHandler.Write("MONITOR SUPERVISOR - Unified monitor initialized");
                }
            }
            else
            {
                string linkName = "UNKNOWN";
                if(link == 1)
                {
                    linkName = "main link";
                }else if (link == 2)
                {
                    linkName = "backup link";
                }else if (link == 0)
                {
                    linkName = "unified";

                }
                LogsHandler.Write($"ERROR: NETWORK MANAGER - cannot initialize {linkName} monitor");
            }
            return process;
        }

        private bool CheckLink(int link)
        {
            string dest1 = config.PingIp1;
            string dest2 = config.PingIp2;
            string dest3 = config.PingIp3;
            int timeout = config.Timeout;
            string source = "";

            if (link == 1)
            {
                source = GetIp(config.MlName);
            }
            else if (link == 2)
            {
                source = GetIp(config.BlName);
            }
            if (source == "ERROR")
            {
                return false;
            }
            string args;
            string path = AppConfig.GetScriptPath("monitor.py");
            if (link != 0)
            {
                args = $"-u \"{path}\" -m \"Check\" -d1 \"{dest1}\" -d2 \"{dest2}\" -d3 \"{dest3}\" -t {timeout} -l \"{link}\"";
            }
            else args = $"-u \"{path}\" -m \"Check\" -d1 \"{dest1}\" -d2 \"{dest2}\" -d3 \"{dest3}\" -s \"{source}\" -t {timeout} -l \"{link}\"";



            ProcessStartInfo startInfo = new ProcessStartInfo
            {
                FileName = AppConfig.pythonInterpreter,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
                using (Process process = Process.Start(startInfo))
            {
                if (process != null)
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string errors = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (!string.IsNullOrEmpty(errors))
                    {
                        LogsHandler.Write($"ERROR: MONITOR SUPERVISOR - link monitor mode check crashed: {errors}");

                        return false;
                    }
                    else if (output.Trim() == "No internet connection.")
                    {
                        if (link == 'M')
                        {
                            LogsHandler.Write($"ERROR: MONITOR SUPERVISOR - Main link offline");

                        }
                        else
                        {
                            LogsHandler.Write($"ERROR: MONITOR SUPERVISOR - Backup link offline");
                        }
                        return false;
                    }
                    else
                    {
                        return true;
                    }
                } else return false;
            }
        }
      

        private void Rerun(int link)
        {
            if (link == 1 && MLMonitorState == true)
            {
                LogsHandler.Write("MONITOR SUPERVISOR - Rerunning main link monitor");
                MLMonitor = StartMonitor(link);
            }
            else if (link == 2 && BLMonitorState == true)
            {
                LogsHandler.Write("MONITOR SUPERVISOR - Rerunning backup link monitor");
                BLMonitor = StartMonitor(link);
            }else if (UMonitorState)
            {
                LogsHandler.Write("MONITOR SUPERVISOR - Rerunning Unified link monitor");
                UMonitor = StartMonitor(link);
            }
        }

        private void KillMonitors() {
            MLMonitorState = false; BLMonitorState = false; UMonitorState = false;
            if (MLMonitor != null)
            {
                try
                {
                    MLMonitor.Kill();
                    MLMonitor = null;
                    LogsHandler.Write("MONITOR SUPERVISOR - Main link monitor script terminated");
                }
                catch
                {
                    LogsHandler.Write("ERROR: MONITOR SUPERVISOR - failed to kill main link monitor script");
                }
            }
            if (BLMonitor != null)
            {
                try
                {
                    BLMonitor.Kill();
                    BLMonitor = null;
                    LogsHandler.Write("MONITOR SUPERVISOR - Backup link monitor script terminated");
                }
                catch
                {
                    LogsHandler.Write("ERROR: MONITOR SUPERVISOR - failed to kill backup link monitor script");
                }
            }
            if (UMonitor != null)
            {
                try
                {
                    UMonitor.Kill();
                    UMonitor = null;
                    LogsHandler.Write("MONITOR SUPERVISOR - Unified monitor script terminated");
                }
                catch
                {
                    LogsHandler.Write("ERROR: MONITOR SUPERVISOR - failed to kill unified monitor script");
                }
            }
        }
        
    }
}
