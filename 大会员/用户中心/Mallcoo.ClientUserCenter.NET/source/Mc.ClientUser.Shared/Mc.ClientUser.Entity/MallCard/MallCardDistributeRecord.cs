using System;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 给第三方生成的临时卡号记录（如：美团点评会员卡的特性需要一个临时卡号关联）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardDistributeRecord : IAutoIncr<long>
    {
        /// <summary>
        /// 初始化
        /// </summary>
        public MallCardDistributeRecord()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
        }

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
        /// 首次生成的UserID，用于数据合并后的记录
        /// </summary>
        public long UserID_Bac { get; set; }

        /// <summary>
        /// 消息ID（区分请求批次）
        /// </summary>
        public string MsgID { get; set; }

        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        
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
        /// 第一次成功响应时是否为新会员
        /// </summary>
        public bool IsNewMember { get; set; }

        /// <summary>
        /// 假卡号已成功回写成真实卡号
        /// </summary>
        public bool ExternalCardRewritten { get; set; }

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? AliPayLastOpenAcceptedAt { get; set; }

        public string AliPayAuthAppID { get; set; }
        public string AliPayISVAppID { get; set; }
        public string AliPayTemplateID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

    }
}
