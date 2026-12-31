using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService
{
    public static class Extensions
    {
        public static double ToDouble(this string inData)
        {
            double.TryParse(inData, out double result);
            return result;
        }
    }
}
