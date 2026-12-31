using Mc.Coupon.Weixin.Enum.WxCoupon;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.Entity.Config
{
    /// <summary>
    /// 微信券核销通知第三方配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UseNoticeConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 通知类别
        /// </summary>
        public NoticeType NoticeType { get; set; }

        /// <summary>
        /// 券模板ID集合
        /// </summary>
        public List<long> RuleIDs { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PubKey { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public string IdentityID { get; set; }

        /// <summary>
        /// 接口url
        /// </summary>
        public string Url { get; set; }

        #region 通用字段

        /// <summary>
        /// 逻辑删除字段（true：已删除）
        /// </summary>
        public bool Del { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        #endregion
    }
}
