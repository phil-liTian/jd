using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 积分上限
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BonusClearHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批次编号
        /// </summary>
        public string BatchID { get; set; }

        /// <summary>
        ///总积分
        /// </summary>
        public double TotalBonus { get; set; }

        /// <summary>
        /// 清除时间
        /// </summary>
        public DateTime ClearTime { get; set; }

        
    }
}
