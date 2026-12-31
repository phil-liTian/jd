using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Business
{
    /// <summary>
    /// 字符串业务逻辑
    /// </summary>
    public class StringBusiness
    {
        /// <summary>
        /// 正则表达式特殊字符转换，防止因为存在特殊字符导致匹配报错
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string EscapeSpecialChars(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }
            return Regex.Replace(input, @"[\-\[\]\/\{\}\(\)\*\+\?\.\\\^\$\|]", @"\$0");
        }
    }
}
