using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response
{
    /// <summary>
    /// 统一返回结果
    /// </summary>
    public class McOpenResponse<T>
    {
        /// <summary>
        /// 1 成功
        /// </summary>
        public int Code { get; set; }


        public T Data { get; set; }


        public string Message { get; set; }
    }
}
