using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询当前用户当前时间点可以使用的优惠券列表
    /// </summary>
    public class QueryCurrentCouponModel
    {
        /// <summary>
        /// 卡券列表
        /// </summary>
        public List<QueryCurrentCouponEntity> CouponList { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public QueryCurrentCouponModel()
        {
            CouponList = new List<QueryCurrentCouponEntity>();
        }
    }
}
