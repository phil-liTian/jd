using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 退款单
    /// </summary>
    public class RefundOrder : IEntity<string>, ICloneable, IVersionObject
    {
        /// <summary>
        /// 退款单Id(退款单号)
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 订单号(支付单号)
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
        /// 第三方退款单号/支付中心退款单号
        /// </summary>
        public string RefundNumber { get; set; }
        /// <summary>
        /// 退款现金
        /// </summary>
        public decimal Cash { get; set; }
        /// <summary>
        /// 退回积分
        /// </summary>
        public decimal Score { get; set; }
        /// <summary>
        /// 退款类型
        /// </summary>
        public OrderRefundType RefundType { get; set; }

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
        /// 买家手机
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 买家昵称
        /// </summary>
        public string NickName { get; set; }
        #endregion

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名字
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }
        #endregion

        /// <summary>
        /// 退款目标
        /// </summary>
        public OrderRefundTarget RefundTarget { get; set; }
        /// <summary>
        /// 订单退款状态
        /// </summary>
        public OrderRefundStatus RefundStatus { get; set; }
        /// <summary>
        /// 订单内部退款状态
        /// </summary>
        public OrderInternalRefundStatus InternalRefundStatus { get; set; }
        /// <summary>
        /// 资金退款状态
        /// </summary>
        public MoneyRefundStatus CashRefundStatus { get; set; }
        /// <summary>
        /// 积分退还状态
        /// </summary>
        public OrderResourceStatus ScoreRefundStatus { get; set; }
        /// <summary>
        /// 审核用户
        /// </summary>
        public string AuditUser { get; set; }
        /// <summary>
        /// 审核备注
        /// </summary>
        public string AuditRemark { get; set; }
        /// <summary>
        /// 审核时间/退款提交时间
        /// </summary>
        public DateTime AuditTime { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 退款原因
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 退款时间
        /// </summary>
        public DateTime RefundTime { get; set; }
        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 用户取消时间
        /// </summary>
        public DateTime UserCancelTime { get; set; }
        /// <summary>
        /// 退款流程
        /// </summary>
        public OrderRefundFlow RefundFlow { get; set; }
        /// <summary>
        /// 手动退款时间
        /// </summary>
        public DateTime ManualRefundTime { get; set; }
        /// <summary>
        /// 退款备注
        /// </summary>
        public string RefundRemark { get; set; }
        /// <summary>
        /// 手动退款渠道
        /// </summary>
        public string ManualRefundChannel { get; set; }
        /// <summary>
        /// 审核用户Id
        /// </summary>
        public long AuditUserId { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        public void PopulateOrderInfo(Order order)
        {
            if (order == null)
                return;
            OrderId = order.ID;
            PayChannel = order.PayChannel;
            OrderPayNumber = order.PayNumber;
            MallId = order.MallId;
            UserId = order.UserId;
            UserName = order.UserName;
            NickName = order.NickName;
            UserMobile = order.UserMobile;
            TuanId = order.TuanId;
            TuanName = order.TuanName;
            TuanType = order.TuanType;

            //if (order.PayCash > 0)
            //{
            //    RefundFlow = order.PayOrderCreated ? OrderRefundFlow.PayCenter : OrderRefundFlow.TuanManual;
            //}
            //else
            //{
            //    RefundFlow = OrderRefundFlow.FullScore;
            //}
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }
    }
}
