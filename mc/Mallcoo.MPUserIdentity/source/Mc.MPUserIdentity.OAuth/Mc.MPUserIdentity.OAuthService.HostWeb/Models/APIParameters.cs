using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Models
{
    /// <summary>
    /// API参数
    /// </summary>
    public class APIParameters
    {
        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// 签名字符串
        /// </summary>
        public string Signature { get; set; }
    }

    public class APIParameters<T> : APIParameters
    {
        /// <summary>
        /// 传入数据（格式为JSON）
        /// </summary>
        public T Data { get; set; }
    }
}