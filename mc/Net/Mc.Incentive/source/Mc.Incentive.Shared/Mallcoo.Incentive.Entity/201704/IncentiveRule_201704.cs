using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity._201704
{
    /// <summary>
    /// 2017年4月临时满赠规则
    /// </summary>
    [BsonIgnoreExtraElements]
    public class IncentiveRule_201704 : IAutoIncr<long>
    {
        /// <summary>
        /// 临时满赠规则ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 满赠名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 规则集合
        /// </summary>
        public List<Rule_201704> RuleList { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 是否为新用户专享
        /// </summary>
        public bool IsNewUser { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public IncentiveRule_201704()
        {
            RuleList = new List<Rule_201704>();
        }
    }

    /// <summary>
    /// 规则集合
    /// </summary>
    public class Rule_201704
    {
        /// <summary>
        /// 消费金额
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 发券数量
        /// </summary>
        public int SendCouponCount { get; set; }
    }
}
