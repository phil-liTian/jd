using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity.PQRTCode
{
    /// <summary>
    /// 纸张模板
    /// </summary>
    public class PaperTicketTemplate : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 存储的字符串
        /// </summary>
        public Object JsonObj { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastUpdateTime { get; set; }

        /// <summary>
        /// 最后一次修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 最后一次修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 函数
        /// </summary>
        public PaperTicketTemplate()
        {
            CreateTime = DateTime.Now;
            LastUpdateTime = DateTime.Now;
        }

    }
}
