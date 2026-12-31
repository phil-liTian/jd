using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum.Navigation
{
    /// <summary>
    /// 导航模式
    /// </summary>
    public enum RouteMode
    {
        //fixme -------分别用0x000000001，0x000000010，0x000000100，0x000001000代替，可以计算模式组合一起
        //modeBusDefault = 0,
        //modeBusSaveMoney = 1,
        //modeBusLeaseChange = 2,
        //modeBusLeaseWalk = 3,
        //modeBusMostComfortable = 4,
        //modeDrivingDefault = 10,
        //modeDrivingSaveMoney = 11,
        //modeDrivingLeastDistance = 12,
        //modeDrivingNoFastRoad = 13,
        //modeIndoorDefault = 14,

        /// <summary>
        /// 默认策略
        /// </summary>
        modeDefault = 1,
        /// <summary>
        /// 电梯优先
        /// </summary>
        modePreferElevator = 2,
        /// <summary>
        /// 扶梯优先
        /// </summary>
        modePreferEscalator = 3,
        /// <summary>
        /// 步梯优先
        /// </summary>
        modePreferStairs = 4,
    };

}
