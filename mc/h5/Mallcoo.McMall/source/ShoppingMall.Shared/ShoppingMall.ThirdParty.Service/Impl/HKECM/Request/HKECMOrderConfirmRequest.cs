using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Request
{
    /// <summary>
    /// 海库ECM发货单确认请求参数
    /// </summary>
    [XmlType("request")]
    public class HKECMOrderConfirmRequest : HKECMRequest
    {
        [XmlElement("deliveryOrder")]
        public DeliverOrder DeliveryOrder { get; set; }
    }

    public class DeliverOrder
    {
        /// <summary>
        /// ERP出库单号/平台订单号
        /// </summary>
        [XmlElement("deliveryOrderCode")]
        public string DeliveryOrderCode { get; set; }

        /// <summary>
        /// 仓储系统出库编号
        /// </summary>
        [XmlElement("deliveryOrderId")]
        public string DeliveryOrderId { get; set; }

        /// <summary>
        /// 仓库编码
        /// </summary>
        [XmlElement("warehouseCode")]
        public string WarehouseCode { get; set; }

        /// <summary>
        /// 出库单类型，JYCK=一般交易出库,HHCK=换货出库,BFCK=补发出库，QTCK=其他出库单
        /// </summary>
        [XmlElement("orderType")]
        public string OrderType { get; set; }

        /// <summary>
        /// 出库单状态( DELIVERED-发货完成) ,(只传英文编码) 
        /// </summary>
        [XmlElement("status")]
        public string Status { get; set; }

        /// <summary>
        /// 外部业务编码, 消息ID, 用于去重, ISV对于同一请求，分配一个唯一性的编码。用来保证因为网络等原因导致重复传输，请求不会被重复处理，条件为一单需要多次确认时
        /// </summary>
        [XmlElement("outBizCode")]
        public string OutBizCode { get; set; }

        /// <summary>
        /// 支持出库单多次发货, int多次发货后确认时 0 表示发货单最终状态确认1 表示发货单中间状态确认；
        /// </summary>
        [XmlElement("confirmType")]
        public int ConfirmType { get; set; }

        /// <summary>
        /// 订单完成时间 , YYYY-MM-DD HH:MM:SS
        /// </summary>
        [XmlElement("orderConfirmTime")]
        public string OrderConfirmTime { get; set; }

        /// <summary>
        /// 当前状态操作员编码
        /// </summary>
        [XmlElement("operatorCode")]
        public string OperatorCode { get; set; }

        /// <summary>
        /// 当前状态操作员姓名
        /// </summary>
        [XmlElement("operatorName")]
        public string OperatorName { get; set; }

        /// <summary>
        /// 当前状态操作时间, YYYY-MM-DD
        /// </summary>
        [XmlElement("operateTime")]
        public string OperateTime { get; set; }

        /// <summary>
        /// 仓储费用
        /// </summary>
        [XmlElement("storageFee")]
        public double StorageFee { get; set; }

        /// <summary>
        /// 物流公司编码, string (50)  , 必填, SF=顺丰、EMS=标准快递、EYB=经济快件、ZJS=宅急送、YTO=圆通  、ZTO=中通 (ZTO) 、HTKY=百世汇通、UC=优速、STO=申通
        /// 、TTKDEX=天天快递  、QFKD=全峰、FAST=快捷、POSTB=邮政小包  、GTO=国通、YUNDA=韵达、JD=京东配送、DD=当当宅配、AMAZON=亚马逊物流、OTHER=其他， (只传英文编码)
        /// </summary>
        [XmlElement("logisticsCode")]
        public string LogisticsCode { get; set; }

        /// <summary>
        /// 物流公司名称
        /// </summary>
        [XmlElement("logisticsName")]
        public string LogisticsName { get; set; }

        /// <summary>
        /// 运单号
        /// </summary>
        [XmlElement("expressCode")]
        public string ExpressCode { get; set; }
    }
}
