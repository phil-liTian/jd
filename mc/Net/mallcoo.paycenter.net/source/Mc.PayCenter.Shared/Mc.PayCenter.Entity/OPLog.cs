using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.PayCenter.Enum;

namespace Mc.PayCenter.Entity
{

    [BsonIgnoreExtraElements]
    public class OPLog: IEntity<string>
    {
        /// <summary>
        /// 日志ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 日志类型
        /// </summary>
        public LogType Type { get; set; }

        /// <summary>
        /// 表名
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// 操作之前的内容(存储实体)
        /// </summary>
        public Dictionary<string, string> ContentBefore { get; set; }

        /// <summary>
        /// 操作之后的内容(存储实体)
        /// </summary>

        public Dictionary<string, string> ContentAfter { get; set; }


        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OPID { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OPName { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OPTime { get; set; }


        /// <summary>
        /// 默认构造函数
        /// </summary>
        public OPLog()
        {
            OPTime = DateTime.Now;
        }
    }

    
}
