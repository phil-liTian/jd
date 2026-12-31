using Mc.Content.Entity;
using Mc.Content.Enum;
using Mc.Content.MP.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business
{
    public class ArticleBusiness
    {
        private static ArticleRepo ArticleRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleRepo>();
            }
        }

        /// <summary>
        /// 获取文章列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="categoryId">一级分类</param>
        /// <param name="subCategoryId">二级分类(0:二级分类为空)</param>
        /// <param name="status">文章状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="creator">上传者</param>
        /// <param name="sortBy">排序列</param>
        /// <param name="sortDirection">排序方向</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <returns></returns>
        public static async Task<IEnumerable<Entity.Article>> GetListAsync(long mallId, string keyword, long? categoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10,
            bool includeHidden = true, List<long> categoryIds = null, List<long> subCategoryIds = null,
            List<long> excludeCategoryIds = null, List<long> excludeSubCategoryIds = null)
        {
            var result = await ArticleRepo.GetListAsync(mallId, keyword, categoryId, subCategoryId, status, publishStartTime, publishEndTime, creator, sortBy, sortDirection, pageIndex, pageSize,
                includeHidden, categoryIds, subCategoryIds, excludeCategoryIds, excludeSubCategoryIds);

            return result;
        }

        /// <summary>
        /// 获取查询总数
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">标题、内容概要、内容</param>
        /// <param name="parentCategoryId">一级分类</param>
        /// <param name="subCategoryId">二级分类</param>
        /// <param name="status">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="creator">上传者</param>
        /// <returns>查询结果数据总量</returns>
        public static async Task<long> GetCountAsync(long mallId, string keyword, long? parentCategoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator)
        {
            var result = await ArticleRepo.GetCountAsync(mallId, keyword, parentCategoryId, subCategoryId, status, publishStartTime, publishEndTime, creator);
            return result;
        }

        /// <summary>
        /// 冻结文章
        /// </summary>
        /// <param name="articleId">文章编号</param>
        /// <param name="userId">用户</param>
        /// <param name="userName">用户名</param>
        /// <returns></returns>
        public static async Task FrozenArticleAsync(long articleId, long userId, string userName)
        {
            await ArticleRepo.ChangeStatusAsync(articleId, ArticleStatus.Frozen, userId, userName);
        }

        /// <summary>
        /// 修改文章权重
        /// </summary>
        /// <param name="articleId">文章编号</param>
        /// <param name="rank">权重</param>
        /// <returns></returns>
        public static async Task UpdateRankAsync(long articleId, int rank)
        {
            await ArticleRepo.ChangeRankAsync(articleId, rank);
        }
    }
}
