
namespace linealgorithm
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
            this.tbx1 = new System.Windows.Forms.TextBox();
            this.panel = new System.Windows.Forms.Panel();
            this.tby1 = new System.Windows.Forms.TextBox();
            this.tbx2 = new System.Windows.Forms.TextBox();
            this.tby2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.buttondisplay = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(85, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(25, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "X1";
            // 
            // tbx1
            // 
            this.tbx1.Location = new System.Drawing.Point(184, 51);
            this.tbx1.Name = "tbx1";
            this.tbx1.Size = new System.Drawing.Size(100, 22);
            this.tbx1.TabIndex = 1;
            // 
            // panel
            // 
            this.panel.Location = new System.Drawing.Point(656, 115);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(269, 221);
            this.panel.TabIndex = 2;
            // 
            // tby1
            // 
            this.tby1.Location = new System.Drawing.Point(184, 115);
            this.tby1.Name = "tby1";
            this.tby1.Size = new System.Drawing.Size(100, 22);
            this.tby1.TabIndex = 1;
            // 
            // tbx2
            // 
            this.tbx2.Location = new System.Drawing.Point(472, 48);
            this.tbx2.Name = "tbx2";
            this.tbx2.Size = new System.Drawing.Size(100, 22);
            this.tbx2.TabIndex = 1;
            // 
            // tby2
            // 
            this.tby2.Location = new System.Drawing.Point(472, 131);
            this.tby2.Name = "tby2";
            this.tby2.Size = new System.Drawing.Size(100, 22);
            this.tby2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(85, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(25, 17);
            this.label2.TabIndex = 0;
            this.label2.Text = "Y1";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(340, 51);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(25, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "X2";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(340, 131);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "Y2";
            // 
            // buttondisplay
            // 
            this.buttondisplay.Location = new System.Drawing.Point(251, 273);
            this.buttondisplay.Name = "buttondisplay";
            this.buttondisplay.Size = new System.Drawing.Size(167, 63);
            this.buttondisplay.TabIndex = 3;
            this.buttondisplay.Text = "DISPLAY";
            this.buttondisplay.UseVisualStyleBackColor = true;
            this.buttondisplay.Click += new System.EventHandler(this.buttondisplay_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(941, 509);
            this.Controls.Add(this.buttondisplay);
            this.Controls.Add(this.panel);
            this.Controls.Add(this.tby2);
            this.Controls.Add(this.tbx2);
            this.Controls.Add(this.tby1);
            this.Controls.Add(this.tbx1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbx1;
        private System.Windows.Forms.Panel panel;
        private System.Windows.Forms.TextBox tby1;
        private System.Windows.Forms.TextBox tbx2;
        private System.Windows.Forms.TextBox tby2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button buttondisplay;
    }
}

