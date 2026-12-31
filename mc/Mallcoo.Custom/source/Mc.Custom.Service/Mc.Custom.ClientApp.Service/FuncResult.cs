using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    /// <summary>
    /// 方法/回调返回
    /// </summary>
    public class FuncResult
    {
        /// <summary>
        /// 是否调用成功
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// 返回信息
        /// </summary>
        public string Message { get; set; }
    }
    /// <summary>
    /// 方法/回调返回
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class FuncResult<T> : FuncResult
    {
        /// <summary>
        /// 返回内容
        /// </summary>
        public T Data { get; set; }
        public FuncResult()
        {
            Success = true;
        }
    }
}
