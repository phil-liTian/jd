using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace Mc.Tuan.MP.WebSite.Util
{
    public class CommonUtil
    {

        /// <summary>
        /// 替换字符串中占位符
        /// </summary>
        /// <param name="extJson"></param>
        /// <param name="inputParams"></param>
        /// <returns></returns>
        public static string NormalizeDicPlaceholder(string normalizeString, Dictionary<string, string> inputParams)
        {
            string tempString = normalizeString;
            foreach (var item in inputParams)
            {
                var needCatchRegex = new Regex("{" + item.Key + "}");
                if (needCatchRegex.IsMatch(tempString))
                {
                    tempString = needCatchRegex.Replace(tempString, inputParams[item.Key] ?? "");
                }
            }
            return tempString;
        }

        /// <summary>
        /// 替换字符串中占位符
        /// </summary>
        /// <param name="extJson"></param>
        /// <param name="placeHolderKey"></param>
        /// <param name="placeHolderValue"></param>
        /// <returns></returns>
        public static string NormalizePlaceholder(string normalizeString , string placeHolderKey, string placeHolderValue)
        {
            string tempString = normalizeString;

            var needCatchRegex = new Regex("{" + placeHolderKey + "}");
            if (needCatchRegex.IsMatch(tempString))
            {
                tempString = needCatchRegex.Replace(tempString, placeHolderValue ?? "");
            }

            return tempString;
        }
    }
}