using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 订单流程日志（记录订单所有的生成和处理过程）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderFlowLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID（Order.ID）
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号（用于提交订单接口未初始化id时使用）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退款单编号（OrderRefund.ID）
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 日志类别
        /// </summary>
        public FlowLogType FlowLogType { get; set; }

        /// <summary>
        /// 订单操作类别枚举
        /// </summary>
        public OrderOperateType OrderOperateType { get; set; }

        /// <summary>
        /// 调用接口返回信息
        /// </summary>
        public string ResponseMsg { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperateID { get; set; }

        /// <summary>
        /// 操作人名称
        /// </summary>
        public string OperateName { get; set; }

        /// <summary>
        /// 初始化参数值
        /// </summary>
        public OrderFlowLog()
        {
            OperateTime = DateTime.Now;
        }
    }
}
