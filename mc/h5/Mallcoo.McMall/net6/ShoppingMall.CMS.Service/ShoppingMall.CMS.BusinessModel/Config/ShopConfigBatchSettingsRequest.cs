using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    /// <summary>
    /// 商户批量设置接口入参
    /// </summary>
    public class ShopConfigBatchSettingsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID集合
        /// </summary>
        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// 用户消费积分
        /// </summary>
        public int? ConsumeBonus { get; set; }

        /// <summary>
        /// 商场审核退款
        /// </summary>
        public int? AuditRefund { get; set; }

        /// <summary>
        /// 商场自营商户
        /// </summary>
        public int? Self { get; set; }

        /// <summary>
        /// 商品上架审核
        /// </summary>
        public int? PutawayAutid { get; set; }
    }
}
