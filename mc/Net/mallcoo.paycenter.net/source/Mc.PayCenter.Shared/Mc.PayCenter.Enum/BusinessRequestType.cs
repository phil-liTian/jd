using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 电商收付通请求类型
    /// </summary>
    public enum BusinessRequestType
    {
        [Description("空")]
        None = 0,
        /// <summary>
        /// 微信申请进件
        /// </summary>
        [Description("微信申请进件")]
        WxApplyMent = 1,
        /// <summary>
        /// 微信修改结算
        /// </summary>
        [Description("微信修改结算")]
        WxModifySettlement = 2,

        /// <summary>
        /// 获取电商收付通账单
        /// </summary>
        [Description("获取电商收付通账单")]
        WxBusinessCircleBill = 3,
    }
}
