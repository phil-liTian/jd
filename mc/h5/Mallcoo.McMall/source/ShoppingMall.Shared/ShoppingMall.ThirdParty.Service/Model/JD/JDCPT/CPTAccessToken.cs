using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT
{
    /// <summary>
    /// AccessToken - 回参
    /// </summary>
    public class CPTAccessTokenResponse
    {
        /// <summary>
        /// 0 表示成功
        /// </summary>
        public long code { get; set; }

        /// <summary>
        /// 错误原因，只有失败时才有值
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 调接口使用
        /// </summary>
        public string access_token { get; set; }

        /// <summary>
        /// AccessToken 过期时，刷新使用
        /// </summary>
        public string refresh_token { get; set; }

        /// <summary>
        /// accessToken 的过期时间，毫秒级别,有效期 24 小时
        /// </summary>
        public string expires_in { get; set; }

    }
}
