using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.TaskModel
{
    public class ManualRefundTask: TaskBase, IEntity<String>
    {
        /// <summary>
        /// 退款单号 主键
        /// </summary>
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 退款金额
        /// </summary>
        public decimal RefundAmount { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 通知状态 待通知或通知成功
        /// </summary>
        public NotifyState State { get; set; }
        /// <summary>
        /// 下次通知时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime NextNotifyTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        public override string GetSerchKey()
        {
            return OrderNo;
        }
    }
}
