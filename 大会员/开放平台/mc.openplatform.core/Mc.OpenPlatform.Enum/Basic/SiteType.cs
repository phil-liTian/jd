using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Enum
{
    /// <summary>
    /// 站点类型
    /// </summary>
    [Description("站点类型")]
    public enum SiteType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 标准版后台
        /// </summary>
        [Description("标准版后台")]
        SP_MP = 1,

        /// <summary>
        /// 标准版API
        /// </summary>
        [Description("标准版API")]
        SP_API = 2,

        /// <summary>
        /// 标准版Lapp
        /// </summary>
        [Description("标准版Lapp")]
        SP_Lapp = 3,
    }
}
