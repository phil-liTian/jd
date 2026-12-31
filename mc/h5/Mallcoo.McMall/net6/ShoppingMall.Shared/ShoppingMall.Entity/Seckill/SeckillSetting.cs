using MongoDB.Bson.Serialization.Attributes;
using System;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class SeckillSetting : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否显示首页秒杀
        /// </summary>
        public bool IsDisplayIndex { get; set; }

        /// <summary>
        /// 是否开启商户秒杀
        /// </summary>
        public bool OpenShopSetting { get; set; }

        /// <summary>
        /// 是否开启商场审核
        /// </summary>
        public bool OpenAudit { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        #endregion
    }
}
