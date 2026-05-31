namespace Examen
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.nt1 = new System.Windows.Forms.TextBox();
            this.nt2 = new System.Windows.Forms.TextBox();
            this.nt3 = new System.Windows.Forms.TextBox();
            this.nt4 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(232, 235);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 64);
            this.button1.TabIndex = 0;
            this.button1.Text = "Calcular";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // nt1
            // 
            this.nt1.Location = new System.Drawing.Point(446, 79);
            this.nt1.Name = "nt1";
            this.nt1.Size = new System.Drawing.Size(213, 22);
            this.nt1.TabIndex = 1;
            this.nt1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // nt2
            // 
            this.nt2.Location = new System.Drawing.Point(443, 143);
            this.nt2.Name = "nt2";
            this.nt2.Size = new System.Drawing.Size(215, 22);
            this.nt2.TabIndex = 2;
            this.nt2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // nt3
            // 
            this.nt3.Location = new System.Drawing.Point(441, 216);
            this.nt3.Name = "nt3";
            this.nt3.Size = new System.Drawing.Size(216, 22);
            this.nt3.TabIndex = 3;
            this.nt3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // nt4
            // 
            this.nt4.Location = new System.Drawing.Point(439, 290);
            this.nt4.Name = "nt4";
            this.nt4.Size = new System.Drawing.Size(217, 22);
            this.nt4.TabIndex = 4;
            this.nt4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.nt4);
            this.Controls.Add(this.nt3);
            this.Controls.Add(this.nt2);
            this.Controls.Add(this.nt1);
            this.Controls.Add(this.button1);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox nt1;
        private System.Windows.Forms.TextBox nt2;
        private System.Windows.Forms.TextBox nt3;
        private System.Windows.Forms.TextBox nt4;
    }
}