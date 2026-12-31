using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JCQ
{
    public class CT_Order_StockOut_Body
    {
        /// <summary>
        /// 京东订单号
        /// </summary>
        public long orderId { get; set; }

        /// <summary>
        /// 直接父单号，没拆单值为0；如，订单A拆成B和C，订单B再拆成D和E， 订单E的订单创建消息为：dParentOrderId的值为B，rootOrderId的值为A；
        /// </summary>
        public long dParentOrderId { get; set; }

        /// <summary>
        /// 顶级父单号，没拆单值为0 [TODO: 这种情况很少见，本次暂不处理]
        /// </summary>
        public long rootOrderId { get; set; }
        /// <summary>
        /// 渠道订单号
        /// </summary>
        public string channelOrderId { get; set; }

        /// <summary>
        /// 包裹信息
        /// </summary>
        public List<CT_Order_Package> packages { get; set; }

    }

    /// <summary>
    /// 包裹信息
    /// </summary>
    public class CT_Order_Package
    {
        /// <summary>
        /// 订单出库时间
        /// </summary>
        public string outboundTime { get; set; }

        /// <summary>
        /// 物流公司编码
        /// </summary>
        public string logisticsCode { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        public string waybillCode { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string logisticsName { get; set; }

        /// <summary>
        /// 商品详情
        /// </summary>
        public List<CT_Order_Sku> skuList { get; set; }
    }
}
