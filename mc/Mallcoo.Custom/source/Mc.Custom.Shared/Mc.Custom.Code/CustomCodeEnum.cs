using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Code
{
    public enum CustomCodeEnum
    {
        [Description("车辆已进场")]
        CarComeIn = 1001,

        [Description("车辆已出场")]
        CarComeOut = 10002
    }

    public enum RechargeStatus
    {
        /// <summary>
        /// 待充值|1
        /// </summary>
        WaitRecharge = 1,

        /// <summary>
        /// 已充值|2
        /// </summary>
        Recharged = 2,

        /// <summary>
        /// 充值失败|-2
        /// </summary>
        RechargeFail = -2
    }

    public enum QRNavigatorBizTypeEnum
    {
        [Description("商户")]
        QRNavigatorBizTypeShop = 1,

        [Description("停车位")]
        QRNavigatorBizTypePark = 2
    }

}
