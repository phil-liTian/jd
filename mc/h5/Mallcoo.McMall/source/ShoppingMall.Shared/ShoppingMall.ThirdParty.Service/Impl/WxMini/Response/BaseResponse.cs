using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini.Response
{
    /// <summary>
    /// 基础类型
    /// </summary>
    public class BaseResponse
    {
        /// <summary>
        /// 错误码
        /// </summary>
        public int errcode { get;set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string errmsg { get;set; }

        /// <summary>
        /// 运力返回的错误码
        /// </summary>
        public int delivery_resultcode { get;set; }

        /// <summary>
        /// 运力返回的错误信息
        /// </summary>
        public string delivery_resultmsg { get;set; }

        public bool IsSuccess() {
            return errcode == 0; 
        }
    }
}
