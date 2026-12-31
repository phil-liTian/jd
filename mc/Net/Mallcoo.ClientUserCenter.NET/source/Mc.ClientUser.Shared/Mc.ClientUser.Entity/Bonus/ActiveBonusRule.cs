#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.Enum;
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
    /// 活跃积分规则
    /// </summary>

    [BsonIgnoreExtraElements]
    public class ActiveBonusRule : IAutoIncr<long>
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
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction BonusAction { get; set; }
        /// <summary>           
        ///动作名称
        /// </summary>
        public string ActionName { get; set; }
        /// <summary>
        /// 奖励要求字段（1:全部字段|2:必填字段）
        /// </summary>
        public int RewardClaimFields { get; set; }
        /// <summary>
        /// 获得积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Weight { get; set; }
        /// <summary>
        /// 有效期起始
        /// </summary>
        public DateTime ExpTimeStart { get; set; }
        /// <summary>
        /// 有效期截止
        /// </summary>
        public DateTime ExpTimeEnd { get; set; }
        /// <summary>
        /// 会员卡类型（如金卡、银卡等）
        /// </summary>
        //public List<long> MemberCardConfigIDList;

        /// <summary>
        /// 会员卡类型（如金卡、银卡等）
        /// </summary>
        public List<MemberCardMBonusRule> MemberCardMBonusRuleList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Desc { get; set; }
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

        public ActiveBonusRule()
        {
            ExpTimeStart = DateTime.Now;
            ExpTimeEnd = DateTime.Now;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;
            RewardClaimFields = 1;
        }



    }
}
