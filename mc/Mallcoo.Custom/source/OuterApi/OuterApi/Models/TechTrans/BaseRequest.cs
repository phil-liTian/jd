using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Newtonsoft.Json;

namespace OuterApi.Models.TechTrans
{
    public class BaseRequest : RequestModel, IAPISign
    {
        /// <summary>
        /// 请求日期-yyyyMMdd length:8
        /// </summary>
        public string reqdate { get; set; }
        /// <summary>
        /// 请求时间-HHmmss length:6
        /// </summary>
        public string reqtime { get; set; }
        /// <summary>
        /// 接口名称 length:1-30 区分大小写
        /// </summary>
        public string method { get; set; }
        /// <summary>
        /// 请求用户 length:1-10 区分大小写
        /// </summary>
        public string user { get; set; }
        /// <summary>
        /// 操作码 length:1-64 区分大小写
        /// </summary>
        public string crc { get; set; }
        /// <summary>
        /// 签名 不区分大小写
        /// </summary>
        [JsonProperty("sign")]
        [IgnoreAPISign]
        public string Sign { get; set; }

        /// <summary>
        /// 请求内容Json
        /// </summary>
        public string data { get; set; }

        public override bool ParamValid()
        {
            if (string.IsNullOrWhiteSpace(reqdate))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(reqtime))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(method))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(user))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(crc))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(Sign))
            {
                return false;
            }
            if (string.IsNullOrWhiteSpace(data))
            {
                return false;
            }
            return true;
        }

        public string Signature(string appSecret)
        {
            string signParam = $"{method}{data}{crc}{appSecret}";
            var sign = Util.EncryptHelper.MD5_32(signParam);
            return sign;
        }

        public override void UrlDecodeElement()
        {
            //不处理
        }
    }
}