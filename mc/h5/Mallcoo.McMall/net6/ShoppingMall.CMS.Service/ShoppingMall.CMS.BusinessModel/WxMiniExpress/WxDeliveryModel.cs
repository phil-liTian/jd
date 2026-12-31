using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.WxMiniExpress
{
    /// <summary>
    /// 微信物流公司
    /// </summary>
    public class WxDeliveryModel
    {
        /// <summary>
        /// 	快递公司 ID
        /// </summary>
        public string DeliveryId { get; set; }

        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string DeliveryName { get; set; }
    }
}
