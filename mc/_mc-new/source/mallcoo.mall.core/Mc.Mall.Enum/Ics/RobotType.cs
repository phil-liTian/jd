using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.Ics
{
    public enum RobotType
    {
        /// <summary>
        /// 在线对话机器人 | 1
        /// </summary>
        [Description("在线对话机器人")]
        OnlineDialog = 1,

        /// <summary>
        /// 语音应答机器人 | 2
        /// </summary>
        [Description("语音应答机器人")]
        IVR = 2,

    }
}
