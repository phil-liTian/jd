using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Request
{
    /// <summary>
    /// 发货单查询请求
    /// </summary>
    [XmlType("request")]
    public class HKECMOrderQueryRequest : HKECMRequest
    {
        /// <summary>
        /// 仓库编码。必须。
        /// </summary>
        [XmlElement("warehouseCode")]
        public string WarehouseCode { get; set; }

        /// <summary>
        /// 订单来源平台编码，平台海关备案编号。必须。
        /// </summary>
        [XmlElement("sourcePlatformCode")]
        public string SourcePlatformCode { get; set; }

        /// <summary>
        /// ERP出库单号/平台订单号。必须。
        /// </summary>
        [XmlElement("orderCode")]
        public string OrderCode { get; set; }
    }
}
