using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

public class Notification : Form
{
    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams cp = base.CreateParams;
            // WS_EX_NOACTIVATE (0x08000000) | WS_EX_TOPMOST (0x00000008) | WS_EX_TRANSPARENT (0x00000020)
            cp.ExStyle |= 0x08000000 | 0x00000008 | 0x00000020;
            return cp;
        }
    }

    public static void Send(string message, int durationMs = 4000)
    {
        var thread = new Thread(() =>
        {
            var toast = new Notification
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                BackColor = Color.FromArgb(43, 45, 49),
                Opacity = 0.92,
                Size = new Size(300, 75),
                ShowInTaskbar = false
            };

            var titleLabel = new Label
            {
                Text = "FOFB",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Location = new Point(12, 10),
                AutoSize = true
            };

            var msgLabel = new Label
            {
                Text = message,
                ForeColor = Color.FromArgb(200, 205, 210),
                Font = new Font("Segoe UI", 9),
                Location = new Point(12, 32),
                Size = new Size(276, 35)
            };

            toast.Controls.Add(titleLabel);
            toast.Controls.Add(msgLabel);

            var area = Screen.PrimaryScreen!.WorkingArea;
            toast.Location = new Point(area.Right - toast.Width - 15, area.Bottom - toast.Height - 15);

            var timer = new System.Windows.Forms.Timer { Interval = durationMs };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                timer.Dispose();
                toast.Close();
            };

            toast.Shown += (s, e) => timer.Start();

            toast.FormClosed += (s, e) =>
            {
                toast.Dispose();
                Application.ExitThread();
            };

            Application.Run(toast);
        });

        thread.IsBackground = true;
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }
}
