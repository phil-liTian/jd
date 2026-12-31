using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.PayCenter
{
    /// <summary>
    /// 
    /// </summary>
    public class MQOfflineConsumeNotifyRequest : MQ.MQBaseRequest<MQOfflineConsumeNotifyModel>, ISearchKey
    {
        public override string GetSearchKey()
        {
            return $"mid:{Data.MallId},uid:{Data.UserId}";
        }
    }
    /// <summary>
    /// 
    /// </summary>
    public class MQOfflineConsumeNotifyModel : IMQMessageModel
    { 
    
        /// <summary>
        /// 猫酷商场ID
        /// </summary>
       public long MallId { get; set; }
        /// <summary>
        /// 用户id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 线下平台类型  1：支付宝，2：微信，3：云闪付
        /// </summary>
        public int PlatformType { get; set; }
        /// <summary>
        /// 线下支付渠道枚举1：口碑，2：微信商圈，3：支付宝，4：云闪付       口碑和支付宝都属于支付宝平台下的消费
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 渠道商场Id，微信和云闪付 为小程序appId
        /// </summary>
        public string ChannelMallId { get; set; }
        /// <summary>
        /// 道用户标识（微信openId以及支付宝userId和云闪付）
        /// </summary>
        public string ChannelUserId { get; set; }
        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelShopId { get; set; }

        /// <summary>
        /// 猫酷商户Id
        /// </summary>
        public long?  ShopId { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime? TradeTime { get; set; }
        /// <summary>
        /// 消费金额（分）,以分为单位，long类型
        /// </summary>
        public long? Amount { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 1:交易，2：退货
        /// </summary>
        public int TradeType { get; set; }
        /// <summary>
        /// 用户退款金额,以分为单位，long类型
        /// </summary>
        public long? RefundAmount { get; set; }
        /// <summary>
        /// 退款交易单号
        /// </summary>
        public string RefundTradeNo { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime? RefundTime { get; set; }
        /// <summary>
        /// 获取商场ID
        /// </summary>
        /// <returns></returns>
        public long GetMallID()
        {
            return MallId;
        }
        /// <summary>
        /// 获取用户ID
        /// </summary>
        /// <returns></returns>
        public long GetUID()
        {
            return UserId;
        }
    }
}
