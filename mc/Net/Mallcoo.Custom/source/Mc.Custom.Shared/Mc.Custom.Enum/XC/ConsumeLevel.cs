using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;

namespace Mc.Custom.Enum.XC
{
    /// <summary>
    /// 消费等级
    /// </summary>
    public enum ConsumeLevel
    {
        LevelZero = 0,

        [Description("会员消费0-0.01档")]
        LevelOne = 1,

        [Description("会员消费0.01-0.02档")]
        LevelTwo = 2,

        [Description("会员消费0.02-0.03档")]
        LevelThree = 3,

        [Description("会员消费0.03-0.04档")]
        LevelFoue = 4,

        [Description("会员消费0.04-0.05档")]
        LevelFive = 5,

        [Description("会员消费0.05-0.1档")]
        LevelSix = 6,

        [Description("会员消费0.11-0.2档")]
        LevelSeven = 7,

        [Description("会员消费0.21-0.3档")]
        LevelEight = 8,

        [Description("会员消费0.31-0.4档")]
        LevelNine = 9,

        [Description("会员消费0.41-1档")]
        LevelTen = 10,
    }

}
