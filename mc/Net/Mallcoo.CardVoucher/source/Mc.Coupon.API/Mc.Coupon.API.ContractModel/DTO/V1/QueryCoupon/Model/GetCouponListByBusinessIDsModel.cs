using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据事务ID集合获取对应的卡券集合 出参
    /// </summary>
    public class GetCouponListByBusinessIDsModel
    {
        /// <summary>
        /// 实体集合
        /// Key：BusinessID，Value：其对应的券信息集合
        /// </summary>
        public Dictionary<string, List<GetCouponListByBusinessIDs_Out>> GetCouponListByBusinessIDsDic { get; set; }
    }
}
