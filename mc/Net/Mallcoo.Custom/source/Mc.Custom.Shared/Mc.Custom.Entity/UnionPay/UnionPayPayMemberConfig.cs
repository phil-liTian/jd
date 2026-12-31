using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.UnionPay
{
    public class UnionPayPayMemberConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        /// <summary>
        /// 商户识别码
        /// </summary>
        public string MctCode { get; set; }
        public string AppId { get; set; }
        public string AppKey { get; set; }
        //public string CA { get; set; }
        //public string CAPassword { get; set; }
        public string PrivateKey { get; set; }
    }
}
