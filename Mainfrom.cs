
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PasswordExitApp
{
    public class MainForm : Form
    {
        private const string ExitPassword = "559021";
        private const string StartupName = "PasswordExitApp";

        private bool allowClose = false;
        private CheckBox startupCheck;

        public MainForm()
        {
            Text = "PasswordExitApp";
            BackColor = Color.FromArgb(25, 25, 35);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.Sizable;
            WindowState = FormWindowState.Maximized;
            TopMost = true;
            StartPosition = FormStartPosition.CenterScreen;

            var title = new Label
            {
                Text = "ПРИЛОЖЕНИЕ ЗАПУЩЕНО",
                ForeColor = Color.White,
                Font = new Font("Arial", 28, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(50, 50)
            };

            startupCheck = new CheckBox
            {
                Text = "Запускать вместе с Windows",
                ForeColor = Color.White,
                Font = new Font("Arial", 15),
                AutoSize = true,
                Location = new Point(50, 130),
                Checked = IsStartupEnabled()
            };

            startupCheck.CheckedChanged += (s, e) =>
            {
                SetStartup(startupCheck.Checked);
            };

            var exitButton = new Button
            {
                Text = "Закрыть приложение",
                Font = new Font("Arial", 14),
                Size = new Size(230, 55),
                Location = new Point(50, 190)
            };

            exitButton.Click += (s, e) => Close();

            Controls.Add(title);
            Controls.Add(startupCheck);
            Controls.Add(exitButton);
        }

        private bool IsStartupEnabled()
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run");

            return key?.GetValue(StartupName) != null;
        }

        private void SetStartup(bool enabled)
        {
            using var key = Registry.CurrentUser.OpenSubKey(
                @"Software\Microsoft\Windows\CurrentVersion\Run",
                true);

            if (key == null)
                return;

            if (enabled)
            {
                string exePath = Application.ExecutablePath;
                key.SetValue(StartupName, "\"" + exePath + "\"");
            }
            else
            {
                key.DeleteValue(StartupName, false);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!allowClose)
            {
                using var prompt = new Form();
                using var input = new TextBox();
                using var ok = new Button();

                prompt.Text = "Подтверждение выхода";
                prompt.Size = new Size(340, 170);
                prompt.StartPosition = FormStartPosition.CenterScreen;
                prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                prompt.TopMost = true;

                input.PasswordChar = '*';
                input.Location = new Point(20, 20);
                input.Width = 280;

                ok.Text = "Подтвердить";
                ok.Location = new Point(20, 65);
                ok.DialogResult = DialogResult.OK;

                prompt.Controls.Add(input);
                prompt.Controls.Add(ok);
                prompt.AcceptButton = ok;

                if (prompt.ShowDialog(this) == DialogResult.OK &&
                    input.Text == ExitPassword)
                {
                    allowClose = true;
                }
                else
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);
        }
    }
}
