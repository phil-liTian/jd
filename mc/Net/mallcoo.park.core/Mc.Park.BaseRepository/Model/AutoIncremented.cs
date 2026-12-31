using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.BaseRepository.Model
{
    /// <summary>
    /// 自增
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIncremented : IAutoIncr<long>
    {
        public AutoIncremented()
        { }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="CollectionName">表名</param>
        /// <param name="FieldName">字段名</param>
        /// <param name="IncrementID">自增值</param>
        public AutoIncremented(string CollectionName, string FieldName, long IncrementID)
        {
            this.IncrementID = IncrementID;
            this.CollectionName = CollectionName;
            this.FieldName = FieldName;
        }
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string CollectionName;

        /// <summary>
        /// 字段名
        /// </summary>
        public string FieldName;

        /// <summary>
        /// 值
        /// </summary>
        public long IncrementID;

        /// <summary>
        /// 商场id，区分商场会员卡卡号
        /// </summary>
        public long MallID;
    }
}
