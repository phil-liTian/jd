using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaGetPageResponse : BaseResponse
    {
        /// <summary>
        /// page_list 页面配置列表
        /// </summary>
        public List<string> page_list { get; set; }
    }
}
