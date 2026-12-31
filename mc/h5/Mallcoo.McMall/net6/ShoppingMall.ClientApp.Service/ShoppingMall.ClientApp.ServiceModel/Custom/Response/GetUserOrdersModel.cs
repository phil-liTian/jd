using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 根据获取用户订单（智齿客服）
    /// </summary>
    public class GetUserOrdersModel
    {

        /// <summary>
        /// 订单ID(定制单ID)
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单优惠总额
        /// </summary>
        public decimal Promotion { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public List<UserOrderItem> OrderItem { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public LogisticsInfo Logistics { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        public GetUserOrdersModel()
        {
            OrderItem = new List<UserOrderItem>();
            Logistics = new LogisticsInfo();
        }
    }

    /// <summary>
    /// 订单Item 
    /// </summary>
    public class UserOrderItem
    {

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品总数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 单价（商品原单价）
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 总价
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string RelishDesc { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WinesLabelName { get; set; }
    }


    /// <summary>
    /// 物流信息
    /// </summary>
    public class LogisticsInfo
    {

        /// <summary>
        /// 是否展示物流
        /// </summary>
        public bool ShowLogistics { get; set; }

        /// <summary>
        /// 发货人地址
        /// </summary>
        public string SendAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 物流状态
        /// </summary>
        public string ExpressStatus { get; set; }
    }
}
