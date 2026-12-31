using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    public class GetCouponRuleAllByCouponTypesParam : BaseParam_Page
    {
        /// <summary>
        /// 页码（默认1，从1开始）
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 券类型 多种使用逗号隔开，例如：1,2,3
        /// </summary>
        public string CouponTypes { get; set; }
    }
}
