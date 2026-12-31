using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 收集信息类型
    /// </summary>
    public enum AncillaryInfoType
    {
        /// <summary>
        /// 无
        /// </summary>
        [Description("无")]
        None =0,
        /// <summary>
        /// 宠物管理
        /// </summary>
        [Description("宠物管理")]
        Pets =1,
        /// <summary>
        /// 白领认证
        /// </summary>
        [Description("白领认证")]
        WhiteCollarCert=2,
        /// <summary>
        /// 其他
        /// </summary>
        [Description("其他")]
        Other =99,
    }
}
