using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YuYuan
{
    /// <summary>
    /// 小电设备
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class XiaoDianDevice : LBaseMPEntity
    {
        /// <summary>
        /// 商户id
        /// </summary>
        public long  ShopId { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public string DeviceId { get; set; }
    }
}