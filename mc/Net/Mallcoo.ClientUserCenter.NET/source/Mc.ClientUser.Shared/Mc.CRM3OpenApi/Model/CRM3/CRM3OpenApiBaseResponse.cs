using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CRM3OpenApi.Model.CRM3
{
    public class CRM3OpenApiBaseResponse
    {
        public CRM3OpenApiBaseResponse()
        {
            //默认为成功
            Code = 1;
            Message = "";
        }

        public int Code { get; set; }

        public string Message { get; set; }
    }

    public class CRM3OpenApiBaseResponse<TData>
    {
        public CRM3OpenApiBaseResponse()
        {
            //默认为成功
            Code = 1;
            Message = "";
        }

        public int Code { get; set; }

        public TData Data { get; set; }

        public string Message { get; set; }
    }


    [DataContract]
    public class InvokeResponse<TData>
    {
        /// <summary>
        /// 
        /// </summary>
        public InvokeResponse()
        {
            //默认为成功
            Code = 1;
            Data = new BizData<TData>();
        }

        [DataMember(Name = "m")]
        public int Code { get; set; }

        [DataMember(Name = "d")]
        public BizData<TData> Data { get; set; }

        [DataMember(Name = "e")]
        public string Message { get; set; }
    }

    public class BizData<TData>
    {
        public BizData()
        {
            bizCode = 1;
            msg = "";
        }

        /// <summary>
        /// 
        /// </summary>
        public int bizCode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 接口调用返回
        /// </summary>
        public string apiResult { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public TData data { get; set; }
    }
}
