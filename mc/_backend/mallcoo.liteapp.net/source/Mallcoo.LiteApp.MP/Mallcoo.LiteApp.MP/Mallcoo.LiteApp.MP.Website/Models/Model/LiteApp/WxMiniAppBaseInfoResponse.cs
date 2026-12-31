using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class WxMiniAppBaseInfoResponse
    {
        public HeadImageInfoEntity head_image_info { get; set; }

        /// <summary>
        /// 小程序名称
        /// </summary>
        public string nickname { get; set; }

        public string principal_name { get; set; }

        /// <summary>
        /// 是否资质认证
        /// </summary>
        public WxVerifyInfoEntity wx_verify_info { get; set; }
    }

    public class WxVerifyInfoEntity
    {
        /// <summary>
        /// 是否资质认证
        /// </summary>
        public bool qualification_verify { get; set; }
    }

    public class HeadImageInfoEntity
    {
        public string head_image_url { get; set; }
    }
}