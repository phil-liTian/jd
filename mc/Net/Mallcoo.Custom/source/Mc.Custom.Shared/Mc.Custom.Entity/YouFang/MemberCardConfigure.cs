using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouFang
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCardConfigure
    {
        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 卡等级名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 积分倍率
        /// </summary>
        public decimal Mulity { get; set; }
    }
}
