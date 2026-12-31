using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Extensions
{
    public static class ObjectExtensions
    {
        /// <summary>
        /// 转换为Double ，失败则为0
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static double ToDouble(this object d)
        {
            double t;
            if (d != null && double.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0d;
        }
        /// <summary>
        /// 转换为Long ，失败则为0
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static long ToLong(this object d)
        {
            long t;
            if (d != null && long.TryParse(d.ToString(), out t))
            {
                return t;
            }
            return 0;
        }
    }
}
