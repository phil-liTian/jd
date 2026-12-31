using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 域名类型
    /// </summary>
    public enum DomainType
    {
        /// <summary>
        /// request 合法域名
        /// </summary>
        [Description("request合法域名")]
        Request = 1,

        /// <summary>
        /// socket 合法域名
        /// </summary>
        [Description("socket合法域名")]
        WsRequest,

        /// <summary>
        /// uploadFile  合法域名
        /// </summary>
        [Description("uploadFile合法域名")]
        Upload,

        /// <summary>
        /// downloadFile  合法域名
        /// </summary>
        [Description("downloadFile合法域名")]
        Download,

        /// <summary>
        /// 小程序业务域名
        /// </summary>
        [Description("小程序业务域名")]
        Webview
    }
}
