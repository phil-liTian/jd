using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 服务提供方类型
    /// </summary>
    public enum PushMsgProviderType:int
    {
        /// <summary>
        /// Umeng deviceToken由umeng服务系统生成，同一台设备同一个应用devicetoken会产生变化
        /// 设备device-token变化有两种最可能的情况: 一种是设备卸载过，又重新安装，token可能会变化；
        /// 另一种是设备没有SD卡，设备id变化导致的device-token变化
        /// token有必要check和update
        /// </summary>
        Umeng = 1,

        /// <summary>
        /// apple apns device token 同一设备有可能会发生变化。
        /// 1.升级系统device token有可能变化，确认的是升级到iOS5会变化，猜测是升级大的系统版本后device token会变化。
        /// 2.抹掉所有内容和设置，reset设备后，device token会变化。
        /// 3.恢复一个非本机的备份后，device token会变化。
        /// 4.device token会过期
        /// token有必要check和update
        /// </summary>
        Apns = 2
    }
}
