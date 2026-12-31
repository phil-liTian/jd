using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum.OffLine
{
    /// 目前从微信那边得到的结果是有以下四种情况
    /// 1、支付前5小时内定位命中商圈边界
    /// 2、门店下单有回传在所属商圈门店编号
    /// 3、停车到场
    /// 4、无圈外交易的单店
    public enum BoundayCrossType
    {
        [Description("None")]
        None,

        [Description("打开商圈小程序")]
        LocationIn,

        [Description("门店下单回传商圈门店编号")]
        PosIn,

        [Description("停车到场")]
        CardIn,

        [Description("无圈外交易的单店")]
        OwnUseMchNo,
    }
}
