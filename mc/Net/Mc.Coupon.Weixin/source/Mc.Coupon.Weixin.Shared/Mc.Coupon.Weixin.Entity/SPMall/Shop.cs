using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.Entity.SPMall
{
    /// <summary>
    /// 商家简略信息
    /// </summary>

    [BsonIgnoreExtraElements]
    public class Shop : IAutoIncr<long>
    {
        /// <summary>
        ///商家ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商家名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///商家Logo
        /// </summary>
        public string Logo { get; set; }
    }
}