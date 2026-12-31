using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.OrderCouon
{
    /// <summary>
    /// 获取抖音码 记录
    /// </summary>
    public class GetCouponListRequest : PageBase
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
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }


        /// <summary>
        /// 发券时间--开始
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 发券时间--结束
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public long VerifyShopID { get; set; }

        /// <summary>
        /// 核销其实时间
        /// </summary>
        public DateTime? VerifyStartTime { get; set; }

        /// <summary>
        /// 核销结束时间
        /// </summary>
        public DateTime? VerifyEndTime { get; set; }
    }
}
