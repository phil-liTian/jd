using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Import
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ImportTempRecord<TEntity> : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// 0:待导入,1:已导入,2:导入失败
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// 待导入数据
        /// </summary>
        public TEntity Data { get; set; }
    }
}
