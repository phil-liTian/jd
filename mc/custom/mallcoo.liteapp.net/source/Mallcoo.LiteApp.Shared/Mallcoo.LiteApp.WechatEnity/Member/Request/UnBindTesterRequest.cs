using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class UnBindTesterRequest : BaseRequest
    {
        //微信号
        public string wechatid { get; set; }

        //人员对应的唯一字符串（可通过获取体验者api获取已绑定人员的字符串，userstr和wechatid填写其中一个即可）
        public string userstr { get; set; }
    }
}
