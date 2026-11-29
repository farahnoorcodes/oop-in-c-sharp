using System;
using System.Collections.Generic;
using System.IO;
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
        Ghost red,yellow,pink,blue;
        List<Ghost> ghostsList = new List<Ghost>();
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
            foreach(PictureBox coin in coinsList)
            {
                collectingCoins(pacman, coin);
            }
            if (score == coinsList.Count())
            {
                showCoins();
                score = 0;
            }
            red.ghostmovement(pacman);
            yellow.ghostmovement(pacman);
            pink.ghostmovement(pacman);
            blue.ghostmovement(pacman);
            foreach (Ghost g in ghostsList)
            {
                ghostCollision(g, pacman, g.image);
            }
        }

        private void startButtonClick(object sender, EventArgs e)
        {
            panel.Enabled = false;
            panel.Visible = false;
            goLeft=goRight= goUp = goDown = noLeft = noRight = noUp = noDown = false;
            score = 0;
            red.image.Location = new Point(60, 60);
            yellow.image.Location = new Point(560, 60);
            pink.image.Location = new Point(60, 350);
            blue.image.Location = new Point(560, 350);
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
            red = new Ghost(this, Properties.Resources.red, 60, 60); ghostsList.Add(red);
            yellow = new Ghost(this, Properties.Resources.yellow, 560, 60); ghostsList.Add(yellow);
            pink = new Ghost(this, Properties.Resources.pink, 60, 350); ghostsList.Add(pink);
            blue = new Ghost(this, Properties.Resources.blue, 560, 350); ghostsList.Add(blue);
            this.Text = "Pacman Game";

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
        private void showCoins()
        {
            foreach(PictureBox coin in coinsList)
            {
                coin.Visible = true;
            }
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
            if (pacman.Bounds.IntersectsWith(coin.Bounds))
            {
                if (coin.Visible)
                {
                    coin.Visible = false;
                    score += 1;
                }
            }
        }
        private void ghostCollision(Ghost g,PictureBox pacman,PictureBox ghost)
        {
            if(pacman.Bounds.IntersectsWith(ghost.Bounds))
            {
                int best = saveHighScore();
                gameOver("Game Over!!!  Score: " + score + "  Best: " + best);
                g.changeDirection();
            }
        }
        private void gameOver(string message)
        {
            panel.Visible = true;
            panel.Enabled = true;
            GameTimer.Stop();
            showCoins();
            pacman.Location = new Point(300, 200);
            label2.Text = message;
        }
        private int saveHighScore()
        {
            string[] lines = File.ReadAllLines(Sessions.DbPath);
            int best = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');

                // TODO 1: if parts[0].Trim() is the same as Sessions.Username
                if (parts[0].Trim() == Sessions.Username)
                {
                    // TODO 2: if parts.Length > 3, put int.Parse(parts[3]) in best
                    if (parts.Length > 3)
                    {
                        best = int.Parse(parts[3]);
                    }
                    // TODO 3: if score is greater than best, set best = score
                    if (score > best)
                    {
                        best = score;
                    }
                    // TODO 4: lines[i] = parts[0] + "," + parts[1] + "," + parts[2] + "," + best
                    lines[i] = parts[0] + "," + parts[1] + "," + parts[2] + "," + best;
                }
                
            }

            File.WriteAllLines(Sessions.DbPath, lines);
            return best;
        }
    }
}
