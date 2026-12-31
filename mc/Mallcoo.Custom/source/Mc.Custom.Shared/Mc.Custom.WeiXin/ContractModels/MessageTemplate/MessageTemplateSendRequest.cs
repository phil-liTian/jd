using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels.MessageTemplate
{

    public class MessageTemplateSendRequest
    {
        /// <summary>
        /// 用户openid
        /// </summary>
        public string touser { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string template_id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Miniprogram miniprogram { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public Dictionary<string, ContentParam> data { get; set; }

        public void AddContantParam(string key, string value, string color)
        {
            if (data == null)
            {
                data = new Dictionary<string, ContentParam>();
            }
            data.Add(key, new ContentParam() { value = value, color = color });
        }
    }

    //如果好用，请收藏地址，帮忙分享。
    public class Miniprogram
    {
        /// <summary>
        /// 
        /// </summary>
        public string appid { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string pagepath { get; set; }
    }

    public class ContentParam
    {
        public string value { get; set; }
        public string color { get; set; }
    }

}
