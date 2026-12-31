using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// [删除券接口]参数
    /// </summary>
    public class DeleteParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【必填】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券ID【必填】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 变更渠道【必填】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必填】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 变更人ID【必填】（如果是在券包删除这里就是用户ID）
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人【必填】（如果是在券包删除这里就是用户昵称+用户姓名【格式：string.Format("{0}[{1}]", NickName, UserName)】）
        /// </summary>
        public string ChangePeople { get; set; }
    }
}
