using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 券使用按钮动作类型
    /// </summary>
    [Description("按钮动作")]
    public enum UseButtonType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错 | 0
        /// </summary>
        [Description()]
        None = 0,

        /// <summary>
        /// 自定义Url | 1
        /// </summary>
        [Description("自定义Url")]
        CustomUrl = 1,
    }
}