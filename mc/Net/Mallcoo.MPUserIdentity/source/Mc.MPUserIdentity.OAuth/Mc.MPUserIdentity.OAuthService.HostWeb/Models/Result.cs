using Mc.MPUserIdentity.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.OAuthService.HostWeb.Models
{
    /// <summary>
    /// 接口返回结果
    /// </summary>
    public class Result
    {
        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        public OAuthCodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 异常
        /// </summary>
        public Exception Exception { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }

        /// <summary>
        /// 签名字符串
        /// </summary>
        public string Signature { get; set; }

        public Exception Throw()
        {
            if (this.Code == OAuthCodeEnum.Error)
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
            this.Code = OAuthCodeEnum.Error;
            this.Exception = ex;
            this.Message = ex.Message;
        }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public Result()
        {
            Code = OAuthCodeEnum.Success;
            TimeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        /// <summary>
        /// 生成签名字符串
        /// </summary>
        /// <param name="PrivateKey">私钥</param>
        public void GenerateSignature(string PrivateKey)
        {
            this.Signature = Mallcoo.Core.Util.Common.StrToMd5(this.AppId + this.TimeStamp + PrivateKey);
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