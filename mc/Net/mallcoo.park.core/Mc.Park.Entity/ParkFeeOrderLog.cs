
using Mc.Park.Enum;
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
    /// 订单生命周期日志
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkFeeOrderLog : IEntity<string>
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
        /// 第三方车场ID
        /// </summary>
        [Obsolete]
        public long ThirdParkID { get; set; }

        /// <summary>
        /// 第三方车场编码
        /// </summary>
        public string ThirdParkCode { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNO { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public PayOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 操作说明
        /// </summary>
        public string OperationDesc { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public ParkFeeOrderLog()
        {
            CreateTime = DateTime.Now;
        }

        public ParkFeeOrderLog(ParkFeeOrder order, string desc)
        {
            MallID = order.MallID;
            ParkID = order.ParkID;
            ThirdParkID = order.ThirdParkID;
            ThirdParkCode = order.ThirdParkCode;
            UID = order.UID;
            OrderID = order.ID;
            OrderNO = order.OrderNo;
            OrderTradeNo = order.OrderTradeNo;
            PaymentPlatformTradeNo = order.PaymentPlatformTradeNo;
            OrderStatus = order.OrderStatus;
            OperationDesc = desc;
            CreateTime = DateTime.Now;
        }

        public ParkFeeOrderLog(string orderTradeNo, string desc)
        {
            OrderTradeNo = orderTradeNo;
            OperationDesc = desc;
            CreateTime = DateTime.Now;
        }
    }
}
