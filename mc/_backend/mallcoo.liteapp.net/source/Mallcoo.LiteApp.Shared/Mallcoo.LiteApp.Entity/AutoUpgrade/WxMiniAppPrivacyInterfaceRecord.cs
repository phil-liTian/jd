using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity.AutoUpgrade
{
    /// <summary>
    /// 隐私接口申请记录表
    /// </summary>
    public class WxMiniAppPrivacyInterfaceRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
    }
}
