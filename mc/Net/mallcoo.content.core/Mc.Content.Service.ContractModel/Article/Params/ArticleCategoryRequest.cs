using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Params
{
    /// <summary>
    /// 文章分类入参
    /// </summary>
    public class ArticleCategoryRequest : RequestModel
    {
        /// <summary>
        /// 商户ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long? ParentID { get; set; } = 0;

        /// <summary>
        /// 排序字段 (_id[默认])
        /// </summary>
        public string sf { get; set; }

        /// <summary>
        /// 排序方式 desc(倒序)[默认] asc(正序)
        /// </summary>
        public string sd { get; set; }
    }
}