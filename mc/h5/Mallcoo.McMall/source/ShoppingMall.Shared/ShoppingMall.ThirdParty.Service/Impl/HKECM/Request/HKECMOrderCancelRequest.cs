using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Request
{
    /// <summary>
    /// 海库ECM发货单取消请求参数
    /// </summary>
    [XmlType("request")]
    public class HKECMOrderCancelRequest : HKECMRequest
    {
        /// <summary>
        /// 仓库编码, string (50)，必填 ，统仓统配等无需ERP指定仓储编码的情况填OTHER
        /// </summary>
        [XmlElement("warehouseCode")]
        public string WarehouseCode { get; set; }

        /// <summary>
        /// ERP出库单号/平台订单号, string (50) ，必填
        /// </summary>
        [XmlElement("orderCode")]
        public string OrderCode { get; set; }

        /// <summary>
        /// 单据类型，必填,  JYCK= 一般交易出库单，HHCK= 换货出库 ，BFCK= 补发出库 PTCK=普通出库单，DBCK=调拨出库 ，B2BRK=B2B入库，B2BCK=B2B出库，QTCK=其他出库
        /// ， SCRK=生产入库，LYRK=领用入库，CCRK=残次品入库，CGRK=采购入库 ，DBRK= 调拨入库 ，QTRK= 其他入库 ，XTRK= 销退入库，THRK=退货入库，HHRK= 换货入库 
        /// ，CNJG= 仓内加工单 ，CGTH=采购退货出库单
        /// </summary>
        [XmlElement("orderType")]
        public string OrderType { get; set; }

        /// <summary>
        /// 取消原因, string (500)
        /// </summary>
        [XmlElement("cancelReason")]
        public string CancelReason { get; set; }
    }
}
