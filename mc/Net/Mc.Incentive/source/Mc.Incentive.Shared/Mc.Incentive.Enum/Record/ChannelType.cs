using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Enum.Record
{
    /// <summary>
    /// 渠道类型
    /// </summary>
    [Description("渠道类型")]
    public enum ChannelType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错 | 0
        /// </summary>
        [Description("")]
        None = 0,

        /// <summary>
        /// 开放平台 | 1
        /// </summary>
        [Description("开放平台")]
        OpenPlatform = 1,

        /// <summary>
        /// IMS智能营销 | 2
        /// </summary>
        [Description("IMS智能营销")]
        IMS = 2,

        /// <summary>
        /// 抽奖 | 3
        /// </summary>
        [Description("抽奖")]
        Lottery = 3,

        /// <summary>
        /// 勋章 | 4
        /// </summary>
        [Description("勋章")]
        Medal = 4,

        /// <summary>
        /// 邀请有礼 | 5
        /// </summary>
        [Description("邀请有礼")]
        InvitingActivity = 5,
    }
}
