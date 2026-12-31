using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 我的券列表查询（支持多种组合条件，查询某个用户的券列表） 入参
    /// </summary>
    public class GetMyCouponListParam : GetMyCouponListBaseParam
    {
        /// <summary>
        /// 每页展示条数【必填，最多每页展示 200 条】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页最小ID【必填】[因为是倒序](首页则填写0)
        /// </summary>
        public long MinID { get; set; }
    }
}
