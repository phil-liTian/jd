using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.Pay;
using Newtonsoft.Json;

namespace Mc.PayCenter.SDK.UmsPay.Contract
{
    /// <summary>
    /// 银联商务响应基类参数
    /// </summary>
    public class UmsResponseBase : UmsRequestBase
    {

        /// <summary>
        ///平台错误码
        /// </summary>
        [HttpParam("errCode")]
        [JsonProperty("errCode")]
        public string ErrCode { get; set; }
        /// <summary>
        ///平台错误信息
        /// </summary>
        [HttpParam("errMsg")]
        [JsonProperty("errMsg")]
        public string ErrMsg { get; set; }
        /// <summary>
        ///业务类型
        /// </summary>
        [HttpParam("instMid")]
        [JsonProperty("instMid")]
        public string InstMid { get; set; }

        public UmsResponseBase() : base(new UmsWxPayAccount())
        {
        }
    }
}
