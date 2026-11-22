namespace Picture_viewer
{
    partial class Picture_Viewer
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnPower = new System.Windows.Forms.Button();
            this.directory_label = new System.Windows.Forms.Label();
            this.Directory_textBox = new System.Windows.Forms.TextBox();
            this.Directory_button = new System.Windows.Forms.Button();
            this.history_groupBox = new System.Windows.Forms.GroupBox();
            this.History = new System.Windows.Forms.ListBox();
            this.img_groupBox = new System.Windows.Forms.GroupBox();
            this.btnMaximize = new System.Windows.Forms.Button();
            this.btnMinimize = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnPrevious = new System.Windows.Forms.Button();
            this.btnRepeat = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.title = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.history_groupBox.SuspendLayout();
            this.img_groupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.Brown;
            this.panel1.Controls.Add(this.btnPower);
            this.panel1.Controls.Add(this.title);
            this.panel1.Location = new System.Drawing.Point(-10, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(989, 80);
            this.panel1.TabIndex = 0;
            // 
            // btnPower
            // 
            this.btnPower.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPower.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPower.ForeColor = System.Drawing.Color.Brown;
            this.btnPower.Location = new System.Drawing.Point(887, 12);
            this.btnPower.Name = "btnPower";
            this.btnPower.Size = new System.Drawing.Size(68, 47);
            this.btnPower.TabIndex = 6;
            this.btnPower.Text = "⏻";
            this.btnPower.UseVisualStyleBackColor = true;
            this.btnPower.Click += new System.EventHandler(this.btnPower_Click);
            // 
            // directory_label
            // 
            this.directory_label.AutoSize = true;
            this.directory_label.Font = new System.Drawing.Font("Vivaldi", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.directory_label.ForeColor = System.Drawing.SystemColors.Window;
            this.directory_label.Location = new System.Drawing.Point(35, 102);
            this.directory_label.Name = "directory_label";
            this.directory_label.Size = new System.Drawing.Size(116, 33);
            this.directory_label.TabIndex = 1;
            this.directory_label.Text = "Directory";
            // 
            // Directory_textBox
            // 
            this.Directory_textBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Directory_textBox.BackColor = System.Drawing.Color.LightCoral;
            this.Directory_textBox.Location = new System.Drawing.Point(157, 108);
            this.Directory_textBox.Name = "Directory_textBox";
            this.Directory_textBox.Size = new System.Drawing.Size(540, 26);
            this.Directory_textBox.TabIndex = 2;
            // 
            // Directory_button
            // 
            this.Directory_button.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.Directory_button.Font = new System.Drawing.Font("Vivaldi", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Directory_button.ForeColor = System.Drawing.Color.Brown;
            this.Directory_button.Location = new System.Drawing.Point(703, 97);
            this.Directory_button.Name = "Directory_button";
            this.Directory_button.Size = new System.Drawing.Size(211, 43);
            this.Directory_button.TabIndex = 3;
            this.Directory_button.Text = "Open Directory";
            this.Directory_button.UseVisualStyleBackColor = true;
            this.Directory_button.Click += new System.EventHandler(this.Directory_button_Click);
            // 
            // history_groupBox
            // 
            this.history_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.history_groupBox.Controls.Add(this.History);
            this.history_groupBox.Font = new System.Drawing.Font("Vivaldi", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.history_groupBox.ForeColor = System.Drawing.SystemColors.Window;
            this.history_groupBox.Location = new System.Drawing.Point(23, 160);
            this.history_groupBox.Name = "history_groupBox";
            this.history_groupBox.Size = new System.Drawing.Size(245, 458);
            this.history_groupBox.TabIndex = 4;
            this.history_groupBox.TabStop = false;
            this.history_groupBox.Text = "Images";
            // 
            // History
            // 
            this.History.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.History.ForeColor = System.Drawing.Color.Brown;
            this.History.FormattingEnabled = true;
            this.History.ItemHeight = 29;
            this.History.Location = new System.Drawing.Point(18, 36);
            this.History.Name = "History";
            this.History.Size = new System.Drawing.Size(206, 410);
            this.History.TabIndex = 0;
            this.History.SelectedIndexChanged += new System.EventHandler(this.History_SelectedIndexChanged);
            // 
            // img_groupBox
            // 
            this.img_groupBox.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.img_groupBox.Controls.Add(this.pictureBox1);
            this.img_groupBox.Font = new System.Drawing.Font("Vivaldi", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.img_groupBox.ForeColor = System.Drawing.SystemColors.Window;
            this.img_groupBox.Location = new System.Drawing.Point(287, 160);
            this.img_groupBox.Name = "img_groupBox";
            this.img_groupBox.Size = new System.Drawing.Size(658, 405);
            this.img_groupBox.TabIndex = 5;
            this.img_groupBox.TabStop = false;
            this.img_groupBox.Text = "Image Preview";
            this.img_groupBox.Enter += new System.EventHandler(this.img_groupBox_Enter);
            // 
            // btnMaximize
            // 
            this.btnMaximize.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnMaximize.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMaximize.ForeColor = System.Drawing.Color.Brown;
            this.btnMaximize.Location = new System.Drawing.Point(688, 571);
            this.btnMaximize.Name = "btnMaximize";
            this.btnMaximize.Size = new System.Drawing.Size(68, 47);
            this.btnMaximize.TabIndex = 4;
            this.btnMaximize.Text = "☐";
            this.btnMaximize.UseVisualStyleBackColor = true;
            this.btnMaximize.Click += new System.EventHandler(this.btnMaximize_Click);
            // 
            // btnMinimize
            // 
            this.btnMinimize.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnMinimize.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinimize.ForeColor = System.Drawing.Color.Brown;
            this.btnMinimize.Location = new System.Drawing.Point(623, 571);
            this.btnMinimize.Name = "btnMinimize";
            this.btnMinimize.Size = new System.Drawing.Size(59, 47);
            this.btnMinimize.TabIndex = 5;
            this.btnMinimize.Text = "—";
            this.btnMinimize.UseVisualStyleBackColor = true;
            this.btnMinimize.Click += new System.EventHandler(this.btnMinimize_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnClose.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.Brown;
            this.btnClose.Location = new System.Drawing.Point(762, 571);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(68, 47);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "✖";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnNext.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Brown;
            this.btnNext.Location = new System.Drawing.Point(549, 571);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(68, 47);
            this.btnNext.TabIndex = 6;
            this.btnNext.Text = "▶";
            this.btnNext.UseVisualStyleBackColor = true;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnPrevious.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrevious.ForeColor = System.Drawing.Color.Brown;
            this.btnPrevious.Location = new System.Drawing.Point(401, 571);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.Size = new System.Drawing.Size(68, 47);
            this.btnPrevious.TabIndex = 7;
            this.btnPrevious.Text = "◀";
            this.btnPrevious.UseVisualStyleBackColor = true;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // btnRepeat
            // 
            this.btnRepeat.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnRepeat.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRepeat.ForeColor = System.Drawing.Color.Brown;
            this.btnRepeat.Location = new System.Drawing.Point(475, 571);
            this.btnRepeat.Name = "btnRepeat";
            this.btnRepeat.Size = new System.Drawing.Size(68, 47);
            this.btnRepeat.TabIndex = 6;
            this.btnRepeat.Text = "🔁";
            this.btnRepeat.UseVisualStyleBackColor = true;
            this.btnRepeat.Click += new System.EventHandler(this.btnRepeat_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Location = new System.Drawing.Point(6, 30);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(646, 369);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // title
            // 
            this.title.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.title.Font = new System.Drawing.Font("Vivaldi", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.title.Location = new System.Drawing.Point(14, 0);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(950, 80);
            this.title.TabIndex = 7;
            this.title.Text = "Picture Viewer";
            this.title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.title.Click += new System.EventHandler(this.title_Click);
            // 
            // Picture_Viewer
            // 
            this.AccessibleName = "Picture_Viewer";
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Maroon;
            this.ClientSize = new System.Drawing.Size(966, 630);
            this.Controls.Add(this.btnRepeat);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnMinimize);
            this.Controls.Add(this.btnMaximize);
            this.Controls.Add(this.img_groupBox);
            this.Controls.Add(this.history_groupBox);
            this.Controls.Add(this.Directory_button);
            this.Controls.Add(this.Directory_textBox);
            this.Controls.Add(this.directory_label);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.SystemColors.Window;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Picture_Viewer";
            this.Text = "picture Viewer";
            this.panel1.ResumeLayout(false);
            this.history_groupBox.ResumeLayout(false);
            this.img_groupBox.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label directory_label;
        private System.Windows.Forms.TextBox Directory_textBox;
        private System.Windows.Forms.Button Directory_button;
        private System.Windows.Forms.GroupBox history_groupBox;
        private System.Windows.Forms.ListBox History;
        private System.Windows.Forms.GroupBox img_groupBox;
        private System.Windows.Forms.Button btnMaximize;
        private System.Windows.Forms.Button btnMinimize;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnPrevious;
        private System.Windows.Forms.Button btnRepeat;
        private System.Windows.Forms.Button btnPower;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label title;
    }
}

