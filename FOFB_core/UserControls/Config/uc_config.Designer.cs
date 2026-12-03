namespace FOFB_core
{
    partial class uc_config
    {
        /// <summary> 
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod wygenerowany przez Projektanta składników

        /// <summary> 
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować 
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            bigLabelDestinations = new Label();
            ip1 = new TextBox();
            ip2 = new TextBox();
            ip3 = new TextBox();
            labelDestination1 = new Label();
            labelDestination2 = new Label();
            labelDestination3 = new Label();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            radioMLPhysical = new RadioButton();
            radioMLWifi = new RadioButton();
            labelMLName = new Label();
            labelMLSsid = new Label();
            linkname1 = new TextBox();
            labelMLType = new Label();
            bigLabelML = new Label();
            ssid1 = new TextBox();
            groupBox3 = new GroupBox();
            radioBLPhysical = new RadioButton();
            radioBLWifi = new RadioButton();
            labelBLName = new Label();
            labelBLSsid = new Label();
            linkname2 = new TextBox();
            labelBLType = new Label();
            bigLabelBL = new Label();
            ssid2 = new TextBox();
            buttonTest = new Button();
            buttonSave = new Button();
            groupBox4 = new GroupBox();
            radioModeFailback = new RadioButton();
            radioModeMonitor = new RadioButton();
            radioModeFailover = new RadioButton();
            labelFrequency = new Label();
            labelMode = new Label();
            timeout = new TextBox();
            bigLabelTimeout = new Label();
            groupBox5 = new GroupBox();
            bigLabelClock = new Label();
            labelDefaultTime = new Label();
            labelIncrementTime = new Label();
            labelMaxTime = new Label();
            labelGlobalBlockTime = new Label();
            defaultTime = new TextBox();
            incrementTime = new TextBox();
            maxTime = new TextBox();
            blockTime = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // bigLabelDestinations
            // 
            bigLabelDestinations.AutoSize = true;
            bigLabelDestinations.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            bigLabelDestinations.ForeColor = SystemColors.ControlText;
            bigLabelDestinations.Location = new Point(10, 20);
            bigLabelDestinations.Name = "bigLabelDestinations";
            bigLabelDestinations.Size = new Size(304, 32);
            bigLabelDestinations.TabIndex = 0;
            bigLabelDestinations.Text = "Connectivity destinations";
            // 
            // ip1
            // 
            ip1.Location = new Point(75, 65);
            ip1.Name = "ip1";
            ip1.Size = new Size(100, 23);
            ip1.TabIndex = 1;
            ip1.Text = "8.8.8.8";
            ip1.TextAlign = HorizontalAlignment.Right;
            // 
            // ip2
            // 
            ip2.Location = new Point(265, 65);
            ip2.Name = "ip2";
            ip2.Size = new Size(100, 23);
            ip2.TabIndex = 2;
            ip2.Text = "1.1.1.1";
            ip2.TextAlign = HorizontalAlignment.Right;
            // 
            // ip3
            // 
            ip3.Location = new Point(455, 65);
            ip3.Name = "ip3";
            ip3.Size = new Size(100, 23);
            ip3.TabIndex = 3;
            ip3.Text = "9.9.9.9";
            ip3.TextAlign = HorizontalAlignment.Right;
            // 
            // labelDestination1
            // 
            labelDestination1.AutoSize = true;
            labelDestination1.Font = new Font("Segoe UI", 12F);
            labelDestination1.Location = new Point(10, 65);
            labelDestination1.Name = "labelDestination1";
            labelDestination1.Size = new Size(60, 21);
            labelDestination1.TabIndex = 5;
            labelDestination1.Text = "Dest. 1:";
            // 
            // labelDestination2
            // 
            labelDestination2.AutoSize = true;
            labelDestination2.Font = new Font("Segoe UI", 12F);
            labelDestination2.Location = new Point(200, 65);
            labelDestination2.Name = "labelDestination2";
            labelDestination2.Size = new Size(60, 21);
            labelDestination2.TabIndex = 6;
            labelDestination2.Text = "Dest. 2:";
            // 
            // labelDestination3
            // 
            labelDestination3.AutoSize = true;
            labelDestination3.Font = new Font("Segoe UI", 12F);
            labelDestination3.Location = new Point(390, 65);
            labelDestination3.Name = "labelDestination3";
            labelDestination3.Size = new Size(60, 21);
            labelDestination3.TabIndex = 7;
            labelDestination3.Text = "Dest. 3:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ip1);
            groupBox1.Controls.Add(labelDestination2);
            groupBox1.Controls.Add(labelDestination3);
            groupBox1.Controls.Add(ip2);
            groupBox1.Controls.Add(labelDestination1);
            groupBox1.Controls.Add(bigLabelDestinations);
            groupBox1.Controls.Add(ip3);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.Location = new Point(20, 20);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(612, 120);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radioMLPhysical);
            groupBox2.Controls.Add(radioMLWifi);
            groupBox2.Controls.Add(labelMLName);
            groupBox2.Controls.Add(labelMLSsid);
            groupBox2.Controls.Add(linkname1);
            groupBox2.Controls.Add(labelMLType);
            groupBox2.Controls.Add(bigLabelML);
            groupBox2.Controls.Add(ssid1);
            groupBox2.FlatStyle = FlatStyle.Flat;
            groupBox2.Location = new Point(20, 150);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(612, 130);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            // 
            // radioMLPhysical
            // 
            radioMLPhysical.AutoSize = true;
            radioMLPhysical.Location = new Point(61, 55);
            radioMLPhysical.Name = "radioMLPhysical";
            radioMLPhysical.Size = new Size(55, 19);
            radioMLPhysical.TabIndex = 11;
            radioMLPhysical.TabStop = true;
            radioMLPhysical.Text = "Cable";
            radioMLPhysical.UseVisualStyleBackColor = true;
            // 
            // radioMLWifi
            // 
            radioMLWifi.AutoSize = true;
            radioMLWifi.Location = new Point(61, 80);
            radioMLWifi.Name = "radioMLWifi";
            radioMLWifi.Size = new Size(53, 19);
            radioMLWifi.TabIndex = 10;
            radioMLWifi.TabStop = true;
            radioMLWifi.Text = "Wi-Fi";
            radioMLWifi.UseVisualStyleBackColor = true;
            // 
            // labelMLName
            // 
            labelMLName.AutoSize = true;
            labelMLName.Font = new Font("Segoe UI", 12F);
            labelMLName.Location = new Point(145, 65);
            labelMLName.Name = "labelMLName";
            labelMLName.Size = new Size(85, 21);
            labelMLName.TabIndex = 6;
            labelMLName.Text = "Link name:";
            // 
            // labelMLSsid
            // 
            labelMLSsid.AutoSize = true;
            labelMLSsid.Font = new Font("Segoe UI", 12F);
            labelMLSsid.Location = new Point(375, 65);
            labelMLSsid.Name = "labelMLSsid";
            labelMLSsid.Size = new Size(89, 21);
            labelMLSsid.TabIndex = 7;
            labelMLSsid.Text = "SSID name:";
            // 
            // linkname1
            // 
            linkname1.Location = new Point(245, 65);
            linkname1.Name = "linkname1";
            linkname1.Size = new Size(100, 23);
            linkname1.TabIndex = 2;
            linkname1.Text = "Wi-Fi";
            linkname1.TextAlign = HorizontalAlignment.Right;
            // 
            // labelMLType
            // 
            labelMLType.AutoSize = true;
            labelMLType.Font = new Font("Segoe UI", 12F);
            labelMLType.Location = new Point(10, 65);
            labelMLType.Name = "labelMLType";
            labelMLType.Size = new Size(45, 21);
            labelMLType.TabIndex = 5;
            labelMLType.Text = "Type:";
            // 
            // bigLabelML
            // 
            bigLabelML.AutoSize = true;
            bigLabelML.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            bigLabelML.ForeColor = SystemColors.ControlText;
            bigLabelML.Location = new Point(10, 20);
            bigLabelML.Name = "bigLabelML";
            bigLabelML.Size = new Size(121, 32);
            bigLabelML.TabIndex = 0;
            bigLabelML.Text = "Main link";
            // 
            // ssid1
            // 
            ssid1.Enabled = false;
            ssid1.Location = new Point(475, 65);
            ssid1.Name = "ssid1";
            ssid1.Size = new Size(100, 23);
            ssid1.TabIndex = 3;
            ssid1.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(radioBLPhysical);
            groupBox3.Controls.Add(radioBLWifi);
            groupBox3.Controls.Add(labelBLName);
            groupBox3.Controls.Add(labelBLSsid);
            groupBox3.Controls.Add(linkname2);
            groupBox3.Controls.Add(labelBLType);
            groupBox3.Controls.Add(bigLabelBL);
            groupBox3.Controls.Add(ssid2);
            groupBox3.FlatStyle = FlatStyle.Flat;
            groupBox3.Location = new Point(20, 290);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(612, 130);
            groupBox3.TabIndex = 10;
            groupBox3.TabStop = false;
            // 
            // radioBLPhysical
            // 
            radioBLPhysical.AutoSize = true;
            radioBLPhysical.Location = new Point(61, 55);
            radioBLPhysical.Name = "radioBLPhysical";
            radioBLPhysical.Size = new Size(55, 19);
            radioBLPhysical.TabIndex = 11;
            radioBLPhysical.TabStop = true;
            radioBLPhysical.Text = "Cable";
            radioBLPhysical.UseVisualStyleBackColor = true;
            // 
            // radioBLWifi
            // 
            radioBLWifi.AutoSize = true;
            radioBLWifi.Location = new Point(61, 80);
            radioBLWifi.Name = "radioBLWifi";
            radioBLWifi.Size = new Size(53, 19);
            radioBLWifi.TabIndex = 10;
            radioBLWifi.TabStop = true;
            radioBLWifi.Text = "Wi-Fi";
            radioBLWifi.UseVisualStyleBackColor = true;
            // 
            // labelBLName
            // 
            labelBLName.AutoSize = true;
            labelBLName.Font = new Font("Segoe UI", 12F);
            labelBLName.Location = new Point(145, 65);
            labelBLName.Name = "labelBLName";
            labelBLName.Size = new Size(85, 21);
            labelBLName.TabIndex = 6;
            labelBLName.Text = "Link name:";
            // 
            // labelBLSsid
            // 
            labelBLSsid.AutoSize = true;
            labelBLSsid.Font = new Font("Segoe UI", 12F);
            labelBLSsid.Location = new Point(375, 65);
            labelBLSsid.Name = "labelBLSsid";
            labelBLSsid.Size = new Size(89, 21);
            labelBLSsid.TabIndex = 7;
            labelBLSsid.Text = "SSID name:";
            // 
            // linkname2
            // 
            linkname2.Location = new Point(245, 65);
            linkname2.Name = "linkname2";
            linkname2.Size = new Size(100, 23);
            linkname2.TabIndex = 2;
            linkname2.Text = "Wi-Fi";
            linkname2.TextAlign = HorizontalAlignment.Right;
            // 
            // labelBLType
            // 
            labelBLType.AutoSize = true;
            labelBLType.Font = new Font("Segoe UI", 12F);
            labelBLType.Location = new Point(10, 65);
            labelBLType.Name = "labelBLType";
            labelBLType.Size = new Size(45, 21);
            labelBLType.TabIndex = 5;
            labelBLType.Text = "Type:";
            // 
            // bigLabelBL
            // 
            bigLabelBL.AutoSize = true;
            bigLabelBL.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            bigLabelBL.ForeColor = SystemColors.ControlText;
            bigLabelBL.Location = new Point(10, 20);
            bigLabelBL.Name = "bigLabelBL";
            bigLabelBL.Size = new Size(151, 32);
            bigLabelBL.TabIndex = 0;
            bigLabelBL.Text = "Backup Link";
            // 
            // ssid2
            // 
            ssid2.Enabled = false;
            ssid2.Location = new Point(475, 65);
            ssid2.Name = "ssid2";
            ssid2.Size = new Size(100, 23);
            ssid2.TabIndex = 3;
            ssid2.TextAlign = HorizontalAlignment.Right;
            // 
            // buttonTest
            // 
            buttonTest.Location = new Point(685, 570);
            buttonTest.Name = "buttonTest";
            buttonTest.Size = new Size(75, 23);
            buttonTest.TabIndex = 11;
            buttonTest.Text = "Test switch";
            buttonTest.UseVisualStyleBackColor = true;
            buttonTest.Click += ButtonTest_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(780, 570);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(75, 23);
            buttonSave.TabIndex = 12;
            buttonSave.Text = "Save";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += ButtonSave_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(blockTime);
            groupBox4.Controls.Add(maxTime);
            groupBox4.Controls.Add(incrementTime);
            groupBox4.Controls.Add(defaultTime);
            groupBox4.Controls.Add(labelGlobalBlockTime);
            groupBox4.Controls.Add(labelMaxTime);
            groupBox4.Controls.Add(labelIncrementTime);
            groupBox4.Controls.Add(labelDefaultTime);
            groupBox4.Controls.Add(bigLabelClock);
            groupBox4.FlatStyle = FlatStyle.Flat;
            groupBox4.Location = new Point(20, 430);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(612, 163);
            groupBox4.TabIndex = 13;
            groupBox4.TabStop = false;
            // 
            // radioModeFailback
            // 
            radioModeFailback.AutoSize = true;
            radioModeFailback.Checked = true;
            radioModeFailback.Location = new Point(10, 204);
            radioModeFailback.Name = "radioModeFailback";
            radioModeFailback.Size = new Size(68, 19);
            radioModeFailback.TabIndex = 17;
            radioModeFailback.TabStop = true;
            radioModeFailback.Text = "Failback";
            radioModeFailback.UseVisualStyleBackColor = true;
            // 
            // radioModeMonitor
            // 
            radioModeMonitor.AutoSize = true;
            radioModeMonitor.Location = new Point(10, 166);
            radioModeMonitor.Name = "radioModeMonitor";
            radioModeMonitor.Size = new Size(68, 19);
            radioModeMonitor.TabIndex = 16;
            radioModeMonitor.Text = "Monitor";
            radioModeMonitor.UseVisualStyleBackColor = true;
            // 
            // radioModeFailover
            // 
            radioModeFailover.AutoSize = true;
            radioModeFailover.Location = new Point(10, 185);
            radioModeFailover.Name = "radioModeFailover";
            radioModeFailover.Size = new Size(66, 19);
            radioModeFailover.TabIndex = 15;
            radioModeFailover.Text = "Failover";
            radioModeFailover.UseVisualStyleBackColor = true;
            // 
            // labelFrequency
            // 
            labelFrequency.AutoSize = true;
            labelFrequency.Font = new Font("Segoe UI", 12F);
            labelFrequency.Location = new Point(10, 60);
            labelFrequency.Name = "labelFrequency";
            labelFrequency.Size = new Size(152, 21);
            labelFrequency.TabIndex = 6;
            labelFrequency.Text = "Ping frequency [ms]:";
            // 
            // labelMode
            // 
            labelMode.AutoSize = true;
            labelMode.Font = new Font("Segoe UI", 12F);
            labelMode.Location = new Point(10, 139);
            labelMode.Name = "labelMode";
            labelMode.Size = new Size(53, 21);
            labelMode.TabIndex = 14;
            labelMode.Text = "Mode:";
            // 
            // timeout
            // 
            timeout.Location = new Point(10, 85);
            timeout.Name = "timeout";
            timeout.Size = new Size(100, 23);
            timeout.TabIndex = 2;
            timeout.Text = "200";
            timeout.TextAlign = HorizontalAlignment.Right;
            // 
            // bigLabelTimeout
            // 
            bigLabelTimeout.AutoSize = true;
            bigLabelTimeout.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            bigLabelTimeout.ForeColor = SystemColors.ControlText;
            bigLabelTimeout.Location = new Point(10, 20);
            bigLabelTimeout.Name = "bigLabelTimeout";
            bigLabelTimeout.Size = new Size(78, 32);
            bigLabelTimeout.TabIndex = 0;
            bigLabelTimeout.Text = "Other";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(radioModeFailback);
            groupBox5.Controls.Add(bigLabelTimeout);
            groupBox5.Controls.Add(radioModeMonitor);
            groupBox5.Controls.Add(labelFrequency);
            groupBox5.Controls.Add(radioModeFailover);
            groupBox5.Controls.Add(timeout);
            groupBox5.Controls.Add(labelMode);
            groupBox5.Location = new Point(655, 20);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(200, 400);
            groupBox5.TabIndex = 14;
            groupBox5.TabStop = false;
            // 
            // bigLabelClock
            // 
            bigLabelClock.AutoSize = true;
            bigLabelClock.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            bigLabelClock.ForeColor = SystemColors.ControlText;
            bigLabelClock.Location = new Point(10, 19);
            bigLabelClock.Name = "bigLabelClock";
            bigLabelClock.Size = new Size(242, 32);
            bigLabelClock.TabIndex = 1;
            bigLabelClock.Text = "Failback time values";
            // 
            // labelDefaultTime
            // 
            labelDefaultTime.AutoSize = true;
            labelDefaultTime.Font = new Font("Segoe UI", 12F);
            labelDefaultTime.Location = new Point(10, 65);
            labelDefaultTime.Name = "labelDefaultTime";
            labelDefaultTime.Size = new Size(84, 21);
            labelDefaultTime.TabIndex = 6;
            labelDefaultTime.Text = "Default [s]:";
            // 
            // labelIncrementTime
            // 
            labelIncrementTime.AutoSize = true;
            labelIncrementTime.Font = new Font("Segoe UI", 12F);
            labelIncrementTime.Location = new Point(10, 110);
            labelIncrementTime.Name = "labelIncrementTime";
            labelIncrementTime.Size = new Size(104, 21);
            labelIncrementTime.TabIndex = 7;
            labelIncrementTime.Text = "Increment [s]:";
            // 
            // labelMaxTime
            // 
            labelMaxTime.AutoSize = true;
            labelMaxTime.Font = new Font("Segoe UI", 12F);
            labelMaxTime.ImageAlign = ContentAlignment.TopLeft;
            labelMaxTime.Location = new Point(300, 65);
            labelMaxTime.Name = "labelMaxTime";
            labelMaxTime.Size = new Size(63, 21);
            labelMaxTime.TabIndex = 8;
            labelMaxTime.Text = "Max [s]:";
            labelMaxTime.TextAlign = ContentAlignment.TopCenter;
            // 
            // labelGlobalBlockTime
            // 
            labelGlobalBlockTime.AutoSize = true;
            labelGlobalBlockTime.Font = new Font("Segoe UI", 12F);
            labelGlobalBlockTime.Location = new Point(300, 110);
            labelGlobalBlockTime.Name = "labelGlobalBlockTime";
            labelGlobalBlockTime.Size = new Size(71, 21);
            labelGlobalBlockTime.TabIndex = 9;
            labelGlobalBlockTime.Text = "Block [s]:";
            // 
            // defaultTime
            // 
            defaultTime.Location = new Point(130, 67);
            defaultTime.Name = "defaultTime";
            defaultTime.Size = new Size(100, 23);
            defaultTime.TabIndex = 10;
            defaultTime.TextAlign = HorizontalAlignment.Right;
            // 
            // incrementTime
            // 
            incrementTime.Location = new Point(130, 112);
            incrementTime.Name = "incrementTime";
            incrementTime.Size = new Size(100, 23);
            incrementTime.TabIndex = 11;
            incrementTime.TextAlign = HorizontalAlignment.Right;
            // 
            // maxTime
            // 
            maxTime.Location = new Point(390, 67);
            maxTime.Name = "maxTime";
            maxTime.Size = new Size(100, 23);
            maxTime.TabIndex = 12;
            maxTime.TextAlign = HorizontalAlignment.Right;
            // 
            // blockTime
            // 
            blockTime.Location = new Point(390, 112);
            blockTime.Name = "blockTime";
            blockTime.Size = new Size(100, 23);
            blockTime.TabIndex = 13;
            blockTime.TextAlign = HorizontalAlignment.Right;
            // 
            // uc_config
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDarkDark;
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(buttonSave);
            Controls.Add(buttonTest);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "uc_config";
            Size = new Size(900, 625);
            Load += uc_config_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label bigLabelDestinations;
        private TextBox ip1;
        private TextBox ip2;
        private TextBox ip3;
        private Label labelDestination1;
        private Label labelDestination2;
        private Label labelDestination3;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label labelMLName;
        private Label labelMLSsid;
        private TextBox linkname1;
        private Label labelMLType;
        private Label bigLabelML;
        private TextBox ssid1;
        private RadioButton radioMLPhysical;
        private RadioButton radioMLWifi;
        private GroupBox groupBox3;
        private RadioButton radioBLPhysical;
        private RadioButton radioBLWifi;
        private Label labelBLName;
        private Label labelBLSsid;
        private TextBox linkname2;
        private Label labelBLType;
        private Label bigLabelBL;
        private TextBox ssid2;
        private Button buttonTest;
        private Button buttonSave;
        private GroupBox groupBox4;
        private Label labelFrequency;
        private Label labelIncrementTime;
        private TextBox timeout;
        private Label bigLabelTimeout;
        private TextBox incrementTime;
        private RadioButton radioModeFailback;
        private RadioButton radioModeMonitor;
        private RadioButton radioModeFailover;
        private Label labelMode;
        private GroupBox groupBox5;
        private Label bigLabelClock;
        private Label labelGlobalBlockTime;
        private Label labelMaxTime;
        private Label labelDefaultTime;
        private TextBox blockTime;
        private TextBox maxTime;
        private TextBox defaultTime;
    }
}
