
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PasswordExitApp
{
    public class MainForm : Form
    {
        private const string ExitPassword = "559021";
        private bool allowClose = false;

        public MainForm()
        {
            Text = "Моё приложение";
            BackColor = Color.FromArgb(25, 25, 35);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.None;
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

            var exitButton = new Button
            {
                Text = "Закрыть приложение",
                Font = new Font("Arial", 14),
                Size = new Size(230, 55),
                Location = new Point(50, 120)
            };

            exitButton.Click += (s, e) => Close();

            Controls.Add(title);
            Controls.Add(exitButton);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!allowClose)
            {
                using (var prompt = new Form())
                using (var input = new TextBox())
                using (var ok = new Button())
                using (var cancel = new Button())
                {
                    prompt.Text = "Подтверждение выхода";
                    prompt.Size = new Size(340, 170);
                    prompt.StartPosition = FormStartPosition.CenterScreen;
                    prompt.FormBorderStyle = FormBorderStyle.FixedDialog;
                    prompt.MaximizeBox = false;
                    prompt.MinimizeBox = false;
                    prompt.TopMost = true;

                    input.PasswordChar = '*';
                    input.Location = new Point(20, 20);
                    input.Width = 280;

                    ok.Text = "Подтвердить";
                    ok.Location = new Point(20, 65);
                    ok.DialogResult = DialogResult.OK;

                    cancel.Text = "Отмена";
                    cancel.Location = new Point(130, 65);
                    cancel.DialogResult = DialogResult.Cancel;

                    prompt.Controls.Add(input);
                    prompt.Controls.Add(ok);
                    prompt.Controls.Add(cancel);
                    prompt.AcceptButton = ok;
                    prompt.CancelButton = cancel;

                    if (prompt.ShowDialog(this) == DialogResult.OK &&
                        input.Text == ExitPassword)
                    {
                        allowClose = true;
                    }
                    else
                    {
                        e.Cancel = true;
                        MessageBox.Show(
                            "Неверный пароль или выход отменён.",
                            "Выход запрещён",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }

            base.OnFormClosing(e);
        }
    }
}
