using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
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
        public static ResponseModel<TData> Error(int code, string des, TData  data)
        {
            return new ResponseModel<TData>
            {
                Code = code,
                Message = des,
                Data= data,
            };
        }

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
                Message = des
            };
        }
    }

    [DataContract]
    public class ResponseModel : Raven.Rpc.IContractModel.ResponseModel<int>
    {
        public ResponseModel()
        {
            Code = 1;
        }
        [DataMember(Name = "m")]
        public override int Code { get; set; }

        [DataMember(Name = "e")]
        public override string Message { get; set; }

        public static ResponseModel Error(int code,string message) 
        {
            ResponseModel model = new ResponseModel();
            model.Code = code;
            model.Message = message;
            return model;
        }
    }
}