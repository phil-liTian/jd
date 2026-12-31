using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Response
{
    /// <summary>
    /// 服务返回结果
    /// </summary>
    public class FuluBaseReponse<T>
    {
        /// <summary>
        /// 状态码，成功200
        /// </summary>
        public int code { get; set; }

        /// <summary>
        /// 错误信息
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        public string sign { get; set; }

        /// <summary>
        /// 数据体
        /// </summary>
        public T data { get; set; }

        public bool IsSuccess()
        {
            return this.code == 200;
        }
    }
}
