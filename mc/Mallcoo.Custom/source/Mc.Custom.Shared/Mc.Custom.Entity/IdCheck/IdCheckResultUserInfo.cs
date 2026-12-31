using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.IdCheck
{
    /// <summary>
    /// 实名认证返回信息
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class IdCheckResultUserInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long UID { get; set; }
        public long MallID { get; set; }
        public string realName { get; set; }
        public string cardNo { get; set; }
        public detail details { get; set; }
    }

    public class detail
    {
        public string addrCode { get; set; }
        public string birth { get; set; }
        public byte sex { get; set; }
        public int length { get; set; }
        public string checkBit { get; set; }
        public string addr { get; set; }
        public string province { get; set; }
        public string city { get; set; }
        public string area { get; set; }
    }
}
