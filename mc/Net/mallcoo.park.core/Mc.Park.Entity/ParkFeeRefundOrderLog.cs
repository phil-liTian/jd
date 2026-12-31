using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 车费退款单日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ParkFeeRefundOrderLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ThirdParkCode { get; set; }

        /// <summary>
        /// 退款订单ID
        /// </summary>
        public long RefundOrderID { get; set; }

        /// <summary>
        /// 退款订单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string RefundOrderTradeNo { get; set; }

        /// <summary>
        /// 车场订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 操作说明
        /// </summary>
        public string OperationDesc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        public ParkFeeRefundOrderLog()
        {
            CreateTime = DateTime.Now;
        }

        public ParkFeeRefundOrderLog(ParkFeeRefundOrder order, string desc)
        {
            MallID = order.MallID;
            ParkID = order.ParkID;
            ThirdParkCode = order.ThirdParkCode;
            RefundOrderID = order.ID;
            RefundOrderNo = order.RefundOrderNo;
            RefundOrderTradeNo = order.RefundOrderTradeNo;
            OrderID = order.OrderID;
            OrderTradeNo = order.OrderTradeNo;
            OperationDesc = desc;
            CreateTime = DateTime.Now;
        }

        public ParkFeeRefundOrderLog(string orderTradeNo, string desc)
        {
            RefundOrderTradeNo = orderTradeNo;
            OperationDesc = desc;
            CreateTime = DateTime.Now;
        }
    }
}
