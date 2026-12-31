using Mc.Content.Enum;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Model
{
    public class ArticleModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 标题   
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 作者
        /// </summary>
        public string Author { get; set; }
        /// <summary>
        /// 内容概要
        /// </summary>
        public string Summary { get; set; }
        /// <summary>
        /// 列表页图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 一级分类
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 二级分类
        /// </summary>
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 发表时间
        /// </summary>
        public DateTime? PublishTime { get; set; }

        /// <summary>
        /// 猫酷标识
        /// </summary>
        public string From { get; set; }

        /// <summary>
        /// 外部页面地址
        /// </summary>
        public string OuterLinkUrl { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        public string Content { get; set; }

        public ArticleModel()
        {

        }
    }
}
