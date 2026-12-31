using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Park.MP.WebSite.Util
{
    /// <summary>
    /// 枚举帮助类
    /// </summary>
    public static class EnumHelper
    {

        /// <summary>
        /// 获取枚举名称集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static string[] GetNamesArr<T>()
        {
            return System.Enum.GetNames(typeof(T));
        }

        /// <summary>
        /// 获取枚举对应集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static Dictionary<string, int> getEnumDic<T>()
        {

            Dictionary<string, int> resultList = new Dictionary<string, int>();
            Type type = typeof(T);
            var strList = GetNamesArr<T>().ToList();
            foreach (string key in strList)
            {
                string val = System.Enum.Format(type, System.Enum.Parse(type, key), "d");
                if (val != "0")
                {
                    int tempVal = int.Parse(val);
                    resultList.Add(val, tempVal);
                }
            }
            return resultList;
        }
    }
}