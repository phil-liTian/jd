using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Web.Util
{
    /// <summary>
    /// 券相关
    /// </summary>
    public static class McCouponUtil
    {

        /// <summary>
        /// 猫酷券码转第三方券码（西瓜券）
        /// </summary>
        /// <param name="mcVCode"></param>
        /// <returns></returns>
        public static string GetThirdVCode(string mcVCode) {
            string vcode=mcVCode;
            if (mcVCode.StartsWith("957"))
            {
                vcode = mcVCode.Replace(mcVCode.Substring(0, 5), "");
            }
            return vcode;
        }
    }
}
