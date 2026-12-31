using ShoppingMall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 返回DTO基类
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 设置异常
        /// </summary>
        /// <param name="ex"></param>
        public void SetException(Exception ex)
        {
            this.Code = -1;
            this.Message = ex.Message;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get { return code; }
            set
            {
                code = value;
                CodeEnum codeEnum = (CodeEnum)code;
                if (string.IsNullOrWhiteSpace(Message))
                {
                    Message = codeEnum.GetDesc();
                }
            }
        }
        private int code;

        /// <summary>
        /// 泛型Data
        /// </summary>
        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 响应内容包装
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="input"></param>
        /// <returns></returns>
        public static ResponseModel<TData> ActionResponse(TData input)
        {
            JsonSerializerSettings JsonSerializerSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
            };
            IsoDateTimeConverter timeConverter = new IsoDateTimeConverter();

            timeConverter.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
            JsonSerializerSettings.Converters.Add(timeConverter);

            return new ResponseModel<TData>
            {
                Data = input,
                Code = 1,
                Message = CodeEnum.Success.GetDesc()
            };
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Success(TData data)
        {
            return new ResponseModel<TData>
            {
                Data = data,
                Code = 1,
                Message = CodeEnum.Success.GetDesc()
            };
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Fail(string msg)
        {
            return new ResponseModel<TData>
            {
                Data = default(TData),
                Code = -1,
                Message = msg
            };
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Fail(int code, string msg)
        {
            return new ResponseModel<TData>
            {
                Data = default(TData),
                Code = code,
                Message = msg
            };
        }
    }

    /// <summary>
    /// 返回DTO基类
    /// </summary>
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        /// <summary>
        /// 构造函数，默认成功
        /// </summary>
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }
        /// <summary>
        /// 状态码
        /// </summary>
        [DataMember(Name = "m")]
        public override int Code
        {
            get { return code; }
            set
            {
                code = value;
                CodeEnum codeEnum = (CodeEnum)code;
                if (string.IsNullOrWhiteSpace(Message))
                {
                    Message = codeEnum.GetDesc();
                }
            }
        }
        private int code;

        /// <summary>
        /// 状态描述
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResponseModel Success(string msg = "")
        {
            return new ResponseModel
            {
                Code = 1,
                Message = msg
            };
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel Fail(string msg)
        {
            return new ResponseModel
            {
                Code = -1,
                Message = msg
            };
        }

        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel Fail(int code, string msg)
        {
            return new ResponseModel
            {
                Code = code,
                Message = msg
            };
        }
    }
}
