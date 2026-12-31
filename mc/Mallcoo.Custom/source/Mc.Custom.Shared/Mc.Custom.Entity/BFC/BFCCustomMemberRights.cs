using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BFC
{
    /// <summary>
    /// BFC定制会员权益
    /// </summary>
    public class BFCCustomMemberRights:LBaseMPEntity
    {
        /// <summary>
        /// 首图
        /// </summary>
        public string Img1 { get; set; }
        /// <summary>
        /// 中间图
        /// </summary>
        public string Img2 { get; set; }
        /// <summary>
        /// 尾图
        /// </summary>
        public string Img3 { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<MenberLevelPutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }
        /// <summary>
        /// 到期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 状态0下线1上线
        /// </summary>
        public int Status{ get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 活动编号
        /// </summary>
        public string ActivityNo { get; set; }
        /// <summary>
        /// 可以领取次数
        /// </summary>
        public int CanCount { get; set; }
    }

    /// <summary>
    /// 会员等级对应券
    /// </summary>
    public class MenberLevelPutInCoupon: PutInCoupon
    {

        /// <summary>
        /// 会员等级
        /// </summary>
        public string AlMenberLevel { get; set; }
        public int ThirdPartyItemID { get; set; }
    }
}
