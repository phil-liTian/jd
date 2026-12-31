using Mc.Content.Entity;
using Mc.Content.MP.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business
{
    public class ArticleCommentBusiness
    {
        private static ArticleCommentRepo ArticleCommentRepository
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleCommentRepo>();
            }
        }
        private static ArticleRepo ArticleRepository
        {
            get
            {
                return RepositoryContainer.Resolve<ArticleRepo>();
            }
        }



        /// <summary>
        /// 获取文章品论/回复列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="userName">用户名</param>
        /// <param name="type">类型（评论/回复）</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="sortBy">排序列</param>
        /// <param name="articleId">文章编号</param>
        /// <param name="pageIndex">页码</param>
        /// <param name="pageSize">页面大小</param>
        /// <returns></returns>
        public static async Task<IEnumerable<ArticleComment>> GetListAsync(long mallId, string keyword, string nickName,
           int type, DateTime? publishStartTime, DateTime? publishEndTime, string sortBy, long? articleId, int pageIndex = 1, int pageSize = 10)
        {
            var result = await ArticleCommentRepository.GetListAsync(mallId, keyword, nickName, type, publishStartTime, publishEndTime, sortBy, articleId, pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 获取搜索总数
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">关键字</param>
        /// <param name="userName">用户名</param>
        /// <param name="type">类型（评论/回复）</param>
        /// <param name="publishStartTime">发表开始日期</param>
        /// <param name="publishEndTime">发表结束日期</param>
        /// <param name="articleId">文章编号</param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long mallId, string keyword, string userName,
           int type, DateTime? publishStartTime, DateTime? publishEndTime, long? articleId)
        {
            var result = await ArticleCommentRepository.GetCountAsync(mallId, keyword, userName, type, publishStartTime, publishEndTime, articleId);

            return result;
        }

        /// <summary>
        /// 删除单条评论/回复
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <returns></returns>
        public static async Task DeleteAsync(long commentId,int type)
        {
            await ArticleCommentRepository.DeleteAsync(commentId);

            if (type == 1)//评论
            {
                //级联删除相关回复
                await ArticleCommentRepository.DeleteAsyncReply(commentId);

                //更新文章有效评论数量
                await UpdateArticleCommentCount(commentId);
            }

        }

        /// <summary>
        /// 批量删除评论/回复
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public static async Task DeleteBatchAsync(IEnumerable<long> idList,int type)
        {
            await ArticleCommentRepository.DeleteBatchAsync(idList);

            if (type == 1)//评论，级联删除相关回复
            {
                //级联删除相关回复
                await ArticleCommentRepository.DeleteBatchAsyncReply(idList);

                foreach (var commentId in idList)
                {
                    //更新文章有效评论数量
                    await UpdateArticleCommentCount(commentId);
                }
            }
        }

        /// <summary>
        /// 更新文章有效评论数量
        /// </summary>
        /// <param name="commentId"></param>
        /// <returns></returns>
        private static async Task UpdateArticleCommentCount(long commentId)
        {
            //更新文章有效评论数量
            var article = await ArticleCommentRepository.GetAsync(commentId);
            int count = await ArticleCommentRepository.GetCommentCountAsync(article.ArticleID);

            await ArticleRepository.UpdateCommentCountAsync(article.ArticleID, count);
        }


        /// <summary>
        /// 更新是否为精选
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <param name="isSelection">是否为精选</param>
        /// <returns></returns>
        public static async Task UpdateIsSelectionAsync(long commentId, bool isSelection)
        {
            await ArticleCommentRepository.UpdateIsSelectionAsync(commentId, isSelection);
        }


        /// <summary>
        /// 删除单条评论/回复
        /// </summary>
        /// <param name="commentId">评论/回复编号</param>
        /// <returns></returns>
        public static async Task ToppingArticleComment(long commentId)
        {
            await ArticleCommentRepository.DeleteAsync(commentId);
        }

        /// <summary>
        /// 置顶/取消置顶
        /// </summary>
        /// <param name="commentId">评论ID</param>
        /// <param name="isTopping">是否置顶</param>
        /// <returns></returns>
        public static async Task<bool> UpdateToppingComment(long commentId, bool isTopping)
        {
            return await ArticleCommentRepository.UpdateToppingComment(commentId: commentId, isTopping: isTopping);
        }
    }
}
