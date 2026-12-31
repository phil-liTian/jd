using ShoppingMall.Entity.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 2.0良食局订单推送任务视图模型
    /// </summary>
    public class PostSalesTaskModel
    {
        /// <summary>
        /// 2.0良食局订单推送任务
        /// </summary>
        public List<PostSalesTask> PostSalesTaskList { get; set; }

        /// <summary>
        /// 分页
        /// </summary>
        public string Page { get; set; }
    }
}