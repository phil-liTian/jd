using Mc.PayCenter.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 发送邮件请求体
    /// </summary>
    public class SendEmailRequest
    {
        /// <summary>
        /// 发送邮箱地址
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 发送模板类型
        /// </summary>
        public SendTemplateType TemplateType { get; set; }
        /// <summary>
        /// 主题
        /// </summary>
        public string Subject { get; set; }
        /// <summary>
        /// 邮件内容
        /// </summary>
        public string Body { get; set; }
        /// <summary>
        /// 内容是否使用Html
        /// </summary>
        public bool? IsbodyHtml { get; set; }
    }
}