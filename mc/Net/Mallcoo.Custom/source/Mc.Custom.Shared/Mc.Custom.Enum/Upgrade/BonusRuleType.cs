using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.Upgrade
{
    public enum BonusRuleType
    {
        /// <summary>
        /// 会员生日月首笔消费|1
        /// </summary>
        [Description("会员生日月首笔消费")]
        BirthdayBonusRule = 1,
    }

    /// <summary>
    /// 积分倍数 *100
    /// </summary>
    public enum Multiple
    {
        [Description("1.5倍积分")]
        OnePointFive = 150,
        [Description("2倍积分")]
        Two = 200,
        [Description("2.5倍积分")]
        TwoPointFive = 250,
        [Description("3倍积分")]
        Three = 300,
        [Description("3.5倍积分")]
        ThreePointFive = 350,
        [Description("4倍积分")]
        Four = 400,
        [Description("4.5倍积分")]
        FourPointFive = 450,
        [Description("5倍积分")]
        Five = 500,
        [Description("10倍积分")]
        Ten = 1000,
    }
}
