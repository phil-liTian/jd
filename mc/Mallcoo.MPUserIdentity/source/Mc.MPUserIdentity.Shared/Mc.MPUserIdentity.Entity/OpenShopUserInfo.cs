using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Entity
{
    /// <summary>
    /// 存储以商家ID开户的信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OpenShopUserInfo : IEntity<long>
    {
        /// <summary>
        /// 主键（商户ID）
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 以商家ID开户的次数
        /// </summary>
        public int OpenCount { get; set; }

    }
}
