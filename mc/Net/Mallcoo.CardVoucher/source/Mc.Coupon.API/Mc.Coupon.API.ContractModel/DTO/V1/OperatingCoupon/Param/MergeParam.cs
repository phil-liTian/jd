using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// [券合并接口]参数
    /// </summary>
    public class MergeParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 旧用户ID【必传】
        /// </summary>
        public long OldUserID { get; set; }

        /// <summary>
        /// 新用户ID【必传】
        /// </summary>
        public long NewUserID { get; set; }

        /// <summary>
        /// 姓名【选填】
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称【必传】
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 卡号【选填】
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号【必传】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 变更渠道【必传】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必传】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 变更人ID【选填】
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人【选填】
        /// </summary>
        public string ChangePeople { get; set; }
    }
}
