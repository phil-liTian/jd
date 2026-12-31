
using Mc.Park.Enum;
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
    /// 会员权益
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkMemberRight : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 状态（1|未使用，0|已使用）
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 权益
        /// </summary>
        public MemberRight Right { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// 销核方式（用户销核|0，后台销核|1）
        /// </summary>
        public int DeductType { get; set; }

        /// <summary>
        /// 销核人 ID
        /// </summary>
        public long DeductUserId { get; set; }

        /// <summary>
        /// 销核人 名称
        /// </summary>
        public string DeductUserName { get; set; }

        public ParkMemberRight() {
            Right = new MemberRight();
        }

        public ParkMemberRight(long mid, long m, string b, string cardID,string cardNo)
        {
            MallID = mid;
            UID = m;
            Mobile = b;
            CardID = cardID;
            CardNo = cardNo;
            Right = new MemberRight();
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
