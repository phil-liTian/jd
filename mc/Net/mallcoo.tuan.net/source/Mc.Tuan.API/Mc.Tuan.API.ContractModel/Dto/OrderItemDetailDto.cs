using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Dto
{
    /// <summary>
    /// 订单详情详情传输对象
    /// </summary>
    public class OrderItemDetailDto : OrderItemDto
    {
        /// <summary>
        /// 团购大图
        /// </summary>
        public string TuanBigImage { get; set; }
        /// <summary>
        /// 团购小图
        /// </summary>
        public string TuanSmallImage { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购价
        /// </summary>
        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 团购版本
        /// </summary>
        public int TuanVersion { get; set; }
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }

        public decimal OrderTotalPrice { get; set; }

        public int OrderItemCount { get; set; }

        public int RefundOrderItemCount { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }

        /// <summary>
        /// 使用的积分
        /// </summary>
        public decimal UsedScore { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }

        /// <summary>
        /// 拼单Id
        /// </summary>
        public long GroupId { get; set; }

        public List<RefundOrderItemInfo> RefundOrderItemList { get; set; }

        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }

        /// <summary>
        /// 会员优惠价格
        /// </summary>
        public decimal MemberDiscountPrice { get; set; }
        /// <summary>
        /// 付费会员优惠价格
        /// </summary>
        public decimal PaidMemberDiscountPrice { get; set; }
    }

    public class RefundOrderItemInfo
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 订单详情现金
        /// </summary>
        public decimal ItemCash { get; set; }
        /// <summary>
        /// 订单详情积分
        /// </summary>
        public decimal ItemScore { get; set; }
    }
}
