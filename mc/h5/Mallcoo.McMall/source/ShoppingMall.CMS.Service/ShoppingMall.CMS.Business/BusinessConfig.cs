using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// web.config
    /// </summary>
    public class BusinessConfig
    {
        #region 公共商品虚拟商户信息
        /// <summary>
        /// 公共商品虚拟商户信息-商户ID
        /// </summary>
        public static readonly long VirtulShopID = long.Parse(ConfigurationManager.AppSettings[nameof(VirtulShopID)]);
        /// <summary>
        /// 公共商品虚拟商户信息-商户名称， 使用公共方法获取
        /// </summary>
        public static readonly string VirtulShopName = ConfigurationManager.AppSettings[nameof(VirtulShopName)];
        #endregion

        #region 猫酷在京东速配中的青龙业主号

        public static readonly string VendorCode = ConfigurationManager.AppSettings[nameof(VendorCode)];

        public static readonly string VendorName = ConfigurationManager.AppSettings[nameof(VendorName)];

        #endregion

        #region 电商shopping.service 签名key
        public static readonly string ShoppingMallService_Secret = ConfigurationManager.AppSettings[nameof(ShoppingMallService_Secret)];
        #endregion
    }
}
