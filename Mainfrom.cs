
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PasswordExitApp;

public sealed class MainForm : Form
{
    private const string ExitPassword = "1234";
    private bool allowClose = false;

    public MainForm()
    {
        Text = "PasswordExitApp";
        Size = new Size(500, 300);
        StartPosition = FormStartPosition.CenterScreen;

        var title = new Label
        {
            Text = "Приложение запущено",
            Dock = DockStyle.Top,
            Height = 100,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 20, FontStyle.Bold)
        };

        var button = new Button
        {
            Text = "Выйти",
            Width = 150,
            Height = 45,
            Left = 165,
            Top = 140
        };

        button.Click += (_, _) => Close();

        Controls.Add(title);
        Controls.Add(button);

        FormClosing += (_, e) =>
        {
            if (allowClose) return;

            using var prompt = new Form
            {
                Text = "Введите пароль",
                Width = 320,
                Height = 160,
                StartPosition = FormStartPosition.CenterScreen
            };

            var input = new TextBox
            {
                Left = 20,
                Top = 20,
                Width = 260,
                UseSystemPasswordChar = true
            };

            var ok = new Button
            {
                Text = "Подтвердить",
                Left = 85,
                Top = 65,
                Width = 130
            };

            ok.Click += (_, _) =>
            {
                if (input.Text == ExitPassword)
                    prompt.DialogResult = DialogResult.OK;
                else
                    MessageBox.Show("Неверный пароль!");
            };

            prompt.Controls.Add(input);
            prompt.Controls.Add(ok);

            if (prompt.ShowDialog() == DialogResult.OK)
                allowClose = true;
            else
                e.Cancel = true;
        };
    }
}
