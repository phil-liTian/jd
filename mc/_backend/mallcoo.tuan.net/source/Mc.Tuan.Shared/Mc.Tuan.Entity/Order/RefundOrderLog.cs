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
    /// 订单退款日志
    /// </summary>
    public class RefundOrderLog : IEntity<string>
    {

        public RefundOrderLog() { }

        public RefundOrderLog(RefundOrder refundOrder)
        {
            RefundOrderId = refundOrder.ID;
            Version = refundOrder.Version + 1;
            GenerateId();
            CreateTime = DateTime.Now;
        }
        public string ID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderId { get; set; }
        /// <summary>
        /// 修改前订单退款状态
        /// </summary>
        public OrderRefundStatus OldOrderRefundStatus { get; set; }
        /// <summary>
        /// 修改后订单退款状态
        /// </summary>
        public OrderRefundStatus NewOrderRefundStatus { get; set; }
        /// <summary>
        /// 修改前订单内部退款状态
        /// </summary>
        public OrderInternalRefundStatus OldOrderInternalRefundStatus { get; set; }
        /// <summary>
        /// 修改后订单内部退款状态
        /// </summary>
        public OrderInternalRefundStatus NewOrderInternalRefundStatus { get; set; }
        /// <summary>
        /// 修改前资金退款状态
        /// </summary>
        public MoneyRefundStatus OldCashRefundStatus { get; set; }
        /// <summary>
        /// 修改后资金退款状态
        /// </summary>
        public MoneyRefundStatus NewCashRefundStatus { get; set; }

        /// <summary>
        /// 修改后积分退还状态
        /// </summary>
        public OrderResourceStatus NewScoreRefundStatus { get; set; }
        /// <summary>
        /// 修改前积分退还状态
        /// </summary>
        public OrderResourceStatus OldScoreRefundStatus { get; set; }
        
        


        /// <summary>
        /// 其他内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        public DateTime CreateTime;

        public void GenerateId()
        {
            if (!string.IsNullOrEmpty(ID))
                return;
            if (Version == 0)
                throw new ArgumentNullException("Version");
            if (string.IsNullOrEmpty(RefundOrderId))
                throw new ArgumentNullException("RefundOrderId");
            ID = string.Format("{0}_{1}", RefundOrderId, Version);
        }
    }
}
