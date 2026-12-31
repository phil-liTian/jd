using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK.JdAggregate.JdaResult
{
    /// <summary>
    /// 京东聚合支付订单创建回调地址
    /// </summary>
    public class JdaBaseResult<T>
    {
        /// <summary>
        /// 响应状态
        /// </summary>
        public string result { get; set; }

        /// <summary>
        /// 异常数据
        /// </summary>
        public JdaBaseResultError error { get; set; }

        public T data { get; set; }

        /// <summary>
        /// 是否执行成功的表示
        /// </summary>
        /// <returns></returns>
        public bool IsSuccess()
        {
            return result == "success";
        }
    }

    /// <summary>
    /// 异常
    /// </summary>
    public class JdaBaseResultError
    {
        /// <summary>
        /// 异常原因
        /// </summary>
        public string errorMsg { get; set; }
    }
}
