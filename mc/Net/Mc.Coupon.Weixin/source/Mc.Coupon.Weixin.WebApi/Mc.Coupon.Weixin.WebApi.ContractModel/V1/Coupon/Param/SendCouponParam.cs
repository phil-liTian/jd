using Mc.Coupon.Weixin.Enum.ConponCenter;
using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 多券领取接口[参数]
    /// </summary>
    public class SendCouponParam : BaseParam
    {
        /// <summary>
        /// 用户信息集合【必填】
        /// </summary>
        public List<SendCouponUserInfo> UserList { get; set; }

        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 领取平台类型【必填】
        /// </summary>
        public CouponChangePlatformV2 ChangePlatform { get; set; }

        /// <summary>
        /// 操作渠道【必填】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 发券人ID【选填】
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 发券人【选填】
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 领取状态【必填】
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        #region 发券方信息（主动发券）
        /// <summary>
        /// 发券商户ID（主动发券请务必照实填写（没有为0），用户手动领取请无视）
        /// 猫管家发券、后台发券、盒子发券、……
        /// </summary>
        public long SendShopID { get; set; }

        /// <summary>
        /// 发券方（主动发券请务必照实填写，用户手动领取请无视）
        /// 猫管家发券、后台发券、盒子发券
        /// </summary>
        public OperationMethod SendType { get; set; }
        #endregion

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public SendCouponParam()
        {
            UserList = new List<SendCouponUserInfo>();
            ReceiveState = ReceiveState.Receive;
            SendShopID = 0;
            SendType = OperationMethod.None;
        }
    }
}