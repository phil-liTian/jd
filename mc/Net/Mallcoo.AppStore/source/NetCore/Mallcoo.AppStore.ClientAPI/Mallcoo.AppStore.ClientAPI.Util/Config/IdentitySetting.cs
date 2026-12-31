using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.AppStore.ClientAPI.Util
{
    /// <summary>
    /// 应用基础配置项
    /// </summary>
    public class IdentitySetting
    {
        /// <summary>
        /// 应用标识(建议用域名)
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 跨域策略KEY
        /// </summary>
        public string CorsPolicyKey { get; set; }
    }
}
