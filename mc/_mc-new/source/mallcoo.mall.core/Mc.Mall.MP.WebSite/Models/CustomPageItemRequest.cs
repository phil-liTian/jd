using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 批量新增自定义数据
    /// </summary>
    public class CustomPageItemRequest
    {
        /// <summary>
        /// 自定义组件数据
        /// </summary>
        public CustomPageItem CustomPageItem { get; set; }

        /// <summary>
        /// 商场列表
        /// </summary>
        public List<long> MallIdList { get; set; }

    }

    /// <summary>
    /// 自定义组件可以选择的商场分组列表
    /// </summary>
    public class CanSelCustomMallListModel
    {
        //public 
    }

    /// <summary>
    /// 可以选择的商场数据
    /// </summary>
    public class CanSelMallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
    }

}