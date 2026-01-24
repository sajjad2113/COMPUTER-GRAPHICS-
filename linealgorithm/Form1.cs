using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace linealgorithm
{
    public partial class Form1 : Form
    {
        private void buttondisplay_Click(object sender, EventArgs e)
        {
            int x1 = int.Parse(tbx1.Text);
            int y1 = int.Parse(tby1.Text);
            int x2 = int.Parse(tbx2.Text);
            int y2 = int.Parse(tby2.Text);

            Graphics g = panel.CreateGraphics();
            Pen p = new Pen(Color.Black, 1);

            float m = (float)(y2 - y1) / (x2 - x1);

            float x = x1;
            float y = y1;

            g.DrawRectangle(p, (int)Math.Round(x), (int)Math.Round(y), 1, 1);


            if (x1 < x2)
            {
                // left to right
                while (x < x2)
                {
                    x = x + 1;
                    y = y + m;
                    g.DrawRectangle(p, (int)Math.Round(x), (int)Math.Round(y), 1, 1);
                }
            }
            else if (x1 > x2)
            {
                // right to left
                while (x > x2)
                {
                    x = x - 1;
                    y = y - m;
                    g.DrawRectangle(p, (int)Math.Round(x), (int)Math.Round(y), 1, 1);
                }
            }
        }
    }
}