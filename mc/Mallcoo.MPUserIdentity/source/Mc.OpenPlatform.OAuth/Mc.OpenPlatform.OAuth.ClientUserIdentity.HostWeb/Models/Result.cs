using Mc.OpenPlatform.Code;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.OpenPlatform.OAuth.ClientUserIdentity.HostWeb.Models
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
        /// 消息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        public string TimeStamp { get; set; }


        /// <summary>
        /// 默认构造函数
        /// </summary>
        public Result()
        {
            Code = OAuthCodeEnum.Success;
        }

        /// <summary>
        /// 设置【结果编码】和【错误消息】
        /// </summary>
        /// <param name="oace">第三方授权登录代码枚举</param>
        public void SetCodeAndMessge(OAuthCodeEnum oace)
        {
            this.Code = oace;
            this.Message = oace.Description();
            this.TimeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        }
    }

    /// <summary>
    /// 接口返回结果
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class Result<T> : Result
    {
        /// <summary>
        /// 数据
        /// </summary>
        public T Data { get; set; }
    }
}