using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Content.MP.Repository
{
    public class ArticleCommentRepo : ContentBaseRepository_Mongo<ArticleComment, long>
    {
        /// <summary>
        /// 获取评论/回复列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="userName">用户名</param>
        /// <param name="type">评论/回复</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="sortBy">排序列</param>
        /// <param name="articleId">文章编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <returns></returns>
        public async Task<IEnumerable<ArticleComment>> GetListAsync(long mallId, string keyword, string nickName,
           int type, DateTime? publishStartTime, DateTime? publishEndTime, string sortBy, long? articleId, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, keyword, nickName, type, publishStartTime, publishEndTime, articleId);

            SortDefinition<ArticleComment> sort = null;
            switch (sortBy)
            {
                case "LikeCount":
                    sort = Sort.Descending(t => t.LikeCount).Descending(t => t.CreateTime);
                    break;
                default:
                    sort = Sort.Descending(t => t.CreateTime);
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
        /// <param name="userName">用户名</param>
        /// <param name="type">类型（评论/回复）</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="articleId">文章编号</param>
        /// <returns>查询结果数据总量</returns>
        public async Task<long> GetCountAsync(long mallId, string keyword, string nickName,
            int type, DateTime? publishStartTime, DateTime? publishEndTime, long? articleId)
        {
            var filter = GetFilter(mallId, keyword, nickName, type, publishStartTime, publishEndTime, articleId);
            var count = await CountAsync(filter);

            return count;
        }


        /// <summary>
        /// 获取文章的有效评论数量
        /// </summary>
        /// <param name="commentId"></param>
        /// <param name="articleId"></param>
        /// <returns></returns>
        public async Task<int> GetCommentCountAsync(long articleId)
        {
            var count = await CountAsync(t=>t.ArticleID==articleId && t.Type==1 && t.Status==Status.Normal);

            return (int)count;
        }


        /// <summary>
        /// 获取评论/回复
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <returns></returns>
        public async Task<ArticleComment> GetAsync(long commentId)
        {
            return await GetAsync(t => t.ID == commentId);
        }

        /// <summary>
        /// 删除评论/回复
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <returns></returns>
        public async Task DeleteAsync(long commentId)
        {
            await FindOneAndUpdateAsync(t => t.ID == commentId, Builders<ArticleComment>.Update.Set(t => t.Status, Status.Deleted));
        }

        /// <summary>
        /// 批量删除评论/回复
        /// </summary>
        /// <param name="idList">编号列表</param>
        /// <returns></returns>
        public async Task DeleteBatchAsync(IEnumerable<long> idList)
        {
            await UpdateManyAsync(Filter.In(t => t.ID, idList), Builders<ArticleComment>.Update.Set(t => t.Status, Status.Deleted));
        }



        /// <summary>
        /// 删除评论相关回复
        /// </summary>
        /// <param name="commentId">评论编号</param>
        /// <returns></returns>
        public async Task DeleteAsyncReply(long commentId)
        {
            await UpdateManyAsync(t => t.ParentID == commentId, Builders<ArticleComment>.Update.Set(t => t.Status, Status.Deleted));
        }

        /// <summary>
        /// 批量删除评论相关回复
        /// </summary>
        /// <param name="idList">评论编号列表</param>
        /// <returns></returns>
        public async Task DeleteBatchAsyncReply(IEnumerable<long> idList)
        {
            await UpdateManyAsync(Filter.In(t => t.ParentID, idList), Builders<ArticleComment>.Update.Set(t => t.Status, Status.Deleted));
        }



        /// <summary>
        /// 更新是否为精选
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <param name="isSelection">是否为精选</param>
        /// <returns></returns>
        public async Task UpdateIsSelectionAsync(long commentId, bool isSelection)
        {
            await UpdateManyAsync(t => t.ID == commentId, Builders<ArticleComment>.Update.Set(t => t.IsSelection, isSelection));
        }
        /// <summary>
        /// 置顶Or取消置顶
        /// </summary>
        /// <param name="commentId">评论ID</param>
        /// <param name="isTopping">是否置顶</param>
        /// <returns></returns>
        public async Task<bool> UpdateToppingComment(long commentId,bool isTopping)
        {
            var filter = Filter.Eq(x => x.ID,commentId);
            var update = Update.Set(x => x.IsTopping, isTopping);
            if (isTopping)
            {
                update = update.Set(x => x.ToppingTime, DateTime.Now);
            }
            else
            {
                update = update.Set(x => x.ToppingTime, null);
            }
            var commentEn = await base.FindOneAndUpdateAsync(filter:filter,update: update);
            return commentEn != null;
        }

        #region helpers
        /// <summary>
        /// 根据参数组合查询条件
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="userName">用户名</param>
        /// <param name="type">状态</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="articleId">文章编号</param>
        private FilterDefinition<ArticleComment> GetFilter(long mallId, string keyword, string nickName,
            int type, DateTime? publishStartTime, DateTime? publishEndTime, long? articleId)
        {
            var filter = new List<FilterDefinition<ArticleComment>>() { Filter.Eq(t => t.MallID, mallId),Filter.Eq(t => t.Type, type), Filter.Eq(t => t.Status, Status.Normal) };

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filter.Add(Filter.Where(t => t.Content.Contains(keyword)));
            }
            if (!string.IsNullOrWhiteSpace(nickName))
            {
                filter.Add(Filter.Where(t => t.NickName.Contains(nickName)));//昵称
            }
            if (publishStartTime.HasValue)
            {
                filter.Add(Filter.Gte(t => t.CreateTime, publishStartTime.Value));
            }
            if (publishEndTime.HasValue)
            {
                filter.Add(Filter.Lte(t => t.CreateTime, publishEndTime.Value.AddDays(1).AddSeconds(-1)));
            }
            if (articleId.HasValue)
            {
                filter.Add(Filter.Eq(t => t.ArticleID, articleId.Value));
            }

            return Filter.And(filter);
        }
        #endregion
    }
}
