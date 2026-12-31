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
    /// 查询第三方券-request
    /// </summary>
    public class GetThirdCouponListRequest : RequestModel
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
        /// 券状态 3未使用
        /// </summary>
        public int CouponStatus { get; set; } = 3;

        /// <summary>
        /// 券类型 1：代金券 2:折扣券 3：礼品券 4：停车券 5：通用券
        /// </summary>
        public int CouponType { get; set; } = 0;

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 每页数量
        /// </summary>
        public int PageSize { get; set; } = 10;
    }

    /// <summary>
    /// 查询第三方券-response
    /// </summary>
    public class GetThirdCouponListResponse : ResponseModel<List<ThirdCoupon>>{
        /// <summary>
        /// 数量
        /// </summary>
        [DataMember]
        public int Count { get; set; }
    }

    /// <summary>
    /// 第三方券
    /// </summary>
    public class ThirdCoupon
    {
        public string BeginTime { get; set; }
        public string Code { get; set; }
        public int CouponType { get; set; }
        public string EndTime { get; set; }
        public string MemberId { get; set; }
        public string Name { get; set; }
        public string ProductId { get; set; }
        public string Remark { get; set; }
        public int State { get; set; }
        public float Value { get; set; }
    }
}
