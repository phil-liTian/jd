using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using Raven.Rpc.IContractModel;

namespace OuterApi.Models
{

    public class RequestModel : IRequestModel<Header>
    {
        public RequestModel() { }
        [IgnoreDataMember]
        public virtual Header Header { get; set; }

        public virtual bool ParamValid()
        {
            return true;
        }

        public virtual void UrlDecodeElement()
        {
            var propertyInfos = this.GetType().GetProperties();
            foreach (var propertyInfo in propertyInfos)
            {
                if (propertyInfo.PropertyType.Name.Equals("String"))
                {
                    var temp = propertyInfo.GetMethod.Invoke(this, null);
                    if (temp != null)
                    {
                        propertyInfo.SetMethod.Invoke(this, new object[] { HttpUtility.UrlDecode(temp.ToString()) });
                    }
                }
            }
        }
    }

    public class RequetModel<T> : RequestModel
    {
        public virtual T Data { get; set; }
    }
    public class RequestModelWithSign : RequestModel, IAPISign
    {
        /// <summary>
        /// 请求AppID
        /// </summary>
        [APISign("appid")]
        public string AppID { get; set; }
        /// <summary>
        /// 请求签名
        /// </summary>
        [IgnoreAPISign]
        public string Sign { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        [APISign("timestamp")]
        public string Timestamp { get; set; }
        public RequestModelWithSign() { }

        [IgnoreDataMember]
        public override Header Header { get; set; }

        public virtual bool CheckSign(string appSecret)
        {
            //基础签名参数验证
            if (string.IsNullOrEmpty(AppID) || string.IsNullOrEmpty(Timestamp) || string.IsNullOrEmpty(Sign))
            {
                return false;
            }

            //时间戳验证 十分钟有效
            long timestamp;
            long.TryParse(Timestamp, out timestamp);
            timestamp = Math.Abs(DateTimeOffset.UtcNow.ToUnixTimeSeconds() - timestamp);
            if (timestamp > 600)
            {
#if !DEBUG
                return false;
#endif
            }

            //验证签名结果
            string sign = Signature(appSecret);
            if (sign.Equals(Sign))
            {
                return true;
            }

            return false;
        }
        /// <summary>
        /// 签名方法
        /// </summary>
        public virtual string Signature(string appSecret)
        {
            return Util.SignHelper.OuterAPISign(this, appSecret);
        }
    }
}