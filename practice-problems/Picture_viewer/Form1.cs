using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Picture_viewer
{
    public partial class Picture_Viewer : Form
    {

        List<string> imagePaths = new List<string>();  // full path of every picture
        bool repeatOn = false;

        public Picture_Viewer()
        {
            InitializeComponent();
            Directory_textBox.ReadOnly = true;
        }

        // Open Directory
        private void Directory_button_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                Directory_textBox.Text = fbd.SelectedPath;
                imagePaths.Clear();
                History.Items.Clear();

                foreach (string file in Directory.GetFiles(fbd.SelectedPath))
                {
                    string ext = Path.GetExtension(file).ToLower();

                    if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" ||
                        ext == ".bmp" || ext == ".gif")
                    {
                        imagePaths.Add(file);
                        History.Items.Add(Path.GetFileName(file));
                    }
                }

                if (History.Items.Count > 0)
                    History.SelectedIndex = 0;
                else
                    MessageBox.Show("No pictures found in this folder.");
            }
        }

        // Show the selected picture
        private void History_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (History.SelectedIndex >= 0)
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(imagePaths[History.SelectedIndex]);
                }
                catch
                {
                    MessageBox.Show("This file could not be opened.");
                }
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (History.Items.Count == 0) return;

            int index = History.SelectedIndex - 1;

            if (index < 0)
            {
                if (repeatOn) index = History.Items.Count - 1;
                else return;
            }

            History.SelectedIndex = index;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (History.Items.Count == 0) return;

            int index = History.SelectedIndex + 1;

            if (index >= History.Items.Count)
            {
                if (repeatOn) index = 0;
                else return;
            }

            History.SelectedIndex = index;
        }

        private void btnRepeat_Click(object sender, EventArgs e)
        {
            repeatOn = !repeatOn;
            btnRepeat.BackColor = repeatOn ? Color.LightGreen : Color.White;
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Normal)
                this.WindowState = FormWindowState.Maximized;
            else
                this.WindowState = FormWindowState.Normal;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void img_groupBox_Enter(object sender, EventArgs e)
        {
        }
        private void btnPower_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to close Picture Viewer?",
                "Power off",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
                Application.Exit();
        }

        private void title_Click(object sender, EventArgs e)
        {

        }
    }
}