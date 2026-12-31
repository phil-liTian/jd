using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.Util
{
    public class ValidateUtil
    {
        private static Regex RegCHZN = new Regex("[\u4e00-\u9fa5]");

        /// <summary>
        /// 检测是否有中文字符
        /// </summary>
        /// <param name="inputData"></param>
        /// <returns></returns>
        public static bool IsHasCH(string inputData)
        {
            var m = RegCHZN.Match(inputData);
            return m.Success;
        }
    }
}
