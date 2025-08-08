using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class Circle
    {
        private double radius;

        public double Radius
        {
            get { return radius; }
        }

        public void SetRadius(double value)
        {
            if (value > 0)
            {
                radius = value;
            }
            else
            {
                throw new InvalidRadiusException(value);
            }
        }

        public override string ToString()
        {
            return $"Circle [Radius = {radius}]";
        }
    }
}
