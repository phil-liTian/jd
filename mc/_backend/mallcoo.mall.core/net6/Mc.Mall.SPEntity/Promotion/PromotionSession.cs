using Mc.Mall.Entity.Common;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Mc.Mall.Entity
{
    /// <summary>
    /// 活动场次
    /// </summary>
    [BsonIgnoreExtraElements]
    public  class PromotionSession : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 所在商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 活动id
        /// </summary>
        public long  PromotionID { get; set; }
        /// <summary>
        /// 活动名称
        /// </summary>
        public string PromotionName { get; set; }

        /// <summary>
        /// 创建场次标识
        /// </summary>
        public string FlagID { get; set; }

        /// <summary>
        /// 场次日期（开始）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionStartDate { get; set; }


        /// <summary>
        /// 场次日期（结束）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionEndDate { get; set; }


        /// <summary>
        /// 场次开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionStartTime { get; set; }

        /// <summary>
        /// 场次结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SessionEndTime { get; set; }

        /// <summary>
        /// 入场开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnterStartTime { get; set; }
        /// <summary>
        /// 入场结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EnterEndTime { get; set; }

        /// <summary>
        /// 总名额
        /// </summary>
        public int TotalCount { get; set; }
        /// <summary>
        /// 剩余名额
        /// </summary>
        public int RemainCount { get; set; }


        /// <summary>
        /// 是否是多场次
        /// </summary>
        public bool IsMultiSession;

        /// <summary>
        /// 场次类型 1|单场次 2|多场次 3|周期场次
        /// </summary>
        public PromotionSessionType SessionType;

        #region 通用字段
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; }

        /// <summary>
        /// 是否预删除（页面操作尚未保存：清空场次、删除场次）
        /// </summary>
        public bool IsPreDel { get; set; }

        /// <summary>
        /// 是否预编辑（修改库存）
        /// </summary>
        public bool IsPreEdit { get; set; }

        /// <summary>
        ///库存调整数量（增加或减少库存量）
        /// </summary>
        public int ChangeCount { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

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
       /// 备注
       /// </summary>
        public string Desc { get; set; }
        #endregion

        #region 多场次 -- 循环周期性增加字段
        /// <summary>
        /// 是否循环周期场次
        /// </summary>
        [Description("是否循环周期场次")]
        public bool IsCycleSession { get; set; } = false;
        /// <summary>
        /// 循环周期性场次ID
        /// </summary>
        [Description("循环周期性场次ID")]
        public long CycleSessionID { get; set; } = 0;
        /// <summary>
        /// 场次日期天数戳
        /// </summary>
        [Description("场次日期天数戳")]
        public long DayTimeStamp { get; set; } = 0;
        /// <summary>
        /// 周几
        /// </summary>
        [Description("周几")]
        public int WeekDay { get; set; }
        /// <summary>
        /// 使用名额
        /// </summary>
        [Description("使用名额")]
        public int UseCount { get; set; } = 0;
        /// <summary>
        /// 是否已过期
        /// </summary>
        [Description("是否已过期")]
        public bool IsExpire { get; set; } = false;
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
        /// 循环周期状态[0、初始；1、删除（在循环周期中删除了）]
        /// </summary>
        [Description("循环周期状态")]
        public int CycleStatus { get; set; } = 0;

        #endregion
        /// <summary>
        /// 构造
        /// </summary>
        public PromotionSession()
        {
            CreateTime = DateTime.Now;
            SessionStartDate = DateTime.Now;
            SessionEndDate = DateTime.Now;
            IsDel = false;
            IsPreDel = false;
            IsPreEdit = false;
            IsCycleSession = false;
            IsExpire = false;
            CycleStatus = 0;
        }


    }
}
