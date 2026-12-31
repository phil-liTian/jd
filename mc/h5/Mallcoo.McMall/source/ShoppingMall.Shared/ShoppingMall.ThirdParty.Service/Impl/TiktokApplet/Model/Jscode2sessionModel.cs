using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model
{
    /// <summary>
    /// 获取会话密钥
    /// </summary>
    public class Jscode2sessionModel: TiktokAppletBaseModel
    {
        /// <summary>
        /// 匿名用户在当前小程序的 ID，如果请求时有 anonymous_code 参数才会返回
        /// </summary>
        public string anonymous_openid { get;set; }

        /// <summary>
        /// 用户在当前小程序的 ID，如果请求时有 code 参数才会返回
        /// </summary>
        public string openid { get; set; }

        /// <summary>
        /// 会话密钥，如果请求时有 code 参数才会返回
        /// </summary>
        public string session_key { get; set; }

        /// <summary>
        /// 用户在小程序平台的唯一标识符，请求时有 code 参数才会返回。如果开发者拥有多个小程序，可通过 unionid 来区分用户的唯一性。
        /// </summary>
        public string unionid { get; set; }
    }
}
