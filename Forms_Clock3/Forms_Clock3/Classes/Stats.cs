using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Forms_Clock3.Classes
{
    // Task: Draw clock_interface only once instead of each tick of timer (This did NOT work, i hate this fuck ass clock man)
    public class Stats
    {
        /// <summary>
        /// draw clock interface around c based on r and bitmap
        /// </summary>
        /// <algo>
        /// Loop through the 12 clock numbers
        /// Convert the number of the clock into a angle for the clock
        /// Offset angle so 12 is at the top
        /// Center string of numbers to crrect offset
        /// Place the number at distance r from center point c
        /// Draw circle based on given cordinates and size
        /// </algo>
        public static void clock_interface(int r, Point c, Graphics g, int w, int h)
        {
            Point p = new Point();
            for (int i = 1; i <= 12; i++)
            {
                double angle = i * Math.PI / 6 - Math.PI / 2;

                p.X = c.X + (int)(r * Math.Cos(angle));
                p.Y = c.Y + (int)(r * Math.Sin(angle));

                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                g.DrawEllipse(new Pen(Color.Black, 1f), 0, 0, w, h);
                g.DrawString(i.ToString(), new Font("Arial", 12), Brushes.Black, p, sf);
            }
        }
        /// <summary>
        /// draw line from point p to point c based on r
        /// </summary>
        /// <algo>
        /// Converts given angle (d) from degrees to radials
        /// Uses Sine and Cosine to calculate the x and y cordinate from center point (c)
        /// Draw line from c to end point (p)
        /// </algo>
        public static void drawHand(double d, int l, Pen pen, Point c, Graphics g)
        {
            double r = Math.PI * d / 180.0;
            Point p = new Point();

            p.X = c.X + (int)(l * Math.Sin(r));
            p.Y = c.Y - (int)(l * Math.Cos(r));

            g.DrawLine(pen, c, p);
        }
    }
}
