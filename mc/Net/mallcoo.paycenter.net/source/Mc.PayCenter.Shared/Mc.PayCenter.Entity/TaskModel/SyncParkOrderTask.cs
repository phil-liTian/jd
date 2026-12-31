using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    [BsonIgnoreExtraElements]
    public class SyncParkOrderTask: TaskBase, IEntity<String>
    {
        
        [BsonId]
        public string ID { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 卖家账号
        /// </summary>
        public string SellerId { get; set; }
        /// <summary>
        /// 交易状态
        /// </summary>
        public string TradeState { get; set; }
        /// <summary>
        /// 交易完成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime TimeEnd { get; set; }
        /// <summary>
        /// 第三方交易单号
        /// </summary>
        public string TransactionId { get; set; }
        /// <summary>
        /// 购买者ID
        /// </summary>
        public string Buyer { get; set; }
        /// <summary>
        /// 商家订单号
        /// </summary>
        public string OutTradeNo { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        /// 支付账号版本号
        /// </summary>
        public int AccountVersion { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public NotifyState State { get; set; }
        /// <summary>
        /// 重试次数
        /// </summary>
        public int RetryCount { get; set; }
        /// <summary>
        /// 重试间隔
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }
        public long MallId { get; set; }
        public override string GetSerchKey()
        {
            return OutTradeNo;
        }
    }
}
