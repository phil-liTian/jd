using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券领取撤销（券作废） 接口入参
    /// </summary>
    public class CancelByVCodesParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【选填（填则查询此用户下的，不填则不分用户）】
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 券码集合【必填】
        /// </summary>
        public List<string> VCodes { get; set; }

        /// <summary>
        /// 变更渠道【必填】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID【必填】
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人【必填】
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台【必填】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }
    }
}
