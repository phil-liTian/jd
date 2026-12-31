using Mc.Mall.Enum;
using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.ClientApp.API.ContractModel
{
    /// <summary>
    /// 支付签名请求
    /// </summary>
    public class PaySignRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 用户票据
        /// </summary>
        public string _token { get; set; }
        /// <summary>
        /// 支付单号
        /// </summary>
        public string Id { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 微信openId
        /// </summary>
        public string OpenId { get; set; }
        /// <summary>
        /// 支付回跳地址
        /// </summary>
        public string ResultUrl { get; set; }
        /// <summary>
        /// 微信小程序code
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 已经配置在后台的小程序的appid
        /// </summary>
        public string LiteAppId { get; set; }

        /// <summary>
        /// 选中的分期数
        /// </summary>
        public int PlanSelect { get; set; }

        /// <summary>
        /// 分账渠道（目前仅用于判断是否通联支付分账）
        /// </summary>
        public PayChannel SharingChannel { get; set; } = PayChannel.None;

    }
}
