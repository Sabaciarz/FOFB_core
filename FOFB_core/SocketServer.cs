using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Globalization;


namespace FOFB_core
{
    public static class SocketServer
    {
        private static bool isRunning;
        private const int PORT = 25001;
        private static TcpListener listener = new TcpListener(IPAddress.Loopback, PORT);
        public static string lastMID, lastBID;


        //containers
        public static ConcurrentCircularBuffer MLMonitorQ_delay;
        public static ConcurrentCircularBuffer BLMonitorQ_delay;
        public static ConcurrentCircularBuffer MLMonitorQ_connection;
        public static ConcurrentCircularBuffer BLMonitorQ_connection;



        public static void Start()
        {
            if (isRunning) return;
            LogsHandler.Write("SOCKET SERVER - Started");
            CreateContainers();

            listener.Start();
            isRunning = true;

            Task.Run(() => ListenLoop());
        }

        private static void CreateContainers()
        {
            int max_lines=0;
            
            anomalies_list anomalyList = anomalies_list.GetAnomalies();

            foreach (var anomaly in anomalyList.Rules)
            {
                if (anomaly.Within > max_lines) max_lines = anomaly.Within;
            }

            MLMonitorQ_delay = new ConcurrentCircularBuffer(max_lines);
            BLMonitorQ_delay = new ConcurrentCircularBuffer(max_lines);
            MLMonitorQ_connection = new ConcurrentCircularBuffer(10);
            BLMonitorQ_connection = new ConcurrentCircularBuffer(10);
        }



        private static void ListenLoop()
        {
            while (isRunning)
            {
                try
                {
                    // Waiting for connection
                    TcpClient client = listener.AcceptTcpClient();

                    // Handling client in task
                    Task.Run(() => ClientHandle(client));
                }
                catch
                {
                    //Aborting on stop
                }
            }
        }

        private static void ClientHandle(TcpClient client)
        {
            try
            {
                using (client)
                using (NetworkStream stream = client.GetStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null) //reading new line
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        char link = line[0];
                        LogsHandler.Write(line, false, 'M');
                        if(link == 'U')
                        {
                            if(AppConfig.activeLink == 1)
                            {
                                link = 'M';
                                BLMonitorQ_delay.Add(AppConfig.currentConfig.Timeout);
                                BLMonitorQ_connection.Add(0);
                            }
                            else if (AppConfig.activeLink == 2)
                            {
                                link = 'B';
                                MLMonitorQ_delay.Add(AppConfig.currentConfig.Timeout);
                                MLMonitorQ_connection.Add(0);
                            }
                        }
                        // shattering line into pieces
                        string[] pieces = line.Split(',');
                        if (link == 'M')
                        {
                            // handling main link monitor information
                            lastMID = pieces[0];
                            MLMonitorQ_delay.Add(double.Parse(pieces[1], System.Globalization.CultureInfo.InvariantCulture));
                            MLMonitorQ_connection.Add(double.Parse(pieces[2], System.Globalization.CultureInfo.InvariantCulture));

                        }

                        else if (link == 'B')
                        {
                            // handling backup link monitor information
                            lastBID = pieces[0];
                            BLMonitorQ_delay.Add(double.Parse(pieces[1], System.Globalization.CultureInfo.InvariantCulture));
                            BLMonitorQ_connection.Add(double.Parse(pieces[2], System.Globalization.CultureInfo.InvariantCulture));
                        }
                    }
                }
            }
            catch
            {
                // CONNECTION LOST
                //LogsHandler.Write("ERROR: SOCKET SERVER - Lost client");
            }
        }

        public static void Stop()
        {
            LogsHandler.Write("SOCKET SERVER - Terminated");
            isRunning = false;
            listener?.Stop();
        }

       
    }



}
