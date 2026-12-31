using System;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 支付宝用户取消授权通知
    /// </summary>
    public class AlipayUserAuthCancelNotifyRequest : RequestModel
    {
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场支付宝应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 支付宝通知ID
        /// </summary>
        public string NotifyID { get; set; }

        /// <summary>
        /// 支付宝通知时间
        /// </summary>
        public DateTime NotifyTime { get; set; }

        /// <summary>
        /// 支付宝用户取消授权时间
        /// </summary>
        public DateTime CancelTime { get; set; }
    }
}