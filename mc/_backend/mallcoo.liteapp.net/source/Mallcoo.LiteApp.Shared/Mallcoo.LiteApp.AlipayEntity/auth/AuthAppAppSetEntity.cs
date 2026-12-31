using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.auth
{
    /// <summary>
    /// 配置 AES 密钥
    /// </summary>
    public class AuthAppAppSetEntity : BaseAlipayMiniRequest
    {
        /// <summary>
        /// 商家应用appId
        /// </summary>
        public string merchant_app_id { get; set; }
    }
}
