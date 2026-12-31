using System;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.SDK.WxPay.WxResult
{
    /// <summary>
    /// 微信支付请求结果
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WxResult:WxPayModel, IEntity<String>
    {
        /// <summary>
        /// 返回状态码
        /// </summary>
        [HttpParam("return_code")]
        public string ReturnCode { get; set; }
        /// <summary>
        /// 返回信息
        /// </summary>
        [HttpParam("return_msg")]
        public string ReturnMsg { get; set; }
        /// <summary>
        /// 业务结果
        /// </summary>
        [HttpParam("result_code")]
        public string ResultCode { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        [HttpParam("err_code")]
        public string ErrCode { get; set; }
        /// <summary>
        /// 错误代码描述
        /// </summary>
         [HttpParam("err_code_des")]
        public string ErrCodeDes { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        [HttpParam("device_info")]
        public string DeviceInfo { get; set; }
    }
}
