using Mc.MemberPro.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Raven.Data.Entity;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Entity
{
    /// <summary>
    /// 兑换码明细表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class RedeemCodeDetail : IAutoIncr<long>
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
        /// 兑换码ID
        /// </summary>
        public long RedeemCodeID { get; set; }

        /// <summary>
        /// 兑换码Code
        /// </summary>
        public string RedeemCode { get; set; }

        /// <summary>
        /// 用户ID / 下单人ID
        /// </summary>
        public long UserID { get; set; }
        
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RedeemTime { get; set; }

        /// <summary>
        /// 生成时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EnableTime { get; set; }

        /// <summary>
        /// 到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public long SkuID { get; set; }
        
        /// <summary>
        /// 兑换码兑换状态
        /// </summary>
        public RedeemCodeStatus RedeemCodeStatus { get; set; }

        /// <summary>
        /// 状态（冻结或禁用|0，正常或启用|1）
        /// </summary>
        public int Status { get; set; }

        public RedeemCodeDetail()
        {
            Status = 1;
            RedeemCodeStatus = RedeemCodeStatus.NotRedeem;
            EnableTime = DateTime.Now;
        }
    }
}
