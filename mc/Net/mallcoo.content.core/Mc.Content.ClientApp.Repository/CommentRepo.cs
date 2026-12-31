using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class CommentRepo : ContentBaseRepository_Mongo<ArticleComment, long>
    {
        /// <summary>
        /// 获取评论列表
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isSelection">是否加精</param>
        /// <returns></returns>
        public async Task<List<ArticleComment>> GetCommentList(CommentListRequest request, bool isSelection = false)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ArticleID == request.AID && c.Type == 1 && c.Status == Mall.Enum.Status.Normal && c.IsSelection == isSelection);
            if (!isSelection)
            {
                var list = await GetListAsync(filter, null, Sort.Descending(c => c.CreateTime), request.PS, (request.PI - 1) * request.PS);
                return list;
            }
            else
            {
                var list = await GetListAsync(filter, null, Sort.Descending(c => c.CreateTime));
                return list;
            }
        }

        /// <summary>
        /// 获取某一个评论的回复列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<List<ArticleComment>> GetRevertList(RevertListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ArticleID == request.AID && c.Type == 2 && c.ParentID == request.PID && c.Status == Mall.Enum.Status.Normal);
            var list = await GetListAsync(filter, null, Sort.Ascending(c => c.CreateTime), request.PS, (request.PI - 1) * request.PS);
            return list;
        }

        /// <summary>
        /// 获取某一个评论的回复数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<long> GetRevertCount(RevertListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ArticleID == request.AID && c.Type == 2 && c.ParentID == request.PID && c.Status == Mall.Enum.Status.Normal);
            var count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 添加评论或回复
        /// </summary>
        /// <param name="comment"></param>
        /// <returns></returns>
        public async Task AddComment(ArticleComment comment)
        {
            await InsertAsync(comment);
        }

        /// <summary>
        /// 获取评论详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ArticleComment> GetCommentDetail(CommentDetailRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ID == request.ID && c.ArticleID == request.AID && c.Status == Mall.Enum.Status.Normal);
            var detail = await GetAsync(filter);
            return detail;
        }

        /// <summary>
        /// 给评论点赞
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task Like(CommentLikeRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ArticleID == request.AID && c.Type == 1 && c.ID == request.ID);
            var update = Update.Inc("LikeCount", 1);
            await FindOneAndUpdateAsync(filter, update);
        }

        public async Task<List<ArticleComment>> GetSelectionCommentList(CommentListRequest request)
        {
            var filter = Filter.Where(c => c.MallID == request.MallID && c.ArticleID == request.AID && c.Type == 1 && c.Status == Mall.Enum.Status.Normal && c.IsSelection == true);
            var sort = Sort.Descending(x => x.ToppingTime).Ascending(x => x.CreateTime) ;
            return await GetListAsync(filter, null, sort, request.PS, (request.PI - 1) * request.PS);
        }
    }
}
