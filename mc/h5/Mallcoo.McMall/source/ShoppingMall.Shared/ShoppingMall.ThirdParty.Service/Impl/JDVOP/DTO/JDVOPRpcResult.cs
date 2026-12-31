using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO
{
    /// <summary>
    /// 响应result
    /// </summary>
    [Serializable]
    public class JDVOPRpcResult<T>
    {
        public string ResultCode { get; set; }
        public string ResultMessage { get; set; }
        public bool Success { get; set; }

        public T Result { get; set; }
    }
}
