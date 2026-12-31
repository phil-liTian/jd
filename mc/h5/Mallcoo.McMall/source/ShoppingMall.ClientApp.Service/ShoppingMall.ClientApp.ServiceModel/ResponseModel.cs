using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.ClientApp.Code;
using Newtonsoft.Json;

namespace ShoppingMall.ClientApp.ServiceModel
{
    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember(Name = "m")]
        public new CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember(Name = "e")]
        public new string Message { get; set; }

        public ResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

        public ResponseModel(CodeEnum code, string message)
        {
            Code = code;
            Message = message;
        }



        /// <summary>
        /// 失败 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel Error(CodeEnum code, string msg)
        {
            return new ResponseModel(code, msg);
        }

        /// <summary>
        /// 失败 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel Success(string msg="")
        {
            return new ResponseModel(CodeEnum.Success, msg);
        }

    }

    [DataContract]
    public class ResponseModel<T> : Raven.Rpc.IContractModel.ResponseModel<T, CodeEnum>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember(Name = "m")]
        public new CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember(Name = "e")]
        public new string Message { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        [DataMember(Name = "d")]
        public new T Data { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public ResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="data"></param>
        public ResponseModel(T data,string msg="")
        {
            Code = CodeEnum.Success;
            Message = msg;
            Data = data;
        }

        public ResponseModel(CodeEnum code, string message)
        {
            Code = code;
            Message = message;
        }

        /// <summary>
        /// 失败 
        /// </summary>
        /// <param name="code"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel<T> Error(CodeEnum code, string msg)
        {
            return new ResponseModel<T>(code, msg);
        }

        /// <summary>
        /// 成功
        /// </summary>
        /// <param name="data"></param>
        /// <param name="msg"></param>
        /// <returns></returns>
        public static ResponseModel<T> Success(T data,string msg="")
        {
            return new ResponseModel<T>(data, msg);
        }
    }

    [DataContract]
    public class ResponseModel<T, T2> : ResponseModel<T>
    {
        /// <summary>
        /// 数据
        /// </summary>
        [DataMember(Name = "d2")]
        public new T2 Data2 { get; set; }
    }

}
