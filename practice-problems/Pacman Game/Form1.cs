using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pacman_Game
{
    public partial class Pacman_Game : Form
    {
        bool goLeft, goRight, goUp, goDown;
        bool noUp, noDown, noLeft, noRight;
        List<PictureBox> wallsList = new List<PictureBox>();
        List<PictureBox> coinsList = new List<PictureBox>();
        int speed = 8;
        int score = 0;
        //ghost will be created in the future
        public Pacman_Game()
        {
            InitializeComponent();
            setUp();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void keyIsDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Left&&!noLeft)
            {
                goLeft = true;
                goRight=goDown=goUp = false;
                noRight=noDown = noUp = false;
                pacman.Image=Properties.Resources.pacman_left;
            }
            if(e.KeyCode == Keys.Right && !noRight)
            {
                goRight = true;
                goLeft = goDown = goUp = false;
                noLeft = noDown = noUp = false;
                pacman.Image = Properties.Resources.pacman_right;
            }
            if(e.KeyCode == Keys.Up && !noUp)
            {
                goUp = true;
                goLeft = goRight = goDown = false;
                noLeft = noRight = noDown = false;
                pacman.Image = Properties.Resources.pacman_up;
            }
            if(e.KeyCode == Keys.Down && !noDown)
            {
                goDown = true;
                goLeft = goRight = goUp = false;
                noLeft = noRight = noUp = false;
                pacman.Image = Properties.Resources.pacman_down;
            }
        }

        private void GameTimerEvent(object sender, EventArgs e)
        {
            playerMovement();
            foreach(PictureBox wall in wallsList)
            {
                checkBoundaries(pacman, wall);
            }
        }

        private void startButtonClick(object sender, EventArgs e)
        {
            panel.Enabled = false;
            panel.Visible = false;
            goLeft=goRight= goUp = goDown = noLeft = noRight = noUp = noDown = false;
            score = 0;
            //add ghost creation in the future
            GameTimer.Start();
        }
        private void setUp()
        {
            foreach (Control x in this.Controls)
            {
                if (x is PictureBox && (string)x.Tag == "wall")
                {
                    wallsList.Add((PictureBox)x);
                }
                if (x is PictureBox && (string)x.Tag == "coin")
                {
                    coinsList.Add((PictureBox)x);
                }
            }
            this.Text = wallsList.Count + "          " + coinsList.Count;
        }
        private void playerMovement()
        {
            if(goLeft)
            {
                pacman.Left -= speed;
            }
            if(goRight)
            {
                pacman.Left += speed;
            }
            if(goUp)
            {
                pacman.Top -= speed;
            }
            if(goDown)
            {
                pacman.Top += speed;
            }
            if (pacman.Left < -30)
            {
                pacman.Left = this.ClientSize.Width - pacman.Width;
            }
            if (pacman.Left + pacman.Width > this.ClientSize.Width)
            {
                pacman.Left = -10;
            }
            if (pacman.Top < -30)
            {
                pacman.Top = this.ClientSize.Height - pacman.Height;
            }
            if (pacman.Top + pacman.Height > this.ClientSize.Height)
            {
                pacman.Top = -10;
            }

        }
        private void shoeCoins()
        {
        }
        private void checkBoundaries(PictureBox pacman, PictureBox wall)
        {
            if (pacman.Bounds.IntersectsWith(wall.Bounds))
            {
                if (goLeft)
                {
                    noLeft = true;
                    goLeft = false;
                    pacman.Left = wall.Right+2;

                }
                if (goRight)
                {
                    noRight = true;
                    goRight = false;
                    pacman.Left = wall.Left - pacman.Width - 2;
                }
                if (goUp)
                {
                    noUp = true;
                    goUp = false;
                    pacman.Top = wall.Bottom + 2;
                }
                if (goDown)
                {
                    noDown = true;
                    goDown = false;
                    pacman.Top = wall.Top - pacman.Height - 2;
                }
            }
        }
        private void collectingCoins(PictureBox pacman, PictureBox coin)
        {
        }
        private void ghostCollision(Ghost g,PictureBox pacman,PictureBox ghost)
        {
        }
        private void gameOver()
        {
        }
    }
}
