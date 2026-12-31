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
    /// IGC商场积分优惠规则
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class IGCDiscountBonusRule : IAutoIncr<long>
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
        ///车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 智选
        /// </summary>
        public bool IsIntellegent { get; set; }

        /// <summary>
        /// 商场积分优惠规则
        /// </summary>
        public List<MallBonusRule> BonusRuleList { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 无参构造
        /// </summary>
        public IGCDiscountBonusRule()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }

    /// <summary>
    /// 商场积分
    /// </summary>
    public class MallBonusRule
    {
        /// <summary>
        /// 使用积分
        /// </summary>
        public int UseBonus { get; set; }

        /// <summary>
        /// 减免小时
        /// </summary>
        public int ReductionHour { get; set; }
    }
}
