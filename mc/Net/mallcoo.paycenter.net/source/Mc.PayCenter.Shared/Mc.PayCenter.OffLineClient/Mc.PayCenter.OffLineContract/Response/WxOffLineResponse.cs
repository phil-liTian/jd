using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.OffLineContract.Response
{
    /// <summary>
    /// 微信商圈响应
    /// </summary>
    public class WxOffLineResponse
    {
        /// <summary>
        /// 返回状态码，成功时返回SUCCESS
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        public string message { get; set; }


        public WxOffLineResponse(string codeResult, string msg)
        {
            code = codeResult;
            message = msg;
        }

        public WxOffLineResponse() : this("SUCCESS", "ok")
        {

        }
    }
}
