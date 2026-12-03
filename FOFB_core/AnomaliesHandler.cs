using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using static System.Windows.Forms.LinkLabel;

namespace FOFB_core
{
    public class AnomaliesHandler
    {
        private List<AnomalyRowModel> Anomalies { get; set; } = new List<AnomalyRowModel>();
        private CancellationTokenSource cts;
        private bool BackupUp = true;


        // Initializing
        public void OverseerStart()
        {
            
            OverseerStop();
            anomalies_list anomalyList = anomalies_list.GetAnomalies();
            if (anomalyList == null)
            {
                OverseerStop();
                LogsHandler.Write("ERROR: OVERSEER - No netrules to watch");
                return;
            }
            cts = new CancellationTokenSource();

            LogsHandler.Write("OVERSEER - Netrule overseer started");

            // Each anomaly gets it's own task
            foreach (var anomaly in anomalyList.Rules)
            {
                Task.Run(() => SingleAnomalyWatcher(anomaly, cts.Token));
                LogsHandler.Write($"OVERSEER - Started watcher for netrule {anomaly.Id}");
            }
            if (!(AppConfig.currentConfig.MlType == true && AppConfig.currentConfig.BlType == true)){
                Task.Run(() => BackupWatcher(cts.Token));
                LogsHandler.Write($"OVERSEER - Started backup link availability watcher");
            }

        }

        // Terminating - killing all the watchers
        public void OverseerStop()
        {
            if (cts != null)
            {
                cts.Cancel();
                cts.Dispose();
                cts = null;

                LogsHandler.Write("OVERSEER - Netrule overseer terminated");
            }
        }
        private async Task BackupWatcher(CancellationToken token)
        {
            int timeout = AppConfig.currentConfig.Timeout;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    double score = Calculate(10, 2, 2);
                    if (score == 0)
                    {
                        LogsHandler.Write("ERROR: OVERSEER - Backup link is down", true);
                        BackupUp = false;
                        if (AppConfig.activeLink == 2)
                        {
                            NetworkManager.SwitchNetwork(2);
                        }
                    }
                    else
                    {
                        if (!BackupUp)
                        {
                            BackupUp = true;
                            LogsHandler.Write("OVERSEER - Backup link is back online");
                        }
                    }
                    

                }
                catch
                {
                }


                // Waiting for new ping response
                await Task.Delay(timeout, token);
            }
        }

        private async Task SingleAnomalyWatcher(AnomalyRowModel anomaly, CancellationToken token)
        {
            int timeout = AppConfig.currentConfig.Timeout;
            int tempBlock = 0;

            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (tempBlock != 0) tempBlock--;
                    // //if both links are wifi and backup is active watcher cant work
                    if (AppConfig.currentConfig.MlType == true && AppConfig.currentConfig.BlType == true && AppConfig.activeLink == 2) 
                    {
                        await Task.Delay(timeout, token);
                        continue;
                    }
                    // Calculating the data gathered
                    double score = Calculate(anomaly.Within, anomaly.Type);
                    // 21372137 is a flag that not enough data has been gathered (packets received < within)
                    bool anomalyDetected = false;
                    if (score == 12864705)
                    {
                        continue;
                    }
                    if (anomaly.Type == 1)
                    {
                        if (score > anomaly.Value) anomalyDetected = true;
                    }else if (anomaly.Type == 2)
                    {
                        if (score < anomaly.Value) anomalyDetected = true;
                    }
                    // Checking to see if anomaly happened on recent ping response
                    if (anomalyDetected)
                    {
                        if (tempBlock == 0)
                        {
                            // Anomaly detected
                            LogsHandler.Write($"OVERSEER - Netrule violation found on main link - ID{anomaly.Id}");

                            if (BackupUp)
                            {
                                tempBlock += anomaly.Within * 2;
                                if (timeout > 0 && tempBlock > 0)
                                {
                                    int incrementInCycles = (int)((AppConfig.currentConfig.ClockIncrementTime * 1000.0) / timeout);
                                    if (tempBlock >= incrementInCycles && tempBlock > 10)
                                    {
                                        tempBlock = incrementInCycles - 10;
                                    }
                                }



                                if (!AppConfig.currentConfig.Failover)
                                {
                                    await Task.Delay(timeout, token);
                                    continue;
                                }
                                if (AppConfig.activeLink == 1)
                                {
                                    NetworkManager.SwitchNetwork(2);
                                }
                                if (AppConfig.currentConfig.Failback == true)
                                {
                                    Clock.ClockAdd();
                                }
                            }
                            else
                            {
                                LogsHandler.Write($"ERROR: OVERSEER - Cannot react to netrule violation ID{anomaly.Id} due to backup link being offline");

                            }



                        }
                        

                    }
                }
                catch
                {
                    // 
                }

                // Waiting for new ping response
                await Task.Delay(timeout, token);
            }
        }



        private double Calculate(int no_values, int type, int link = 1)
        {
            // Selecting buffer
            ConcurrentCircularBuffer buffer = null;
            if (link == 1)
            {
                if (type == 1)
                {
                    buffer = SocketServer.MLMonitorQ_delay;
                }else if (type == 2)
                {
                    buffer = SocketServer.MLMonitorQ_connection;
                }
            }
            else
            {
                if (type == 1)
                {
                    buffer = SocketServer.BLMonitorQ_delay;
                }
                else if (type == 2)
                {
                    buffer = SocketServer.BLMonitorQ_connection;
                }
            }

            // Downloading X latest values
            double[] values = buffer.GetLatestX(no_values);
            int validValues = no_values;
            // Not enough data flag
            if (values.Length < no_values)
            {
                return 12864705;
            }

            // Average
            double sum = 0;
            for (int i = 0; i < values.Length; i++)
            {
                if (type == 1 && values[i] == AppConfig.currentConfig.Timeout) validValues--;
                else sum += values[i];
            }
            double score = 12864705;
            if (validValues >= 0.5*no_values) score = sum / validValues;
 
            if (type == 1)
            {
                return score;
            }
            else if(type==2)
            {
                score *= 100;
            }
            return score;
        }


    }
}
