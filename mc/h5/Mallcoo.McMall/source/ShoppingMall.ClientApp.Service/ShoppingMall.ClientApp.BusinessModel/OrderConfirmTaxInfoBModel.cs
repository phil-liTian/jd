using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 订单税费
    /// </summary>
    public class OrderConfirmTaxInfoBModel
    {
        /// <summary>
        /// 是否有税费（true：有，需要显示在C端，false：没有，无需显示）
        /// </summary>
        public bool HasTaxInfo { get; set; }

        /// <summary>
        /// 税费总额（单位：元）
        /// </summary>
        public double TotalTax { get; set; }

        /// <summary>
        /// 获取小程序用户唯一ID
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 微信应用开发者ID
        /// </summary>
        public string WxAppId { get; set; }

        /// <summary>
        /// 京东融合收银台 需要的bizkey
        /// </summary>
        public string BizKey { get; set; }
    }
}
