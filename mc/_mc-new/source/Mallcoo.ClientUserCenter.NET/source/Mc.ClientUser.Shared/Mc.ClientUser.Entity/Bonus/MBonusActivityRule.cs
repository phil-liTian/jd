using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 消费积分活动规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MBonusActivityRule : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        ///规则层级
        /// </summary>
        public MBonusRuleLevel RuleLevel { get; set; }

        /// <summary>
        /// 是否独享
        /// </summary>
        public bool EnjoyAlone { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public long Weight { get; set; }

        /// <summary>
        /// 倍率
        /// </summary>
        public double Multiple { get; set; }

        /// <summary>
        /// 开始日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束日期
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 会员卡类型（如金卡、银卡等）
        /// </summary>
        public List<long> MemberCardConfigIDList { get; set; }

        /// <summary>
        ///业态IDList
        /// </summary>
        public List<long> MallCategoryIDList { get; set; }

        /// <summary>
        ///商户IDList
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 是否生日
        /// </summary>
        public bool ISBirthDay { get; set; }
        /// <summary>
        /// 生日积分类型
        /// </summary>
        public BirthDayType BirthDayType { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        public MBonusActivityRule()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            EnjoyAlone = false;
        }


    }
}
