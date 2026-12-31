using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Open.Business.Model.Customs
{
    /// <summary>
    /// 百度获取小程序SchemeUrl 接口
    /// </summary>
    [DataContract]
    public class GetSchemeUrlResult
    {

        /// <summary>
        /// 请求编码，0:成功
        /// </summary>
        [DataMember(Name = "code")]
        public int Code { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [DataMember(Name = "msg")]
        public string Msg { get; set; }

        [DataMember(Name = "result")]
        public SchemeModel Result { get; set; }

        public GetSchemeUrlResult()
        {
            Code = 0;
            Result = new SchemeModel();
        }

        public GetSchemeUrlResult(int code, string msg) : this()
        {
            this.Code = code;
            this.Msg = msg;
        }
    }

    [DataContract]
    public class SchemeModel
    {
        /// <summary>
        /// 微信 api2 返回的 openlink
        /// </summary>
        [DataMember(Name = "scheme")]
        public string Scheme { get; set; }
    }
}
