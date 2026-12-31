using Mc.Content.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Model
{
    /// <summary>
    /// 文章列表返回值model
    /// </summary>
    public class ArticleCategoryModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }

    }
}