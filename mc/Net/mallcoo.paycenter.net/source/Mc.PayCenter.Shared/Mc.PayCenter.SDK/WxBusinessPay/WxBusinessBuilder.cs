using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessPay
{
    public class WxBusinessBuilder
    {
        /// <summary>
        /// 替换字符串中占位符
        /// </summary>
        /// <param name="extJson"></param>
        /// <param name="placeHolderKey"></param>
        /// <param name="placeHolderValue"></param>
        /// <returns></returns>
        public static string NormalizeExtJson(string extJson, string placeHolderKey, string placeHolderValue)
        {
            string tempJson = extJson;

            var needCatchRegex = new Regex("{" + placeHolderKey + "}");
            if (needCatchRegex.IsMatch(tempJson))
            {
                tempJson = needCatchRegex.Replace(tempJson, placeHolderValue ?? "");
            }
            return tempJson;
        }
    }
}
