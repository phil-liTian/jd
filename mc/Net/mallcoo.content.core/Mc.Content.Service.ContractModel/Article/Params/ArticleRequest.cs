using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Mc.Content.Service.ContractModel.Article.Params
{
    public  class ArticleRequest : RequestModel
    { /// <summary>
      /// 商场ID
      /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第几页，从0开始
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        ///  每页查询数据的数量
        /// </summary>
        public int PageSize { get; set; }



    }

    public class GetArticleListV1Request : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第几页，从0开始
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        ///  每页查询数据的数量
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 是否返回列表隐藏数据：0-不返回隐藏数据，1-返回隐藏数据（默认）
        /// </summary>
        public int IncludeHidden { get; set; } = 1;
        /// <summary>
        /// 根据一级分类ID集合查询（为空时不过滤）
        /// </summary>
        public List<long> CategoryIds { get; set; }
        /// <summary>
        /// 根据二级分类ID集合查询（为空时不过滤）
        /// </summary>
        public List<long> SubCategoryIds { get; set; }
        /// <summary>
        /// 排除的一级分类ID集合（为空时不排除）
        /// </summary>
        public List<long> ExcludeCategoryIds { get; set; }
        /// <summary>
        /// 排除的二级分类ID集合（为空时不排除）
        /// </summary>
        public List<long> ExcludeSubCategoryIds { get; set; }
    }
}
