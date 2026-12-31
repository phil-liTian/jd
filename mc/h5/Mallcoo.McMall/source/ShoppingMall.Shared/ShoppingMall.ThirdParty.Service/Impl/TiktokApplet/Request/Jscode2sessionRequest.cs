using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Request
{
    /// <summary>
    /// 获取会话密钥
    /// </summary>
    public class Jscode2sessionRequest
    {
        /// <summary>
        /// 小程序 ID
        /// </summary>
        public string appid { get; set; }

        /// <summary>
        /// login 接口返回的登录凭证
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 小程序的 APP Secret
        /// </summary>
        public string secret { get; set; }

        /// <summary>
        /// login 接口返回的匿名登录凭
        /// </summary>
        public string anonymous_code { get; set; } = "";
    }

}
