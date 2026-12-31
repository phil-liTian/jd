using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Tiktok
{
    /// <summary>
    /// 抖音小程序tt.createOrder所需参数，仅必须参数
    /// </summary>
    public class TiktokCreateOrderModel
    {

        public TiktokCreateOrderModel()
        {
            goodsList = new List<Goods>();
            payment=new Payment();
            callbackData = new OrderCpExtra();
        }
        /// <summary>
        /// 下单商品
        /// 注意：目前仅支持单 SPU 商品下单
        /// </summary>
        public List<Goods> goodsList { get; set; }

        /// <summary>
        /// 订单支付信息
        /// </summary>
        public Payment payment { get; set; }

        /// <summary>
        /// 订单备注
        /// </summary>
        public string note { get; set; }
        /// <summary>
        /// 透传至服务端的信息，会被JSON.stringfy处理，长度不能大于2048字节
        /// </summary>
        public OrderCpExtra callbackData { get; set; }

        /// <summary>
        /// 业务线
        /// 1：团购 
        /// 3：外卖
        /// </summary>
        public int businessLine { get; set; } = 1;

     
    }

    /// <summary>
    /// 支付信息
    /// </summary>
    public class Payment {
        /// <summary>
        /// 订单总价
        /// </summary>
        public decimal totalAmount { get; set; }
    }

    /// <summary>
    /// 商品信息
    /// </summary>
    public class Goods {

        /// <summary>
        /// 购买数量
        /// </summary>
        public int quantity { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public decimal price { get; set; }

        /// <summary>
        /// 商品名称   字段长度为 1～256 字节
        /// </summary>
        public string goodsName { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string goodsPhoto { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public string goodsId { get; set; }

        /// <summary>
        /// 商品类型
        /// 1：商品库商品
        /// 2：非商品库商品
        /// </summary>
        public int goodsType { get; set; } = 1;

    }

    /// <summary>
    /// 透传字段对象
    /// </summary>
    public class OrderCpExtra
    {
        /// <summary>
        /// 支付中心支付单号
        /// </summary>
        public string pay_order_id { get; set; }
    }
}
