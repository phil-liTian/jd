using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BirthdayGift
{
    /// <summary>
    ///  券领取记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ReceiveCouponRecord : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键 分组ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 券领取记录 编号
        /// </summary>
        [SubDisplayName("领取记录编号", 0)]
        public string RecordNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        [SubDisplayName("用户ID", 1)]
        public long UID { get; set; }

        /// <summary>
        /// 领取券的规则ID
        /// </summary>
        [SubDisplayName("券配置ID", 6)]
        public long CouponRulesID { get; set; }

        /// <summary>
        /// 已领取 券分组ID
        /// </summary>
        [SubDisplayName("券分组ID", 7)]
        public long CouponGroupID { get; set; }

        /// <summary>
        /// 领取时用户卡等级ID
        /// </summary>
        public long CardID { get; set; }

        /// <summary>
        /// 券投放渠道 27：生日礼遇  28：升级礼遇
        /// </summary>
        [SubDisplayName("券投放渠道", 8)]
        public string CouponChannelStr { get; set; }

        public long CouponChannel { get; set; }

        /// <summary>
        /// 领取时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        [SubDisplayName("领取时间", 9)]
        public DateTime CreateTime { get; set; }

        #region 新增
        /// <summary>
        /// 会员卡号
        /// </summary>
        [SubDisplayName("会员卡号", 2)]
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡级
        /// </summary>
        [SubDisplayName("会员卡级", 4)]
        public string CardTitle { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        [SubDisplayName("用户手机号", 3)]
        public string Mobile { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        [SubDisplayName("券码", 5)]
        public string CouponVCode { get; set; }

        
        #endregion

    }


}
