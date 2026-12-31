using ShoppingMall.OpenEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite.Models
{
    /// <summary>
    /// 海信订单推送任务视图模型
    /// </summary>
    public class OrderRecordedModel
    {
        /// <summary>
        /// 订单推送任务集合
        /// </summary>
        public List<OrderRecorded> OrderRecordedList { get; set; }

        /// <summary>
        /// 分页
        /// </summary>
        public string Page { get; set; }
    }
}