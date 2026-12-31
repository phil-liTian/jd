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
    /// 完结分账订单状态查询
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FinishSharingOrderStatusQueryTask : TaskBase, IEntity<String>
    {
        /// <summary>
        /// 分账订单号
        /// </summary>
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 支付订单Id
        /// </summary>
        public string PayOrderId { get; set; }

        /// <summary>
        /// 交易流水号
        /// </summary>
        public string TransactionId { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 渠道分账单号
        /// </summary>
        public string SharingNo { get; set; }

        /// <summary>
        /// 下次执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextExeTime { get; set; }

        public override string GetSerchKey()
        {
            return ID;
        }
    }
}
