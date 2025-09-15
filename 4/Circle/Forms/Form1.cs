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
    public partial class Form1 : Form
    {
        public Form1()
        {
            //Circle
            InitializeComponent();
        }

        SolidBrush brush = new SolidBrush(Color.Red); // кисть
        Rectangle rc; //прямоугольная область, в которой находиться фигура
        public Circle circle = new Circle();

        private void button1_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled == false)
            {
                timer1.Enabled = true;
                button1.Text = "Стоп";
            }
            else
            {
                timer1.Enabled = false;
                button1.Text = "Начать";
            }
        }

        private void button2_Click(object sender, EventArgs e) 
        {
            Form2 Settings = new Form2(circle, this);
            
            button2.Enabled = false;
            Settings.Show();
        }


        // событие работы таймера с заданным интервалом
        private void timer1_Tick(object sender, EventArgs e)
        {
            rc = new Rectangle(circle.x, circle.y, circle.w, circle.h); // размер прямоугольной области
            this.Invalidate(rc, true);      // вызываем прорисовку области                        
            
            circle.UpdateCircle(this.ClientSize.Width);
            
            if (circle.flag == STATUS.Left)
                brush = new SolidBrush(circle.colorToLeft);
            else
                brush = new SolidBrush(circle.colorToRight);
            rc = new Rectangle(circle.x, circle.y, circle.w, circle.h); // новая прямоугольная область
            this.Invalidate(rc, true);  // вызываем прорисовку этой области
        }

        private void Form1_Paint(object sender, PaintEventArgs e) // событие перерисовки формы
        {
            e.Graphics.FillEllipse(brush, rc);  // рисуем закрашенный эллипс
        }

    }
}
