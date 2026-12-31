using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Extensions
{
    public static class StringExtensions
    {
        public static double ToDouble(this string str)
        {
            double t;
            if (str != null && double.TryParse(str, out t))
            {
                return t;
            }
            return 0;
        }
        public static long ToLong(this string str)
        {
            long t;
            if (str != null && long.TryParse(str, out t))
            {
                return t;
            }
            return 0;
        }
        /// <summary>
        /// 获取Int32开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int ToFirstInt(this string str)
        {
            var numStr = str.ToFirstNumString();
            if (string.IsNullOrWhiteSpace(numStr))
            {
                return -1;
            }
            else
            {
                int result = 0;
                if (int.TryParse(numStr, out result) == true)
                {
                    return result;
                }
                else
                {
                    return -1;
                }
            }
        }

        /// <summary>
        /// 获取Long开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static long ToFirstLong(this string str)
        {
            var numStr = str.ToFirstNumString();
            if (string.IsNullOrWhiteSpace(numStr))
            {
                return -1;
            }
            else
            {
                return long.Parse(numStr);
            }
        }

        /// <summary>
        /// 查找数字开头的部分(非负数)
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static string ToFirstNumString(this string str)
        {
            StringBuilder sb = new StringBuilder();
            var bytes = Encoding.ASCII.GetBytes(str);
            foreach (var item in bytes)
            {
                //数字范围
                if (item > 47 && item < 58)
                {
                    sb.Append(item - 48);
                }
                else
                {
                    break;
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// 基于逗号分隔符分割字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        public static IEnumerable<T> ConvertToList<T>(this string mallIds)
        {
            if (string.IsNullOrWhiteSpace(mallIds))
            {
                return null;
            }
            var list = mallIds.Split(',');
            return list.Select(o => (T)Convert.ChangeType(o, typeof(T)));
        }
    }
}
