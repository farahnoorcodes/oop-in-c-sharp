using System;
using System.IO;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;
namespace Pacman_Game
{
    public partial class login_page : Form
    {
        string dbPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
        "users.txt");
        string captchaCode = "";
        Random rnd = new Random();

        public login_page()
        {
            InitializeComponent();
            this.Text = "LOGIN IN for Pacman Game";
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(login_page));
            this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            this.BackgroundImage = Properties.Resources.login_bg;
            this.BackgroundImageLayout = ImageLayout.Stretch;
            if (!File.Exists(dbPath))
            {
                File.WriteAllText(dbPath, "admin,admin@gmail.com,12345678" + Environment.NewLine);
            }
            refresh_button.Text = "\uE72C";
            GenerateCaptcha();
        }

        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
            captchaCode = "";

            for (int i = 0; i < 5; i++)
            {
                captchaCode += chars[rnd.Next(chars.Length)];
            }

            CAPTCHA.Text = captchaCode;   // box that shows the code
            entered_captcha.Clear();             // box the user types in
        }

        private void login_page_Load(object sender, EventArgs e)
        {
            refresh_button.Text = "\uE72C";

            GenerateCaptcha();
        }



        private void login_buttion_Click(object sender, EventArgs e)
        {
            if (entered_captcha.Text.ToUpper() != captchaCode)
            {
                MessageBox.Show("Incorrect captcha. Please try again.");
                GenerateCaptcha();
                return;
            }
            string input = entered_username_or_email.Text.Trim();
            string password = entered_password.Text.Trim();
            bool found = false;
            string foundUser = "";
            string[] lines = File.ReadAllLines(dbPath);

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length >= 3 &&
                    (parts[0].Trim() == input || parts[1].Trim() == input) &&
                    parts[2].Trim() == password)
                {
                    foundUser = parts[0].Trim();
                    found = true;
                    break;
                }
            }

            if (found)
            {
                Sessions.Username = foundUser;
                MessageBox.Show("Login successful!");
                this.Hide();
                Pacman_Game game = new Pacman_Game();
                game.ShowDialog();
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
                GenerateCaptcha();
            }

        }

        private void refresh_button_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
        }

        private void linkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            signUpForm signUp = new signUpForm();
            signUp.ShowDialog();
        }

        
    }
}