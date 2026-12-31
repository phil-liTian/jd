using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.Shopping
{
    public class ShoppingCMSReponse
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public Exception Exception { get; set; }
    }
    public class ShoppingCMSReponse<T> : ShoppingCMSReponse
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }
}
