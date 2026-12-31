using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YDYun
{
    /// <summary>
    /// 运动数据统计
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MotionStatistics : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }


        /// <summary>
        /// 连续运动天数
        /// </summary>
        public int ContinueMotionDays { get; set; }

        /// <summary>
        /// 累计运动天数
        /// </summary>
        public int TotalMotionDays { get; set; }

        /// <summary>
        /// 累计运动里程
        /// </summary>
        public double TotalMotionDistance { get; set; }

        /// <summary>
        /// 累计跑步次数
        /// </summary>
        public int TotalRuningCount { get; set; }

        /// <summary>
        /// 连续运动最后一次运动时间
        /// </summary>
        public long LastContinueMotionStamp { get; set; }

        /// <summary>
        ///记录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]

        public DateTime OperateTime { get; set; }

        /// <summary>
        /// 服务最后一次处理时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastDealTime { get; set; }
    }
}
