using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Upgrade
{
    public class Custom_BonusHistory: LAPIUserinfoEntity
    {
        /// <summary>
        /// 规则id
        /// </summary>
        public long SingleConsumptionId { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime BonusTime { get; set; }
        /// <summary>
        /// 赠送积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 当前消费积分值
        /// </summary>
        public double ConsumeBonus { get; set; }
        /// <summary>
        /// 是否包含基础积分
        /// 0不包含、1包含
        /// </summary>
        public int HasBasics { get; set; }
    }
}
