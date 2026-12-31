using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 正则表达式相关
    /// </summary>
    public static class RegexHelper
    {
        /// <summary>
        /// 正则表达式 校验数字或者字符或者同时存在
        /// </summary>

        private static string NbrAndChar = @"^[A-ZA-Z0-9]+$";

        /// <summary>
        /// 校验物流单号 仅数字与字母
        /// </summary>
        /// <returns></returns>
        public static Tuple<bool, string> CheckExpressNbr(string nbr)
        {
            if (string.IsNullOrWhiteSpace(nbr))
            {
                return new Tuple<bool, string>(false, nbr);
            }
            nbr = nbr.Trim().Replace(" ", "");
            if (nbr.Length >= 50)
            {
                return new Tuple<bool, string>(false, nbr);
            }
            Regex regex = new Regex(NbrAndChar, RegexOptions.None);
            return new Tuple<bool, string>(regex.IsMatch(nbr), nbr);
        }
    }
}
