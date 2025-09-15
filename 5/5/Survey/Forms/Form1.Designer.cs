using System.Windows.Forms.DataVisualization.Charting;

namespace Forms
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            ChartArea chartArea3 = new ChartArea();
            Legend legend3 = new Legend();
            Series series3 = new Series();
            Title title2 = new Title();
            ChartArea chartArea4 = new ChartArea();
            CustomLabel customLabel6 = new CustomLabel();
            CustomLabel customLabel7 = new CustomLabel();
            CustomLabel customLabel8 = new CustomLabel();
            CustomLabel customLabel9 = new CustomLabel();
            CustomLabel customLabel10 = new CustomLabel();
            Legend legend4 = new Legend();
            Series series4 = new Series();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            button1 = new Button();
            label1 = new Label();
            comboBox1 = new ComboBox();
            tabPage2 = new TabPage();
            label2 = new Label();
            button3 = new Button();
            button2 = new Button();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            tabPage3 = new TabPage();
            chart1 = new Chart();
            tabPage4 = new TabPage();
            chart2 = new Chart();
            saveFileDialog1 = new SaveFileDialog();
            openFileDialog1 = new OpenFileDialog();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart1).BeginInit();
            tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)chart2).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(1, 1);
            tabControl1.Margin = new Padding(4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1008, 581);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.PaleGreen;
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(comboBox1);
            tabPage1.Location = new Point(4, 30);
            tabPage1.Margin = new Padding(4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4);
            tabPage1.Size = new Size(1000, 547);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Опрос";
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(49, 284);
            button1.Margin = new Padding(4);
            button1.Name = "button1";
            button1.Size = new Size(270, 121);
            button1.TabIndex = 2;
            button1.Text = "Подтвердить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label1.Location = new Point(49, 83);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(464, 36);
            label1.TabIndex = 1;
            label1.Text = "Какую оценку вы дадите ИСПО?";
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "1", "2", "3", "4", "5" });
            comboBox1.Location = new Point(104, 170);
            comboBox1.Margin = new Padding(4);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(127, 39);
            comboBox1.TabIndex = 0;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.RosyBrown;
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(button3);
            tabPage2.Controls.Add(button2);
            tabPage2.Controls.Add(dataGridView1);
            tabPage2.Location = new Point(4, 30);
            tabPage2.Margin = new Padding(4);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4);
            tabPage2.Size = new Size(1000, 547);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Таблица";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.Location = new Point(559, 47);
            label2.Name = "label2";
            label2.Size = new Size(188, 27);
            label2.TabIndex = 3;
            label2.Text = "Средняя оценка: ";
            // 
            // button3
            // 
            button3.Location = new Point(572, 329);
            button3.Name = "button3";
            button3.Size = new Size(282, 120);
            button3.TabIndex = 2;
            button3.Text = "Выгрузить из файла";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Load;
            // 
            // button2
            // 
            button2.Location = new Point(118, 329);
            button2.Name = "button2";
            button2.Size = new Size(282, 120);
            button2.TabIndex = 1;
            button2.Text = "Загрузить в файл";
            button2.UseVisualStyleBackColor = true;
            button2.Click += Save;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3 });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Location = new Point(66, 34);
            dataGridView1.Margin = new Padding(4);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.ScrollBars = ScrollBars.None;
            dataGridView1.Size = new Size(453, 227);
            dataGridView1.TabIndex = 0;
            // 
            // Column1
            // 
            Column1.HeaderText = "Оценка";
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            Column1.Width = 150;
            // 
            // Column2
            // 
            Column2.HeaderText = "Количество оценок";
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            Column2.Width = 150;
            // 
            // Column3
            // 
            Column3.HeaderText = "В процентах";
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Width = 150;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = Color.Pink;
            tabPage3.Controls.Add(chart1);
            tabPage3.Location = new Point(4, 30);
            tabPage3.Margin = new Padding(4);
            tabPage3.Name = "tabPage3";
            tabPage3.Size = new Size(1000, 547);
            tabPage3.TabIndex = 2;
            tabPage3.Text = "Круговая диаграмма";
            // 
            // chart1
            // 
            chart1.BackColor = Color.Transparent;
            chart1.BorderlineColor = Color.Transparent;
            chartArea3.Name = "ChartArea1";
            chart1.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            chart1.Legends.Add(legend3);
            chart1.Location = new Point(3, 3);
            chart1.Name = "chart1";
            series3.ChartArea = "ChartArea1";
            series3.ChartType = SeriesChartType.Pie;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            chart1.Series.Add(series3);
            chart1.Size = new Size(994, 541);
            chart1.TabIndex = 0;
            chart1.Text = "chart1";
            title2.Font = new Font("Times New Roman", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            title2.Name = "Title1";
            title2.Text = "Какую оценку дали ИСПО?";
            chart1.Titles.Add(title2);
            // 
            // tabPage4
            // 
            tabPage4.BackColor = Color.FromArgb(255, 224, 192);
            tabPage4.Controls.Add(chart2);
            tabPage4.Location = new Point(4, 30);
            tabPage4.Name = "tabPage4";
            tabPage4.Size = new Size(1000, 547);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "Столбчатая диаграмма";
            // 
            // chart2
            // 
            chart2.BackColor = Color.Transparent;
            customLabel6.Text = "1*";
            customLabel6.ToPosition = 2D;
            customLabel7.Text = "2*";
            customLabel7.ToPosition = 4D;
            customLabel8.Text = "3*";
            customLabel8.ToPosition = 6D;
            customLabel9.Text = "4*";
            customLabel9.ToPosition = 8D;
            customLabel10.Text = "5*";
            customLabel10.ToPosition = 10D;
            chartArea4.AxisX.CustomLabels.Add(customLabel6);
            chartArea4.AxisX.CustomLabels.Add(customLabel7);
            chartArea4.AxisX.CustomLabels.Add(customLabel8);
            chartArea4.AxisX.CustomLabels.Add(customLabel9);
            chartArea4.AxisX.CustomLabels.Add(customLabel10);
            chartArea4.AxisX.Title = "Оценка";
            chartArea4.AxisX.TitleFont = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            chartArea4.AxisY.Title = "Количество оценок";
            chartArea4.AxisY.TitleFont = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            chartArea4.Name = "ChartArea1";
            chart2.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chart2.Legends.Add(legend4);
            chart2.Location = new Point(3, 3);
            chart2.Name = "chart2";
            series4.ChartArea = "ChartArea1";
            series4.IsValueShownAsLabel = true;
            series4.Legend = "Legend1";
            series4.Name = "Оценки ИСПО";
            series4.XValueType = ChartValueType.Int64;
            series4.YValueType = ChartValueType.Int64;
            chart2.Series.Add(series4);
            chart2.Size = new Size(994, 541);
            chart2.TabIndex = 0;
            chart2.Text = "chart2";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(1010, 583);
            Controls.Add(tabControl1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "Form1";
            Text = "Оценка ИСПО";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart1).EndInit();
            tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)chart2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TabPage tabPage3;
        private Button button1;
        private Label label1;
        private ComboBox comboBox1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private Button button3;
        private Button button2;
        private SaveFileDialog saveFileDialog1;
        private OpenFileDialog openFileDialog1;
        private Chart chart1;
        private Label label2;
        private TabPage tabPage4;
        private Chart chart2;
    }
}
