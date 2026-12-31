using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 券作废（领取撤销）入参
    /// </summary>
    public class CancelSendParam : BaseParam
    {
        /// <summary>
        /// 用户ID【三选一】
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 猫酷会员卡号【三选一】
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 用户手机号码【三选一】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 事务ID【必填】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】
        /// 默认是：true
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CancelSendParam()
        {
            IsAllSuccess = true;
        }
    }
}
