using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ParkOrderModel
    {
        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总金额  （车场返回）
        /// </summary>
        public double ParkingTotalFee { get; set; }

        /// <summary>
        /// 本次需要支付金额（车场返回）
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        ///  应付金额
        /// </summary>
        public double NeedPayAmount { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string CreateTime { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public bool OrderStatus { get; set; }

        /// <summary>
        /// 订单支付状态
        /// </summary>
        public int OrderPayStatus { get; set; }

        /// <summary>
        /// 开票状态
        /// </summary>
        public bool InvoiceStatus { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int ParkOrderStatus { get; set; }
        /// <summary>
        /// 退款状态
        /// </summary>
        public int ParkRefundStatus { get; set; }

        /// <summary>
        ///  支付渠道  0|线上，1|线下,2|无感停车,3|无
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 输入车牌类型  0 正常 1 港澳台
        /// </summary>
        public int CarInputType { get; set; }

        /// <summary>
        /// 发票编码
        /// </summary>
        public string InvoiceOrderNo { get; set; }
    }

    public class GetParkOrderRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long ParkID { get; set; }

        public long UID { get; set; }

        public string OpenId { get; set; }

        public string CardNo { get; set; }

        public string Mobile { get; set; }

        public string PlateNo { get; set; }

        public string Barcode { get; set; }

        public string CouponID { get; set; }

        public bool IsUseBonus { get; set; }

        public bool IsUseMallAllowance { get; set; }

        public bool IsUseVipRights { get; set; }

        public bool IsUseOtherRights { get; set; }

        public int PayType { get; set; }

        public long OrderID { get; set; }

        public double ChooseBonus { get; set; }

        public string GetSearchKey()
        {
            return PlateNo;
        }
    }

    public class GetParkOrderResponse : ResponseModel<ParkOrderModel>
    {

    }

    public class GetParkOrderListRequest : RequestModel
    {
        public long UID { get; set; }

        public long MallID { get; set; }

        public long ParkID { get; set; }

        /// <summary>
        /// 是否验证开过发票
        /// </summary>
        public bool IsCheckInvoice { get; set; }

        public int pageIndex { get; set; }

        public int pageSize { get; set; }

        public string UUID { get; set; }
    }

    public class GetParkOrderListResponse : ResponseModel<List<ParkOrderModel>>
    {

    }

    public class OrderDetailModel
    {
        /// <summary>
        /// 第三方code
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 交易编号
        /// </summary>
        public string OrderTradeNo { get; set; }

        /// <summary>
        /// 支付交易编号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 线下车场订单号
        /// </summary>
        public string FeeID { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 小票号
        /// </summary>
        public string Barcode { get; set; }

        /// <summary>
        /// 停车时长
        /// </summary>
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 应付金额
        /// </summary>
        public double ParkingFee { get; set; }

        /// <summary>
        /// 实缴金额
        /// </summary>
        public double OrderPrice { get; set; }

        /// <summary>
        ///  缴费方式
        /// </summary>
        public string PayChannel { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayType { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public string OrderPayStatus { get; set; }

        /// <summary>
        /// 支付时间
        /// </summary>
        public string PayTime { get; set; }

        /// <summary>
        /// 退权益状态
        /// </summary>
        public string ParkDiscountStatus { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public string ParkRefundStatus { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string ParkOrderStatus { get; set; }

        /// <summary>
        /// 订单创建时间
        /// </summary>
        public string CreateTime { get; set; }


        /// <summary>
        /// 入场时间
        /// </summary>
        public string EntryTime { get; set; }

        /// <summary>
        /// 出场时间
        /// </summary>
        public string OutTime { get; set; }

        /// <summary>
        /// 已付金额
        /// </summary>
        public double PaidAmount { get; set; }

        /// <summary>
        /// 优惠集合
        /// </summary>
        public List<OrderDiscount> DiscountList { get; set; }

        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// 用户
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 游客身份
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 是否支持开票
        /// </summary>
        public bool IsSupportOpenInvoice { get; set; }

        /// <summary>
        /// 订单开票状态
        /// </summary>
        public int? InvoiceStatus { get; set; }

        /// <summary>
        /// 猫管家发票中转页
        /// </summary>
        public string MGJInvoiceUrl { get; set; }
    }

    public class OrderDiscount
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 优惠金额（分）
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 优惠分钟
        /// </summary>
        public double Munite { get; set; }

        /// <summary>
        /// 暂时用于存积分数
        /// </summary>
        public string Remark { get; set; }
    }

    public class GetParkOrderListLatelyRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string PlateNo { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }


    public class GetParkOrderListLatelyResponse : ResponseModel<List<OrderDetailModel>>
    {
    }

    public class GetParkOrderDetailLatelyRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public string OrderTradeNo { get; set; }

        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{OrderTradeNo}_{PlateNo}";
        }
    }

    public class GetParkOrderDetailLatelResponse : ResponseModel<OrderDetailModel>
    {
    }
}
