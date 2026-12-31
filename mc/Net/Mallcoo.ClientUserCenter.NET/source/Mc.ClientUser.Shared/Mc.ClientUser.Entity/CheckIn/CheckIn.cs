#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 签到
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Checkin : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public double Longitude { get; set; }

        /// <summary>
        /// 维度
        /// </summary>
        public double Latitude { get; set; }

        /// <summary>
        /// 是否在商场内，1|在，0|否
        /// </summary>
        public int InMall { get; set; }

        ///// <summary>
        ///// 商户id 暂时弃用 
        ///// </summary>
        //public long ShopID;

        /// <summary>
        /// 室内坐标X
        /// </summary>
        public double X { get; set; }

        /// <summary>
        /// 室内坐标Y
        /// </summary>
        public double Y { get; set; }

        /// <summary>
        /// 签到时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CheckinTime { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 手机来源，1|android，2|ios
        /// </summary>
        public DataSource Source { get; set; }
       

        /// <summary>
        /// ip地址
        /// </summary>
        public string Ip { get; set; }

        /// <summary>
        /// 当前城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 签到消息（例：签到成功！获赠5点会员积分。连续签到5天可获赠电影院观影券一张！）
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 唯一索引
        /// </summary>
        public string UniqueIndex { get; set; }
        /// <summary>
        /// 1.0中的主键
        /// </summary>
        public long ID_PP { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public Checkin()
        {
            CheckinTime = DateTime.Now;
            DateTime minValue = new DateTime(1970, 1, 1);
            MillisecondsTime = Convert.ToInt64(Math.Floor((CheckinTime.Date - minValue).TotalMilliseconds));
            //TODO 从数据库中获取应用类型信息
            Source = DataSource.Android;
        }
    }
}
