using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssSoulation
{
    internal struct Point
    {
        public double x { set; get; }
        public double y { set; get; }

        public Point(double x, double y) {
            this.x = x; this.y = y;
        }


        // arrow funcetion that reurn val after => 
        static public double  Clc_2_points_Distance(Point p1, Point p2) => Math.Sqrt(Math.Pow(p2.x - p1.x, 2) + Math.Pow(p2.y - p1.y, 2));

    }
}
