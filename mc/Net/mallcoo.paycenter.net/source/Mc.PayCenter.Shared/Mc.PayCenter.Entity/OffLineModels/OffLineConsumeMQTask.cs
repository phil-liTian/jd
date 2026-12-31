using Mc.PayCenter.Entity.TaskModel;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 线下消费消息队列Task
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OffLineConsumeMQTask : TaskBase,  IAutoIncr<long>
    {
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 所属平台类型
        /// </summary>
        public int PlatformType { get; set; }
        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 渠道商场Id
        /// </summary>
        public string ChannelMallId { get; set; }
        /// <summary>
        /// 渠道用户标识（微信openId以及支付宝userId）
        /// </summary>
        public string ChannelUserId { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 渠道商户Id
        /// </summary>
        public string ChannelShopId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 交易时间
        /// </summary>
        public string TradeTime { get; set; }
        /// <summary>
        /// 消费金额（分）,以分为单位
        /// </summary>
        public long Amount { get; set; }
        /// <summary>
        /// 交易单号
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 1:正向交易，2：退货
        /// </summary>
        public int TradeType { get; set; }
        /// <summary>
        /// 用户退款金额
        /// </summary>
        public long RefundAmount { get; set; }
        /// <summary>
        /// 退款交易单号
        /// </summary>
        public string RefundTradeNo { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public string RefundTime { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }
        /// <summary>
        /// 执行间隔（秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrMsg { get; set; }
        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public override string GetSerchKey()
        {
            return TradeNo;
        }
        public void IncreCount()
        {
            Interval *= 2;
            if (Interval > 3600)
                Interval = 3600;
            NextExeTime = DateTime.Now.AddSeconds(Interval);
            RetryCount++;
        }
    }
}
