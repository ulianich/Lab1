namespace Forms
{
    partial class Игра
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textBox1 = new TextBox();
            label1 = new Label();
            label3 = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            button1 = new Button();
            label4 = new Label();
            label2 = new Label();
            label5 = new Label();
            label6 = new Label();
            button2 = new Button();
            label7 = new Label();
            button3 = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(242, 200);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(193, 35);
            textBox1.TabIndex = 0;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 323);
            label1.Name = "label1";
            label1.Size = new Size(208, 27);
            label1.TabIndex = 1;
            label1.Text = "Количество букв: 3";
            // 
            // label3
            // 
            label3.Location = new Point(65, 160);
            label3.Name = "label3";
            label3.Size = new Size(544, 27);
            label3.TabIndex = 3;
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += SecondPassed;
            // 
            // button1
            // 
            button1.Location = new Point(65, 241);
            button1.Name = "button1";
            button1.Size = new Size(234, 41);
            button1.TabIndex = 4;
            button1.Text = "Следующее условие";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 28);
            label4.Name = "label4";
            label4.Size = new Size(138, 27);
            label4.TabIndex = 5;
            label4.Text = "Сложность: ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(398, 28);
            label2.Name = "label2";
            label2.Size = new Size(237, 27);
            label2.TabIndex = 7;
            label2.Text = "Оставшееся время: 60";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 73);
            label5.Name = "label5";
            label5.Size = new Size(207, 27);
            label5.TabIndex = 6;
            label5.Text = "Лучший результат: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(398, 73);
            label6.Name = "label6";
            label6.Size = new Size(101, 27);
            label6.TabIndex = 8;
            label6.Text = "Баллы: 0";
            // 
            // button2
            // 
            button2.Enabled = false;
            button2.Location = new Point(375, 241);
            button2.Name = "button2";
            button2.Size = new Size(234, 41);
            button2.TabIndex = 9;
            button2.Text = "Подтвердить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(454, 203);
            label7.Name = "label7";
            label7.Size = new Size(0, 27);
            label7.TabIndex = 10;
            // 
            // button3
            // 
            button3.Location = new Point(375, 316);
            button3.Name = "button3";
            button3.Size = new Size(234, 41);
            button3.TabIndex = 11;
            button3.Text = "Вернуться в меню";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // Игра
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Beige;
            ClientSize = new Size(682, 375);
            Controls.Add(button3);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label2);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "Игра";
            Text = "Игра";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Label label1;
        private Label label3;
        private System.Windows.Forms.Timer timer1;
        private Button button1;
        private Label label4;
        private Label label2;
        private Label label5;
        private Label label6;
        private Button button2;
        private Label label7;
        private Button button3;
    }
}