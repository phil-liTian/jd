using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地VIP车位预约订单
    /// </summary>
    public class XTDParkingReservationOrder : LAPIMallCardAndUserEntity
    {
        /// <summary>
        /// 预约区域ID
        /// </summary>
        public long AreaID { get; set; }
        #region 冗余字段  调用第三方接口
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkID { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        #endregion
        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 预约所需积分
        /// </summary>
        public double ReservationBonus { get; set; }

        /// <summary>
        /// 预约时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReservationTime { get; set; }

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
        /// 预约失效时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime FailureTime { get; set; }
        /// <summary>
        /// 订单状态
        /// </summary>
        public XTDParkingReservationOrderStatus Status { get; set; }
        /// <summary>
        /// 操作日志
        /// </summary>
        public List<XTDParkingReservationOrderLog> Log { get; set; }
        /// <summary>
        /// 第三方订单编号
        /// </summary>
        public string ThirdOrderNo { get;set;}
        /// <summary>
        /// 用户取消原因
        /// </summary>
        public string CancelReason { get; set; }
        /// <summary>
        /// 管理员取消原因
        /// </summary>
        public string AdminCancelReason { get; set; }
        /// <summary>
        /// 操作人记录
        /// </summary>
        public AdminOperation AdminOperation { get; set; }
        /// <summary>
        /// 扣费状态(当前只有积分)
        /// </summary>
        public ReduceFeeStatus ReduceFeeStatus { get; set; } = ReduceFeeStatus.UnKnow;
    }
    /// <summary>
    /// 后台操作人记录
    /// </summary>
    public class AdminOperation 
    { 
        /// <summary>
        /// 操作人
        /// </summary>
         public string Operator { get; set; }
        /// <summary>
        /// 操作ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatorTime { get; set; }
    }
    /// <summary>
    /// 操作日志
    /// </summary>
    public class XTDParkingReservationOrderLog
    {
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
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
    }
}
