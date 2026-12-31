using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WS
{
    public class WSConvertMemSign : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set ; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public long UID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string VipCarNo { get; set; }

        /// <summary>
        /// 会员手机
        /// </summary>
        public string VipMobile { get; set; }

        /// <summary>
        /// 积点签约时间
        /// </summary>
        public DateTime SignTime { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
}
