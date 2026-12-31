using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Custom.Entity.QDJinMao
{
    /// <summary>
    /// 标签积分规则配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class JinMaoTagsBounsRule : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 猫ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleTitle { get; set; }
        /// <summary>
        /// 积分倍数
        /// </summary>
        public double BounsTimes { get; set; }
        /// <summary>
        /// 有效期开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpirStartTime { get; set; }
        /// <summary>
        /// 有效期结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpirEndTime { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public List<TagInfo> Tags { get; set; }
        /// <summary>
        /// 状态 0启用1冻结
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        ///修改时间 
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
    }
    /// <summary>
    /// 标签信息
    /// </summary>
    public class TagInfo
    {
        /// <summary>
        /// 标签ID
        /// </summary>
        public string TagID { get; set; }
        /// <summary>
        /// 标签内容
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TagTypeID { get; set; }
    }
}
