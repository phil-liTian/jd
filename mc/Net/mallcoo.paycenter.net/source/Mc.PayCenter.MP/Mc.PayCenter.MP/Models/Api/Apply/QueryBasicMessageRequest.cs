using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询基础信息请求体
    /// </summary>
    public class QueryBasicMessageRequest
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public string MsgType { get; set; }

        /// <summary>
        /// 请求体,json字符串
        /// </summary>
        public string Body { get; set; }
        /// <summary>
        /// 基础请求渠道1.微信，2：聚合
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
    }
}