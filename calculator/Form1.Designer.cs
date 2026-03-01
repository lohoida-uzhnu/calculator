namespace calculator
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            answer = new Label();
            plus = new Button();
            minus = new Button();
            mnoj = new Button();
            dile = new Button();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(52, 90);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(120, 23);
            textBox1.TabIndex = 0;
            textBox1.Text = " ";
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(212, 90);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(120, 23);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // answer
            // 
            answer.AutoSize = true;
            answer.Location = new Point(383, 93);
            answer.Name = "answer";
            answer.Size = new Size(0, 15);
            answer.TabIndex = 2;
            // 
            // plus
            // 
            plus.BackColor = SystemColors.ControlLightLight;
            plus.Location = new Point(52, 269);
            plus.Name = "plus";
            plus.Size = new Size(100, 100);
            plus.TabIndex = 3;
            plus.Text = "+";
            plus.UseVisualStyleBackColor = false;
            plus.Click += plus_Click;
            // 
            // minus
            // 
            minus.Location = new Point(212, 269);
            minus.Name = "minus";
            minus.Size = new Size(100, 100);
            minus.TabIndex = 4;
            minus.Text = "-";
            minus.UseVisualStyleBackColor = true;
            minus.Click += minus_Click;
            // 
            // mnoj
            // 
            mnoj.Location = new Point(52, 438);
            mnoj.Name = "mnoj";
            mnoj.Size = new Size(100, 100);
            mnoj.TabIndex = 5;
            mnoj.Text = "*";
            mnoj.UseVisualStyleBackColor = true;
            mnoj.Click += mnoj_Click;
            // 
            // dile
            // 
            dile.Location = new Point(212, 438);
            dile.Name = "dile";
            dile.Size = new Size(100, 100);
            dile.TabIndex = 6;
            dile.Text = "/";
            dile.UseVisualStyleBackColor = true;
            dile.Click += dile_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 639);
            Controls.Add(dile);
            Controls.Add(mnoj);
            Controls.Add(minus);
            Controls.Add(plus);
            Controls.Add(answer);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private Label answer;
        private Button plus;
        private Button minus;
        private Button mnoj;
        private Button dile;
    }
}
