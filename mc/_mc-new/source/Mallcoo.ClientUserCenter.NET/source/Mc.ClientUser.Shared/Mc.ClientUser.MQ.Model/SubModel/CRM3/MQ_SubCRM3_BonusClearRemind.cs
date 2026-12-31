using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.MQ.Model.SubModel
{
    /// <summary>
    /// 积分清零提醒
    /// </summary>
    public class MQ_SubCRM3_BonusClearRemind
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long projectId { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long groupId { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long userId { get; set; }
        /// <summary>
        /// 用户外部编号
        /// </summary>
        public string userRefId { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }

        /// <summary>   
        /// 过期时间当天将要过期的积分总值
        /// </summary>
        public double currentExpireBonus { get; set; }
        /// <summary>   
        /// 当前会员可用积分
        /// </summary>
        public double usableBonus { get; set; }
        /// <summary>
        /// 在过期时间前要过期的总积分
        /// </summary>
        public double totalExpireBonus { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime expireTime { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? sendTime { get; set; }
    }
}
