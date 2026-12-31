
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
    /// 商场补贴
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ParkMallAllowance : IEntity<string>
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
        /// 补贴
        /// </summary>
        public MallAllowance Allowance { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ParkMallAllowance() { }

        public ParkMallAllowance(long mid, long m, string b, string cardID, string cardNo, MallAllowance allowance, DateTime expireTime)
        {
            MallID = mid;
            UID = m;
            Mobile = b;
            CardID = cardID;
            CardNo = cardNo;
            Allowance = allowance;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            ExpireTime = expireTime;
            UpdateTime = DateTime.Now;
        }

        /// <summary>
        /// 获取hash值
        /// </summary>
        /// <returns></returns>
        public override int GetHashCode()
        {
            return string.Concat(Mobile, CardID, CardNo).GetHashCode();
        }
    }
}
