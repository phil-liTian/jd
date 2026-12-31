using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace ShoppingMallService.Business
{
    public class BusinessConfig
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
        /// 支付中心回调路径
        /// </summary>
        public static readonly string PayCenter_CallBack= ConfigurationManager.AppSettings[nameof(PayCenter_CallBack)];
    }
}
