using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Other
{

    /// <summary>
    /// 邀请好友记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InviteRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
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
        /// 邀请数据类型
        /// </summary>
        public InviteTypeEnum InviteType { get; set; }

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 邀请人Code
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 邀请人
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 业务来源ID{开放平台：1,电商：3}  28888 | 酉无忌YOS用户邀请  28889|酉无忌YOD用户邀请  28899|酉无忌落地页用户注册开卡
        /// </summary>
        public string BusinessSourceID { get; set; }

        /// <summary>
        /// 邀请人手机号
        /// </summary>
        public string Moblie { get; set; }

        /// <summary>
        /// 被邀请人
        /// </summary>
        public long InviteeUID { get; set; }

        /// <summary>
        /// 被邀请人
        /// </summary>
        public string Invitee { get; set; }

        /// <summary>
        /// 被邀请人手机号
        /// </summary>
        public string InviteeMoblie { get; set; }

        /// <summary>
        /// 被邀请人头像
        /// </summary>
        public string InviteeAvatar { get; set; }

        /// <summary>
        /// 订单数
        /// </summary>
        public long OrderNum { get; set; }

        /// <summary>
        /// 总金额(不包括退款金额但是包括售后金额)
        /// </summary>
        public double TotalAmount { get; set; }

        /// <summary>
        /// 总积分(不包括退款金额但是包括售后金额)
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 邀请成功时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime InviteTime { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public InviteRecord() {
            InviteType = InviteTypeEnum.OpenCard;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Freezed;
        }
    }
}
