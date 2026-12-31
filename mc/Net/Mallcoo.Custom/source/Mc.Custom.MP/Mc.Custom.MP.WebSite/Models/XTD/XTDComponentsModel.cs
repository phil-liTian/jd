using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.XTD
{
    /// <summary>
    /// xtd自定义组件
    /// </summary>
    public class XTDComponentsModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 组件Code
        /// </summary>
        public string ComponentCode { get; set; }
        /// <summary>
        /// 组件内容
        /// </summary>

        public string ComponentContent { get; set; }
    }
}