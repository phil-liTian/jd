using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class ExperienceManageRequest
    {
        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 绑定微信ID
        /// </summary>
        public string BindWechatId { get; set; }

        /// <summary>
        /// 解绑用户ID
        /// </summary>
        public string UnBindWechatId { get; set; }
    }

    public class AliExperienceManageRequest
    {
        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 绑定微信ID
        /// </summary>
        public string BindAliId { get; set; }

        public string Role { get; set;}
    }
}