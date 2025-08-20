using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ass4
{
    internal class Rectangle
    {
        int height;
        int width;
public Rectangle()
        {
height = 0; width = 0;
        }

        public Rectangle( int height,int width)
        {
            this.height = height;
            this.width = width;
        }

        public Rectangle(int heightWithwidth)
        {
            this.width=heightWithwidth;
            this.height = heightWithwidth;
        }



    }
}
