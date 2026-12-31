using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 用户礼包关系表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserGiftPackage : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }

        public long UserID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 大礼包类型
        /// </summary>
        public GiftPackageType GiftPackageType { get; set; }
        /// <summary>
        /// 大礼包名称
        /// </summary>
        public string GiftPackageName { get; set; }
        /// <summary>
        /// 大礼包ID
        /// </summary>
        public long GiftPackageID { get; set; }
        /// <summary>
        /// 大礼包关联优惠ID
        /// </summary>
        public long GiftPackageRefID { get; set; }
        /// <summary>
        /// 是否已领取
        /// </summary>
        public bool IsGet { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? GetTime { get; set; }

        public UserGiftPackage()
        {
            CreateTime = DateTime.Now;
        }

    }
}
