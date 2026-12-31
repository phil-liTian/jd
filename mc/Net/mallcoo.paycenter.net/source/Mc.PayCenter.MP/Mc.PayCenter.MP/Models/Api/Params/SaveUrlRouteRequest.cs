using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.Api.Params
{
    public class SaveUrlRouteRequest
    {
        public long UrlRouteId { get; set; }
        public string Channel { get; set; }
        /// <summary>
        /// 渠道枚举
        /// </summary>
        public int ChannelEnum { get; set; }
        public string Host { get; set; }
        public bool UseUrlRoute { get; set; }
        public List<AccountUrlItem> AccountUrlList { get; set; }


        public class AccountUrlItem 
        {
            public int EventType { get; set; }
            public string Url { get; set; }
        }
    }
}