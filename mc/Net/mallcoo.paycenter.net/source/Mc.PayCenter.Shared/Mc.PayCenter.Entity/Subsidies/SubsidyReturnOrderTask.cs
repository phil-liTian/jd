using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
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
    /// 补差回退
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SubsidyReturnOrderTask : TaskBase, IEntity<string>
    {
        /// <summary>
        /// 补差回退订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 微信退款单号，当金额小于补差金额的时候，进行退款需要传入微信的退款单号，目前这个字段不需要
        /// </summary>
        public string RefundTransaction { get; set; }

        /// <summary>
        /// 支付的流水号
        /// </summary>
        public string Transaction { get; set; }

        /// <summary>
        /// 原支付的商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderId { get; set; }

        /// <summary>
        /// 商场
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 补差回退金额
        /// </summary>
        public long Amount { get; set; }

        /// <summary>
        /// 回退描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public long RetryCount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSerchKey()
        {
            return ID.ToString();
        }
    }
}
