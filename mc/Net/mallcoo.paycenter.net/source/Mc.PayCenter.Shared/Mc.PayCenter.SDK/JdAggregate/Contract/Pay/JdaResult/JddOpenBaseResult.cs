using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{

    public class JddOpenBaseResult
    {
        public string code { get; set; }

        public string msg { get; set; }

        public bool isSuccess()
        {
            return true;
        }
    }

    /// <summary>
    ///  京东开放平台相关接口的结果集父类
    ///  注意这边是输出的body，不包含header，header额外去处理
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class JddOpenBaseResult<T> : JddOpenBaseResult
    {
        /// <summary>
        /// 请求返回数据
        /// </summary>
        public T data { get; set; }
    }
}
