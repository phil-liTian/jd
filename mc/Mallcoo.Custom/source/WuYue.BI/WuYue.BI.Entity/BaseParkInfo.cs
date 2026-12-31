using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.Entity
{
    [BsonIgnoreExtraElements]
    public class BaseParkInfo
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车场Code
        /// </summary>
        public string ParkCode { get; set; }


        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public bool? IsDel { get; set; }
    }
    /// <summary>
    /// 停车场信息
    /// </summary>
    public class ParkInfo : BaseParkInfo, IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 中心坐标
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// 车场供应商
        /// </summary>
        public Supplier Supplier { get; set; }

        /// <summary>
        /// 是否收费
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; } = 1;

        /// <summary>
        /// 剩余车位数(只记录当天数据)
        /// </summary>
        public int EmptyCount { get; set; }

        /// <summary>
        /// 进场车次  (只记录当天数据)
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场车次  (只记录当天数据)
        /// </summary>
        public int OutCount { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 车场拼音
        /// </summary>
        public string ParkPinYin { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        #region 缴费信息
        /// <summary>
        /// 缴费信息
        /// </summary>
        public string ParkingFeeInfo { get; set; }
        /// <summary>
        /// 缴费信息更新人ID
        /// </summary>
        public long ParkingFeeInfoUpdatorID { get; set; }

        /// <summary>
        /// 缴费信息更新人
        /// </summary>
        public string ParkingFeeInfoUpdator { get; set; }

        /// <summary>
        /// 缴费信息更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ParkingFeeInfoUpdateTime { get; set; }
        #endregion
    }

    /// <summary>
    /// 经纬度
    /// </summary>
    public class Location
    {
        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public double Latitude { get; set; }
    }
}
