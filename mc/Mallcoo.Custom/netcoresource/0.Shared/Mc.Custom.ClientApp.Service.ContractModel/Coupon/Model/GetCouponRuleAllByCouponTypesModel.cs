using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetCouponRuleAllByCouponTypesModel
    {
        public List<GetCouponRuleAllByCouponTypesItemModel> CouponRuleList { get; set; }
        public long Count { get; set; }
    }
    public class GetCouponRuleAllByCouponTypesItemModel : GetCouponRuleAllItemModel
    {
        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }
    }
}
