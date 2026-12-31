using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 订单详情
    /// </summary>
    public class OrderItem : IEntity<string>, IVersionObject
    {
        /// <summary>
        ///主键
        /// </summary>
        public string ID { get; set; }

        #region 订单信息
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderId { get; set; }
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string OrderPayNumber { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 可退款时间
        /// </summary>
        public DateTime RefundAvailableTime { get; set; }
        /// <summary>
        /// 订单详情排序
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderId { get; set; }
        #endregion

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购版本
        /// </summary>
        public int TuanVersion { get; set; } = 0;
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 是否可退款
        /// </summary>
        public bool CanRefund { get; set; }
        #endregion

        #region 价格
        /// <summary>
        /// 订单详情现金
        /// </summary>
        public decimal ItemCash { get; set; }
        /// <summary>
        /// 订单详情积分
        /// </summary>
        public decimal ItemScore { get; set; }
        #endregion

        #region 买家信息
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 买家Id
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 买家名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }
        #endregion

        #region 状态
        /// <summary>
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        /// <summary>
        /// 订单退款状态
        /// </summary>
        public OrderRefundStatus RefundStatus { get; set; }
        /// <summary>
        /// 资金支付状态
        /// </summary>
        public MoneyPayStatus CashPayStatus { get; set; }
        /// <summary>
        /// 资金退款状态
        /// </summary>
        public MoneyRefundStatus CashRefundStatus { get; set; }
        /// <summary>
        /// 卡券状态
        /// </summary>
        public CouponStatus CouponStatus { get; set; }

        /// <summary>
        /// 积分使用状态
        /// </summary>
        public OrderResourceStatus  ScoreStatus { get; set; }
        #endregion

        #region 时间
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 用户取消时间
        /// </summary>
        public DateTime UserCancelTime { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 发货时间
        /// </summary>
        public DateTime DeliveryTime { get; set; }
        #endregion

        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }
        /// <summary>
        /// 数据源
        /// </summary>
        public DataSource DataSource { get; set; }

        /// <summary>
        /// 填充团购信息
        /// </summary>
        /// <param name="tuan"></param>
        public void PopulateTuanInfo(TuanOffer tuan)
        {
            TuanId = tuan.ID;
            CanRefund = tuan.CanRefund;
            TuanName = tuan.Name;
            TuanVersion = tuan.Version;
        }

        public void PopulateOrderInfo(Order order)
        {
            OrderId = order.ID;
            PayChannel = order.PayChannel;
            MallId = order.MallId;
            UserId = order.UserId;
            UserName = order.UserName;
            UserMobile = order.UserMobile;
            DataSource = order.DataSource;
            NickName = order.NickName;
            CreateTime = order.CreateTime;
            ExpireTime = order.ExpireTime;
        }

        public void GenerateId()
        {
            //if (!string.IsNullOrEmpty(ID))
            //    return;
            ID = OrderId + Sort;
        }
    }
}
