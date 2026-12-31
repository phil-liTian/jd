using Mc.ClientUser.Entity.OutSourcing;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.ClientUser.Entity.Bonus
{
    /// <summary>
    /// 消费积分作废原因配置
    /// MongoDB 索引规划（需运维手工创建）：
    /// 1. ux_mallid unique：{ MallID:1 }  一商场一文档，Repo 层判重
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusDiscardReason : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 仅支持选择作废原因
        /// </summary>
        public bool OnlySelectReason { get; set; }

        /// <summary>
        /// 作废原因，最多20条
        /// </summary>
        public List<BonusDiscardReasonItem> ReasonList { get; set; }

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public BonusDiscardReason()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            OnlySelectReason = false;
            ReasonList = new List<BonusDiscardReasonItem>();
        }
    }

    /// <summary>
    /// 作废原因子项
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusDiscardReasonItem : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 原因名称
        /// </summary>
        public string ReasonName { get; set; }

        /// <summary>
        /// 是否有效
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 排序号，越小越靠前
        /// </summary>
        public int Sort { get; set; }

        public BonusDiscardReasonItem()
        {
            IsEnable = true;
            Sort = 0;
        }
    }
}
