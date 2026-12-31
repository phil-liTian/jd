using Mallcoo.LiteApp.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    /// <summary>
    /// 获取通用码组件设置的基础数据模型
    /// </summary>
    public class ComponentBasicDataParams
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 是否只查询已经发布的小程序
        /// </summary>
        public bool NeedPublished { get; set; }
    }
}