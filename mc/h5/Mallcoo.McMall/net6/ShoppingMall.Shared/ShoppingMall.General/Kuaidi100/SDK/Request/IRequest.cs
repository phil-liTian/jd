using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Kuaidi100.SDK.Request
{
    public interface IRequest
    {
        /// <summary>
        /// 获取请求地址
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <returns></returns>
        string GetUrl(string baseUrl);
    }
}
