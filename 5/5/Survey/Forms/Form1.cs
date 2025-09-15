using Survey;
using System;
using System.Windows.Forms.DataVisualization.Charting;

namespace Forms
{
    public partial class Form1 : Form
    {

        Results results = new Results();

        public Form1()
        {
            InitializeComponent();
        }

        string[] xValues = new string[5];
        int[] yValues = new int[5];
        int[] xValCol = new int[5];

        int i = 0;



        public void Diagrams(Results Z)
        {
            // Установить вид диаграммы.
            chart1.Series.Clear();
            chart1.Series.Add(new Series("PieSeries") { ChartType = SeriesChartType.Pie });

            chart2.Series.Clear();
            chart2.Series.Add(new Series("Оценка ИСПО") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true });

            for (int i = 0; i < 5; i++)
            {
                xValues[i] = $"{i + 1} *";
                yValues[i] = Z[i];
                xValCol[i] = i + 1;
                chart2.Series[0].Points.AddXY(xValCol[i], yValues[i]);
            }
            chart1.Series["PieSeries"].Points.DataBindXY(xValues, yValues);
        }
        public void update()
        {
            dataGridView1.Rows.Clear();
            for (int i = 0; i < 5; i++)
            {
                dataGridView1.Rows.Add(i + 1, results[i], results.GetPercent(i + 1));
            }
            label2.Text = $"Средняя оценка: {Math.Round(results.Average, 2)}";
            Diagrams(results);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            results.AddMark(comboBox1.SelectedIndex);
            update();
            tabControl1.SelectedIndex = 1;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            button1.Enabled = true;
        }
        private void Save(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Text file(.txt)|*.txt";
            if (saveFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;
            string filename = saveFileDialog1.FileName;
            results.WriteToFile(filename);
        }
        private void Load(object sender, EventArgs e)
        {
            try
            {
                if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                    return;
                string filename = openFileDialog1.FileName;
                results = new Results(filename);

                update();
            }
            catch {
                MessageBox.Show("Неподходящее содержимое файла. Загрузить можно только сохранённые до этого данные.", "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
