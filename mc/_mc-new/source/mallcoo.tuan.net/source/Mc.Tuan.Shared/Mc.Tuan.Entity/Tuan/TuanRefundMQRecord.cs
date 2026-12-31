using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购退款入MQ记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanRefundMQRecord : IAutoIncr<long>
    {

        [BsonId]
        public long ID
        {
            get; set;
        }
        public long MallId { get; set; }
        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundID { get; set; }
        /// <summary>
        /// 退款写入mq数据
        /// </summary>
        public string RefundJson { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
    }
}
