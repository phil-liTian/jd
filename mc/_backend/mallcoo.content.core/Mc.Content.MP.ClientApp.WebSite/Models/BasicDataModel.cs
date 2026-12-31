using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Content.MP.WebSite.Models
{
    /// <summary>
    /// 查下返回
    /// </summary>
    public class BasicDataModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
}