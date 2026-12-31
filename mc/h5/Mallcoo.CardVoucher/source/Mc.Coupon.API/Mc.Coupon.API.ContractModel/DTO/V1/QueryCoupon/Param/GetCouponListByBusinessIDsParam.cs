using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据事务ID集合获取对应的卡券集合 入参
    /// </summary>
    public class GetCouponListByBusinessIDsParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【选填（填则查询此用户下的，不填则不分用户）】
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 需要查询的事务ID集合【必填】
        /// </summary>
        public List<string> BusinessIDList { get; set; }
    }
}
