using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;

namespace FOFB_core

{
    public partial class FOFB : Form
    {
        private uc_config pageConfig = new uc_config();
        private uc_anomalies pageAnomalies = new uc_anomalies();
        private uc_logs pageLogs = new uc_logs();
        private uc_graphs pageGraphs = new uc_graphs();
        //private uc_settings pageSettings = new uc_settings();


        private Color inactiveColor = Color.FromArgb(42, 42, 42);
        private Color activeColor = Color.FromArgb(88, 88, 88);
        private Color blockedColor = Color.FromArgb(130, 130, 130);

        private System.Windows.Forms.Timer uiTimer;

        private bool freshStart = true;


        public FOFB()
        {
            InitializeComponent();

            try
            {
                // ICONS
                string appFolder = AppDomain.CurrentDomain.BaseDirectory;
                string iconFolder = Path.Combine(appFolder, "icons");
                buttonNavAnomalies.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonAnomalies.png"));
                buttonNavConfig.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonConfig.png"));
                //buttonNavSettings.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonSettings.png"));
                buttonNavGraphs.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonGraphs.png"));
                buttonNavLogs.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonLogs.png"));
                buttonNavMain.BackgroundImage = Image.FromFile(Path.Combine(iconFolder, "buttonMain.png"));

            }
            catch (Exception ex)
            {
                // no files anticrash
                MessageBox.Show($"ERROR: MAIN PAGE - Cannot load icons: {ex.Message}");
            }

            // Binding nav buttons
            buttonNavConfig.Click += (s, ev) =>
            {
                ShowPage(pageConfig, buttonNavConfig);
                labelCurrentPage.Text = "Config";
            };
            buttonNavAnomalies.Click += (s, ev) =>
            {
                ShowPage(pageAnomalies, buttonNavAnomalies);
                labelCurrentPage.Text = "Anomalies";
            };
            buttonNavLogs.Click += (s, ev) =>
            {
                ShowPage(pageLogs, buttonNavLogs);
                labelCurrentPage.Text = "Logs";
            };
            buttonNavGraphs.Click += (s, ev) =>
            {
                ShowPage(pageGraphs, buttonNavGraphs);
                labelCurrentPage.Text = "Graphs";
            };
            /*buttonNavSettings.Click += (s, ev) =>
            {
                ShowPage(pageSettings, buttonNavSettings);
                labelCurrentPage.Text = "Settings";
            };*/
            buttonNavMain.Click += (s, ev) =>
            {
                MainPage(s, ev);
                labelCurrentPage.Text = "Main";
            };


            LogsHandler.Write("App started");

            // Loading first page
            this.Load += MainPage;

            uiTimer = new System.Windows.Forms.Timer();
            uiTimer.Interval = 1000; // in ms
            uiTimer.Tick += UiTimer_Tick; // action on tick
            uiTimer.Start();

        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            
            // Main screen clock update
            if (labelClock != null && !labelClock.IsDisposed)
            {
                TimeSpan time = TimeSpan.FromSeconds(Clock.GetRemainingTime());
                labelClock.Text = $"Automatic switch to main in:\n{time.ToString(@"mm\:ss")}";
            }
            // Changing UI
            UpdateMainPageUI();
        }

        private void UpdateMainPageUI()
        {
            if (buttonMain == null) return;  // Checking for main page

            if (NetworkManager.State.running == false)
            {
                buttonMain.BackColor = Color.LimeGreen;
                buttonMain.Text = "START SYSTEM";
                buttonNavAnomalies.Enabled = true;
                buttonNavConfig.Enabled = true;
                buttonNavAnomalies.BackColor = inactiveColor;
                buttonNavConfig.BackColor = inactiveColor;
                labelActive.Text = "Active link:\n-";
            }
            else
            {
                buttonMain.BackColor = Color.Red;
                buttonMain.Text = "STOP SYSTEM";
                buttonNavAnomalies.Enabled = false;
                buttonNavConfig.Enabled = false;
                buttonNavAnomalies.BackColor = blockedColor;
                buttonNavConfig.BackColor = blockedColor;
            }
            if (freshStart)
            {
                labelActive.Text = "Active link:\n-";
                buttonSwitchBackup.Enabled = true;
                buttonSwitchMain.Enabled = true;
            }
            else
            {
                if (AppConfig.activeLink == 1) // main link
                {
                    buttonSwitchMain.Enabled = false;
                    buttonSwitchBackup.Enabled = true;
                    labelActive.Text = "Active link:\nMAIN";
                }
                else // backup link
                {
                    buttonSwitchMain.Enabled = true;
                    buttonSwitchBackup.Enabled = false;
                    labelActive.Text = "Active link:\nBACKUP";
                }
            }
            
        }


        // Main page load
        private void MainPage(object sender, EventArgs e)
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(buttonMain);
            panelMain.Controls.Add(buttonSwitchMain);
            panelMain.Controls.Add(buttonSwitchBackup);
            panelMain.Controls.Add(labelClock);
            panelMain.Controls.Add(labelActive);

            Check_buttons(buttonNavMain);

        }

        // Other pages load
        private void ShowPage(UserControl chosenPage, Button clickedButton)
        {
            panelMain.Controls.Clear();

            chosenPage.Dock = DockStyle.Fill;

            panelMain.Controls.Add(chosenPage);

            Check_buttons(clickedButton);



        }

        private void Check_buttons(Button clickedButton)
        {

            // Resetting colors
            buttonNavLogs.BackColor = inactiveColor;
            //buttonNavSettings.BackColor = inactiveColor;
            buttonNavMain.BackColor = inactiveColor;
            buttonNavGraphs.BackColor = inactiveColor;

            if (NetworkManager.State.running == true)
            {
                buttonNavConfig.BackColor = blockedColor;
                buttonNavAnomalies.BackColor = blockedColor;
                buttonNavConfig.Enabled = false;
                buttonNavAnomalies.Enabled = false;
            }
            else if (NetworkManager.State.running == false)
            {
                buttonNavConfig.BackColor = inactiveColor;
                buttonNavAnomalies.BackColor = inactiveColor;
                buttonNavConfig.Enabled = true;
                buttonNavAnomalies.Enabled = true;
            }
            clickedButton.BackColor = activeColor;
        }




        private void ButtonMain_Click(object sender, EventArgs e)
        {
            freshStart = false;
            if (NetworkManager.State.running == false)
            {
                buttonMain.BackColor = Color.Orange;
                buttonMain.Text = "Initializing...";
                NetworkManager.Start();
                pageGraphs.ClearGraphs();

            }
            else if (NetworkManager.State.running == true)
            {
                buttonMain.BackColor = Color.LimeGreen;
                buttonMain.Text = "START APP";
                buttonNavAnomalies.Enabled = true;
                buttonNavConfig.Enabled = true;
                buttonNavAnomalies.BackColor = inactiveColor;
                buttonNavConfig.BackColor = inactiveColor;
                NetworkManager.Stop();
            }
        }


        //Close button
        private void ButtonClose_Click(object sender, EventArgs e)
        {
            if(NetworkManager.State.running == true)
            {
                NetworkManager.Stop();

            }
            this.Close();
        }

        //Minimize button
        private void ButtonMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        
        private void ButtonSwitchMain_Click(object sender, EventArgs e)
        {
            //AppConfig.activeLink = 2;
            NetworkManager.SwitchNetwork(1);
            Clock.ClockReset();
            buttonSwitchMain.Enabled = false;
            buttonSwitchBackup.Enabled = true;
            freshStart = false;
        }

        private void ButtonSwitchBackup_Click(object sender, EventArgs e)
        {
            //AppConfig.activeLink = 1;
            NetworkManager.SwitchNetwork(2);
            if (!AppConfig.currentConfig.Failback)
            {
                Clock.ClockAdd();
            }
            buttonSwitchMain.Enabled = true;
            buttonSwitchBackup.Enabled = false;
            freshStart = false;
        }


        private void InitializeComponent()
        {
            panelNavigation = new Panel();
            buttonNavAnomalies = new Button();
            buttonNavGraphs = new Button();
            buttonNavLogs = new Button();
            //buttonNavSettings = new Button();
            buttonNavConfig = new Button();
            buttonNavMain = new Button();
            panelMain = new Panel();
            labelClock = new Label();
            buttonSwitchBackup = new Button();
            buttonSwitchMain = new Button();
            panelHeader = new Panel();
            labelCurrentPage = new Label();
            buttonMinimize = new Button();
            buttonClose = new Button();
            buttonMain = new Button();
            labelActive = new Label();
            panelNavigation.SuspendLayout();
            panelMain.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelNavigation
            // 
            panelNavigation.BackColor = Color.FromArgb(42, 42, 42);
            panelNavigation.Controls.Add(buttonNavAnomalies);
            panelNavigation.Controls.Add(buttonNavGraphs);
            panelNavigation.Controls.Add(buttonNavLogs);
            //panelNavigation.Controls.Add(buttonNavSettings);
            panelNavigation.Controls.Add(buttonNavConfig);
            panelNavigation.Controls.Add(buttonNavMain);
            panelNavigation.Location = new Point(0, 25);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(100, 625);
            panelNavigation.TabIndex = 0;
            // 
            // buttonNavAnomalies
            // 
            buttonNavAnomalies.Location = new Point(0, 200);
            buttonNavAnomalies.Name = "buttonNavAnomalies";
            buttonNavAnomalies.Size = new Size(100, 100);
            buttonNavAnomalies.TabIndex = 2;
            buttonNavAnomalies.UseVisualStyleBackColor = true;
            // 
            // buttonNavGraphs
            // 
            buttonNavGraphs.Location = new Point(0, 300);
            buttonNavGraphs.Name = "buttonNavGraphs";
            buttonNavGraphs.Size = new Size(100, 100);
            buttonNavGraphs.TabIndex = 3;
            buttonNavGraphs.UseVisualStyleBackColor = true;
            // 
            // buttonNavLogs
            // 
            buttonNavLogs.Location = new Point(0, 400);
            buttonNavLogs.Name = "buttonNavLogs";
            buttonNavLogs.Size = new Size(100, 100);
            buttonNavLogs.TabIndex = 4;
            buttonNavLogs.UseVisualStyleBackColor = true;
            // 
            // buttonNavSettings
            // 
            /*
            buttonNavSettings.Location = new Point(0, 500);
            buttonNavSettings.Name = "buttonNavSettings";
            buttonNavSettings.Size = new Size(100, 100);
            buttonNavSettings.TabIndex = 5;
            buttonNavSettings.UseVisualStyleBackColor = true;
            */
            // 
            // buttonNavConfig
            // 
            buttonNavConfig.Location = new Point(0, 100);
            buttonNavConfig.Name = "buttonNavConfig";
            buttonNavConfig.Size = new Size(100, 100);
            buttonNavConfig.TabIndex = 1;
            buttonNavConfig.UseVisualStyleBackColor = true;
            // 
            // buttonNavMain
            // 
            buttonNavMain.Location = new Point(0, 0);
            buttonNavMain.Name = "buttonNavMain";
            buttonNavMain.Size = new Size(100, 100);
            buttonNavMain.TabIndex = 0;
            buttonNavMain.Tag = "1";
            buttonNavMain.UseVisualStyleBackColor = true;
            // 
            // panelMain
            // 
            panelMain.BackColor = SystemColors.ControlDarkDark;
            panelMain.Location = new Point(100, 25);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(900, 625);
            panelMain.TabIndex = 0;
            // 
            // labelActive
            // 
            labelActive.AutoSize = true;
            labelActive.Font = new Font("Segoe UI", 12F);
            labelActive.Location = new Point(406, 360);
            labelActive.Name = "labelClock";
            labelActive.Size = new Size(206, 42);
            labelActive.TabIndex = 2;
            labelActive.Text = "Active link:\n-";
            labelActive.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // labelClock
            // 
            labelClock.AutoSize = true;
            labelClock.Font = new Font("Segoe UI", 12F);
            labelClock.Location = new Point(348, 482);
            labelClock.Name = "labelClock";
            labelClock.Size = new Size(206, 42);
            labelClock.TabIndex = 2;
            labelClock.Text = "Automatic switch to main in:\n00:00";
            labelClock.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // buttonSwitchBackup
            // 
            buttonSwitchBackup.Location = new Point(460, 425);
            buttonSwitchBackup.Name = "buttonSwitchBackup";
            buttonSwitchBackup.Size = new Size(100, 45);
            buttonSwitchBackup.TabIndex = 1;
            buttonSwitchBackup.Text = "Connect to backup link";
            buttonSwitchBackup.UseVisualStyleBackColor = true;
            buttonSwitchBackup.Click += ButtonSwitchBackup_Click;
            // 
            // buttonSwitchMain
            // 
            buttonSwitchMain.Location = new Point(340, 425);
            buttonSwitchMain.Name = "buttonSwitchMain";
            buttonSwitchMain.Size = new Size(100, 45);
            buttonSwitchMain.TabIndex = 0;
            buttonSwitchMain.Text = "Connect to main link";
            buttonSwitchMain.UseVisualStyleBackColor = true;
            buttonSwitchMain.Click += ButtonSwitchMain_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.ControlText;
            panelHeader.Controls.Add(labelCurrentPage);
            panelHeader.Controls.Add(buttonMinimize);
            panelHeader.Controls.Add(buttonClose);
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 25);
            panelHeader.TabIndex = 0;
            // 
            // labelCurrentPage
            // 
            labelCurrentPage.AutoSize = true;
            labelCurrentPage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCurrentPage.ForeColor = SystemColors.ButtonShadow;
            labelCurrentPage.Location = new Point(0, 5);
            labelCurrentPage.Name = "labelCurrentPage";
            labelCurrentPage.Size = new Size(34, 15);
            labelCurrentPage.TabIndex = 0;
            labelCurrentPage.Text = "Main";
            // 
            // buttonMinimize
            // 
            buttonMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonMinimize.FlatAppearance.BorderSize = 0;
            buttonMinimize.FlatStyle = FlatStyle.Flat;
            buttonMinimize.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonMinimize.ForeColor = SystemColors.ButtonShadow;
            buttonMinimize.Location = new Point(950, 0);
            buttonMinimize.Name = "buttonMinimize";
            buttonMinimize.Size = new Size(25, 25);
            buttonMinimize.TabIndex = 1;
            buttonMinimize.Text = "⁻";
            buttonMinimize.TextAlign = ContentAlignment.TopCenter;
            buttonMinimize.UseVisualStyleBackColor = true;
            buttonMinimize.Click += ButtonMinimize_Click;
            // 
            // buttonClose
            // 
            buttonClose.BackColor = SystemColors.ControlText;
            buttonClose.FlatAppearance.BorderSize = 0;
            buttonClose.FlatStyle = FlatStyle.Flat;
            buttonClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonClose.ForeColor = SystemColors.ButtonShadow;
            buttonClose.Location = new Point(975, 0);
            buttonClose.Margin = new Padding(0);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(25, 25);
            buttonClose.TabIndex = 0;
            buttonClose.Text = "X";
            buttonClose.TextAlign = ContentAlignment.TopCenter;
            buttonClose.UseVisualStyleBackColor = false;
            buttonClose.Click += ButtonClose_Click;
            // 
            // buttonMain
            // 
            buttonMain.BackColor = Color.LimeGreen;
            buttonMain.FlatStyle = FlatStyle.Flat;
            buttonMain.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 1, true);
            buttonMain.Location = new Point(300, 200);
            buttonMain.Name = "buttonMain";
            buttonMain.Size = new Size(300, 125);
            buttonMain.TabIndex = 0;
            buttonMain.Text = "START SYSTEM";
            buttonMain.UseVisualStyleBackColor = false;
            buttonMain.Click += ButtonMain_Click;
            // 
            // FOFB
            // 
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(1000, 650);
            Controls.Add(panelHeader);
            Controls.Add(panelMain);
            Controls.Add(panelNavigation);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FOFB";
            StartPosition = FormStartPosition.CenterScreen;
            panelNavigation.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);

        }
        private Panel panelNavigation;
        private Panel panelMain;
        private Button buttonNavMain;
        //private Button buttonNavSettings;
        private Button buttonNavLogs;
        private Button buttonNavGraphs;
        private Button buttonNavAnomalies;
        private Button buttonNavConfig;
        private Panel panelHeader;
        private Button buttonClose;
        private Button buttonMinimize;
        private Button buttonMain;
        private Label labelCurrentPage;
        private Label labelClock;
        private Button buttonSwitchBackup;
        private Button buttonSwitchMain;
        private Label labelActive;

        
    }






}

