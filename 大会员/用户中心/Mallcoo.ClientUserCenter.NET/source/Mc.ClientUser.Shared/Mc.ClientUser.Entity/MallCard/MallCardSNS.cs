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
    /// 会员与第三方SNS平台关联
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardSNS : IAutoIncr<long>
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
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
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
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        //public Status SNSStatus { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        public string AliPayAuthAppID { get; set; }
        public string AliPayISVAppID { get; set; }
        public string AliPayAppliedTemplateID { get; set; }
        public string AliPayRequiredTemplateID { get; set; }
        public bool AliPayMigrationPending { get; set; }
        public int AliPaySourceVersion { get; set; }
        public long AliPayMigrationTaskID { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AliPayNextCompensationTime { get; set; }
        public string AliPayCardUpdateToken { get; set; }
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AliPayCardUpdateExpiresAt { get; set; }
        public long AliPayCardUpdateVersion { get; set; }
        public MallCardSNS()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            //SNSStatus = Status.Normal;
        }

    }
}
