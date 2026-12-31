using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity.PayAccountConfig
{
    /// <summary>
    /// 京东聚合支付进件商户附件记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JdAShopAttachRecord
    {
        /// <summary>
        ///主键ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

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
        /// 商户编号
        /// </summary>
        public string CustomerNum { get; set; }
        /// <summary>
        /// 附件编号
        /// </summary>
        public string AttachNum { get; set; }
        /// <summary>
        /// 附件类型
        /// </summary>
        public string AttachType { get; set; }
        /// <summary>
        /// 附件地址
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 京东附件地址
        /// </summary>
        public string JdAUrl { get; set; }

        #region 变更相关字段

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建者姓名
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建者ID
        /// </summary>
        public long CreateUserId { get; set; }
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

        #endregion
    }
}
