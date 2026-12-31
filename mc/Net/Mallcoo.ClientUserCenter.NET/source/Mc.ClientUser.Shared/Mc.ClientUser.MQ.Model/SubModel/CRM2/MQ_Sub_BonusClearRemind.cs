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
    public class MQ_Sub_BonusClearRemind
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 子集团ID
        /// </summary>
        public long SubGroupID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>   
        /// 过期时间当天将要过期的积分总值
        /// </summary>
        public double CurExpireScore { get; set; }
        /// <summary>
        /// 在过期时间前要过期的总积分
        /// </summary>
        public double TotalExpireScore { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? SendTime { get; set; }
        /// <summary>
        /// 当前会员卡积分
        /// </summary>
        public double MallCardBonus { get; set; }
    }
}
