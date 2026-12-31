using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 保时捷
    /// </summary>
    public class PorscheDiscountModel
    {
    }

    /// <summary>
    /// 注册车牌
    /// </summary>
    public class RegisterPlatesRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string uid { get; set; }

        /// <summary>
        /// 车场编号
        /// </summary>
        public string parkId { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string plateNumber { get; set; }

        /// <summary>
        /// 身份标识 是否减免 0 不减免 1减免
        /// </summary>
        public int deductionFee { get; set; }

        /// <summary>
        /// 车牌颜色 非必填
        /// </summary>
        public string plateColor { get; set; }

        public string GetSearchKey()
        {
            return $"{plateNumber}";
        }
    }
    public class RegisterPlatesResponse : PorscheResponseModel
    {
    }
    public class RegisterPlatesModel
    {
    }
    /// <summary>
    /// 降锁通知
    /// </summary>
    public class UnlockNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public string uid { get; set; }
        /// <summary>
        /// 车场编号
        /// </summary>
        public string parkId { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string plateNumber { get; set; }
        /// <summary>
        /// 降锁时间
        /// </summary>
        public string time { get; set; }
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string orderNo { get; set; }

        public string GetSearchKey()
        {
            return $"{plateNumber}";
        }
    }

    public class OrderToPayRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 车牌
        /// </summary>
        public string plateNumber { get; set; }
        /// <summary>
        /// 支付方式 1=支付宝支付 2=微信支付(待开放) 3=第三方H5支付跳转页面
        /// </summary>
        public int payType { get; set; }
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string orderNo { get; set; }
        public string GetSearchKey()
        {
            return $"{plateNumber}";
        }
    }

    public class OrdersResponse: PorscheResponseModel<OrderModel>
    {
    }
    public class OrderModel
    {
        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 停车时长 （秒）
        /// </summary>
        public int parkTotalTime { get; set; }
        /// <summary>
        /// 长租车位占用时间=升锁-降锁 （秒）
        /// </summary>
        public int rentalTime { get; set; }
        /// <summary>
        /// 本次应付总车费
        /// </summary>
        public decimal totalFee { get; set; }
        /// <summary>
        /// 已支付金额
        /// </summary>
        public decimal paidTotalFee { get; set; }
        /// <summary>
        /// 待支付费用
        /// </summary>
        public decimal tempParkFee { get; set; }
        /// <summary>
        /// 第三方停车场ID
        /// </summary>
        public string parkId { get; set; }
        /// <summary>
        /// 停车场名称
        /// </summary>
        public string parkName { get; set; }
        /// <summary>
        /// 临停时间
        /// </summary>
        public int tempParkTime { get; set; }
        /// <summary>
        /// 进场免费时长 单位(秒)
        /// </summary>
        public int entranceFreeTime { get; set; }
        /// <summary>
        /// 抵扣金额字段
        /// </summary>
        public decimal deductionFee { get; set; }
    }

    #region 场库列表

    /// <summary>
    /// 场库列表
    /// </summary>
    public class PorschePark
    {
        /// <summary>
        /// 第三方停车场ID
        /// </summary>
        public string parkId { get; set; }

        /// <summary>
        /// 停车场名称
        /// </summary>
        public string parkName { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string district { get; set; }
        /// <summary>
        /// 纬度
        /// </summary>
        public string latitude { get; set; }
        /// <summary>
        /// 经度
        /// </summary>
        public string longtitude { get; set; }
        /// <summary>
        /// 开放开始时间 hhmmss格式
        /// </summary>
        public string openTime { get; set; }
        /// <summary>
        /// 开放结束时间 hhmmss格式
        /// </summary>
        public string closeTime { get; set; }
        /// <summary>
        /// 是否支持在线支付 1.是 0.否
        /// </summary>
        public int onlinePay { get; set; }
        /// <summary>
        /// 一天封顶计费价格
        /// </summary>
        public string maxFeePerDay { get; set; }
        /// <summary>
        /// 特殊计费规则,当区间计费字段(日间,夜间一小时内外计费价格)都为空时,特殊计费规则为必填
        /// </summary>
        public string otherFee { get; set; }
        /// <summary>
        /// 进场免费时长 单位(分钟)
        /// </summary>
        public int entranceFreeTime { get; set; }
    }

    /// <summary>
    /// 场库列表Response返回Model
    /// </summary>
    public class PorscheParkList
    {
        /// <summary>
        /// 总记录数
        /// </summary>
        public int total { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int pageSize { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int pageNum { get; set; }
        /// <summary>
        /// 停车场列表数据
        /// </summary>
        public List<PorschePark> list { get; set; }
    }
    /// <summary>
    /// 场库列表Response
    /// </summary>
    public class PorscheParkResponse : PorscheResponseModel<PorscheParkList>
    {

    }

    #endregion

    #region for porsche
    /// <summary>
    /// 地锁
    /// </summary>
    public class GroundLockRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }
    public class GroundLockResponse : ResponseModel<GroundLockModel>
    {
    }
    public class GroundLockModel
    {
        /// <summary>
        /// true|已锁，false|未锁
        /// </summary>
        public bool Locked { get; set; }
    }

    /// <summary>
    /// 车辆进场通知
    /// </summary>
    public class EntranceNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string UID { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 进场时间
        /// </summary>
        public DateTime EntranceTime { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }

    /// <summary>
    /// 车辆离场通知
    /// </summary>
    public class OutNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 停车应付总金额：进出场时段内停车场应收总费用
        /// </summary>
        public decimal TotalFee { get; set; }
        /// <summary>
        /// 总支付金额：非保时捷渠道支付的总费用+保时捷渠道支付的总费用
        /// </summary>
        public decimal PaidTotalFee { get; set; }
        /// <summary>
        /// 非保时捷渠道支付金额：非保时捷渠道支付的总费用
        /// </summary>
        public decimal CpPaidTotalFee { get; set; }
        /// <summary>
        /// 保时捷渠道支付金额：保时捷渠道支付的总费用
        /// </summary>
        public decimal PorschePaidTotalFee { get; set; }
        /// <summary>
        /// 抵扣金额：占用长租车位减免的费用
        /// </summary>
        public decimal DeductionFee { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        public DateTime OutTime { get; set; }
        /// <summary>
        /// 临停时间
        /// </summary>
        public int TempParkTime { get; set; }
        /// <summary>
        /// 长租车位占用时间
        /// </summary>
        public int RentalTime { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }

    /// <summary>
    /// 支付成功通知
    /// </summary>
    public class PayNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 车牌
        /// </summary>
        public string PlateNo { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public decimal PaidFee { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        public DateTime PayTime { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{PlateNo}";
        }
    }
    #endregion
}
