using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab4_Git_WindowsForms
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            Text = "Вторая форма";
            StartPosition = FormStartPosition.CenterParent;
            Width = 400;
            Height = 200;

            var label = new Label
            {
                Text = "Вы перешли на вторую форму!",
                AutoSize = true,
                Left = 30,
                Top = 30,
                Font = new Font("Segoe UI", 12)
            };

            var closeButton = new Button
            {
                Text = "Закрыть",
                Left = 30,
                Top = 80,
                Width = 120,
                Height = 35
            };
            closeButton.Click += (_, _) => Close();

            Controls.Add(label);
            Controls.Add(closeButton);
        }
    }
}