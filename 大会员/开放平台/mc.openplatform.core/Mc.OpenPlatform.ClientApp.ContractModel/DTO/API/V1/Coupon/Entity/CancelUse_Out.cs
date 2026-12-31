using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 撤销核销实体-[撤销核销接口]【返回结果】
    /// </summary>
    public class CancelUse_Out
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 猫酷会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 用户手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 返回结果状态码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 操作描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 追踪ID【不可重复(当前应用下必须唯一)】(保持请求的的唯一性，防止重复提交)
        /// </summary>
        public string TraceID { get; set; }
    }
}
