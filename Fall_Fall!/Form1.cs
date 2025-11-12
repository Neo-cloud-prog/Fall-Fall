using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MathGame
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Random random = new Random();
        private int buttonSpeed = 5;
        private int Counter = 0;
        private bool IsGameOver = false;
        private void CreateRandomButton()
        {
            Button button = new Button();
            button.Width = 100;
            button.Height = 30;
            button.Left = random.Next(0, ClientSize.Width - button.Width);
            button.Top = 0;
            button.Text = random.Next(1, 100).ToString();
            button.Click += Button_Click;
            Controls.Add(button);
        }
        private void MoveButtons()
        {
            foreach (Button button in Controls.OfType<Button>())
            {
                int y = button.Top + buttonSpeed;
                button.Top = y;
            }
        }
        private void RemoveOffscreenButtons()
        {
            bool IsOverFlow = false;
            foreach (Button button in Controls.OfType<Button>())
            {
                if (button.Top >= ClientSize.Height)
                {
                    IsOverFlow = true;
                }
            }
            if (IsOverFlow == true)
            {
                IsGameOver = true;
                timer1.Stop();
            }
        }
        private void EndGame()
        {
            RemoveOffscreenButtons();
            if (IsGameOver)
            {
                MessageBox.Show("Game Over");
            }
        }
        private void Button_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;
            Controls.Remove(button);
            Counter++;
            lbCounter.Text = Counter.ToString();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateRandomButton();
            MoveButtons();
            EndGame();
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            CreateRandomButton();
            timer1.Start();
            this.Controls.Remove(((Button)(sender)));
        }
    }
}
