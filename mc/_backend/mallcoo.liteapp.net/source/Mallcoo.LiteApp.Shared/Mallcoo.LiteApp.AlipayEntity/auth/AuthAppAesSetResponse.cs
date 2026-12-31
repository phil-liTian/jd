using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.auth
{
    /// <summary>
    /// 授权应用aes密钥设置
    /// </summary>
    public class AuthAppAesSetResponse : BaseAlipayMiniResponse
    {
        /// <summary>
        /// 商家应用AES KEY密文，需要ISV使用三方应用配置的AES密钥内容进行解密
        /// </summary>
        public string aes_key { get; set; }
    }
}
