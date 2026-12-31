using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 退款单基础字段
    /// </summary>
    public  class BaseRefundOrderModel
    {
        /// <summary>
        /// 退单id
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 退款数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public RefundOrderStatus Status { get; set; }

        /// <summary>
        /// 退款类型
        /// </summary>
        public RefundOrderType RefundOrderType { get; set; }
    }
    /// <summary>
    /// 退款单列表
    /// </summary>
    public class RefundOrderListModel : BaseRefundOrderModel
    {
        /// <summary>
        /// 退还积分
        /// </summary>
        public double RefundBonus { get; set; }

        /// <summary>
        /// 退还金额
        /// </summary>
        public double RefundAmount { get; set; }
    }

    /// <summary>
    /// 退款单详情
    /// </summary>
    public class RefundOrderModel : RefundOrderListModel
    {

        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType GiftPayType { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 礼品名称
        /// </summary>
        public string GiftName { get; set; }
        /// <summary>
        /// 兑换编号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        ///申请时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 最后更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 退款说明
        /// </summary>
        public string RefundReason { get; set; }
        /// <summary>
        /// 驳回原因
        /// </summary>
        public string RejectReason { get; set; }
    }
}
