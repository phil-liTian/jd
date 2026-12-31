using Mc.Gift.Enum;
using Mc.Gift.MP.ContractModel.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Request
{
    public class OrderPageListRequest : BasePageRequest
    {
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
        public GiftType? GiftType { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus? SendCouponStatus { get; set; }
        /// <summary>
        /// 兑换状态
        /// </summary>
        public OrderStatus? OrderStatus { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }
        /// <summary>
        /// 扣积分状态
        /// </summary>
        public ReduceFeeStatus? ReduceFeeStatus { get; set; }
        /// <summary>
        /// 支付方式
        /// </summary>
        public GiftPayType? PayType { get; set; }
        /// <summary>
        /// 礼品分类
        /// </summary>
        public long? GiftCategoryID { get; set; }
        /// <summary>
        /// 是否客服台礼品
        /// </summary>
        public bool? IsMPGift { get; set; }
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 礼品ID
        /// </summary>
        public List<long> GiftIds { get; set; }
    }
}
