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
    /// 订单
    /// </summary>
    public class Order : IEntity<string>, IVersionObject
    {
        /// <summary>
        /// 订单号(支付单号)
        /// </summary>
        public string ID { get; set; }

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
        /// 买家真实姓名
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

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }
        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        /// <summary>
        /// 市场价
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 团购类型
        /// </summary>
        public TuanType TuanType { get; set; }
        /// <summary>
        /// 团购大图
        /// </summary>
        public string TuanBigImage { get; set; }
        /// <summary>
        /// 团购小图
        /// </summary>
        public string TuanSmallImage { get; set; }
        /// <summary>
        /// 团购限购数量
        /// </summary>
        public int TuanBuyLimit { get; set; }
        /// <summary>
        /// 团购版本
        /// </summary>
        public int TuanVersion { get; set; }

        /// <summary>
        /// 拼单Id
        /// </summary>
        public long GroupId { get; set; }
        #endregion

        #region 时间
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建时间戳
        /// </summary>
        public long CreateTimestamp { get; set; }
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
        /// 订单状态
        /// </summary>
        public OrderStatus OrderStatus { get; set; }
        /// <summary>
        /// 系统退款状态
        /// </summary>
        public OrderRefundStatus SystemRefundStatus { get; set; }
        /// <summary>
        /// 系统退款单号
        /// </summary>
        public string SystemRefundOrderId { get; set; }

        /// <summary>
        /// 资金支付状态
        /// </summary>
        public MoneyPayStatus CashPayStatus { get; set; }

        /// <summary>
        ///拼单状态
        /// </summary>
        public GroupStatus GroupStatus { get; set; }

        /// <summary>
        /// 购买商品数量
        /// </summary>
        public int BuyCount { get; set; }
        /// <summary>
        /// 退款商品数量
        /// </summary>
        public int ReturnCount { get; set; }

        #region 价格
        /// <summary>
        /// 团购价（单价）
        /// </summary>
        public decimal TuanPrice { get; set; }
        /// <summary>
        /// 总价
        /// </summary>
        public decimal TotalPrice { get; set; }
        /// <summary>
        /// 支付现金
        /// </summary>
        public decimal PayCash { get; set; }
        /// <summary>
        /// 券抵扣金额
        /// </summary>
        public decimal CouponPrice { get; set; }
        /// <summary>
        /// 积分抵扣金额
        /// </summary>
        public decimal ScorePrice { get; set; }
        /// <summary>
        /// 积分单价
        /// </summary>
        public decimal ScoreUnitPrice { get; set; }
        /// <summary>
        /// 拼团价
        /// </summary>
        public decimal GroupPrice { get; set; }
        /// <summary>
        /// 拼主价
        /// </summary>
        public decimal GroupMasterPrice { get; set; }

        #endregion

        #region 使用卡券信息
        /// <summary>
        /// 使用的券Id
        /// </summary>
        public long UsedCouponId { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public OrderResourceStatus CouponStatus { get; set; }
        #endregion

        #region 使用积分信息
        /// <summary>
        /// 积分预约Id
        /// </summary>
        public string ScoreBookId { get; set; }
        /// <summary>
        /// 使用的积分
        /// </summary>
        public long UsedScore { get; set; }
        /// <summary>
        /// 积分状态
        /// </summary>
        public OrderResourceStatus ScoreStatus { get; set; }
        #endregion

        #region 支付信息
        /// <summary>
        /// 第三方支付单号
        /// </summary>
        public string PayNumber { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int PayChannel { get; set; }
        /// <summary>
        /// 可退款时间
        /// </summary>
        public DateTime RefundAvailableTime { get; set; }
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
        /// 支付中心支付单是否已创建
        /// </summary>
        public bool PayOrderCreated { get; set; }

        /// <summary>
        /// 活动Id
        /// </summary>
        public long ActivityId { get; set; }
        /// <summary>
        /// 发券状态
        /// </summary>
        public SendCouponStatus SendCouponStatus { get; set; }
        /// <summary>
        /// 营销活动信息
        /// </summary>
        public string ActivityInfo { get; set; }
        /// <summary>
        /// 下单IP
        /// </summary>
        public string OrderIp { get; set; } = "";
        /// <summary>
        /// 填充团购信息
        /// </summary>
        /// <param name="tuan"></param>
        public void PopulateTuanInfo(TuanOffer tuan)
        {
            TuanId = tuan.ID;
            TuanName = tuan.Name;
            TuanType = tuan.Type;
            TuanBigImage = tuan.BigImage;
            TuanSmallImage = tuan.SmallImage;
            TuanPrice = tuan.Price;
            MarketPrice = tuan.MarketPrice;
            TuanBuyLimit = tuan.BuyLimit;
            TuanVersion = tuan.Version;
            GroupPrice = tuan.GroupPrice;
            ActivityInfo = "";
        }
    }
}
