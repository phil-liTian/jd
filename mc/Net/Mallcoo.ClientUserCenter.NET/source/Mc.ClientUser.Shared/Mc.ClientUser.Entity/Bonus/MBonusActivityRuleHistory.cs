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
    /// 消费活动积分规则匹配log
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MBonusActivityRuleHistory : IAutoIncr<long>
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
        ///用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 外部单据号,积分操作关联业务唯一ID
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 倍率
        /// </summary>
        public double Multiple { get; set; }
        /// <summary>
        /// 获得积分(倍率计算之后的数值)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 消费活动积分规则ID
        /// </summary>
        public long MBonusActivityRuleID { get; set; }
        /// <summary>
        /// 规则名称
        /// </summary>
        public string RuleName { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }


        public MBonusActivityRuleHistory()
        {
            CreateTime = DateTime.Now;
        }

    }
}
