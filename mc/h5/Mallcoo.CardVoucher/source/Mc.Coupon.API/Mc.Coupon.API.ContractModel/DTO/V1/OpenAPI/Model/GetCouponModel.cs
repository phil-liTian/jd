using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [多券领取接口]返回结果
    /// </summary>
    public class GetCouponModel
    {
        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public string PICMID { get; set; }

        /// <summary>
        /// 领券返回状态
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 券是否领取成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 失败原因
        /// </summary>
        public string FailReason { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }
    }
}
