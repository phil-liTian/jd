using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace WuYue.WeChat.ContractModel.WeChat
{
    public class BaseWeChatRequest
    {
        [JsonIgnore]
        public long MallID { get; set; }
        [JsonIgnore]
        public string Action { get; set; }
        [JsonIgnore]
        public string AccessToken { get; set; }
        [JsonIgnore]
        public List<KeyValuePair<string, string>> UrlParams { get; set; }
        [JsonIgnore]
        public DateTime BeginDate { get; set; }
        [JsonIgnore]
        public DateTime EndDate { get; set; }
        public string begin_date
        {
            get
            {
                return BeginDate.ToString("yyyy-MM-dd");
            }
            set
            {
                BeginDate = DateTime.Parse(value);
            }
        }
        public string end_date
        {
            get
            {
                return EndDate.ToString("yyyy-MM-dd");
            }
            set
            {
                EndDate = DateTime.Parse(value);
            }
        }

        public BaseWeChatRequest(string accessToken = "")
        {
            AccessToken = accessToken;
        }

        /// <summary>
        /// 仅用于子类初始化，避免循环调用
        /// </summary>
        /// <param name="request"></param>
        protected void LoadForBaseWeChatRequest(BaseWeChatRequest request)
        {
            MallID = request.MallID;
            AccessToken = request.AccessToken;
            UrlParams = request.UrlParams;
            BeginDate = request.BeginDate;
            EndDate = request.EndDate;
        }
    }
}
