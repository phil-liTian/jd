using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MPUserIdentity.PmsnManager.HostWeb.Areas.API.Models
{
    /// <summary>
    /// A标签
    /// </summary>
    public class A
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string href { get; set; }

        /// <summary>
        /// 显示文本
        /// </summary>
        public string text { get; set; }

        /// <summary>
        /// 样式【class】
        /// </summary>
        public string ClassName { get; set; }

        /// <summary>
        /// 何处打开链接文档
        /// </summary>
        public string target { get; set; }
    }
}