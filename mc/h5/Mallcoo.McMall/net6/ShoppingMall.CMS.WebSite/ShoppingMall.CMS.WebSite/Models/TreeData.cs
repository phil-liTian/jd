using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 临时表
    /// </summary>
    public class TreeData
    {
        /// <summary>
        /// ID
        /// </summary>
        public string id { set; get; }
        /// <summary>
        /// 父ID
        /// </summary>
        public long pareId { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 是否有下一级
        /// </summary>
        public bool open { get; set; }
        /// <summary>
        /// 是否是父类
        /// </summary>
        public bool isParent { get; set; }

        /// <summary>
        /// 是否公共商品库商品
        /// </summary>
        public bool isPcl { get; set; }
    }
}