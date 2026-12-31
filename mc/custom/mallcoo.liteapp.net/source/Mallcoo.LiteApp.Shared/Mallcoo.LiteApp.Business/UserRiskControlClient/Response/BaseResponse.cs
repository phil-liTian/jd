using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.UserRiskControlClient.Response
{

    [DataContract]
    public  class BaseResponse<TData> :Raven.Rpc.IContractModel.ResponseModel<TData, int>
    {

        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "d")]
        public BizResponse<TData> Data { get; set; }
    }

    [DataContract]
    public class BizResponse<TData> {

        /// <summary>
        /// bizcode
        /// </summary>
        [DataMember(Name = "bizCode")]
        public int BizCode { get; set; }
        /// <summary>
        /// 数据
        /// </summary>
       [DataMember(Name = "data")]
        public TData Data { get; set; }
        /// <summary>
        ///返回内容
        /// </summary>
        [DataMember(Name = "msg")]
        public string Message { get; set; }
    }
}
