using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business
{
    /// <summary>
    /// 微信extjson替换逻辑
    /// </summary>
    public class MiniAppBuilder
    {
        ///// <summary>
        ///// 小程序替换extjson
        ///// </summary>
        ///// <param name="configJson"></param>
        ///// <param name="configParams"></param>
        ///// <returns></returns>
        //public static string Replace(string configJson, Dictionary<string, string> configParams)
        //{
        //    // "extAppid": "{{extAppid--描述--string}}"


        //}

        /// <summary>
        /// 解析扩展字段内容
        /// </summary>
        /// <param name="extJson"></param>
        /// <returns></returns>
        public static List<Tuple<string, string, int>> AnalysisConfig(string extJson)
        {
            //内容格式 "extAppid": "{{extAppid--描述--string}}"
            List<Tuple<string, string, int>> result = new List<Tuple<string, string, int>>();
            Regex regex = new Regex("{{(\\w*)--(\\w*)--(\\w*)}}");
            var collections = regex.Matches(extJson);
            foreach (Match item in collections)
            {
                var type = 1;
                switch (item.Groups[3].Value)
                {
                    case "string": type = 1; break;
                    case "bool": type = 2; break;
                    default: type = 1; break;
                }
                if (result.All(l => l.Item1 != item.Groups[1].Value))
                {
                    result.Add(new Tuple<string, string, int>(item.Groups[1].Value, item.Groups[2].Value, type));
                }
            }
            return result;
        }

        /// <summary>
        /// 计算extJson
        /// </summary>
        /// <param name="extJson"></param>
        /// <param name="inputParams"></param>
        /// <returns></returns>
        public static string CalculateExtJson(string extJson, Dictionary<string, string> inputParams)
        {
            string tempJson = extJson;
            foreach (var item in inputParams)
            {
                var needCatchRegex = new Regex("{{" + item.Key + "--(\\w*)--(\\w*)}}");
                if (needCatchRegex.IsMatch(tempJson))
                {
                    tempJson = needCatchRegex.Replace(tempJson, inputParams[item.Key] ?? "");
                }
            }
            return tempJson;
        }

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
