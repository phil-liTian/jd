using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util
{
    public static class ReportHelper
    {
        /// <summary>
        /// 获取百分比表示
        /// </summary>
        /// <param name="data">源数据</param>
        /// <param name="num">保留小数位</param>
        /// <returns></returns>
        public static string ToPercentage(this decimal data, byte num = 2)
        {
            return data.ToString($"p{num}");
        }

        /// <summary>
        /// 保留指定小数位
        /// </summary>
        /// <param name="data">数据源</param>
        /// <param name="num">保留小数位</param>
        /// <returns></returns>
        public static string ToFixed(this decimal data, byte num = 2)
        {
            return data.ToString($"F{num}");
        }

        /// <summary>
        /// 获取占比，用百分比表示
        /// </summary>
        /// <param name="data">源数据</param>
        /// <param name="num">保留小数位</param>
        /// <returns></returns>
        public static string ToRatePercentage(decimal dataA, decimal dataB, byte num = 2)
        {
            if (dataB == 0)
            {
                return "-";
            }
            return (dataA / dataB).ToString($"p{num}");
        }
    }
}