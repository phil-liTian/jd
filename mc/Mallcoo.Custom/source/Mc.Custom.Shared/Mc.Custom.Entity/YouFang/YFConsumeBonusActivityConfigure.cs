using Mc.Custom.Entity.CommonModel;
using Mc.Custom.Enum.Common;
using Mc.Custom.Enum.YouFang;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouFang
{
    /// <summary>
    /// 合景悠方消费积分活动规则
    /// </summary>
    public class YFConsumeBonusActivityConfigure : LBaseMPEntity
    {
        /// <summary>
        /// 
        /// </summary>
        public YFConsumeBonusActivityConfigure()
        {
            CardConfigures = new List<MemberCardConfigure>();
            Commercials = new List<CommercialConfigure>();
            Shops = new List<ShopInfo>();
        }
        /// <summary>
        /// 规则编号
        /// </summary>
        public string Identifier { get; set; }
        /// <summary>
        /// 规则层级
        /// </summary>
        public ConfigureTypeEnum ConfigureType { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
        /// <summary>
        /// 活动模式
        /// </summary>
        public ActivityModelEnum ActivityModel { get; set; }
        /// <summary>
        /// 活动时间
        /// </summary>
        public List<int> ActivityTime { get; set; }
        /// <summary>
        /// 积分倍率
        /// </summary>
        public decimal Mulity { get; set; }
        /// <summary>
        /// 是否生日
        /// </summary>
        public bool ISBirthDay { get; set; }
        /// <summary>
        /// 生日模式
        /// </summary>
        public BirthDayTypeEnum BirthDayType { get; set; }
        /// <summary>
        /// 会员卡集
        /// </summary>
        public List<MemberCardConfigure> CardConfigures { get; set; }
        /// <summary>
        /// 业态集
        /// </summary>
        public List<CommercialConfigure> Commercials { get; set; }
        /// <summary>
        /// 商户集
        /// </summary>
        public List<ShopInfo> Shops { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
    }
}
