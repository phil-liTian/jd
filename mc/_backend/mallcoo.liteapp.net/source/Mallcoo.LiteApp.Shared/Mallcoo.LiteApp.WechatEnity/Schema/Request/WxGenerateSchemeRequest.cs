using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    /// <summary>
    ///  urlscheme.generate
    /// </summary>
    public class WxGenerateSchemeRequest : BaseRequest
    {
        /// <summary>
        /// 跳转到的目标小程序信息
        /// </summary>
        public jump_wxa jump_wxa { get; set; }

        /// <summary>
        /// 生成的scheme码类型，到期失效：true，永久有效：false。
        /// </summary>
        public bool is_expire { get; set; }

        /// <summary>
        /// 到期失效的scheme码的失效时间，为Unix时间戳。生成的到期失效scheme码在该时间前有效。最长有效期为1年。生成到期失效的scheme时必填
        /// </summary>
        public long expire_time { get; set; }

        /// <summary>
        /// 到期失效的 scheme 码失效类型，失效时间：0，失效间隔天数：1
        /// 目前系统中使用的都是失效时间
        /// </summary>
        public int expire_type { get; set; }

    }

    /// <summary>
    /// 跳转到的目标小程序信
    /// </summary>
    public class jump_wxa
    {
        /// <summary>
        /// 通过scheme码进入的小程序页面路径，必须是已经发布的小程序存在的页面，不可携带query。path为空时会跳转小程序主页。
        /// </summary>
        public string path { get; set; }

        /// <summary>
        /// 通过scheme码进入小程序时的query，最大1024个字符，只支持数字，大小写英文以及部分特殊字符：!#$&'()*+,/:;=?@-._~
        /// </summary>
        public string query { get; set; }
    }
}
