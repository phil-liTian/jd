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
    /// 集团商场用户礼包关系表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GroupUserGiftPackage : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long ProjectType { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long? GroupID { get; set; }
        /// <summary>
        /// 子集团ID
        /// </summary>
        public long? SubGroupID { get; set; }
        /// <summary>
        /// 会员池ID
        /// </summary>
        public long? BusinessPoolID { get; set; }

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

        public GroupUserGiftPackage()
        {
            CreateTime = DateTime.Now;
        }

    }
}
