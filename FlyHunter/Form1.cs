using System;
using System.Windows.Forms;
using System.Drawing;
using static System.Reflection.Metadata.BlobBuilder;
namespace FlyHunter
{
    public partial class Form1 : Form
    {

        List<Fly> flies = new List<Fly>();
        List<Fly> bloods = new List<Fly>();

        System.Windows.Forms.Timer speedTimer = new System.Windows.Forms.Timer();
        System.Windows.Forms.Timer spawnTimer = new System.Windows.Forms.Timer();

        Random random = new Random();

        Image flyImage;
        Image bloodImage;


        Image bomb = Resource1.bomb;
        Rectangle bombLocation;
        int bombX;
        int bombY;
        int bombSize = 100;
        bool help = false;

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            flyImage = Resource1.fly1;
            bloodImage = Resource1.blood1;

            speedTimer.Interval = 30;
            speedTimer.Tick += (s, e) =>
            {
                foreach (var fly in flies)
                {
                    fly.X += fly.dx;
                    fly.Y += fly.dy;

                    if (fly.X <= 0 || fly.X + fly.Size >= this.ClientSize.Width)
                        fly.dx = -fly.dx;

                    if (fly.Y <= 0 || fly.Y + fly.Size >= this.ClientSize.Height)
                        fly.dy = -fly.dy;
                }


                if (flies.Count > 25)
                {
                    help = true;
                }

                this.MouseDown += (s, e) =>
                {

                    if (bombLocation.Contains(e.Location))
                    {
                        help = false;
                        for (int i = 0; i < flies.Count; i++)
                        {
                            Fly exploded = flies[i];
                            bloods.Add(new Fly(bloodImage, exploded.X, exploded.Y, 0, 0));
                            flies.RemoveAt(i);
                        }
                        System.Windows.Forms.Timer bloodTimer = new System.Windows.Forms.Timer();
                        bloodTimer.Interval = 1500;
                        bloodTimer.Tick += (s, ev) =>
                        {
                            bloods.Clear();
                            bloodTimer.Stop();
                        };
                        bloodTimer.Start();

                    }

                };

                this.Invalidate();
            };
            speedTimer.Start();

            spawnTimer.Interval = 500;
            spawnTimer.Tick += (s, e) => SpawnFly();
            spawnTimer.Start();

            this.MouseDown += (s, e) =>
            {
                for (int i = flies.Count - 1; i >= 0; i--)
                {
                    if (flies[i].GetBounds().Contains(e.Location))
                    {
                        Fly deadFly = flies[i];

                        bloods.Add(new Fly(bloodImage, deadFly.X, deadFly.Y, 0, 0));

                        flies.RemoveAt(i);

                        System.Windows.Forms.Timer bloodTimer = new System.Windows.Forms.Timer();
                        bloodTimer.Interval = 1500;
                        bloodTimer.Tick += (s, ev) =>
                        {
                            bloods.RemoveAt(0);
                            bloodTimer.Stop();
                        };
                        bloodTimer.Start();

                        break;
                    }
                }
            };

        }

        private void SpawnFly()
        {

            Random rnd = new Random();
            int side = rnd.Next(4);
            int x = 25;
            int y = 25;
            switch (side)
            {

                //deðerleri sol üst köþeye göre ayarladýk
                case 0://Sol
                    x = 10;
                    y = random.Next(10, this.Height - 150);
                    break;
                case 1://Sað
                    x = this.Width - 150;
                    y = random.Next(25, this.Height - 150);
                    break;
                case 2://Alt
                    x = random.Next(25, this.Width - 150);
                    y = this.Height - 150;
                    break;
                case 3://Üst
                    x = random.Next(10, this.Width - 150);
                    y = 10;
                    break;
            }

            int dx, dy;

            do
            {
                dx = random.Next(-5, 6);
                dy = random.Next(-5, 6);
            }
            while ((dx == 0 && dy == 0) || dx == 0 || dy == 0);

            flies.Add(new Fly(flyImage, x, y, dx, dy));
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (help)
            {
                bombX = (this.ClientSize.Width / 2) - 50;
                bombY = (this.ClientSize.Height / 2) - 50;
                e.Graphics.DrawImage(bomb, bombX, bombY, bombSize, bombSize);
                bombLocation = new Rectangle(bombX, bombY, bombSize, bombSize);
            }

            foreach (var fly in flies)
            {
                e.Graphics.DrawImage(fly.Image, fly.X, fly.Y, fly.Size, fly.Size);
            }

            foreach (var blood in bloods)
            {
                e.Graphics.DrawImage(blood.Image, blood.X, blood.Y, blood.Size, blood.Size);
            }
        }

        private void lblExit_DoubleClick(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
            Environment.Exit(0);

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}


        
    