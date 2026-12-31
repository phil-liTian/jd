using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券领取撤销 入参
    /// </summary>
    public class CancelByBusinessIDParam : BaseParam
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
        /// 事务ID【必填】
        /// </summary>
        public string BussinessID { get; set; }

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

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，则有一张券撤销失败则全部券都将撤销失败）【必填】
        /// 默认是：true
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public CancelByBusinessIDParam()
        {
            IsAllSuccess = true;
        }
    }
}
