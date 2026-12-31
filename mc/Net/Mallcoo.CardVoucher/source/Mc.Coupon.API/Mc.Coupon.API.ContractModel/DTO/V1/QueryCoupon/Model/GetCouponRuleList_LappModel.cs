using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 获取可以显示在前台的卡券模板集合【C端接口】
    /// </summary>
    public class GetCouponRuleList_LappModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<GetCouponRuleList_Lapp_Out> GetCouponRuleList_LappOutList { get; set; }
    }
}
