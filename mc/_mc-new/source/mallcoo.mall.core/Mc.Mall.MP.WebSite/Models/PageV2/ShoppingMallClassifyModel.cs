using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 电商聚合分类返回实体
    /// </summary>
    public class ShoppingMallClassifyModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
    /// <summary>
    /// 团购分类返回实体
    /// </summary>
    public class TuanClassifyModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }
}