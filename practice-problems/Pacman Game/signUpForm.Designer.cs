using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pacman_Game
{
    partial class signUpForm
    {
        string dbPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
    "users.txt");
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
            username_textbox = new TextBox();
            email_textbox = new TextBox();
            password_textbox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            confirm_password_textbox = new TextBox();
            label5 = new Label();
            signUp_button = new Button();
            linkLabel1 = new LinkLabel();
            SuspendLayout();
            // 
            // username_textbox
            // 
            username_textbox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            username_textbox.Location = new Point(465, 78);
            username_textbox.Name = "username_textbox";
            
            username_textbox.Size = new Size(299, 31);
            username_textbox.TabIndex = 0;
            // 
            // email_textbox
            // 
            email_textbox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            email_textbox.Location = new Point(465, 131);
            email_textbox.Name = "email_textbox";
            
            email_textbox.Size = new Size(299, 31);
            email_textbox.TabIndex = 1;
            // 
            // password_textbox
            // 
            password_textbox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            password_textbox.Location = new Point(465, 184);
            password_textbox.Name = "password_textbox";
            
            password_textbox.Size = new Size(299, 31);
            password_textbox.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.Window;
            label1.Location = new Point(240, 79);
            label1.Name = "label1";
            label1.Size = new Size(172, 30);
            label1.TabIndex = 3;
            label1.Text = "Enter username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Window;
            label2.Location = new Point(240, 132);
            label2.Name = "label2";
            label2.Size = new Size(130, 30);
            label2.TabIndex = 4;
            label2.Text = "Enter email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.Window;
            label3.Location = new Point(240, 183);
            label3.Name = "label3";
            label3.Size = new Size(170, 30);
            label3.TabIndex = 5;
            label3.Text = "Enter password";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.Window;
            label4.Location = new Point(447, 21);
            label4.Name = "label4";
            label4.Size = new Size(122, 32);
            label4.TabIndex = 6;
            label4.Text = "sign up !!";
            // 
            // confirm_password_textbox
            // 
            confirm_password_textbox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            confirm_password_textbox.Location = new Point(465, 239);
            confirm_password_textbox.Name = "confirm_password_textbox";
            
            confirm_password_textbox.Size = new Size(299, 31);
            confirm_password_textbox.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.Transparent;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.Window;
            label5.Location = new Point(240, 238);
            label5.Name = "label5";
            label5.Size = new Size(201, 30);
            label5.TabIndex = 8;
            label5.Text = "Confirm password";
            // 
            // signUp_button
            // 
            signUp_button.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            signUp_button.ForeColor = Color.DarkMagenta;
            signUp_button.Location = new Point(652, 290);
            signUp_button.Name = "signUp_button";
            signUp_button.Size = new Size(112, 34);
            signUp_button.TabIndex = 9;
            signUp_button.Text = "Sign Up";
            signUp_button.UseVisualStyleBackColor = true;
            signUp_button.Click += signUp_button_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.ActiveLinkColor = SystemColors.MenuHighlight;
            linkLabel1.AutoSize = true;
            linkLabel1.BackColor = Color.Transparent;
            linkLabel1.LinkColor = Color.White;
            linkLabel1.Location = new Point(465, 340);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(248, 25);
            linkLabel1.TabIndex = 10;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "Already have a account? login";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // signUpForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkMagenta;
            
            
            ClientSize = new Size(800, 450);
            Controls.Add(linkLabel1);
            Controls.Add(signUp_button);
            Controls.Add(label5);
            Controls.Add(confirm_password_textbox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(password_textbox);
            Controls.Add(email_textbox);
            Controls.Add(username_textbox);
            Name = "signUpForm";
            Text = "signUpForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox username_textbox;
        private TextBox email_textbox;
        private TextBox password_textbox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox confirm_password_textbox;
        private Label label5;
        private Button signUp_button;
        private LinkLabel linkLabel1;
    }
}