using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaUserLogSearchResponse : BaseResponse
    {
        public UserLogSearchResponseData data { get; set; }
    }

    public class UserLogSearchResponseData
    {
        public List<UserLogSearchResponseItem> list { get; set; }
        public int total { get; set; }
    }

    public class UserLogSearchResponseItem
    {
        /// <summary>
        /// 日志等级
        /// </summary>
        public int level { get; set; }

        /// <summary>
        /// 基础库版本
        /// </summary>
        public string libraryVersion { get; set; }

        /// <summary>
        /// 客户端版本
        /// </summary>
        public string clientVersion { get; set; }

        /// <summary>
        /// 微信用户OpenID
        /// </summary>
        public string id { get; set; }

        /// <summary>
        /// 打日志的Unix时间戳
        /// </summary>
        public long timestamp { get; set; }
        
        /// <summary>
        /// 手机系统 1 安卓 2 IOS
        /// </summary>
        public int platform { get; set; }

        /// <summary>
        /// 小程序页面链接
        /// </summary>
        public string url { get; set; }

        /// <summary>
        /// 日志内容数组，log.info等的内容存在这里
        /// </summary>
        public List<Msg> msg { get; set; }

        /// <summary>
        /// 小程序启动的唯一ID，按TraceId查询会展示该次小程序启动过程的所有页面的日志。
        /// </summary>
        public string traceid { get; set; }

        /// <summary>
        /// 微信用户OpenID
        /// </summary>
        public string filterMsg { get; set; }
    }

    public class Msg
    {
        public long time { get; set; }
        public List<string> msg { get; set; }
        public int level { get; set; }
    }
}
