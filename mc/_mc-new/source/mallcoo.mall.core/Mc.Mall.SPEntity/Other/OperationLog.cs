using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 操作日志
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OperationLog : IEntity<string>
    {
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 操作类型（1新增,2修改,3删除）
        /// </summary>
        public int OperationType { get; set; }
        /// <summary>
        /// 操作表名
        /// </summary>
        public string TableName { get; set; }
        /// <summary>
        /// 操作之前的内容(存储实体)        
        /// </summary>       
        public object ContentBefore { get; set; }

        /// <summary>    
        /// 操作之后的内容(存储实体)      
        /// </summary>       
        public object ContentAfter { get; set; }
         
        /// <summary>        
        /// 操作人ID       
        /// </summary>        
        public long OperatingID { get; set; }

        /// <summary>        
        /// 操作人姓名       
        /// </summary>       
        public string OperatingName { get; set; }

        /// <summary>        
        /// 操作时间        
        /// </summary>        
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperatingTime { get; set; }
        public OperationLog()
        {
            OperatingTime = DateTime.Now;
        }
    }
}
