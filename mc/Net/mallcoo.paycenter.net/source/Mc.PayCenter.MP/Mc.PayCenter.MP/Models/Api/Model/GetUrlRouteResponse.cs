using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Model
{
    /// <summary>
    /// UrlRoute配置页面的功能
    /// </summary>
    public class GetUrlRouteResponse
    {
        public long UrlRouteId { get; set; }
        public bool UseUrlRoute { get; set; }
        public string Channel { get; set; }
        /// <summary>
        /// 渠道枚举
        /// </summary>
        public int ChannelEnum { get; set; }
        public string ChannelDesc { get; set; }
        public string Host { get; set; }
        public List<UrlRouteSetting> UrlSettingList { get; set; }

        public class UrlRouteSetting 
        {
            public int UrlRouteType { get; set; }
            public string UrlRouteTypeDesc { get; set; }
            public string Url { get; set; }
        }
    }
}