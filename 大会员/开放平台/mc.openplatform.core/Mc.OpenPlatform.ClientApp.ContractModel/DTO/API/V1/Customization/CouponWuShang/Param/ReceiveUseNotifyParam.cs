using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.CouponWuShang
{
    public class ReceiveUseNotifyParam : BaseParam
    {
        /// <summary>
        /// 全局唯一标识
        /// </summary>
        public string UniqueID { get; set; }

        /// <summary>
        /// 券标识（发券成功返回的券号）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 券种标识
        /// </summary>
        public string TypeID { get; set; }

        /// <summary>
        /// 会员唯一编码
        /// </summary>
        public string UserRefID { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime UseTime { get; set; }

        /// <summary>
        /// 核销订单号（使用此券的订单号）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>
        public string Operator { get; set; }
    }
}
