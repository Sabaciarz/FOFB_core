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
        private readonly static string anomaliesFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "anomalies.json");
        private List<AnomalyRowModel> Anomalies { get; set; } = new List<AnomalyRowModel>();
        private static int AnomaliesCount;
        private CancellationTokenSource cts;


        // Initializing
        public void OverseerStart()
        {
            
            OverseerStop();
            anomalies_list anomalyList = GetAnomalies();
            if (anomalyList == null)
            {
                OverseerStop();
                LogsHandler.Write("ERROR: OVERSEER - No anomalies to watch");
                return;
            }
            cts = new CancellationTokenSource();

            LogsHandler.Write("OVERSEER - Anomaly overseer started");

            // Each anomaly gets it's own task
            foreach (var anomaly in anomalyList.Rules)
            {
                Task.Run(() => SingleAnomalyWatcher(anomaly, cts.Token));
                LogsHandler.Write($"OVERSEER - Started watcher for anomaly {anomaly.Id}");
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

                LogsHandler.Write("OVERSEER - Anomaly overseer terminated");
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
                    if (score == 21372137)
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
                            LogsHandler.Write($"OVERSEER - Anomaly found on main link - ID{anomaly.Id}");
                            tempBlock += anomaly.Within * 2;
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

        // Downloading list of anomalies set by user
        private anomalies_list GetAnomalies()
        {
            anomalies_list anomalies = null;
            if (File.Exists(anomaliesFilePath))
            {
                try
                {
                    string jsonString = File.ReadAllText(anomaliesFilePath);
                    anomalies = JsonSerializer.Deserialize<anomalies_list>(jsonString) ?? new anomalies_list();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error reading anomalies file: {ex.Message}", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    LogsHandler.Write($"ERROR: ANOMALIES HANDLER - Error reading anomalies file");
                    NetworkManager.Stop();
                }
            }
            AnomaliesCount = anomalies.Rules.Count;
            return anomalies;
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

            // Enough data flag
            if (values.Length < no_values)
            {
                return 21372137;
            }

            // Average
            double sum = 0;
            for (int i = 0; i < values.Length; i++)
            {
                sum += values[i];
            }

            double score = sum / no_values;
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
