using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grenade
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random xRandom= new Random();
        PictureBox grenade1;
        PictureBox grenade2;
        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer2.Start();
        }
        int score = -2;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(grenade1==null || grenade1.Location.Y > 506)
            {
                //Grenade 1
                score++;
               grenade1 = new PictureBox();
                grenade1.ImageLocation = "D:\\C# desktop app\\img\\grenade.png";
                grenade1.Size= new Size(50,50);
                grenade1.SizeMode=PictureBoxSizeMode.Zoom;
                grenade1.Location = new Point(xRandom.Next(0, ClientSize.Width/2 - 50), 20);
                this.Controls.Add(grenade1);
            }

            if (grenade2 == null || grenade2.Location.Y > 506)
            {
                //Grenade 2
                score++;
                grenade2 = new PictureBox();
                grenade2.ImageLocation = "D:\\C# desktop app\\img\\grenade.png";
                grenade2.Size = new Size(50, 50);
                grenade2.SizeMode = PictureBoxSizeMode.Zoom;
                grenade2.Location = new Point(xRandom.Next(ClientSize.Width/2, ClientSize.Width-50), 20);
                this.Controls.Add(grenade2);
            }
        }
        SoundPlayer sp=new SoundPlayer("D:\\C# desktop app\\img\\explosion.wav");
        private void timer2_Tick(object sender, EventArgs e)
        {
            if(grenade1!=null && grenade2 != null)
            {
                grenade1.Location = new Point(grenade1.Location.X, grenade1.Location.Y+10);
                grenade2.Location = new Point(grenade2.Location.X, grenade2.Location.Y + 10);
                
                if(grenade1.Bounds.IntersectsWith(person.Bounds) ||
                    grenade2.Bounds.IntersectsWith(person.Bounds))
                {
                    sp.Play();
                    timer1.Stop();
                    timer2.Stop();
                    MessageBox.Show("Game over!\nYour score: " + score);
                    DialogResult d=MessageBox.Show("Do you want to play again?", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (d == DialogResult.Yes)
                    {
                        Application.Restart();
                    }
                    else
                    {
                        Application.Exit();
                    }
                }
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left && person.Location.X > 0)
            {
                person.ImageLocation = "D:\\C# desktop app\\img\\left.png";
                person.Location=new Point(person.Location.X-10, person.Location.Y);
            }

            if (e.KeyCode == Keys.Right && person.Location.X <ClientSize.Width-70)
            {
                person.ImageLocation = "D:\\C# desktop app\\img\\right.png";
                person.Location = new Point(person.Location.X + 10, person.Location.Y);
            }

        }
    }
}
