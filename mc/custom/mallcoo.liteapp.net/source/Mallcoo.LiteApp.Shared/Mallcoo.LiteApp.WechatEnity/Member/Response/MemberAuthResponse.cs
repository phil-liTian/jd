using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class MemberAuthResponse : BaseResponse
    {
        //人员列表
        public List<Members> members { get; set; }
    }

    public class Members
    {
        /// <summary>
        /// 人员对应的唯一字符串
        /// </summary>
        public string userstr { get; set; }


    }
}
