using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 小程序实时日志列表查询
    /// </summary>
    public class GetTimesLogsModel
    {
        public Pager<GetTimesLogsPageEntity> MiniAppTimesLogs { get; set; }
    }

   
    public class GetTimesLogsPageEntity
    {
        /// <summary>
        /// 日志等级
        /// </summary>
        public string Level { get; set; }

        /// <summary>
        /// 基础库版本
        /// </summary>
        public string  LibraryVersion { get; set; }

        /// <summary>
        /// 客户端版本
        /// </summary>
        public string ClientVersion { get; set; }

        /// <summary>
        /// 微信用户OpenID
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 手机系统 1 安卓 2 IOS
        /// </summary>
        public string Platform { get; set; }

        /// <summary>
        /// 小程序页面链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 日志内容数组，log.info等的内容存在这里
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 小程序启动的唯一ID，按TraceId查询会展示该次小程序启动过程的所有页面的日志。
        /// </summary>
        public string Traceid { get; set; }

        /// <summary>
        /// 打日志的时间
        /// </summary>
        public DateTime OccurrenceTime { get; set; }
    }


}