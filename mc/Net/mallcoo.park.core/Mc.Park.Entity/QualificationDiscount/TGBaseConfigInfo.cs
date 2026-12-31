using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Entity.QualificationDiscount
{
    /// <summary>
    /// 基础配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGBaseConfigInfo : IEntity<string>
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业务类型
        /// </summary>
        public BusiType BusiType { get; set; }

        /// <summary>
        /// 业务场景ID
        /// </summary>
        public SceneType SceneID { get; set; }

        /// <summary>
        /// 业务内容ID
        /// </summary>
        public string BusinessID { get; set; }

        /// <summary>
        /// 启用标识
        /// </summary>
        public bool Enabled { get; set; }

        /// <summary>
        /// 可参与用户类型
        /// </summary>
        public List<UserLimitType> UserLimitType { get; set; }

        #region 参与次数

        /// <summary>
        /// 是否限制
        /// </summary>
        public bool LimitEnabeld { get; set; }

        /// <summary>
        /// 限制类型
        /// </summary>
        public LimitType LimitType { get; set; }

        /// <summary>
        /// 频次
        /// </summary>
        public LimitFrequency LimitFrequency { get; set; }

        /// <summary>
        /// 周数/日数
        /// </summary>
        public List<int> LimitItem { get; set; }

        /// <summary>
        /// 参与次数
        /// </summary>
        public int Count { get; set; }

        #endregion

        #region 高级条件限制

        /// <summary>
        /// 高级条件启用标识
        /// </summary>
        public bool AdvancedEnabled { get; set; }

        /// <summary>
        /// 限制类型： 0：全部，1：选择
        /// </summary>
        public int AdvancedType { get; set; }

        /// <summary>
        /// 限制类型为1时有效，限制条数
        /// </summary>
        public int AdvancedCount { get; set; }

        /// <summary>
        /// 高级条件
        /// </summary>
        public List<AdvancedTerm> AdvancedTerms { get; set; }

        #endregion

        /// <summary>
        /// 是否逻辑删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        #region 时间、星期限制

        /// <summary>
        /// 时间限制开关
        /// </summary>
        public bool IsSupportTime { get; set; }

        /// <summary>
        /// 时间限制-开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TimeStart { get; set; }

        /// <summary>
        /// 时间限制-结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? TimeEnd { get; set; }


        /// <summary>
        /// 星期限制开关
        /// </summary>
        public bool IsSupportWeek { get; set; }

        /// <summary>
        /// 星期内时间限制开关
        /// </summary>
        public bool IsSupportWeekTime { get; set; }

        /// <summary>
        /// 周数
        /// </summary>
        public List<int> WeekLimit { get; set; }

        /// <summary>
        /// 周数，部分时段
        /// </summary>
        public List<DailyPartTime> DailyPartTimeList { get; set; }


        #endregion
    }

    #region 每日可用时段

    /// <summary>
    /// 每日可用时段
    /// </summary>
    public class DailyPartTime
    {
        /// <summary>
        /// 星期(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public int Week { get; set; }

        /// <summary>
        /// 适用时段[开始]
        /// </summary>
        public TimeSpan TimeBegin { get; set; }

        /// <summary>
        /// 适用时段[结束]
        /// </summary>
        public TimeSpan TimeEnd { get; set; }
    }

    #endregion
}
