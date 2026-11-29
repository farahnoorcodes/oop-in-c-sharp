using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
namespace Pacman_Game
{
    public partial class signUpForm : Form
    {
        public signUpForm()
        {
            InitializeComponent();
            this.Text = "SIGN UP for Pacman Game";
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(signUpForm));
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.BackgroundImage = Properties.Resources.signup_bg;
            this.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void signUp_button_Click(object sender, EventArgs e)
        {

            string username = username_textbox.Text.Trim();
            string email = email_textbox.Text.Trim();
            string password = password_textbox.Text.Trim();
            string confirm = confirm_password_textbox.Text.Trim();

            if (username == "" || email == "" || password == "" || confirm == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            if (username.Contains(",") || email.Contains(",") || password.Contains(","))
            {
                MessageBox.Show("Commas are not allowed.");
                return;
            }

            if (File.Exists(dbPath))
            {
                foreach (string line in File.ReadAllLines(dbPath))
                {
                    string[] parts = line.Split(',');

                    if (parts.Length == 3 &&
                        (parts[0].Trim() == username || parts[1].Trim() == email))
                    {
                        MessageBox.Show("This username or email already exists.");
                        return;
                    }
                }
            }

            string text = File.ReadAllText(dbPath);

            if (text.Length > 0 && !text.EndsWith("\n"))
            {
                File.AppendAllText(dbPath, Environment.NewLine);
            }

            File.AppendAllText(dbPath, username + "," + email + "," + password + Environment.NewLine);
            MessageBox.Show("Account created! You can now log in.");
            this.Close();

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        

        private void signUpForm_Load(object sender, EventArgs e)
        {

        }

       
    }
}
