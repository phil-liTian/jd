using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Runtime.Serialization;

namespace Mc.Tuan.MP.WebSite.Models
{
    [DataContract]
    public class ResponseModel<TData> : Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {
        public ResponseModel()
        {
            //默认为成功
            Code = 1;
        }

        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "d")]
        public override TData Data { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }

        /// <summary>
        /// 错误响应
        /// </summary>
        /// <param name="code"></param>
        /// <param name="des"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Error(int code, string des)
        {
            return new ResponseModel<TData>
            {
                Code = code,
                Message = des,
            };
        }

        /// <summary>
        /// 默认成功回调
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResponseModel<TData> Success(TData data)
        {
            return new ResponseModel<TData>
            {
                Code = 1,
                Message = "成功",
                Data = data
            };
        }
    }

    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }
    }
}