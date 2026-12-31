using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Mc.CatCoupon.ClientApp.WebSite
{
    public class SiteUtils
    {
        #region 券码的展示

        /// <summary>
        /// 对券码进行样式转换
        /// </summary>
        /// <param name="oldVCode"></param>
        /// <returns></returns>
        public static string GetPresentationVCode(string oldVCode)
        {
            if (string.IsNullOrEmpty(oldVCode)) return oldVCode;
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < oldVCode.Length; i++)
            {
                if (i % 4 == 0 && i > 0)
                {
                    sb.Append(" ");
                }
                sb.Append(oldVCode[i]);
            }
            return sb.ToString();
        }

        #endregion
    }
}