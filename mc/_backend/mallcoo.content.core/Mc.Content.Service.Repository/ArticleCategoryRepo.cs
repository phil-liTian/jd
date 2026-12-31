using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 文章分类
    /// </summary>
    public class ArticleCategoryRepo:ContentBaseRepository_Mongo<ArticleCategory, long>
    {
        /// <summary>
        /// 获取 文章分类 列表
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="parentID">父级ID</param>
        /// <param name="sf">排序字段 (_id[默认])</param>
        /// <param name="sd">排序方式 desc(倒序)[默认] asc(正序)</param>
        /// <returns></returns>
        public async Task<List<ArticleCategory>> GetList(long mallID, long parentID = 0, string sf = "_id", string sd = "desc")
        {
            var filter = Filter.And(Filter.Eq(nameof(ArticleCategory.MallID), mallID)
                , Filter.Eq(nameof(ArticleCategory.Status), Status.Normal));
            if (parentID == 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ArticleCategory.IsRoot), true));
                filter = Filter.And(filter, Filter.Eq(nameof(ArticleCategory.ParentID), parentID));
            }
            else if (parentID > 0)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(ArticleCategory.ParentID), parentID));
            }
            SortDefinition<ArticleCategory> sort = null;
            switch (sf)
            {
                case "_id":
                    sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
                    break;
                case "ParentID":
                    sort = sd == "desc" ? Sort.Descending(t => t.ParentID) : Sort.Ascending(t => t.ParentID);
                    break;
                case "SortNum":
                    sort = sd == "desc" ? Sort.Descending(t => t.SortNum) : Sort.Ascending(t => t.SortNum);
                    break;
                default:
                    sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
                    break;
            }
            var list = await GetListAsync(filter, null, sort);
            return list;
        }
    }
}
