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
    /// 小程序认证文件，用来做普通二维码
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AuthFile : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// 认证ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 认证内容
        /// </summary>
        public string AuthContent { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
