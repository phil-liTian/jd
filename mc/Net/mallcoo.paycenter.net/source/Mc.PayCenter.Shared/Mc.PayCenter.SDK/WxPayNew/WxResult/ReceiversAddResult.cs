using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxPayNew.WxResult
{
    public class ReceiversAddResult : WxPayNewBaseResult
    {
        /// <summary>
        /// 接收方类型
        /// </summary>
        public string type { get; set; }

        /// <summary>
        /// 接收方账号
        /// </summary>
        public string account { get; set; }
    }
}
