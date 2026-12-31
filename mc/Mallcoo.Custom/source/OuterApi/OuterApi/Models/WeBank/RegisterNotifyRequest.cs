using Newtonsoft.Json;
using OuterApi.Util;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models.WeBank
{

    public class RegisterNotifyParamRequest {
        /// <summary>
        /// 微众appid
        /// </summary>
        [APISign("appId")]
        public string AppID { get; set; }

        /// <summary>
        /// 32位随机数
        /// </summary>
        [APISign("nonce")]
        public string Nonce { get; set; }

        /// <summary>
        /// 时间戳
        /// </summary>
        [APISign("timestamp")]
        public string Timestamp { get; set; }

        /// <summary>
        /// 签名
        /// </summary>
        [IgnoreAPISign]
        public string Sign { get; set; }

        /// <summary>
        /// 版本
        /// </summary>
        [APISign("version")]
        public string Version { get; set; }

        /// <summary>
        /// 参数检查
        /// </summary>
        /// <param name="appSecret"></param>
        /// <returns></returns>
        public virtual bool CheckSign(string appSecret,string body)
        {
            //基础签名参数验证
            if (string.IsNullOrEmpty(AppID) || string.IsNullOrEmpty(Timestamp) || string.IsNullOrEmpty(Sign)
                || string.IsNullOrEmpty(Version) || string.IsNullOrEmpty(Nonce))
            {
                return false;
            }

            //时间戳验证 十分钟有效
            long timestamp;
            long.TryParse(Timestamp, out timestamp);
            timestamp = Math.Abs(Tool.Timestamp(DateTime.Now) - timestamp);
            if (timestamp > 60000 * 10)
            {
                return false;
            }
            //验证签名结果
            var sign = Util.SignHelper.WeBankAPISign(this, appSecret, body);
            if (sign.Equals(Sign, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }
    }

    public class RegisterNotifyBodyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户id
        /// </summary>
        public string userId { get; set; }

        /// <summary>
        /// 微众appid
        /// </summary>
        public string appId { get; set; }

        

        /// <summary>
        /// 激活通知
        /// </summary>
        public string actType { get; set; }

        public string GetSearchKey()
        {
            return userId;
        }
    }

    public class WeBankBaseResponse : ResponseModel
    {
        /// <summary>
        /// 返回状态，1成功
        /// </summary>
        [JsonProperty("code")]
        public string WCode { get; set; } = "0";
        [JsonProperty("msg")]
        public string Message { get; set; }
    }
}