using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CommentDomain
    {
        public long Count { get; set; }

        public List<Comment> Comments { get; set; }

        /// <summary>
        /// 评论图片
        /// </summary>
        public Dictionary<long, IEnumerable<string>> DictImg { get; set; }
        public CommentDomain()
        {
            this.Comments = new List<Comment>();
        }
    }
}
