using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Enum.Parking;
using Mc.Mall.Enum;

namespace Mc.Custom.Entity.Parking
{
    public class ParkingReservationOrder : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 预约区域ID
        /// </summary>
        public long AreaID { get; set; }

        /// <summary>
        /// 预约区域Code
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 预约区域名
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 第三方订单号
        /// </summary>
        public string TrdOrderNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 预约所需金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 预约所需积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 预约时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReservationTime { get; set; }
        /// <summary>
        /// 支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? PayTime { get; set; }

        /// <summary>
        /// 预约延长申请时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RenewCreateTime { get; set; }

        /// <summary>
        /// 预约延长支付时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RenewPayTime { get; set; }

        /// <summary>
        /// 入场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnterTime { get; set; }
        /// <summary>
        /// 出场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LeaveTime { get; set; }


        /// <summary>
        /// 支付类型
        /// </summary>
        public ParkingReservationPayMethod PayMethod { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PayOrderStatus PayStatus { get; set; }

        /// <summary>
        /// 支付单ID
        /// </summary>
        public string PayOrderID { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundOrderNo { get; set; }

        /// <summary>
        /// 支付平台交易号
        /// </summary>
        public string PaymentPlatformTradeNo { get; set; }

        /// <summary>
        /// 是否成功预约
        /// </summary>
        public bool IsReservation { get; set; } = false;

        /// <summary>
        /// 是否已预约延长
        /// </summary>
        public bool IsRenew { get; set; } = false;
        /// <summary>
        /// 预约延长-订单号-用于支付中心
        /// </summary>
        public string RenewOrderNo { get; set; }

        /// <summary>
        /// 延长订单时间
        /// </summary>
        public int RenewMinute { get; set; }

        /// <summary>
        /// 预约延长-支付类型
        /// </summary>
        public ParkingReservationPayMethod RenewPayMethod { get; set; }
        /// <summary>
        /// 预约延长-支付方式
        /// </summary>
        public PayType RenewPayType { get; set; }

        /// <summary>
        /// 预约延长-支付状态
        /// </summary>
        public PayOrderStatus RenewPayStatus { get; set; }
        /// <summary>
        /// 预约延长-所需金额
        /// </summary>
        public double RenewAmount { get; set; }
        /// <summary>
        /// 预约延长-所需积分
        /// </summary>
        public double RenewBonus { get; set; }
        /// <summary>
        /// 预约延长-支付单ID
        /// </summary>
        public string RenewPayOrderID { get; set; }
        /// <summary>
        /// 预约延长-退款ID
        /// </summary>
        public string RenewRefundOrderNo { get; set; }

        /// <summary>
        /// 预约延长-支付平台交易号
        /// </summary>
        public string RenewPaymentPlatformTradeNo { get; set; }


        /// <summary>
        /// 订单状态
        /// </summary>
        public ParkingReservationOrderStatus Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<ParkingReservationOrderLog> Logs { get; set; }
        /// <summary>
        /// 预约时间-分钟
        /// </summary>
        public int ReservationMinute { get; set; }
        /// <summary>
        /// 预约期限临近时间-分
        /// </summary>
        public int ReservationTimeLimitNear { get; set; }

        /// <summary>
        /// 停车状态
        /// </summary>
        public string ParkingStatus { get; set; }
        /// <summary>
        /// 后台操作信息
        /// </summary>
        public string MPOperationMessage { get; set; }
        /// <summary>
        /// 是否已取消
        /// </summary>
        public bool IsCancel { get; set; }
    }


    public class ParkingReservationOrderLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }
}
