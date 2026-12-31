using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    public class StandardTemplateModel
    {
        public List<StandardTemplate> StandardTemplates { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }
    }
}