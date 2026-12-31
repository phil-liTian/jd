using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.WxBusinessCircle
{
    /// <summary>
    /// 微信商圈基础返回参数
    /// </summary>
    public class WxBusinessCircleBaseResult
    {
        public string Code { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Message { get; set; }

        public bool IsSuccess
        {
            get
            {
                return string.IsNullOrEmpty(Code);
            }
        }
    }
}
