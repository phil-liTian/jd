using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.Activity
{
    /// <summary>
    /// 活动多场次的循环周期场次类型
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ActivityCycleSession : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        [Description("所在商场ID")]
        public long MallID { get; set; }
        /// <summary>
        /// 所在商场名称
        /// </summary>
        [Description("所在商场名称")]
        public string MallName { get; set; }
        /// <summary>
        /// 活动id
        /// </summary>
        [Description("活动id")]
        public long PromotionID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        [Description("活动名称")]
        public string PromotionName { get; set; }        
        /// <summary>
        /// 场次时间
        /// </summary>
        [Description("循环场次时间")]
        public string SessionTime { get; set; }
        /// <summary>
        /// 入场时间
        /// </summary>
        [Description("循环入场时间")]
        public string EnterTime { get; set; }
        /// <summary>
        /// 总名额
        /// </summary>
        [Description("总名额")]
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        [Description("剩余名额")]
        public int RemainCount { get; set; }
        /// <summary>
        /// 单个场次名额
        /// </summary>
        [Description("单个场次名额")]
        public int SingleCount { get; set; }
        /// <summary>
        /// 周集合
        /// </summary>
        [Description("周集合")]
        public List<int> WeekList { get; set; }
        /// <summary>
        /// 周展示循环周期[1-2-3-4-5-6-7]
        /// </summary>
        [Description("周展示循环周期[1-2-3-4-5-6-7]")]
        public string WeekIdStr { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [Description("记录创建时间")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        [Description("记录创建人ID")]
        public long CreatorID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        [Description("创建人")]
        public string Creator { get; set; }
        /// <summary>
        /// 是否删除
        /// </summary>
        [Description("是否删除")]
        public bool IsDel { get; set; } = false;
        /// <summary>
        /// 是否已过期
        /// </summary>
        [Description("是否已过期")]
        public bool IsExpire { get;set; } = false;

        /// <summary>
        ///最后一次修改时间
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
        /// <summary>
        /// 原因
        /// </summary>
        [Description("原因")]
        public string Remark { get; set; }

        /// <summary>
        /// 多场次循环周期
        /// </summary>
        public ActivityCycleSession()
        {
            CreateTime = DateTime.Now;
            IsDel = false;
            IsExpire = false;
            UpdateTime = DateTime.Now;
        }
    }
}
