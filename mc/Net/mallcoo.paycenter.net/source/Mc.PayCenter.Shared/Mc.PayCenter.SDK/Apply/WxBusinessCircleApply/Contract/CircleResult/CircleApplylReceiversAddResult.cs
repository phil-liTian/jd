using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{
    /// <summary>
    /// 添加分账接收方返回体
    /// </summary>
    public class CircleApplylReceiversAddResult : WxBusinessCircleApplyBaseResult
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
