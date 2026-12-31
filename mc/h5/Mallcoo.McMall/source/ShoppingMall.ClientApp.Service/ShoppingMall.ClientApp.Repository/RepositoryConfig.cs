using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// web.config
    /// </summary>
    public class RepositoryConfig
    {
        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = long.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        /// <summary>
        /// 编码sql语句值中的单双引号（TODO：应该用SqlParameter解决，但时间来不及，先临时处理）
        /// </summary>
        /// <param name="paramVal"></param>
        /// <returns></returns>
        public static string GetEnCodeParam(string paramVal)
        {
            if (string.IsNullOrWhiteSpace(paramVal))
            {
                return paramVal;
            }
            paramVal = Regex.Replace(paramVal, @"\p{Cs}", "");//去掉一些特殊的图标之类的 todo 
            paramVal = paramVal.Replace(@"\", @"\\");//特殊字符转换 \转成\\
            return paramVal.Replace("'", "").Replace("\"", "");
        }
    }
}
