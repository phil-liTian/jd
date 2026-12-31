using ShoppingMall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ShoppingMall.Open.Business.Model.JD
{
    /// <summary>
    /// JD 公共回参模型
    /// </summary>
    /// <typeparam name="TData"></typeparam>
     [DataContract]
    public class JDCallBackResponse : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public JDCallBackResponse()
        {
            success = true;
            base.Code = 1;
        }

        /// <summary>
        /// true 成功 false 失败
        /// </summary>
        [DataMember(Name = "success")]
        public bool success { get; set; }

        /// <summary>
        /// 响应码
        /// </summary>
        //public int resultCode { get; set; }

        /// <summary>
        /// 结果编码，1为成功
        /// </summary>
        [DataMember(Name = "resultCode")]
        public new int Code { get; set; }

        /// <summary>
        /// 错误消息
        /// </summary>
        [DataMember(Name = "resultMessage")]
        public new string Message { get; set; }

        /// <summary>
        /// 响应消息
        /// </summary>
        //public string resultMessage { get; set; }
    }
    /// <summary>
    /// JD 公共回参模型
    /// </summary>
    /// <typeparam name="TData"></typeparam>
    [DataContract]
    public class JDCallBackResponse<TData> : JDCallBackResponse
    {
        /// <summary>
        /// 返回的数据
        /// </summary>
        [DataMember(Name = "value")]
        public TData value { get; set; }
    }
}
