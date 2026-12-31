using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Tiktok.Request
{
    /// <summary>
    /// 抖音码核销
    /// </summary>
    public class TiktokOrderVerifyRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 核销数量
        /// </summary>
        public int Quantity { get; set; }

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
