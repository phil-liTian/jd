using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{

    public class BindTesterResponse : BaseResponse
    {
        /// <summary>
        /// 人员对应的唯一字符串
        /// </summary>
        public string userstr { get; set; }
    }

    /*
     返回码	 说明
     -1	     系统繁忙
    85001	 微信号不存在或微信号设置为不可搜索
    85002	 小程序绑定的体验者数量达到上限
    85003	 微信号绑定的小程序体验者达到上限
    85004	 微信号已经绑定
    */
}
