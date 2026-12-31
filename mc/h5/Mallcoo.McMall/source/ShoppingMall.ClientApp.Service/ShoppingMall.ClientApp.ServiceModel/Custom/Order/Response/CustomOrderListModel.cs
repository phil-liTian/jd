using Mallcoo.Lib.Enum;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Order
{
    /// <summary>
    /// RequestModelRequestModel
    /// </summary>
    public class CustomOrderListModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单流水号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 原订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 分销单号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 订单状态名称
        /// </summary>
        public string OrderStatusName { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 支付剩余时间
        /// </summary>
        public DateTime? PayRemainTime { get; set; }

        /// <summary>
        /// 确认收货剩余时间
        /// </summary>
        public DateTime? ReceiptRemainTime { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 服务器时间
        /// </summary>
        public DateTime ServerTime { get; set; }

        /// <summary>
        /// 订单明细集合
        /// </summary>
        public List<CustomOrderDetailListModel> OrderDetailList { get; set; }

        #region 可操作能力
        /// <summary>
        /// 订单可操作能力
        /// </summary>
        public OrderCanModel OrderCan { get; set; }
        #endregion

        /// <summary>
        ///商品ID 查看评论使用
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 批量定制单ID
        /// </summary>
        public long BCOrderID { get; set; }

        /// <summary>
        /// 批量定制单No
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 是否展示定制信息
        /// </summary>
        public bool ShowCustom { get; set; }
    }

    /// <summary>
    /// 定制订单列表 订单详情Model
    /// </summary>
    public class CustomOrderDetailListModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }


        /// <summary>
        /// 属性值Ids | 2,3
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 属性值名称 | 红色,170
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 属性1名称
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性2名称
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 数量 Quantity 
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品实际售卖单价
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 明细状态
        /// </summary>
        public COrderDetailStatus COrderDetailStatus { get; set; }

        /// <summary>
        /// 该商品对应的默认封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WinesLabelName { get; set; }



    }

}
