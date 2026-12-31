using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酉无送祝福语模板
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineBlessContentTemp : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string RoundNo { get; set; }

        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }
    }
}
