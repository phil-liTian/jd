using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models
{
    /// <summary>
    /// 订单查询
    /// </summary>
    public class OrderSearchModel:PageSearchModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long? GID { get; set; }
        #region 创建时间
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        #endregion
        /// <summary>
        /// 库存来源
        /// </summary>
        public GiftType? giftType { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus? sendCouponStatus { get; set; }
        /// <summary>
        /// 兑换状态
        /// </summary>
        public OrderStatus? orderStatus { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string  keyword { get; set; }
        /// <summary>
        /// 扣积分状态
        /// </summary>
        public ReduceFeeStatus? reduceFeeStatus { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType? payType { get; set; }
        /// <summary>
        /// 礼品分类
        /// </summary>
        public long? GiftCategoryID { get; set; }
        /// <summary>
        /// 是否客服台礼品
        /// </summary>
        public bool? IsMPGift { get; set; }

        #region 排序字段
        /// <summary>
        /// 排序字段
        /// </summary>
        public string sortBy { get; set; }
        /// <summary>
        /// 排序方式
        /// </summary>
        public string sortDirection { get; set; }
        #endregion
    }
}