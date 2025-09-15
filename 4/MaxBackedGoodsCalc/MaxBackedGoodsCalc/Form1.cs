using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaxBackedGoodsCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int pow = (int)numericUpDown3.Value;
            double CpS = (double)numericUpDown2.Value;

            double optimal = (CpS * 1800) / 3 * 20;

            label4.Text = $"Оптимальное количество печенек: {optimal} * 10^{pow}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int pow = (int)numericUpDown3.Value;
            double CpS = (double)numericUpDown2.Value;
            double Cur = (double)numericUpDown1.Value;

            double optimal = (CpS * 1800) / 3 * 20;

            double WillGet;

            if ((CpS * 1800) < (Cur / 20 * 3))
                WillGet = CpS * 1800;
            else
                WillGet = Cur / 20 * 3;

            label4.Text = $"Получу: {WillGet}";
        }
    }
}
