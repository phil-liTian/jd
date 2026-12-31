using Mallcoo.BzLog.AOP;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Content.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    public class ArticleRepo : ContentBaseRepository_Mongo<Article, long>
    {
        /// <summary>
        /// 获取文章列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">标题、内容概要、内容</param>
        /// <param name="categoryId">一级分类</param>
        /// <param name="subCategoryId">二级分类(0:未归类)</param>
        /// <param name="status">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="creator">上传者</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <returns></returns>
        public async Task<IEnumerable<Article>> GetListAsync(long mallId, string keyword, long? categoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10,
            bool includeHidden = true, List<long> categoryIds = null, List<long> subCategoryIds = null,
            List<long> excludeCategoryIds = null, List<long> excludeSubCategoryIds = null)
        {
            var filter = GetFilter(mallId, keyword, categoryId, subCategoryId, status, publishStartTime, publishEndTime, creator,
                includeHidden, categoryIds, subCategoryIds, excludeCategoryIds, excludeSubCategoryIds);

            SortDefinition<Article> sort = null;
            switch (sortBy)
            {
                case "ReadCount":
                    sort = sortDirection == "desc" ? Sort.Descending(t => t.ReadCount) : Sort.Ascending(t => t.ReadCount);
                    break;
                case "LikeCount":
                    sort = sortDirection == "desc" ? Sort.Descending(t => t.LikeCount) : Sort.Ascending(t => t.LikeCount);
                    break;
                case "CommentCount":
                    sort = sortDirection == "desc" ? Sort.Descending(t => t.CommentCount) : Sort.Ascending(t => t.CommentCount);
                    break;
                case "PublishTime":
                    sort = sortDirection == "desc" ? Sort.Descending(t => t.PublishTime).Descending(t => t.CreateTime) : Sort.Ascending(t => t.PublishTime).Ascending(t => t.CreateTime);
                    break;
                default:
                    sort = sortDirection == "asc" ? Sort.Ascending(t => t.Rank) : Sort.Descending(t => t.Rank); //默认按排序权重降序排列
                    break;
            }

            var result = await GetListAsync(filter, limit: pageSize, skip: (pageIndex - 1) * pageSize, sort: sort);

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
        public async Task<long> GetCountAsync(long mallId, string keyword, long? parentCategoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator)
        {
            var filter = GetFilter(mallId, keyword, parentCategoryId, subCategoryId, status, publishStartTime, publishEndTime, creator);
            var count = await CountAsync(filter);

            return count;
        }

        /// <summary>
        /// 更改文章状态
        /// </summary>
        /// <param name="id">文章编号</param>
        /// <param name="status">文章状态</param>
        /// <param name="userId">用户编号</param>
        /// <param name="userName">用户名称</param>
        /// <returns></returns>
        public async Task ChangeStatusAsync(long id, ArticleStatus status, long userId, string userName)
        {
            await UpdateOneAsync(t => t.ID == id, Builders<Article>.Update.Set(t => t.Status, status).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, userId));
        }

        /// <summary>
        /// 修改权重
        /// </summary>
        /// <param name="id">文章编号</param>
        /// <param name="rank">权重</param>
        /// <returns></returns>
        public async Task ChangeRankAsync(long id, int rank)
        {
            await UpdateOneAsync(t => t.ID == id, Builders<Article>.Update.Set(t => t.Rank, rank));
        }

        /// <summary>
        /// 修改评论数量
        /// </summary>
        /// <param name="id">文章编号</param>
        /// <param name="count">回复数量</param>
        /// <returns></returns>
        public async Task UpdateCommentCountAsync(long id, int count)
        {
            await UpdateOneAsync(t => t.ID == id, Builders<Article>.Update.Set(t => t.CommentCount, count));
        }

        /// <summary>
        /// 更新内容管理数据
        /// </summary>
        /// <param name="id">文章编号</param>
        /// <param name="article">内容实体</param>
        /// <returns></returns>
        public async Task UpdateArticleAsync(long id, Article article)
        {
            await UpdateOneAsync(t => t.ID == id, article);
        }
        /// <summary>
        /// 更新并记录日志
        /// </summary>
        /// <param name="filterExp"></param>
        /// <param name="updateEntity"></param>
        /// <param name="isUpsert"></param>
        /// <param name="writeConcern"></param>
        /// <returns></returns>
        [BzLogAdviceAsync(BzType = 17, ConnName = "MongoDB_SP_Mall", DBName = "SP_Content", EntityName = "Mc.Content.Entity.Article")]
        public new async Task<UpdateResult> UpdateOneAsync(Expression<Func<Article, bool>> filterExp, Article updateEntity, bool isUpsert = false, WriteConcern writeConcern = null)
        {
            return await base.UpdateOneAsync(filterExp, updateEntity, isUpsert, writeConcern);
        }

        #region helpers
        /// <summary>
        /// 根据参数组合查询条件
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">标题、内容概要、内容</param>
        /// <param name="parentCategoryId">一级分类</param>
        /// <param name="subCategoryId">二级分类（0：二级分类为空）</param>
        /// <param name="status">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="creator">上传者</param>
        private FilterDefinition<Article> GetFilter(long mallId, string keyword, long? parentCategoryId, long? subCategoryId,
            ArticleStatus? status, DateTime? publishStartTime, DateTime? publishEndTime, string creator,
            bool includeHidden = true, List<long> categoryIds = null, List<long> subCategoryIds = null,
            List<long> excludeCategoryIds = null, List<long> excludeSubCategoryIds = null)
        {
            var filter = new List<FilterDefinition<Article>>() { Filter.Eq(t => t.MallID, mallId) };
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filter.Add(Filter.Where(t => t.Title.Contains(keyword) || t.Summary.Contains(keyword) || t.Content.Contains(keyword)));
            }
            if (parentCategoryId.HasValue)
            {
                filter.Add(Filter.Eq(t => t.CategoryID, parentCategoryId.Value));
            }
            if (subCategoryId.HasValue)
            {
                if (subCategoryId == 0)  //未归类
                {
                    filter.Add(Filter.Eq(t => t.SubCategoryID, null));
                }
                else
                {
                    filter.Add(Filter.Eq(t => t.SubCategoryID, subCategoryId.Value));
                }
            }
            if (status.HasValue)
            {
                filter.Add(Filter.Eq(t => t.Status, status.Value));
            }
            if (publishStartTime.HasValue)
            {
                filter.Add(Filter.Gte(t => t.PublishTime, publishStartTime.Value));
            }
            if (publishEndTime.HasValue)
            {
                filter.Add(Filter.Lte(t => t.PublishTime, publishEndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            if (!string.IsNullOrWhiteSpace(creator))
            {
                filter.Add(Filter.Where(t => t.Creator.Contains(creator)));
            }
            // 不返回隐藏数据时，只查询在列表中显示的文章
            if (!includeHidden)
            {
                filter.Add(Filter.Eq(t => t.IsDisplayOnList, true));
            }
            // 按一级分类ID集合过滤
            if (categoryIds != null && categoryIds.Count > 0)
            {
                filter.Add(Filter.In(t => t.CategoryID, categoryIds));
            }
            // 按二级分类ID集合过滤
            if (subCategoryIds != null && subCategoryIds.Count > 0)
            {
                filter.Add(Filter.In(t => t.SubCategoryID, subCategoryIds.Select(id => (long?)id)));
            }
            // 排除一级分类ID集合
            if (excludeCategoryIds != null && excludeCategoryIds.Count > 0)
            {
                filter.Add(Filter.Nin(t => t.CategoryID, excludeCategoryIds));
            }
            // 排除二级分类ID集合
            if (excludeSubCategoryIds != null && excludeSubCategoryIds.Count > 0)
            {
                filter.Add(Filter.Nin(t => t.SubCategoryID, excludeSubCategoryIds.Select(id => (long?)id)));
            }

            return Filter.And(filter);
        }
        #endregion
    }
}
