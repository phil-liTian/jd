using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 淘宝开放平台商圈授权信息ViewModel
    /// </summary>
    public class TaobaoAuthInfoViewModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long? ID { get; set; }

        /// <summary>
        /// 是否授权
        /// </summary>
        public bool IsAuthorized { get; set; }
        /// <summary>
        /// 授权账号信息
        /// </summary>
        public string AppInfo { get; set; }
    }
}