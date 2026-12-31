using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 总限购次数记录表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SumSaleLimitsRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 购买的付费会员规格ID
        /// </summary>
        public long SpecID { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public SumSaleLimitsRecord()
        {
            CreateTime = UpdateTime = DateTime.Now;
        }
    }
}
