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
    /// 固定二维码信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OpenUserQrCode : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 二维码数据1
        /// </summary>
        public string QrID { get; set; }

        /// <summary>
        /// 二维码数据2
        /// </summary>
        public string QrString { get; set; }
             
    }
}
