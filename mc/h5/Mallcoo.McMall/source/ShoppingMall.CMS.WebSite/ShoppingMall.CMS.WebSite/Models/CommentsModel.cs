using Mall.Entity;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ShoppingMall.CMS.WebSite
{
    /// <summary>
    ///  订单视图模型
    /// </summary>
    public class CommentsModel
    {
        public List<Comment> Comments { get; set; }

        /// <summary>
        /// 评论图片
        /// </summary>
        public Dictionary<long, IEnumerable<string>> DictImg { get; set; }

        /// <summary>
        /// 分页信息
        /// </summary>
        public string Page { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CommentsModel()
        {
            this.Comments = new List<Comment>();
        }
    }
}