using System;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace Lab4_Git_WindowsForms
{
    public partial class Form1 : Form
    {
        private Label messageLabel;
        private Button openButton;
        private Button infoButton;

        public Form1()
        {
            Text = "Лабораторная работа №4 — Главная форма";
            StartPosition = FormStartPosition.CenterScreen;
            Width = 520;
            Height = 320;

            messageLabel = new Label
            {
                Text = "Пример программы для работы с Git",
                AutoSize = true,
                Left = 35,
                Top = 35,
                Font = new Font("Segoe UI", 12)
            };

            openButton = new Button
            {
                Text = "Открыть вторую форму",
                Left = 35,
                Top = 95,
                Width = 190,
                Height = 38
            };
            openButton.Click += (_, _) =>
            {
                var form2 = new Form2();
                form2.Show();
            };

            infoButton = new Button
            {
                Text = "Показать сообщение",
                Left = 35,
                Top = 145,
                Width = 190,
                Height = 38
            };
            infoButton.Click += (_, _) =>
            {
                MessageBox.Show("Это пример работы с Git!", "Сообщение");
            };

            Controls.Add(messageLabel);
            Controls.Add(openButton);
            Controls.Add(infoButton);
        }
    }
}