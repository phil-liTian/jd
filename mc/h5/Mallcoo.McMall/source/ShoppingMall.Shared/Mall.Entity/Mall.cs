using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mall.Entity
{
    [BsonIgnoreExtraElements]
    public class Mall : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 集团商场id
        /// </summary>
        public long? GroupID { get; set; }

        ///// <summary>
        ///// 集团商场是否使用自有crm，默认是false
        ///// </summary>
        //public bool GroupMallUseOwnCRM { get; set; }
    }
}
