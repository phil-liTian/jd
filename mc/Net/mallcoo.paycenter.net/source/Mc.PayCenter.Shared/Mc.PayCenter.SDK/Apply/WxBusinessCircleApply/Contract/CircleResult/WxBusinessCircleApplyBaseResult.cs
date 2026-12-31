using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircleApply
{

    /// <summary>
    /// 微信商圈收付通进件返回基类
    /// </summary>
    public class WxBusinessCircleApplyBaseResult
    {
        public string code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string message { get; set; }

        public bool IsSuccess
        {
            get
            {
                return string.IsNullOrEmpty(code);
            }
        }
    }
}
