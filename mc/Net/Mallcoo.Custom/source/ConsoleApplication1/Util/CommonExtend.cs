using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomConsole.Util
{
    public static class CommonExtend
    {
        public static long ToLong(this object d)
        {
            long t = 0;
            if (d != null && long.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }
    }
}
