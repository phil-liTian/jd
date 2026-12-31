using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response
{
    /// <summary>
    /// 通联支付
    /// </summary>
    public class AllinPayResponse<T>
    {
        /// <summary>
        /// 网关返回码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 网关返回码描述
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 返回参数的集合
        /// </summary>
        public string data { get; set; }

        public T currentData { get; set; }

        public bool isSuccess()
        {
            return code == "0";
        }
    }
}
