using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Collections.Concurrent;
using System.Windows.Forms;
using ScottPlot;
using ScottPlot.Plottables;

namespace FOFB_core
{
    public partial class uc_graphs : UserControl
    {
        public static uc_graphs Instance { get; private set; }

        private DataLogger _loggerDelayMain;
        private DataLogger _loggerDelayBackup;

        private DataLogger _loggerConnectionMain;
        private DataLogger _loggerConnectionBackup;

        private DataLogger _loggerActiveMain;
        private DataLogger _loggerActiveBackup;

        private System.Windows.Forms.Timer GraphUpdateTimer;


        public uc_graphs()
        {
            InitializeComponent();
            SetupCharts();

            GraphUpdateTimer = new System.Windows.Forms.Timer();
            GraphUpdateTimer.Interval = AppConfig.currentConfig.Timeout; // in ms
            GraphUpdateTimer.Tick += GraphUpdateTimer_Tick; // action on tick
            GraphUpdateTimer.Start();
        }

        private void SetupCharts()
        {

            // 1.DELAY 
            _loggerDelayMain = plotDelay.Plot.Add.DataLogger();
            _loggerDelayMain.LegendText = "Main";
            _loggerDelayMain.Color = ScottPlot.Color.FromHex("#007ACC");

            _loggerDelayBackup = plotDelay.Plot.Add.DataLogger();
            _loggerDelayBackup.LegendText = "Backup";
            _loggerDelayBackup.Color = ScottPlot.Color.FromHex("#FF8C00");

            plotDelay.Plot.Title("Link Delay (ms)");
            ConfigureTimeAxisOnly(plotDelay.Plot);

            plotDelay.Plot.Legend.BackgroundColor = Colors.White;
            plotDelay.Plot.Legend.OutlineStyle.IsVisible = false;
            plotDelay.Plot.Legend.OutlineWidth = 0;
            plotDelay.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
            plotDelay.Plot.ShowLegend(Alignment.UpperLeft);


            // 2. CONNECTION
            _loggerConnectionMain = plotConnection.Plot.Add.DataLogger();
            _loggerConnectionMain.LegendText = "Main";
            _loggerConnectionMain.Color = ScottPlot.Color.FromHex("#007ACC");

            _loggerConnectionBackup = plotConnection.Plot.Add.DataLogger();
            _loggerConnectionBackup.LegendText = "Backup";
            _loggerConnectionBackup.Color = ScottPlot.Color.FromHex("#FF8C00");

            plotConnection.Plot.Title("Connection");
            plotConnection.Plot.Axes.SetLimitsY(-0.1, 1.1); // Limits for axis Y
            ConfigureTimeAxisOnly(plotConnection.Plot);
            plotConnection.Plot.Legend.BackgroundColor = Colors.White;
            plotConnection.Plot.Legend.OutlineStyle.IsVisible = false;
            plotConnection.Plot.Legend.OutlineWidth = 0;
            plotConnection.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
            plotConnection.Plot.ShowLegend(Alignment.UpperLeft);

            // 3. ACTIVE LINK STATE 
            _loggerActiveMain = plotActiveLink.Plot.Add.DataLogger();
            _loggerActiveMain.LegendText = "Main";
            _loggerActiveMain.Color = ScottPlot.Color.FromHex("#007ACC");

            _loggerActiveBackup = plotActiveLink.Plot.Add.DataLogger();
            _loggerActiveBackup.LegendText = "Backup";
            _loggerActiveBackup.Color = ScottPlot.Color.FromHex("#FF8C00");

            plotActiveLink.Plot.Title("Active Link");
            plotActiveLink.Plot.Axes.SetLimitsY(-0.1, 1.1); // Limits for axis Y
            ConfigureTimeAxisOnly(plotActiveLink.Plot);

            plotActiveLink.Plot.Legend.BackgroundColor = Colors.White;
            plotActiveLink.Plot.Legend.OutlineStyle.IsVisible = false;
            plotActiveLink.Plot.Legend.OutlineWidth = 0;
            plotActiveLink.Plot.Legend.Orientation = ScottPlot.Orientation.Horizontal;
            plotActiveLink.Plot.ShowLegend(Alignment.UpperLeft);

            //Sliding graphs to the left
            _loggerDelayMain.ViewSlide(); _loggerDelayBackup.ViewSlide();
            _loggerConnectionMain.ViewSlide(); _loggerConnectionBackup.ViewSlide();
            _loggerActiveMain.ViewSlide(); _loggerActiveBackup.ViewSlide();
        }


        // Axis X: time
        private void ConfigureTimeAxisOnly(ScottPlot.Plot plot)
        {
            plot.Axes.DateTimeTicksBottom(); 

            plot.RenderManager.RenderStarting += (s, e) =>
            {
                var ticks = plot.Axes.Bottom.TickGenerator.Ticks;
                for (int i = 0; i < ticks.Length; i++)
                {
                    DateTime dt = DateTime.FromOADate(ticks[i].Position);
                    ticks[i] = new ScottPlot.Tick(ticks[i].Position, dt.ToString("HH:mm:ss"), ticks[i].IsMajor);
                }
            };
        }

        // Clearing graphs
        public void ClearGraphs()
        {
            // Clearing loggers
            _loggerDelayMain.Data.Coordinates.Clear();
            _loggerDelayBackup.Data.Coordinates.Clear();

            _loggerConnectionMain.Data.Coordinates.Clear();
            _loggerConnectionBackup.Data.Coordinates.Clear();

            _loggerActiveMain.Data.Coordinates.Clear();
            _loggerActiveBackup.Data.Coordinates.Clear();

            // Resetting Axis
            plotDelay.Plot.Axes.AutoScale();
            plotConnection.Plot.Axes.AutoScale();
            plotActiveLink.Plot.Axes.AutoScale();
            plotConnection.Plot.Axes.SetLimitsY(-0.1, 1.1);
            plotActiveLink.Plot.Axes.SetLimitsY(-0.1, 1.1);

            // Refreshing graphs
            plotDelay.Refresh();
            plotConnection.Refresh();
            plotActiveLink.Refresh();
        }


        public void UpdateGraphs(int activeLink)
        {
            double nowX = DateTime.Now.ToOADate();
            bool dataChanged = false;

            // DELAY
            if (SocketServer.MLMonitorQ_delay.TryGetLatest(out double valDelayM))
            {
                _loggerDelayMain.Add(nowX, valDelayM);
                dataChanged = true;
            }
            if (SocketServer.BLMonitorQ_delay.TryGetLatest(out double valDelayB))
            {
                _loggerDelayBackup.Add(nowX, valDelayB);
                dataChanged = true;
            }

            // CONNECTION
            if (SocketServer.MLMonitorQ_connection.TryGetLatest(out double valConnectionM))
            {
                _loggerConnectionMain.Add(nowX, valConnectionM);
                dataChanged = true;
            }
            if (SocketServer.BLMonitorQ_connection.TryGetLatest(out double valConnectionB))
            {
                _loggerConnectionBackup.Add(nowX, valConnectionB);
                dataChanged = true;
            }

            // ACTIVE LINK
            if (dataChanged)
            {
                int mainState = 0;
                int backupState = 0;
                if (activeLink == 1)
                {
                    mainState = 1;
                    backupState = 0;
                }
                else if (activeLink == 2)
                {
                    backupState = 1;
                    mainState = 0;
                }


                    _loggerActiveMain.Add(nowX, mainState);
                _loggerActiveBackup.Add(nowX, backupState);

                // Showing only last 2 minutes
                double windowWidth = TimeSpan.FromSeconds(120).TotalDays;

                // Sztywne ramy czasowe osi X – teraz nie zresetują się do zera
                plotDelay.Plot.Axes.SetLimitsX(nowX - windowWidth, nowX);
                plotConnection.Plot.Axes.SetLimitsX(nowX - windowWidth, nowX);
                plotActiveLink.Plot.Axes.SetLimitsX(nowX - windowWidth, nowX);

                // Refreshing
                plotDelay.Refresh();
                plotConnection.Refresh();
                plotActiveLink.Refresh();
            }
            
        }

        private void GraphUpdateTimer_Tick(object sender, EventArgs e)
        {
            if (NetworkManager.State.running)
            {
                UpdateGraphs(AppConfig.activeLink);
            }
        }


    }
}
