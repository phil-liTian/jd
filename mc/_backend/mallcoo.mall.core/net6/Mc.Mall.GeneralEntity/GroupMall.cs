using System;
using System.Collections.Generic;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.Mall.GeneralEntity
{
    /// <summary>
    /// 集团商场（仅用于项目版）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupMall : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 集团名称
        /// </summary>
        public string GroupName { get; set; }

        /// <summary>
        /// 对应App类型
        /// </summary>
        public List<int> AppTypeList { get; set; }

    }
}
