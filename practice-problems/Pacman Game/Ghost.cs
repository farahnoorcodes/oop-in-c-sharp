using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Pacman_Game
{
    internal class Ghost
    {
        int speed=4;
        int xspeed=2, yspeed=2;
        int maxHeight = 350, maxWidth = 560, minHeight = 60, minWidth = 60;
        int change;
        static Random random = new Random();
        string[] directions = {"left", "right", "up", "down","seek"};
        string direction = "left";
        public PictureBox image = new PictureBox();
        public Ghost(Form game,Image img,int x,int y)
        {
            image.Image = img;
            image.SizeMode = PictureBoxSizeMode.StretchImage;
            image.Width = 30;
            image.Height = 30;
            image.Left = x;
            image.Top = y;
            game.Controls.Add(image);
            
        }
        public void ghostmovement(PictureBox pacman)
        {
            if(change>0)
            {
                change--;
            }
            else
            {
                change = random.Next(20, 100);
                direction = directions[random.Next( directions.Length)];
            }
            switch (direction)
            {
                case"left":
                    image.Left -= speed;
                    break;
                case"right":
                    image.Left += speed;
                    break;
                case"up":
                    image.Top -= speed;
                    break;
                case"down":
                    image.Top += speed;
                    break;
                case "seek":
                    if(image.Left < pacman.Left)
                    {
                        image.Left += xspeed;
                    }
                    else if (image.Left > pacman.Left)
                    {
                        image.Left -= xspeed;
                    }
                    if (image.Top < pacman.Top)
                    {
                        image.Top += yspeed;
                    }
                    else if (image.Top > pacman.Top)
                    {
                        image.Top -= yspeed;
                    }
                    break;
            }
            if(image.Left < minWidth)
            {
                image.Left = minWidth;
                direction = "right";
            }
            if(image.Left > maxWidth)
            {
                image.Left = maxWidth;
                direction = "left";
            }
            if(image.Top < minHeight)
            {
                image.Top = minHeight;
                direction = "down";
            }
            if(image.Top > maxHeight)
            {
                image.Top = maxHeight;
                direction = "up";
            }
        }
        public void changeDirection()
        {
            direction = directions[random.Next(directions.Length)];
        }


    }
}
