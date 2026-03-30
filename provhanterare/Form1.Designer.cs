namespace provhanterare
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
            que = new Label();
            nextqua = new Button();
            textquastion = new TextBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            button1 = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // que
            // 
            que.Location = new Point(94, 25);
            que.Name = "que";
            que.Size = new Size(618, 30);
            que.TabIndex = 0;
            que.Tag = "quastion";
            que.Text = "frågan står här";
            que.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // nextqua
            // 
            nextqua.Location = new Point(589, 207);
            nextqua.Name = "nextqua";
            nextqua.Size = new Size(94, 29);
            nextqua.TabIndex = 2;
            nextqua.Text = "nästa fråga";
            nextqua.UseVisualStyleBackColor = true;
            nextqua.Click += nextqua_Click;
            // 
            // textquastion
            // 
            textquastion.Location = new Point(43, 386);
            textquastion.Multiline = true;
            textquastion.Name = "textquastion";
            textquastion.Size = new Size(506, 314);
            textquastion.TabIndex = 3;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(checkBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(checkBox2, 0, 1);
            tableLayoutPanel1.Controls.Add(checkBox3, 1, 0);
            tableLayoutPanel1.Controls.Add(checkBox4, 1, 1);
            tableLayoutPanel1.Location = new Point(58, 73);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(462, 267);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.Dock = DockStyle.Fill;
            checkBox1.Location = new Point(3, 3);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(225, 127);
            checkBox1.TabIndex = 0;
            checkBox1.Text = " ett automatisk schema på maträtter";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.Dock = DockStyle.Fill;
            checkBox2.Location = new Point(3, 136);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(225, 128);
            checkBox2.TabIndex = 1;
            checkBox2.Text = "känna smärta";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.Dock = DockStyle.Fill;
            checkBox3.Location = new Point(234, 3);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(225, 127);
            checkBox3.TabIndex = 2;
            checkBox3.Text = "bryta sig in i någon annans dator och ladda ner pokimon Go";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.Dock = DockStyle.Fill;
            checkBox4.Location = new Point(234, 136);
            checkBox4.MaximumSize = new Size(2000, 220);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(225, 128);
            checkBox4.TabIndex = 3;
            checkBox4.Text = "radera windows(64) filen";
            checkBox4.TextAlign = ContentAlignment.MiddleRight;
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Location = new Point(589, 282);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 5;
            button1.Text = "save";
            button1.UseVisualStyleBackColor = true;
            button1.Click += savebutton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(textquastion);
            Controls.Add(nextqua);
            Controls.Add(que);
            Name = "Form1";
            Text = "Form1";
            tableLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label que;
        private Button nextqua;
        private TextBox textquastion;
        private TableLayoutPanel tableLayoutPanel1;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private Button button1;
    }
}
