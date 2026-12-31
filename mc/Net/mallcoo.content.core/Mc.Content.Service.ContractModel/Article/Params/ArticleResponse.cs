using Mc.Content.Service.ContractModel.Article.Model;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Params
{
    public class ArticleResponse : ResponseModel<List<ArticleModel>>
    {
    }

    /// <summary>
    /// 文章数据
    /// </summary>
    public class ArticleV1Response : ResponseModel<List<ArticleItem>>
    {

    }

    public class ArticleItem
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
        /// 列表页图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 发表时间
        /// </summary>
        public DateTime? PublishTime { get; set; }
    }
}
