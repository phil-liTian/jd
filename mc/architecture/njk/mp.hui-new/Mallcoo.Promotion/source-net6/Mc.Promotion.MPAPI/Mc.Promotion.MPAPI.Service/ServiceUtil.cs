using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Service
{
    /// <summary>
    /// 公用
    /// </summary>
    public class ServiceUtil
    {
        /// <summary>
        /// 手机号脱敏处理
        /// </summary>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public static string GetShowMobile(string mobile)
        {
            if (!string.IsNullOrEmpty(mobile))
            {
                if (mobile.Length > 7)
                {
                    return $"{mobile.Substring(0, 3)}****{mobile.Substring(mobile.Length - 4)}";
                }
                else
                {
                    return mobile;
                }
            }
            return "";
        }
    }
}
