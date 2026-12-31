using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ShoppingMall.ThirdParty.Service.Impl.HKECM.Request
{
    /// <summary>
    /// 海库ECM创建发货单请求参数
    /// </summary>
    [XmlType("request")]
    public class HKECMOrderCreateRequest : HKECMRequest
    {
        [XmlElement("deliveryOrder")]
        public DeliveryOrder DeliveryOrder { get; set; }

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

        /// <summary>
        /// 原出库单号（ERP分配）, string (50)  如果是拼多多的订单，该字段必须传20开头的单号，非拼多多的忽略
        /// </summary>
        [XmlElement("preDeliveryOrderCode")]
        public string PreDeliveryOrderCode { get; set; }

        /// <summary>
        /// 出库单类型。JYCK=一般交易出库单, HHCK=换货出库单, BFCK=补发出库单，QTCK=其他出库单
        /// </summary>
        [XmlElement("orderType")]
        public string OrderType { get; set; }

        /// <summary>
        /// 仓库编码，统仓统配等无需ERP指定仓储编码的情况填OTHER
        /// </summary>
        [XmlElement("warehouseCode")]
        public string WarehouseCode { get; set; }

        /// <summary>
        /// 订单来源平台编码,平台海关备案编号
        /// </summary>
        [XmlElement("sourcePlatformCode")]
        public string SourcePlatformCode { get; set; }

        /// <summary>
        /// 订单来源平台名称,平台海关备案名称
        /// </summary>
        [XmlElement("sourcePlatformName")]
        public string SourcePlatformName { get; set; }

        /// <summary>
        /// 发货单创建时间, YYYY-MM-DD HH:MM:SS
        /// </summary>
        [XmlElement("createTime")]
        public string CreateTime { get; set; }

        /// <summary>
        /// 订单支付时间, YYYY-MM-DD HH:MM:SS
        /// </summary>
        [XmlElement("payTime")]
        public string PayTime { get; set; }

        /// <summary>
        /// 支付平台交易号, 淘系订单传支付宝交易号
        /// </summary>
        [XmlElement("payNo")]
        public string PayNo { get; set; }

        /// <summary>
        /// 店铺名称, string (200)
        /// </summary>
        [XmlElement("shopNick")]
        public string ShopNick { get; set; }

        /// <summary>
        /// 订单总金额 (元), 订单总金额=商品总金额+快递费用+订单税款
        /// </summary>
        [XmlElement("totalAmount")]
        public double TotalAmount { get; set; }

        /// <summary>
        /// 商品总金额 (元)，商品总金额 =实际成交单价*应发商品数量
        /// </summary>
        [XmlElement("itemAmount")]
        public double ItemAmount { get; set; }

        /// <summary>
        /// 订单折扣金额 (元) ，如果订单总金额传的是优惠后的，该字段传0；如果订单总金额传的是优惠前的，则该字段传实际优惠金额
        /// </summary>
        [XmlElement("discountAmount")]
        public double DiscountAmount { get; set; }

        /// <summary>
        /// 快递费用 (元) ，没有传0
        /// </summary>
        [XmlElement("freight")]
        public double Freight { get; set; }

        /// <summary>
        /// 收件人信息
        /// </summary>
        [XmlElement("receiverInfo")]
        public ReceiverInfo ReceiverInfo { get; set; }

        /// <summary>
        /// 申报人姓名
        /// </summary>
        [XmlElement("buyerName")]
        public string BuyerName { get; set; }

        /// <summary>
        /// 申报人证件类型， 1-身份证 2-军官证 3-护照 4-其他
        /// </summary>
        [XmlElement("buyerIdType")]
        public string BuyerIdType { get; set; }

        /// <summary>
        /// 申报人证件号码 , 前后去空格,字母大写
        /// </summary>
        [XmlElement("buyerIdNumber")]
        public string BuyerIdNumber { get; set; }

        /// <summary>
        /// 申报人电话 ，为空用收件人电话
        /// </summary>
        [XmlElement("buyerTel")]
        public string BuyerTel { get; set; }

        /// <summary>
        /// 订单税款 , 没有传0
        /// </summary>
        [XmlElement("orderTaxAmount")]
        public double OrderTaxAmount { get; set; }

        /// <summary>
        /// 支付公司编码 ,(支付宝=31222699S7，财付通=ZF14120401)
        /// </summary>
        [XmlElement("payCompanyCode")]
        public string PayCompanyCode { get; set; }
    }

    public class SenderInfo
    {
        [XmlElement("company")]
        public string Company { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
    }

    [XmlType("orderLine")]
    public class OrderLine
    {
        /// <summary>
        /// 单独行号
        /// </summary>
        [XmlElement("orderLineNo")]
        public string OrderLineNo { get; set; }

        /// <summary>
        /// 交易平台订单
        /// </summary>
        [XmlElement("sourceOrderCode")]
        public string SourceOrderCode { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        [XmlElement("itemCode")]
        public string ItemCode { get; set; }

        /// <summary>
        /// 应发商品数量
        /// </summary>
        [XmlElement("planQty")]
        public int PlanQty { get; set; }

        /// <summary>
        /// 实际成交单价（未税单价）
        /// </summary>
        [XmlElement("actualPrice")]
        public double ActualPrice { get; set; }
    }

    /// <summary>
    /// 收件人信息
    /// </summary>
    [XmlType("receiverInfo")]
    public class ReceiverInfo
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [XmlElement("name")]
        public string Name { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        [XmlElement("mobile")]
        public string Mobile { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        [XmlElement("province")]
        public string Province { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        [XmlElement("city")]
        public string City { get; set; }

        /// <summary>
        /// 区域
        /// </summary>
        [XmlElement("area")]
        public string Area { get; set; }

        /// <summary>
        /// 村镇
        /// </summary>
        [XmlElement("town")]
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        [XmlElement("detailAddress")]
        public string DetailAddress { get; set; }
    }
}
