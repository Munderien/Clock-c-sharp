using Forms_Clock3.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms_Clock3
{
    public partial class Form1 : Form
    {
        int w = 300, h = 300, sHand = 140, mHand = 110, hHand = 80;

        // Center
        Point c;

        Bitmap bmp;
        Graphics g;
        /// <summary>
        /// Allows drawing on the bitmap 
        /// </summary>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawImage(bmp, this.Width / 2, this.Height / 2);
        }
        // Make bitmap bit bigger than w and h so that the outline dont get deleted
        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(w + 1, h + 1);
        }

        /// <summary>
        /// Starts timer and determines center of bitmap
        /// </summary>
        private void btnStart_Click(object sender, EventArgs e)
        {
            timer1.Start();

            // center
            c = new Point(w / 2, h / 2);
        }

        /// <summary>
        /// Updates the clock every tick
        /// </summary>
        /// <algo>
        /// Creates graphic field in the bitmap 
        /// Gets the time from the datetime function (Second, Minute and Hour)
        /// Clears bitmap with the clock to make a new one 
        /// Draws clock_interface (circle and numbers) in bitmap 
        /// Gets end cordinates for each hand (second, minute and hour)
        /// redraws bitmap and loads into the form with al the given changes
        /// </algo>
        private void timer1_Tick(object sender, EventArgs e)
        {
            g = Graphics.FromImage(bmp);

            int se = DateTime.Now.Second;
            int mi = DateTime.Now.Minute;
            int ho = DateTime.Now.Hour;

            // Clear bitmap
            g.Clear(BackColor);

            Stats.clock_interface((w / 2) - 20, c, g, w, h);

            Stats.drawHand(se * 6, sHand, new Pen(Color.Red, 1f), c, g);
            Stats.drawHand(mi * 6, mHand, new Pen(Color.Blue, 2f), c, g);
            Stats.drawHand((ho % 12) * 30 + mi * 0.5, hHand, new Pen(Color.Green, 3f), c, g);

            // Load bitmap in form
            this.Invalidate();

            g.Dispose();
        }
    }
}
