using ShoppingMall.ClientApp.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    /// <summary>
    /// 接口返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Result
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public List<Exception> Exception { get; set; }

        public Result()
        {
            Code = CodeEnum.Success;
            Message = "";
            Exception = null;
        }
    }

    public class Result<T> : Result
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }

    public class Result<T, T2> : Result<T>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T2 Data2 { get; set; }
    }


    public class Result<T, T2, T3> : Result<T, T2>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T3 Data3 { get; set; }
    }

    public class Result<T, T2, T3, T4> : Result<T, T2, T3>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T4 Data4 { get; set; }
    }

    public class Result<T, T2, T3, T4, T5> : Result<T, T2, T3, T4>
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T5 Data5 { get; set; }
    }
}
