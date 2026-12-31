using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 卡样模板与第三方平台关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberCardConfigSNS : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡样ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 会员卡背景Url(暂时只有云闪付使用)
        /// </summary>
        public string BackgroundPictureUrl { get; set; }

        /// <summary>
        /// 软删标记。本期不把 3.0 卡样记录置为 true，新旧模板只靠 CardVersion 区分
        /// </summary>
        public bool IsDeleted { get; set; }

        /// <summary>
        /// 记录所属版本。30 为卡样级，31 为项目级合并模板
        /// </summary>
        public int CardVersion { get; set; }

        public MemberCardConfigSNS()
        {
            CreateTime = DateTime.Now;
            IsDeleted = false;
            CardVersion = 30;
        }

    }
}
