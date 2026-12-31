using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.CustomMiniProgramModule
{
    /// <summary>
    /// 定制小程序模块类型
    /// </summary>
    public enum CustomMiniProgramModuleNameEnum
    {
        /// <summary>
        /// 空模块
        /// </summary>
        [Description("空模块")]
        CustomMiniProgramModuleItemModel,
        /// <summary>
        /// 跳转微信客服模块
        /// </summary>
        [Description("跳转微信客服模块")]
        GoToWechatCustomerServiceModule,
    }
}
