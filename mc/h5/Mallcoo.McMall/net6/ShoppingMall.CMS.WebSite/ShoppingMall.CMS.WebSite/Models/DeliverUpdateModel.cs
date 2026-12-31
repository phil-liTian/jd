using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 运费模板更新模型
    /// </summary>
    public class DeliverUpdateModel
    {
        /// <summary>
        /// 区域
        /// </summary>
        public RegionDomain RegionDomain { get; set; }

        /// <summary>
        /// 运费模板
        /// </summary>
        public DeliverTemplate DeliverTemplate { get; set; }
    }
}