using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 查询当前商场可以使用的券列表入参
    /// </summary>
    public class QueryShopVerifyCouponMode
    {
        /// <summary>
        /// 卡券列表
        /// </summary>
        public List<QueryShopVerifyCouponEntity> CouponList { get; set; }

        /// <summary>
        /// 查询总数量
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public QueryShopVerifyCouponMode()
        {
            CouponList = new List<QueryShopVerifyCouponEntity>();
        }
    }
}
