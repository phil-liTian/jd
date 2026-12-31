using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 京东聚合支付返回基础类
    /// </summary>
    public class JdAResultModel<T>
    {
        /// <summary>
        /// 返回码
        /// </summary>
        [HttpParam("data")]
        [JsonProperty("data")]
        public T Data { get; set; }
        /// <summary>
        /// 返回码说明
        /// </summary>
        [HttpParam("result")]
        [JsonProperty("result")]
        public string Result { get; set; }

        /// <summary>
        /// 错误描述
        /// </summary>
        [JsonProperty("error")]
        public JdAErrorModel Error { get; set; }

        /// <summary>
        /// 是否执行成功的表示
        /// </summary>
        /// <returns></returns>
        public bool IsSuccess()
        {
            return Result == "success";
        }
    }

    /// <summary>
    /// 错误实体
    /// </summary>
    public class JdAErrorModel
    {
        /// <summary>
        /// 错误码
        /// </summary>
        [JsonProperty("errorCode")]
        public string errorCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        [JsonProperty("errorMsg")]
        public string ErrorMsg { get; set; }
    }
}
