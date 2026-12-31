using Mc.MPUserIdentity.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models
{
    /// <summary>
    /// 接口返回结果类
    /// </summary>
    [DataContract]
    public class APIResponseModel : Raven.Rpc.IContractModel.ResponseModel<CodeEnum>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember(Name = "m")]
        public override CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public APIResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

    }

    /// <summary>
    /// 接口返回结果类
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    public class APIResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, CodeEnum>
    {
        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember(Name = "m")]
        public override CodeEnum Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public APIResponseModel()
        {
            Code = CodeEnum.Success;
            Message = "";
        }

        /// <summary>
        /// 有参构造函数
        /// </summary>
        /// <param name="data"></param>
        public APIResponseModel(TData data)
        {
            Code = CodeEnum.Success;
            Message = "";
            Data = data;
        }
    }
}