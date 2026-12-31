using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 小程序设置普通二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class QRCodeBusinessConfig : BaseEntity, IEntity<string>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否小程序级别普通二维码
        /// 为小程序通用码服务
        /// </summary>
        public bool IsAppLevel { get; set; }

        /// <summary>
        /// 二维码规则
        /// </summary>
        public string UrlParam { get; set; }

    }
}
