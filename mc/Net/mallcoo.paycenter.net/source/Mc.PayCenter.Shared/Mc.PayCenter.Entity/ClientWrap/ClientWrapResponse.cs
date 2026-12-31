using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Entity
{
    public class ClientWrapResponse
    {
        /// <summary>
        /// 返回code，1为正确
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 接口返回内容
        /// </summary>
        public string Message { get; set; }
    }

    public class ClientWrapResponse<T> : ClientWrapResponse
    {
        /// <summary>
        /// 返回值
        /// </summary>
        public T Data { get; set; }
    }
}
