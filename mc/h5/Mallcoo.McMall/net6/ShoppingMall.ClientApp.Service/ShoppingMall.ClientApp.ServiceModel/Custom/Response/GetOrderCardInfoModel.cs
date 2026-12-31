using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 会话小卡片消息
    /// </summary>
    public class GetOrderCardInfoModel
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public string OrderTime { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public List<OrderItemDto> OrderItem { get; set; }

        public GetOrderCardInfoModel()
        {
            OrderItem = new List<OrderItemDto>();
        }

        public GetOrderCardInfoModel(string orderNo, string orderTime)
            :this()
        {
            OrderNo = orderNo;
            OrderTime = orderTime;
        }
    }

    /// <summary>
    /// 商品明细
    /// </summary>
    public class OrderItemDto
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string RelishDesc { get; set; }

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
