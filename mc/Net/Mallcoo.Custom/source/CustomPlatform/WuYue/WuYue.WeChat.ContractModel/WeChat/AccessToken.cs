using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.WeChat.ContractModel.WeChat
{
    public class AccessTokenRequest : BaseWeChatRequest
    {
        [JsonIgnore]
        public string AppID
        {
            get
            {
                return UrlParams[0].Value;
            }
            set
            {
                UrlParams[0] = new KeyValuePair<string, string>(UrlParams[0].Key, value);
            }
        }
        [JsonIgnore]
        public string AppSecret
        {
            get
            {
                return UrlParams[1].Value;
            }
            set
            {
                UrlParams[1] = new KeyValuePair<string, string>(UrlParams[1].Key, value);
            }
        }
        public AccessTokenRequest()
        {
            Action = "cgi-bin/token?grant_type=client_credential&";
            UrlParams = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("appid",""),
                new KeyValuePair<string, string>("secret","")
            };
        }
    }

    public class AccessTokenResponse : BaseWeChatResponse
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
    }

}
