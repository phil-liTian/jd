using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;
using System;
using Repository.IEntity;
using System.Collections.Generic;

namespace Mc.Custom.Entity.AuctionPayment
{


    /// <summary>
    /// 排名支付订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AuctionPaymentOrder : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户id
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }//  

        /// <summary>
        /// 第三方订单编号
        /// </summary>
        public string ExOrderNo { get; set; }//  

        /// <summary>
        /// 项目id
        /// </summary>
        public string AID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 订单标题
        /// </summary>
        public string OrderDes { get; set; }

        /// <summary>
        /// 退款ID
        /// </summary>
        public string refundOrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付渠道  1微信公众号支付 /// 2支付宝收银台支付 /// 3微信APP支付 /// 4支付宝APP支付 ///
        /// </summary>   
        public int PayChannel { get; set; }

        /// <summary>
        ///  支付状态 
        /// </summary>
        public int PayOrderState { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        //public List<AuctionPayOrderRecordLog> Logs { get; set; }
    }


    public class AuctionPayOrderRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
    }

}
