namespace Forms
{
    partial class РаботаСоСловарём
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
            textBox1 = new TextBox();
            button1 = new Button();
            label1 = new Label();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            richTextBox1 = new RichTextBox();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(12, 54);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(352, 32);
            textBox1.TabIndex = 0;
            textBox1.KeyPress += textBox1_KeyPress;
            // 
            // button1
            // 
            button1.Location = new Point(131, 92);
            button1.Name = "button1";
            button1.Size = new Size(113, 63);
            button1.TabIndex = 2;
            button1.Text = "Добавить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += AddWord;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 17);
            label1.Name = "label1";
            label1.Size = new Size(195, 23);
            label1.TabIndex = 3;
            label1.Text = "Найти или добавить:";
            // 
            // button2
            // 
            button2.Location = new Point(250, 92);
            button2.Name = "button2";
            button2.Size = new Size(114, 63);
            button2.TabIndex = 4;
            button2.Text = "Удалить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += DeleteWord;
            // 
            // button3
            // 
            button3.Location = new Point(190, 502);
            button3.Name = "button3";
            button3.Size = new Size(174, 38);
            button3.TabIndex = 5;
            button3.Text = "Готово";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Complete;
            // 
            // button4
            // 
            button4.Location = new Point(12, 92);
            button4.Name = "button4";
            button4.Size = new Size(113, 63);
            button4.TabIndex = 6;
            button4.Text = "Найти";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Search;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(12, 161);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(352, 335);
            richTextBox1.TabIndex = 7;
            richTextBox1.Text = "";
            // 
            // РаботаСоСловарём
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(376, 552);
            Controls.Add(richTextBox1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "РаботаСоСловарём";
            Text = "Работа со словарём";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button1;
        private Label label1;
        private Button button2;
        private Button button3;
        private Button button4;
        private RichTextBox richTextBox1;
    }
}