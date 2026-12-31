using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.IMS
{
    /// <summary>
    /// IMS计划触达记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MarketingTaskRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }
        /// <summary>
        /// IMS营销计划ID
        /// </summary>
        public long PlanID { get; set; }
        public long UserID { get; set; }
        //public string CardNo { get; set; }
        //public string Mobile { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime Time { get; set; }
    }
}
