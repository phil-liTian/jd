using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.DouDian
{
    /// <summary>
    /// 抖音消息通知返回Response
    /// </summary>
    public class MsgResponse
    {
        public int code { get; set; }

        public string msg { get; set; }

        public MsgResponse()
        {
            this.code = 0;
            this.msg = "success";
        }
    }
}
