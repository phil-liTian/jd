using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.Donation
{
    /// <summary>
    /// 领取券转赠 接口入参
    /// </summary>
    public class ReceiveDonationParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 领取用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 转赠标识号【必填】
        /// </summary>
        public string DonationNo { get; set; }
    }
}
