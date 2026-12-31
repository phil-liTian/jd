using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 订单查询
    /// </summary>
    public class OrderSearch
    {
        public long ShopID { get; set; }

        public long MallID { get; set; }

        public long GroupID { get; set; }

        public long ChannelID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 最低价格
        /// </summary>
        public decimal ProductLPrice { get; set; }

        /// <summary>
        /// 最高价格
        /// </summary>
        public decimal ProductHPrice { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 支付开始时间
        /// </summary>
        public DateTime? PayStartTime { get; set; }

        /// <summary>
        /// 支付结束时间
        /// </summary>
        public DateTime? PayEndTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 订单支付状态
        /// </summary>
        public OrderPayStatus? OrderPayStatus { get; set; }

        /// <summary>
        /// 内部支付方式
        /// </summary>
        public int OwnPayType { get; set; }

        /// <summary>
        /// 退款状态（1：退款中、2：已退款（部分/全部），3：非退款，4：不处于退款中且未全部退款的订单）
        /// </summary>
        public int? ReturnStatus { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 交易单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 关键字
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 核销状态 0|全部，2|已核销，1|未核销
        /// </summary>
        public int UseStatus { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 0 false 1 true
        /// </summary>
        public int IsPCL { get; set; }
        /// <summary>
        /// 是否查找集团下所有的订单 
        /// </summary>
        public bool IsGroup { get; set; }

        #region 用户预定配送时间
        /// <summary>
        /// 用户预定配送开始时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeStart { get; set; }

        /// <summary>
        /// 用户预定配送结束时间
        /// SBD:Support Booking Delivery
        /// </summary>
        public DateTime? SBDTimeEnd { get; set; }
        #endregion

        #region 收货时间
        /// <summary>
        /// 确认收货时间[开始]
        /// </summary>
        public DateTime? ReceiptTimeStart { get; set; }

        /// <summary>
        /// 确认收货时间[结束]
        /// </summary>
        public DateTime? ReceiptTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 发货方式
        /// </summary>
        public DeliverType? DeliverType { get; set; }

        /// <summary>
        /// 订单层级类别（0：全部，1：公共库商品订单，2：商场自建商品订单）
        /// </summary>
        public int OrderLevel { get; set; }

        /// <summary>
        /// 不统计的订单ID
        /// </summary>
        //public List<long> IgnourOrderIds { get; set; }

        /// <summary>
        /// 商户维度 交易分账单号
        /// </summary>
        public string TradeRebateNo { get; set; }

        /// <summary>
        /// 拼团订单号
        /// </summary>
        public string GroupOrderNo { get; set; }

        /// <summary>
        /// 拼单状态
        /// </summary>
        public GroupOrderStatus? GroupOrderStatus { get; set; }

        /// <summary>
        /// 分销订单号
        /// </summary>
        public string DisOrderNo { get; set; }

        /// <summary>
        /// 请求平台 1 电商后台 2 猫管家
        /// </summary>
        public int Platform { get; set; }

        /// <summary>
        /// 营销活动类型
        /// </summary>
        public PromotionCatetory? PromotionType { get; set; }

        /// <summary>
        /// 楼层
        /// </summary>
        public string Floor { get; set; }

        public List<long> ShopIDList { get; set; }

        public OrderSearch()
        {
            this.IsPCL = 0;
            this.PageSize = 10;
            this.Platform = 1;
            this.ShopIDList = null;
        }
    }
}
