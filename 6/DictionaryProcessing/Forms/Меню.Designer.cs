namespace Forms
{
    partial class Меню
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
            button1 = new Button();
            button3 = new Button();
            button4 = new Button();
            comboBox1 = new ComboBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Enabled = false;
            button1.Location = new Point(50, 63);
            button1.Name = "button1";
            button1.Size = new Size(324, 73);
            button1.TabIndex = 0;
            button1.Text = "Начать игру";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.Location = new Point(50, 252);
            button3.Name = "button3";
            button3.Size = new Size(324, 73);
            button3.TabIndex = 2;
            button3.Text = "Работа со словарём";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(50, 343);
            button4.Name = "button4";
            button4.Size = new Size(324, 73);
            button4.TabIndex = 3;
            button4.Text = "Выход";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.Window;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Легко (60 сек)", "Средне (45 сек)", "Сложно (30 сек)" });
            comboBox1.Location = new Point(118, 173);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(181, 39);
            comboBox1.TabIndex = 4;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(100, 139);
            label1.Name = "label1";
            label1.Size = new Size(223, 31);
            label1.TabIndex = 5;
            label1.Text = "Выбор сложности";
            // 
            // Меню
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.Moccasin;
            ClientSize = new Size(432, 467);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button1);
            Font = new Font("Times New Roman", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "Меню";
            Text = "Игра со словарём";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button3;
        private Button button4;
        private ComboBox comboBox1;
        private Label label1;
    }
}
