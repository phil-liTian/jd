using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;

namespace Mc.Custom.Entity.QDJinMao
{
    [Serializable]
    [BsonIgnoreExtraElements]
    //最大积分倍数
    public class JinMaoTagsBounsMax : IAutoIncr<long>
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
        /// 最大积分倍数
        /// </summary>
        public double MaxTimes { get; set; }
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
}
