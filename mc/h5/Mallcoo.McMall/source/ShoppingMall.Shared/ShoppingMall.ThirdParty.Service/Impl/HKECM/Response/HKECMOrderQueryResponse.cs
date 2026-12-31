using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Response
{
    /// <summary>
    /// 海库ECM发货单查询返回类
    /// </summary>
    [XmlType("response")]
    public class HKECMOrderQueryResponse : HKECMResponse
    {
        [XmlElement("deliveryOrder")]
        public DeliveryOrder DeliveryOrder { get; set; }

        /// <summary>
        /// 发货的商品信息，才会有该节点。
        /// </summary>
        [XmlArray("orderLines")]
        public List<OrderLine> OrderLines { get; set; }
    }

    public class DeliveryOrder
    {
        /// <summary>
        /// ERP出库单号/平台订单号
        /// </summary>
        [XmlElement("deliveryOrderCode")]
        public string DeliveryOrderCode { get; set; }
    }

    public class OrderLine
    {
        /// <summary>
        /// 商品编码
        /// </summary>
        [XmlElement("itemCode")]
        public string ItemCode { get; set; }
    }
}
