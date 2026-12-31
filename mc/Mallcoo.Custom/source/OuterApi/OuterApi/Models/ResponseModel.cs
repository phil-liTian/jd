using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace OuterApi.Models
{
    /**
     * ApiController的返回内容是使用Json.Net序列化的
     */

    public class ResponseModel : Raven.Rpc.IContractModel.IResponseModel<int>
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [IgnoreDataMember]
        public virtual int Code { get; set; }
        [IgnoreDataMember]
        public List<KeyValue<string, string>> Extension { get; set; }
        [IgnoreDataMember]
        public virtual string Message { get; set; }
        public virtual string GetCode()
        {
            return Code.ToString();
        }
    }

    public class ResponseModelWithMessage : ResponseModel
    {
        public virtual string Message { get; set; }
    }

    public class ResponseModel<T> : Raven.Rpc.IContractModel.IResponseModel<T, int>
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [IgnoreDataMember]
        public virtual int Code { get; set; }
        [IgnoreDataMember]
        public List<KeyValue<string, string>> Extension { get; set; }
        [IgnoreDataMember]
        public virtual T Data { get; set; }

        public virtual string GetCode()
        {
            return Code.ToString();
        }
    }
    public class ResponseModelWithMessage<T> : ResponseModel<T>
    {
        public virtual string Message { get; set; }
    }

    public class SignAuthResponseModel : ResponseModel, IAPISign
    {
        [IgnoreAPISign]
        [JsonProperty("sign")]
        public string Sign { get; set; }

        public string Signature(string appSecret)
        {
            throw new NotImplementedException();
        }
    }

    public class OuterAPIResponseModel : ResponseModelWithMessage
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("code")]
        public override int Code { get; set; }
        [JsonProperty("message")]
        public override string Message { get; set; }
    }

    public class OuterAPIResponseModel<T> : ResponseModelWithMessage<T>
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("code")]
        public override int Code { get; set; } = 1;
        [JsonProperty("data")]
        public override T Data { get; set; }
        [JsonProperty("message")]
        public override string Message { get; set; }
    }

    /// <summary>
    /// 包含签名的返回
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class OuterAPIResponseModelWithSign<T> : OuterAPIResponseModel<T>, IAPISign
    {
        [JsonProperty("sign")]
        public string Sign { get; set; }
        public virtual string Signature(string appSecret)
        {
            return Util.SignHelper.OuterAPISign(this, appSecret);
        }
    }

    public class OuterAPIResponseModelWithSign : OuterAPIResponseModel, IAPISign
    {
        [IgnoreAPISign]
        [JsonProperty("sign")]
        public string Sign { get; set; }
        public OuterAPIResponseModelWithSign()
        {
            Code = 1;
            Message = "ok";
        }
        public virtual string Signature(string appSecret)
        {
            Sign = Util.SignHelper.OuterAPISign(this, appSecret);
            return Sign;
        }
    }

    public class TraceResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public TraceResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 业务执行状态
        /// </summary>
        [JsonProperty("m")]
        [DataMember(Name = "m")]
        public override int Code { get; set; }
        /// <summary>
        /// 消息
        /// </summary>
        [JsonProperty("e")]
        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}