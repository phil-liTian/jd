using Mc.Custom.Enum.SVC;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.SVC
{
    /// <summary>
    /// 储值卡订单
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class SvcOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 储值卡订单ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        #region 会员信息
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>

        public string  CardID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>

        public string  CardNo { get; set; }
        #endregion

        #region 订单信息
        /// <summary>
        /// 订单名
        /// </summary>
        public string OrderName { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付平台交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 支付中心订单ID
        /// </summary>
        public string PayOrderID { get; set; }

        /// <summary>
        /// 支付中心退款订单ID
        /// </summary>
        public string RefundOrderID { get; set; }

        /// <summary>
        /// 订单来源
        /// </summary>
        public DataSource OrderSource { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int BuyCount { get; set; }

        /// <summary>
        /// 总价
        /// </summary>
        public double TotalMoney { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// </summary>
        public PayOrderStatus OrderStatus { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        #endregion

        #region 储值卡充值状态
        /// <summary>
        /// 储值卡充值状态
        /// </summary>
        public RechargeStatus RechargeStatus { get; set; }

        /// <summary>
        /// 储值卡充值备注
        /// </summary>
        public string RechargeRemark { get; set; }
        #endregion

        public SvcOrder()
        {
            OrderStatus = PayOrderStatus.WaitPay;
            CreateTime = DateTime.Now;
            OrderSource = DataSource.Web;
            RechargeStatus = RechargeStatus.WaitRecharge;
        }
    }
}
