using ShoppingMall.ThirdParty.Service.Model.RMIS.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return
{
    /// <summary>
    /// 增加销售退单接口 请求入参DTO
    /// </summary>
    public class RMIS_AddReturnSalesOrderRequest : BaseRequest
    {
        /// <summary>
        /// 订单主表信息，综合描述信息
        /// </summary>
        public List<RMIS_OrderBillR> OrderBill { get; set; }

        /// <summary>
        /// 订单副表信息（订单的详细信息）
        /// </summary>
        public List<RMIS_OrderDetailR> OrderDetail { get; set; }

        /// <summary>
        /// 订单支付信息
        /// </summary>
        public List<RMIS_OrderPayR> OrderPay { get; set; }
        /// <summary>
        /// 订单付款方式分摊信息
        /// </summary>
        public List<RMIS_OrderPayshareR> OrderPayshare { get; set; }

        /// <summary>
        /// 订单损失信息
        /// </summary>
        public List<RMIS_OrderLostR> OrderLost { get; set; }
    }

    #region 请求入参附表

    /// <summary>
    /// 订单退货主表信息
    /// </summary>
    public class RMIS_OrderBillR
    {
        /// <summary>
        /// 退单编号
        /// </summary>
        public string rId { get; set; }

        /// <summary>
        /// 机构编码
        /// </summary>
        public string acId { get; set; }

        /// <summary>
        /// 会员ID(顾客身份证)
        /// </summary>
        public string cMemberId { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime cApplyTime { get; set; }

        /// <summary>
        /// 退货单审批状态
        /// </summary>
        public ApproveStatus approveStatus { get; set; }

        /// <summary>
        /// 下单方式（front：前台订单 phone：手机订单 backend：后台订单 online:线上订单）
        /// </summary>
        public string cType { get; set; }

        /// <summary>
        /// 退款状态（0：未退款 1：已退款）
        /// </summary>
        public string cRetStatus { get; set; }

        /// <summary>
        /// 根据参数【商品销售单退货时记录数量格式】正负 单位：元
        /// </summary>
        public decimal cRetPrice { get; set; }

        /// <summary>
        /// 退款总计（单位：元（退货金额+运费））
        /// </summary>
        public decimal cRealRetPrice { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string oId { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public string cOrderType { get; set; }


        /// <summary>
        /// 商品优惠金额（单位：元）
        /// </summary>
        public decimal cGdsAlter { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal cPickFreight { get; set; }

        /// <summary>
        /// 邮政编码
        /// </summary>
        public string cPickPostalCode { get; set; }

        /// <summary>
        /// 运费承担
        /// </summary>
        public string cPickFreightBear { get; set; }

        /// <summary>
        /// 快递名称（如：EMS）
        /// </summary>
        public string cPickExpressName { get; set; }

        /// <summary>
        /// 入库物流方式
        /// </summary>
        public string warehousingLogistics { get; set; }

        /// <summary>
        /// 联系人
        /// </summary>
        public string cPickUserName { get; set; }

        /// <summary>
        /// 寄回方式
        /// </summary>
        public string cReturnMode { get; set; }

        /// <summary>
        /// 取件地址
        /// </summary>
        public string cGetAddress { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string cTelephone { get; set; }

        /// <summary>
        /// 退货原因
        /// </summary>
        public string cReason { get; set; }

        /// <summary>
        /// ERP入库状态
        /// </summary>
        public string warehousingState { get; set; }

        /// <summary>
        /// 责任归属
        /// </summary>
        public string responsible { get; set; }

        /// <summary>
        /// 单据来源（区分是否商城对接过来的单据标示如：B2C）
        /// </summary>
        public bool isFromB2C { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string cNote { get; set; }


        /// <summary>
        /// 配送费用（单位：元）
        /// </summary>
        public string totalDeliveryPrice { get; set; }

        /// <summary>
        /// 运费优惠金额（单位：元）
        /// </summary>
        public decimal cFreightAlter { get; set; }
    }

    /// <summary>
    /// 订单退货附表信息（订单退货的详细信息）
    /// </summary>
    public class RMIS_OrderDetailR
    {
        /// <summary>
        /// 退单编号
        /// </summary>
        public string rId { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string oId { get; set; }

        /// <summary>
        /// 库区点id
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
        /// 商品售价（单位：元）
        /// </summary>
        public decimal cPrice { get; set; }

        /// <summary>
        /// 退货单价（单位：元）
        /// </summary>
        public decimal cAftermarketPrice { get; set; }

        /// <summary>
        /// 线上线下结算价格
        /// </summary>
        public decimal cStoreToOnlinePrice { get; set; }

        /// <summary>
        /// 退货数量（根据参数【商品销售单退货时记录数量格式】正负）
        /// </summary>
        public int cNumber { get; set; }

        /// <summary>
        /// 退货金额（如果为空或零，系统根据退货单据和退货数量计算退货金额）
        /// </summary>
        public decimal cAftermarketTotal { get; set; }

        /// <summary>
        /// 退货优惠金额（退优惠金额（退货时原订单该商品优惠的金额，为负数。比如原订单00001商品优惠金额为10元，退该商品时则此值传入-10））
        /// </summary>
        public decimal cAlterAmount { get; set; }
    }

    /// <summary>
    /// 订单退货支付信息
    /// </summary>
    public class RMIS_OrderPayR
    {
        /// <summary>
        /// 退单编号
        /// </summary>
        public string rId { get; set; }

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
    public class RMIS_OrderPayshareR
    {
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
        /// 排序
        /// </summary>
        public int cSort { get; set; }
    }

    /// <summary>
    /// 订单损失信息
    /// </summary>
    public class RMIS_OrderLostR
    {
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
