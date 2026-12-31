using ShoppingMall.CMS.BusinessModel.Custom.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.OrderCouon
{
    /// <summary>
    /// 获取券列表
    /// </summary>
    public class GetCouponListModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 抖音码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销状态
        /// </summary>
        public string VerifyStatus { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long VerifyShopID { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public string VerifyShopName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime? VerifyTime { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>

        public string VerifyUser { get; set; }


        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
