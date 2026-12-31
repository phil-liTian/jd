using Mc.Custom.Enum.Deposit;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Deposit
{
    /// <summary>
    /// 储值卡红包充值记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositRedEnvelopePay : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 红包ID
        /// </summary>
        public string RedEnvelopeID { get; set; }//  

        ///// <summary>
        ///// 支付金额
        ///// </summary>
        //public double Amount { get; set; }//  

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }//  

        /// <summary>
        /// 退款ID
        /// </summary>
        public string RefundOrderID { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }//   

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }//     


        /// <summary>
        /// 支付时间 支付中心支付成功
        /// </summary> 
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 充值订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 支付订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }//    

        /// <summary>
        /// 状态
        /// </summary>
        public DepositRedEnvelopePayStatus Status { get; set; }//    

        /// <summary>
        /// 发红包时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RedEnvelopeTime { get; set; }//     


        /// <summary>
        /// 支付渠道 支付宝|2 //微信公众平台支付|8/// 微信开放平台支付|9/// 支付宝Wap|10 /// 支付宝移动支付|88 ///支付宝Wap支付|89/// 支付宝免密|20 /// 微信免密支付|23,///微信小程序支付|25,
        /// </summary>
        public Mc.Mall.Enum.PayType PayChannel { get; set; }//      

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<DepositPayOrderRecordLog> Logs { get; set; }

    }


}
