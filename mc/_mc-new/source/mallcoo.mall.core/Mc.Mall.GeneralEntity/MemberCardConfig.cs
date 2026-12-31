using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    [BsonIgnoreExtraElements]
    public class MemberCardConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID;

        /// <summary>
        ///会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? MallGroupID { get; set; }
        
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
