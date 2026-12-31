using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.SNS
{
    /// <summary>
    /// 第三方SNS平台自动积分授权表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AutoIntegralAuthSNS : IAutoIncr<long>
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
        /// 支付宝小程序AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 猫酷用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// SNS平台用户ID
        /// </summary>
        public string OpenID { get; set; }

        /// <summary>
        /// SNS平台类型
        /// </summary>
        public SNSType SNSType { get; set; }

        #region 基础字段

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; } = DateTime.Now;

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; } = DateTime.Now;

        #endregion
    }
}