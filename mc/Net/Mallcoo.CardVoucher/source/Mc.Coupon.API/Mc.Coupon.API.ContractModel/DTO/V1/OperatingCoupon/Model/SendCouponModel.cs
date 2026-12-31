using Mc.Coupon.API.ClientCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 多券领取接口
    /// </summary>
    public class SendCouponModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 事务ID
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public string PICMID { get; set; }

        /// <summary>
        /// 领券返回状态
        /// </summary>
        public APIClientCode Code { get; set; }

        /// <summary>
        /// 领券返回状态描述
        /// </summary>
        public string CodeMsg { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券码展示方式
        /// </summary>
        public CardVoucher.Enum.CouponShowType ShowType { get; set; }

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