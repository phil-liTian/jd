using Mc.PayCenter.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    /// <summary>
    /// 京东聚合附件记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdaShopAttachRecord :IEntity<String>
    {
        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 账户Id
        /// </summary>
        public long AccountId { get; set; }

        /// <summary>
        /// 附件类型
        /// </summary>
        public JdAAttachType AttachType { get; set; }
        /// <summary>
        /// 猫酷附件URl
        /// </summary>
        public string MallUrl { get; set; }
        /// <summary>
        /// 京东附件Url
        /// </summary>
        public string JdUrl { get; set; }
        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// 附件编号
        /// </summary>
        public string AttachNum { get; set; }

        /// <summary>
        /// 附件上传状态
        /// </summary>
        public ApplyAttachUploadState Status { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
    }
}
