using System;
using Mc.PayCenter.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.Logs
{
    /// <summary>
    /// 支付单日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderLog:IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OrderTime { get; set; }
        /// <summary>
        /// 订单事件
        /// </summary>
        public OrderEvent OrderEvent { get; set; }
        /// <summary>
        /// 流程类型
        /// </summary>
        public OrderFlowType FlowType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 日志记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LogTime { get; set; }
        ///// <summary>
        ///// 根据事件类型生成备注
        ///// </summary>
        ///// <returns></returns>
        //public string GetRemark()
        //{
        //    switch (OrderEvent)
        //    {
        //        case OrderEvent.Refund:
        //            return "发起退款申请"
        //    }
        //}
    }
}
