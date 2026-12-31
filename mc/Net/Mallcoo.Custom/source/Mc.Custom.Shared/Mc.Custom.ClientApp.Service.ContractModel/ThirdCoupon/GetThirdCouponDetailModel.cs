using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 查询第三方券详情-request
    /// </summary>
    public class GetThirdCouponDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 每页数量
        /// </summary>
        public string Code { get; set; }
    }

    /// <summary>
    /// 查询第三方券详情-response
    /// </summary>
    public class GetThirdCouponDetailResponse : ResponseModel<ThirdCouponDetail>
    {
    }

    /// <summary>
    /// 券详情
    /// </summary>
    public class ThirdCouponDetail
    {
        public ThirdCoupon Coupon { get; set; }

        public ThirdCouponProduct Product { get; set; }
    }
}
