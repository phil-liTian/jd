using ShoppingMall.ThirdParty.Service.Model.RMIS.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Order
{
    /// <summary>
    /// 增加销售订单接口 请求入参DTO
    /// </summary>
    public class RMIS_CreateSalesOrderRequest : BaseRequest
    {
        /// <summary>
        /// 订单主表信息，综合描述信息
        /// </summary>
        public List<RMIS_OrderBill> OrderBill { get; set; }

        /// <summary>
        /// 订单副表信息（订单的详细信息）
        /// </summary>
        public List<RMIS_OrderDetail> OrderDetail { get; set; }

        /// <summary>
        /// 订单支付信息
        /// </summary>
        public List<RMIS_OrderPay> OrderPay { get; set; }

        /// <summary>
        /// 订单付款方式分摊信息
        /// </summary>
        public List<RMIS_OrderPayshare> OrderPayshare { get; set; }

        /// <summary>
        /// 订单损失信息
        /// </summary>
        public List<RMIS_OrderLost> OrderLost { get; set; }

    }

    #region 请求入参附表

    /// <summary>
    /// 订单主表信息（综合描述信息）
    /// </summary>
    public class RMIS_OrderBill
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string oId { get; set; }

        /// <summary>
        /// 机构编码
        /// </summary>
        public string acId { get; set; }

        /// <summary>
        /// 会员ID(顾客身份证)
        /// </summary>
        public string cMemberId { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime cOrderDateTime { get; set; }

        /// <summary>
        /// 订单支付类型
        /// </summary>
        public string cPayType { get; set; }

        /// <summary>
        /// 下单方式
        /// </summary>
        public string cType { get; set; }

        /// <summary>
        /// 成交时间
        /// </summary>
        public DateTime cAuditDatetime { get; set; }

        /// <summary>
        /// 订单处理状态
        /// </summary>
        public string cProcessStatus { get; set; }

        /// <summary>
        /// 订单支付状态
        /// </summary>
        public string payState { get; set; }

        /// <summary>
        /// 订单成交金额
        /// </summary>
        public decimal orderTotal { get; set; }

        /// <summary>
        /// 订单已支付金
        /// </summary>
        public decimal orderHasPayPrice { get; set; }

        /// <summary>
        /// 是否自提（1：是，0：否）
        /// </summary>
        public int isDeliveryPoint { get; set; }

        /// <summary>
        /// 配送/自提地址（如果是自提订单则必填）
        /// </summary>
        public string cDeliverAddress { get; set; }

        /// <summary>
        /// 顾客姓名（如果是自提订单则必填）
        /// </summary>
        public string cName { get; set; }

        /// <summary>
        /// 顾客联系电话（如果是自提订单则必填）
        /// </summary>
        public string cTelephone { get; set; }

        /// <summary>
        /// 收货时间范围（如果是自提订单则必填；格式：自提日期，自提时间范围）
        /// </summary>
        public string cArriveTime { get; set; }

        /// <summary>
        /// 配送要求时常（预留字段）
        /// </summary>
        public string cDeliverTime { get; set; }

        /// <summary>
        /// 其他要求（预留字段）
        /// </summary>
        public string cOthers { get; set; }

        /// <summary>
        /// 顾客备注
        /// </summary>
        public string cNote { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string cOrderType { get; set; }

        /// <summary>
        /// 配送方式
        /// </summary>
        public string cDeliveryMode { get; set; }

        /// <summary>
        /// 配送/自提地区
        /// </summary>
        public string cDeliveryArea { get; set; }

        /// <summary>
        /// 邮政编码
        /// </summary>
        public string cPostalCode { get; set; }

        /// <summary>
        /// 配送费用（单位：元）
        /// </summary>
        public string totalDeliveryPrice { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public CInvoiceType cInvoiceType { get; set; }

        /// <summary>
        /// 发票名称
        /// </summary>
        public string cInvoiceName { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public string cInvoiceContent { get; set; }

        /// <summary>
        /// 商品优惠金额（单位：元）
        /// </summary>
        public decimal cGdsAlter { get; set; }

        /// <summary>
        /// 运费优惠金额（单位：元）
        /// </summary>
        public decimal cFreightAlter { get; set; }

        /// <summary>
        /// 安装说明
        /// </summary>
        public string cInstallNote { get; set; }

        /// <summary>
        /// 渠道：网上商城、到家服务(微信)、到家服务(APP)、微商城(微信)、微商城(APP)、自助买单(微信)、自助买单(APP)。默认为网上商城
        /// </summary>
        public string Channel { get; set; }

        /// <summary>
        /// 缺货处理方式（可传值：缺货取消，缺货配送）
        /// </summary>
        public string cStockoutType { get; set; }

        /// <summary>
        /// 企业税号
        /// </summary>
        public string cTaxRegno { get; set; }

        /// <summary>
        /// 序号
        /// </summary>
        public string cSort { get; set; }

        /// <summary>
        /// 活动期号
        /// </summary>
        public string cPeriod { get; set; }

        ///// <summary>
        ///// 截单日期
        ///// </summary>
        //public DateTime cCloseDt { get; set; }

        /// <summary>
        /// 团购单号
        /// </summary>
        public string cGSaleID { get; set; }
    }

    /// <summary>
    /// 订单附表信息（订单的详细信息）
    /// </summary>
    public class RMIS_OrderDetail
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string oId { get; set; }

        /// <summary>
        /// 库存区点id
        /// </summary>
        public string whId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string skuId { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string cGcode { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string cName { get; set; }

        /// <summary>
        /// 价格类型（RMB：人民币）
        /// </summary>
        public string cType { get; set; }

        /// <summary>
        /// 正常售价
        /// </summary>
        public decimal cPrice { get; set; }

        /// <summary>
        /// 执行售价
        /// </summary>
        public decimal cPriceDisc { get; set; }

        /// <summary>
        /// 线上线下结算价格
        /// </summary>
        public decimal cStoreToOnlinePrice { get; set; }

        /// <summary>
        /// 订货数量（当erp库存计量单位与线上销售计量单位相同时，订货数量与商城订货数量相等且默认的转换倍数为1，否计量单位不同时，则按照设置订货数量=商城订货数量*转换倍数）
        /// </summary>
        public int cNumber { get; set; }

        /// <summary>
        /// 商品优惠金额
        /// </summary>
        public decimal cAlterAmount { get; set; }
    }

    /// <summary>
    /// 订单的支付信息
    /// </summary>
    public class RMIS_OrderPay
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string oId { get; set; }

        /// <summary>
        /// 应收金额
        /// </summary>
        public decimal cAmount { get; set; }

        /// <summary>
        /// 支付状态（0:未支付1:已支付）
        /// </summary>
        public string cStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string cType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal cPayAmount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string cNote { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime cPayDate { get; set; }
    }

    /// <summary>
    /// 订单付款方式分摊信息
    /// </summary>
    public class RMIS_OrderPayshare {
        /// <summary>
        /// 单据号
        /// </summary>
        public string cId { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string cGcode { get; set; }

        /// <summary>
        /// 付款类型 会员券
        /// </summary>
        public string cPayType { get; set; }

        /// <summary>
        /// 分摊金额
        /// </summary>
        public decimal cAmount { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string cNote { get; set; }

        /// <summary>
        /// 交易排序
        /// </summary>
        public int cSort { get; set; }
    }

    /// <summary>
    /// 订单损失信息
    /// </summary>
    public class RMIS_OrderLost {
        /// <summary>
        /// 销售流水
        /// </summary>
        public string cId { get; set; }

        /// <summary>
        /// 本次交易顺序
        /// </summary>
        public int cSort { get; set; }

        /// <summary>
        /// （积分抵现、本地满减、促销损失、整单批示、批示优惠、统一折扣商品、消费折扣金额、优惠券损失等）
        /// </summary>
        public string cType { get; set; }

        /// <summary>
        /// 机构
        /// </summary>
        public string cStoreId { get; set; }

        /// <summary>
        /// 商品编码
        /// </summary>
        public string cGcode { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public DateTime cLostTime { get; set; }

        /// <summary>
        ///损失额
        /// </summary>
        public decimal cAmountLost { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int cQty { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string cNote { get; set; }
    }
    #endregion
}
