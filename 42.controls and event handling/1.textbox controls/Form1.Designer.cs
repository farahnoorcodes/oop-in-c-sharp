namespace _1.textbox_controls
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
            this.cmbdestination = new System.Windows.Forms.ComboBox();
            this.txtTraveler = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.chkmeal = new System.Windows.Forms.CheckBox();
            this.travelerName = new System.Windows.Forms.Label();
            this.chkguide = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbdestination
            // 
            this.cmbdestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbdestination.FormattingEnabled = true;
            this.cmbdestination.Items.AddRange(new object[] {
            "Lahore",
            "Islamabad",
            "Murree",
            "Swat"});
            this.cmbdestination.Location = new System.Drawing.Point(184, 59);
            this.cmbdestination.Name = "cmbdestination";
            this.cmbdestination.Size = new System.Drawing.Size(121, 28);
            this.cmbdestination.TabIndex = 0;
            // 
            // txtTraveler
            // 
            this.txtTraveler.Location = new System.Drawing.Point(116, 12);
            this.txtTraveler.Name = "txtTraveler";
            this.txtTraveler.Size = new System.Drawing.Size(189, 26);
            this.txtTraveler.TabIndex = 1;
            this.txtTraveler.TextChanged += new System.EventHandler(this.txtTraveler_TextChanged);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(224, 153);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(81, 37);
            this.button1.TabIndex = 2;
            this.button1.Text = "Show";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // chkmeal
            // 
            this.chkmeal.AutoSize = true;
            this.chkmeal.Location = new System.Drawing.Point(12, 110);
            this.chkmeal.Name = "chkmeal";
            this.chkmeal.Size = new System.Drawing.Size(125, 24);
            this.chkmeal.TabIndex = 3;
            this.chkmeal.Text = "Include meal";
            this.chkmeal.UseVisualStyleBackColor = true;
            // 
            // travelerName
            // 
            this.travelerName.AutoSize = true;
            this.travelerName.Location = new System.Drawing.Point(12, 15);
            this.travelerName.Name = "travelerName";
            this.travelerName.Size = new System.Drawing.Size(98, 20);
            this.travelerName.TabIndex = 4;
            this.travelerName.Text = "Enter Name:";
            // 
            // chkguide
            // 
            this.chkguide.AutoSize = true;
            this.chkguide.Location = new System.Drawing.Point(175, 110);
            this.chkguide.Name = "chkguide";
            this.chkguide.Size = new System.Drawing.Size(130, 24);
            this.chkguide.TabIndex = 5;
            this.chkguide.Text = "Include guide";
            this.chkguide.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Select destination:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(329, 481);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chkguide);
            this.Controls.Add(this.travelerName);
            this.Controls.Add(this.chkmeal);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtTraveler);
            this.Controls.Add(this.cmbdestination);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbdestination;
        private System.Windows.Forms.TextBox txtTraveler;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox chkmeal;
        private System.Windows.Forms.Label travelerName;
        private System.Windows.Forms.CheckBox chkguide;
        private System.Windows.Forms.Label label1;
    }
}

