using System.Collections.Generic;
using System.Linq;

namespace Mc.MPUserIdentity.Helper
{
    /// <summary>
    /// 集合类型扩展工具
    /// </summary>
    public static class ListExtension
    {
        public static string JoinWith<T>(this List<T> list, char c)
        {
            var str = string.Empty;
            if (list.Count() == 0)
            {
                return str;
            }
            if (list.Count() == 1)
            {
                return list.First().ToString();
            }
            for (int i = 0; i < list.Count(); i++)
            {
                if (i == 0)
                {
                    str += list[i].ToString();
                }
                else
                {
                    str += c + list[i].ToString();
                }
            }
            return str;
        }
    }
}
