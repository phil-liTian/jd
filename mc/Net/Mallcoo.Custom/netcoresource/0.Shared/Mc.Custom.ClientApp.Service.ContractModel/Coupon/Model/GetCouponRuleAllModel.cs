using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetCouponRuleAllModel
    {
        public List<GetCouponRuleAllItemModel> CouponRuleList { get; set; }
        public long Count { get; set; }
    }
    public class GetCouponRuleAllItemModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券标题
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string CouponSubtitle { get; set; }
        /// <summary>
        /// 总库存
        /// </summary>
        public int StoreCount { get; set; }
        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }
        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }
    }
    
}
