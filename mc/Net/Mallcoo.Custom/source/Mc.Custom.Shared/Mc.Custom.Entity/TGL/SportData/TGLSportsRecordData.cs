
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.Entity.TGL.SportData
{
    /// <summary>
    /// 运动记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TGLSportsRecordData : GIDEntity
    {
        /// <summary>
        /// 用户手机号
        /// </summary>
        [SubDisplayName("手机号", 1)]
        public string Mobile { get; set; }

        /// <summary>
        /// 当日运动总距离（单位：米 ）
        /// </summary>
        public int Distance { get; set; }
        [BsonIgnore]
        [SubDisplayName("当日里程", 4)]
        public string txtDistance
        {
            get
            {
                return Distance + "米";
            }
        }

        /// <summary>
        /// 历史运动总距离（单位：米 ）
        /// </summary>
        public int TotalDistance { get; set; }
        [BsonIgnore]
        [SubDisplayName("累计里程", 8)]
        public string txtTotalDistance
        {
            get { return TotalDistance + "米"; }
        }

        /// <summary>
        /// 当日运动总时长（单位：秒）
        /// </summary>
        public int SportTime { get; set; }
        [BsonIgnore]
        [SubDisplayName("当日用时", 5)]
        public string txtSportTime
        {
            get
            {
                return SportTime + "秒";
            }
        }


        /// <summary>
        /// 当日平均配速（单位：秒 ）
        /// </summary>
        public int AveragePace { get; set; }
        [BsonIgnore]
        [SubDisplayName("当日配速", 7)]
        public string txtAveragePace
        {
            get
            {
                return AveragePace + "米/秒";
            }
        }

        /// <summary>
        /// 当日总能量消耗 （单位：千卡）
        /// </summary>
        public double Energy { get; set; }
        [BsonIgnore]
        [SubDisplayName("当日消耗", 6)]
        public string txtEnergy
        {
            get
            {
                return Energy + "千卡";
            }
        }

        /// <summary>
        /// 历史总能量消耗 （单位：千卡）
        /// </summary>
        public double TotalEnergy { get; set; }
        [BsonIgnore]
        [SubDisplayName("累计消耗", 9)]
        public string txtTotalEnergy
        {
            get { return TotalEnergy + "千卡"; }
        }

        /// <summary>
        /// 运动日期（运动数据产生的日期时间）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SportsDate { get; set; }
        [BsonIgnore]
        [SubDisplayName("运动日期", 0)]
        public string txtSportsDate
        {
            get
            {
                return SportsDate.ToString("yyyy-MM-dd");
            }
        }

        /// <summary>
        /// 运动标签（周运动统计）
        /// </summary>
        public string MotionLabel { get; set; }

        /// <summary>
        /// 当日 所在周 0:周日 6:周六
        /// </summary>
        public int WeekDay { get; set; }

        /// <summary>
        /// 当日 所在周序号
        /// </summary>
        public int WeekOfYear { get; set; }

        ///// <summary>
        ///// 时间（入表时间）
        ///// </summary>
        //[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        //public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TGLSportsRecord: TGLSportsRecordData
    {
        /// <summary>
        /// 卡等级id
        /// </summary>
        public long CardLevelId { get; set; }
        /// <summary>
        /// 卡等级名称
        /// </summary>
        [SubDisplayName("卡等级", 3)]
        public string CardLevelName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        [SubDisplayName("昵称",2)]
        public string  NickName { get; set; }
    }

}
