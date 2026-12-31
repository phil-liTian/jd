using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 接口返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Result : ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public override CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public override string Message { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public Exception Exception { get; set; }

        public Exception Throw()
        {
            if (this.Code == CodeEnum.Error)
            {
                if (this.Exception != null)
                {
                    return this.Exception;
                }
                if (!string.IsNullOrWhiteSpace(this.Message))
                {
                    return new Exception(this.Message);
                }
                throw new Exception("异常，无具体异常");
            }
            else
            {
                throw new Exception("无权限");
            }
        }

        /// <summary>
        /// 设置异常
        /// </summary>
        /// <param name="ex"></param>
        public void SetException(Exception ex)
        {
            this.Code = CodeEnum.Error;
            this.Exception = ex;
            this.Message = ex.Message;
        }

        /// <summary>
        /// 设置错误信息
        /// </summary>
        /// <param name="msg"></param>
        public void SetError(string msg)
        {
            this.Code = CodeEnum.Error;
            this.Message = msg;
        }


        public Result()
        {
            Code = CodeEnum.Success;
        }

        public Result(CodeEnum code, string message)
        {
            Code = code;
            Message = message;
        }



        /// <summary>
        /// 设置错误信息
        /// </summary>
        /// <param name="msg"></param>
        public void SetErrorMsg(string msg)
        {
            this.Code = CodeEnum.Error;
            this.Message = msg;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static Result Error(CodeEnum code, string msg)
        {
            return new Result(code, msg);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static Result Success( string msg="")
        {
            return new Result(CodeEnum.Success, msg);
        }

    }

    public class Result<T> : Result
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }

        public static Result<T> Success(T data) {
            var result = new Result<T>();
            result.Data = data;
            result.Code = CodeEnum.Success;
            return result;
        }

        public static Result<T> Error(CodeEnum code, string msg) {
            var result = new Result<T>();
            result.Message = msg;
            result.Code = code;
            return result;
        }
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

    public class PageResult<T> : Result
    {
        public T Data { get; set; }
        public int Count { get; set; }

    }

}
