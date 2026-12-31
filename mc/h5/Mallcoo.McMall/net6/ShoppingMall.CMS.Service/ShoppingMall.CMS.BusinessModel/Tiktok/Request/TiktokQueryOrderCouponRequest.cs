using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Request
{
    /// <summary>
    /// 获取抖音订单券信息
    /// </summary>
    public class TiktokQueryOrderCouponRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 二维码Url上encrypted_data参数
        /// </summary>
        public string EncryptedData { get; set; }

        /// <summary>
        /// 二维码Url上app_id参数
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 二维码Url上out_order_no参数
        /// </summary>
        public string OutOrderNo { get; set; }
    }
}
