using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 多个商场共用一个微信公众号
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WeixinShareApp : BaseCommonEntity
    {
        /// <summary>
        /// 微信公众号所在的商场ID
        /// </summary>
        public long AppMallID { get; set; }
    }
}
