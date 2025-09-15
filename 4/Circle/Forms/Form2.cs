using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class Form2 : Form
    {
        int speed;
        Color colorToRight;
        Color colorToLeft;
        Form1 thisOwner;
        int minR;

        public Form2(Circle circle, Form1 form)
        {
            this.colorToRight = circle.colorToRight;
            this.colorToLeft = circle.colorToLeft;

            InitializeComponent();

            button1.ForeColor = circle.colorToRight;
            button2.ForeColor = circle.colorToLeft;
            trackBar1.Value = circle.dx;
            thisOwner = form;
        }

        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            speed = trackBar1.Value;
            thisOwner.circle.dx = speed;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = colorToRight;
            colorDialog1.ShowDialog();
            colorToRight = colorDialog1.Color;
            button1.ForeColor = colorToRight;
            thisOwner.circle.colorToRight = colorToRight;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = colorToLeft;
            colorDialog1.ShowDialog();
            colorToLeft = colorDialog1.Color;
            button2.ForeColor = colorToLeft;
            thisOwner.circle.colorToLeft = colorToLeft;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            minR = (int)numericUpDown1.Value;
            thisOwner.circle.minR = minR;
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            thisOwner.button2.Enabled = true;
        }
    }
}
