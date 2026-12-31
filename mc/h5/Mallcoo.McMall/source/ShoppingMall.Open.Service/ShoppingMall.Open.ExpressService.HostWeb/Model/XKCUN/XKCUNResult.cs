using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;

namespace ShoppingMall.Open.ExpressService.HostWeb.Model.XKCUN
{
    /// <summary>
    /// 享库存
    /// </summary>
    public class XKCUNResult
    {
        /// <summary>
        /// 享库存回调返回结果
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static HttpResponseMessage Result(string msg) {
            return new HttpResponseMessage { Content = new StringContent(msg, Encoding.GetEncoding("UTF-8"), "text/plain") };
        }
    }
}