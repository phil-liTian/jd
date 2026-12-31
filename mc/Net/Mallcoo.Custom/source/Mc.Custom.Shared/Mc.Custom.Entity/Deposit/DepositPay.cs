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
    [Serializable]
    [BsonIgnoreExtraElements]
    public class DepositPay : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UID { get; set; }
        /// <summary>
        /// 推荐人编号
        /// </summary>
        public string RecommenderNo { get; set; }//
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }//  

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
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }//   

        /// <summary>
        /// 储值卡卡号
        /// </summary>
        //public string DepositNo { get; set; }//    

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }//     

        /// <summary>
        /// 充值时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }//     

        /// <summary>
        /// 支付时间
        /// </summary> 
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PaymentTime { get; set; }

        /// <summary>
        /// 充值订单创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }

        /// <summary>
        /// 充值订单更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }//    

        /// <summary>
        /// 储值卡余额
        /// </summary>
        public double Balance { get; set; }//    

        /// <summary>
        /// 状态
        /// </summary>
        public DepositPayStatus Status { get; set; }//    

        /// <summary>
        /// 充值方式
        /// </summary>
        public DepositPayType PayType { get; set; }//    

        /// <summary>
        /// 支付渠道
        /// </summary>
        //public DepositPayChannel PayChannel { get; set; }//  

        /// <summary>
        /// 支付渠道 支付宝|2 //微信公众平台支付|8/// 微信开放平台支付|9/// 支付宝Wap|10 /// 支付宝移动支付|88 ///支付宝Wap支付|89/// 支付宝免密|20 /// 微信免密支付|23,///微信小程序支付|25,
        /// </summary>
        public Mc.Mall.Enum.PayType PayChannel { get; set; }//      

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<DepositPayOrderRecordLog> Logs { get; set; }

    }

    public class DepositPayOrderRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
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
