using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Extensions
{
    public static class DoubleExtensions
    {
        public static double ToRound(this double value, int num = 2)
        {
            return Math.Round(value, num);
        }
    }
}
