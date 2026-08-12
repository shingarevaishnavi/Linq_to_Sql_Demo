namespace Linq_to_Sql_Demo
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Standard = new System.Windows.Forms.Label();
            this.IDtextBox1 = new System.Windows.Forms.TextBox();
            this.NametextBox2 = new System.Windows.Forms.TextBox();
            this.GendertextBox3 = new System.Windows.Forms.TextBox();
            this.AgetextBox4 = new System.Windows.Forms.TextBox();
            this.ClasstextBox5 = new System.Windows.Forms.TextBox();
            this.Previousbutton = new System.Windows.Forms.Button();
            this.Nextbutton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cooper Black", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(129, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(229, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student Details";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(73, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(72, 141);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 19);
            this.label3.TabIndex = 2;
            this.label3.Text = "Name";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(72, 179);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(59, 19);
            this.label4.TabIndex = 3;
            this.label4.Text = "Gender";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(72, 214);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(36, 19);
            this.label5.TabIndex = 4;
            this.label5.Text = "Age";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // Standard
            // 
            this.Standard.AutoSize = true;
            this.Standard.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Standard.Location = new System.Drawing.Point(73, 259);
            this.Standard.Name = "Standard";
            this.Standard.Size = new System.Drawing.Size(46, 19);
            this.Standard.TabIndex = 5;
            this.Standard.Text = "Class";
            // 
            // IDtextBox1
            // 
            this.IDtextBox1.Location = new System.Drawing.Point(182, 101);
            this.IDtextBox1.Multiline = true;
            this.IDtextBox1.Name = "IDtextBox1";
            this.IDtextBox1.Size = new System.Drawing.Size(124, 20);
            this.IDtextBox1.TabIndex = 6;
            // 
            // NametextBox2
            // 
            this.NametextBox2.Location = new System.Drawing.Point(182, 140);
            this.NametextBox2.Multiline = true;
            this.NametextBox2.Name = "NametextBox2";
            this.NametextBox2.Size = new System.Drawing.Size(124, 20);
            this.NametextBox2.TabIndex = 7;
            // 
            // GendertextBox3
            // 
            this.GendertextBox3.Location = new System.Drawing.Point(182, 178);
            this.GendertextBox3.Multiline = true;
            this.GendertextBox3.Name = "GendertextBox3";
            this.GendertextBox3.Size = new System.Drawing.Size(124, 20);
            this.GendertextBox3.TabIndex = 8;
            // 
            // AgetextBox4
            // 
            this.AgetextBox4.Location = new System.Drawing.Point(182, 213);
            this.AgetextBox4.Multiline = true;
            this.AgetextBox4.Name = "AgetextBox4";
            this.AgetextBox4.Size = new System.Drawing.Size(124, 20);
            this.AgetextBox4.TabIndex = 9;
            // 
            // ClasstextBox5
            // 
            this.ClasstextBox5.Location = new System.Drawing.Point(182, 252);
            this.ClasstextBox5.Multiline = true;
            this.ClasstextBox5.Name = "ClasstextBox5";
            this.ClasstextBox5.Size = new System.Drawing.Size(124, 20);
            this.ClasstextBox5.TabIndex = 10;
            // 
            // Previousbutton
            // 
            this.Previousbutton.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Previousbutton.Location = new System.Drawing.Point(77, 320);
            this.Previousbutton.Name = "Previousbutton";
            this.Previousbutton.Size = new System.Drawing.Size(94, 38);
            this.Previousbutton.TabIndex = 11;
            this.Previousbutton.Text = "Previous";
            this.Previousbutton.UseVisualStyleBackColor = true;
            this.Previousbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // Nextbutton
            // 
            this.Nextbutton.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Nextbutton.Location = new System.Drawing.Point(248, 320);
            this.Nextbutton.Name = "Nextbutton";
            this.Nextbutton.Size = new System.Drawing.Size(84, 38);
            this.Nextbutton.TabIndex = 12;
            this.Nextbutton.Text = "Next";
            this.Nextbutton.UseVisualStyleBackColor = true;
            this.Nextbutton.Click += new System.EventHandler(this.Nextbutton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(457, 385);
            this.Controls.Add(this.Nextbutton);
            this.Controls.Add(this.Previousbutton);
            this.Controls.Add(this.ClasstextBox5);
            this.Controls.Add(this.AgetextBox4);
            this.Controls.Add(this.GendertextBox3);
            this.Controls.Add(this.NametextBox2);
            this.Controls.Add(this.IDtextBox1);
            this.Controls.Add(this.Standard);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label Standard;
        private System.Windows.Forms.TextBox IDtextBox1;
        private System.Windows.Forms.TextBox NametextBox2;
        private System.Windows.Forms.TextBox GendertextBox3;
        private System.Windows.Forms.TextBox AgetextBox4;
        private System.Windows.Forms.TextBox ClasstextBox5;
        private System.Windows.Forms.Button Previousbutton;
        private System.Windows.Forms.Button Nextbutton;
    }
}

