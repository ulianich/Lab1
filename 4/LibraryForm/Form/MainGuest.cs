using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Form
{
    public partial class MainGuest : System.Windows.Forms.Form
    {
        //Глобальные переменные
        List<string> Genres = new List<string>();
        List<string> GenresSelected = new List<string>();


        public MainGuest()
        {
            Genres = new List<string>{ "Тест1", "Тест2", "Тест3"};
            InitializeComponent();


            //Ввод Genres из базы!!!!!!!!!!!!!!!
            comboBox1.Items.Clear();
            comboBox1.Items.Add("");
            foreach (string Genre in Genres)
                comboBox1.Items.Add(Genre);
        }

        private void Add_Ganre(object sender, EventArgs e)
        {
            if (!Genres.Contains(comboBox1.SelectedValue.ToString()))
            {

            }
        }

        private void Clear_Ganres(object sender, EventArgs e)
        {

        }

        private void Find_Books(object sender, EventArgs e)
        {

        }

        private void Clear_All(object sender, EventArgs e)
        {
            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            comboBox1.SelectedIndex = 0;
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Взять из рпм обработку
        }
    }
}
