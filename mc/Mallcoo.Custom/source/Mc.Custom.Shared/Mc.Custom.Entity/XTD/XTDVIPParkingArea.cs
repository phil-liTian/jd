using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地VIP预约车位
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XTDVIPParkingArea: LBaseMPEntity
    {
        /// <summary>
        /// 车场编号
        /// </summary>
        public string ParkID { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string ParkAreaCode { get; set; }
        /// <summary>
        /// 预留时间
        /// </summary>
        public long ReservedDuration { get; set; }
        /// <summary>
        /// 预约积分
        /// </summary>
        public double ReservationBonus { get; set; }
        /// <summary>
        /// 预约规则
        /// </summary>
        public string ReservationRule { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public List<MallCardType> MallCardTypes { get; set; }
        #region 车位数
        /// <summary>
        /// 空车位数
        /// </summary>
        public int Inventory { get; set; } = 0;

        /// <summary>
        /// 总投放车位数
        /// </summary>
        public int InventoryCount { get; set; }
        /// <summary>
        /// 总预约数量-预约成功/取消时更新
        /// </summary>
        public int ReservationCount { get; set; } = 0;
        #endregion
        /// <summary>
        /// 预约限制
        /// </summary>
        public long ReservationLimit { get; set; } = 0;
        /// <summary>
        /// 变更的空位
        /// </summary>
        [BsonIgnore]
        public long UpdateInventoryCount { get; set; } = 0;
        /// <summary>
        /// 是否开启预定
        /// </summary>
        public bool IsOpenReservation { get; set; } = true;

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        [BsonIgnore]
        public string StartTimeStr { get { return StartTime.HasValue ? StartTime.Value.ToString("yyyy-MM-dd") : ""; } }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        [BsonIgnore]
        public string EndTimeStr { get { return EndTime.HasValue ? EndTime.Value.ToString("yyyy-MM-dd") : ""; } }

        /// <summary>
        /// 时间段
        /// </summary>
        public List<TimePeriod> TimePeriods { get; set; }
    }

    /// <summary>
    /// 会员卡类型
    /// </summary>
    public class MallCardType 
    {
        /// <summary>
        /// id
        /// </summary>
        public long  ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

    }

    /// <summary>
    /// 时间段
    /// </summary>
    public class TimePeriod { 
        
        /// <summary>
        /// 开始时段
        /// </summary>
        public TimeSpan StartTime { get; set; }

        [BsonIgnore]
        public string StartTimeStr { get { return StartTime.ToString("hh\\:mm\\:ss"); } }
        /// <summary>
        /// 结束时段
        /// </summary>
        public TimeSpan EndTime { get; set; }

        [BsonIgnore]
        public string EndTimeStr { get { return EndTime.ToString("hh\\:mm\\:ss"); } }
    }
}
