using Mc.Mall.Entity.Content;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository.Content
{
    public class ArticleCategoryRepo: MallSPContentRepository_Mongo<ArticleCategory,long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="title"></param>
        /// <param name="categoryID"></param>
        /// <param name="status"></param>
        /// <param name="sf"></param>
        /// <returns></returns>
        public async Task<List<ArticleCategory>> GetListAsync(long mallID, int status, long parentId = 0, bool isHide = false)
        {
            List<FilterDefinition<ArticleCategory>> filterList = new List<FilterDefinition<ArticleCategory>>();
            filterList.Add(Filter.Eq(x => x.IsHide, isHide));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ParentID, parentId));
            filterList.Add(Filter.Eq(x => x.Status, status));

            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, sort: ArticleCategoryRepo.Sort.Ascending(t => t.SortNum));
            return list;
        }

        #region  V2
        public async Task<List<ArticleCategory>> GetListAsyncV2(long mallID, int status, long parentId = 0, bool isHide = false)
        {
            List<FilterDefinition<ArticleCategory>> filterList = new List<FilterDefinition<ArticleCategory>>();
            filterList.Add(Filter.Eq(x => x.IsHide, isHide));
            filterList.Add(Filter.Eq(x => x.MallID, mallID));
            filterList.Add(Filter.Eq(x => x.ParentID, parentId));
            filterList.Add(Filter.Eq(x => x.Status, status));

            var filter = Filter.And(filterList);

            var list = await GetListAsync(filter, sort: ArticleCategoryRepo.Sort.Ascending(t => t.SortNum));
            return list;
        }
        #endregion

    }
}
