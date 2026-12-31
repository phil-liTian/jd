using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class GetAccountBasicInfoResponse : BaseResponse
    {
        public HeadImageInfo head_image_info { get; set; }

        public string nickname { get; set; }

        public string principal_name { get; set; }

        /// <summary>
        /// 是否资质认证
        /// </summary>
        public WxVerifyInfo wx_verify_info { get; set; }
    }


    public class WxVerifyInfo
    {
        /// <summary>
        /// 是否资质认证
        /// </summary>
        public bool qualification_verify { get; set; }
    }


    public class HeadImageInfo
    {
        public string head_image_url { get; set; }
    }
}
