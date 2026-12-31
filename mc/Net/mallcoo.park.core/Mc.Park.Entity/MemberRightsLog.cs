using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 会员权益日志
    /// </summary>
    public class MemberRightsLog : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long PromotionID { get; set; }

        /// <summary>
        ///  券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        public MemberRightsLog()
        {
            CreateTime = DateTime.Now;
        }

        public MemberRightsLog(long mallID, long uid, string mobile, string cardNo, long pid, long ctid)
        {
            MallID = mallID;
            UID = uid;
            Mobile = mobile;
            CardNo = cardNo;
            PromotionID = pid;
            CouponID = ctid;
            CreateTime = DateTime.Now;
        }
    }
}
