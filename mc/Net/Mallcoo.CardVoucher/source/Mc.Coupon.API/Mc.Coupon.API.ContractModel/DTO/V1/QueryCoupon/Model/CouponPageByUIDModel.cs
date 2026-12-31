using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据UID查询该用户所有指定的券
    /// </summary>
    public class CouponPageByUIDModel
    {
        /// <summary>
        /// 实体集合
        /// </summary>
        public List<CouponPageByUID_Out> CouponPageByUIDList { get; set; }

        /// <summary>
        /// 符合当前查询条件的总条数
        /// </summary>
        public long Count { get; set; }
    }
}
