using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 评论
    /// </summary>
    public class CommentRepo : MallSPBaseRepository_Mongo<Comment, long>
    {
        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid">用户ID</param>
        /// <param name="CommentType">评论类别</param>
        /// <param name="RID">管理ID</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Comment>> GetList(long mallID, CommentType commentType, long rID, int pageIndex = 1, int pageSize = 10)
        {
            //List<FilterDefinition<Comment>> filterList = new List<FilterDefinition<Comment>>();
            //filterList.Add(Filter.Eq(nameof(Comment.MallID), mallID));
            var filter = Filter.And(Filter.Eq(nameof(Comment.MallID), mallID), Filter.Eq(nameof(Comment.CommentType), commentType), Filter.Eq(nameof(Comment.RID), rID), Filter.Eq(nameof(Comment.Status),Status.Normal));

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 评论列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid">用户ID</param>
        /// <param name="CommentType">评论类别</param>
        /// <param name="RID">管理ID</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Task<long> GetCount(long mallID, CommentType commentType, long rID)
        {
            var filter = Filter.And(Filter.Eq(nameof(Comment.MallID), mallID), Filter.Eq(nameof(Comment.CommentType), commentType), Filter.Eq(nameof(Comment.RID), rID), Filter.Eq(nameof(Comment.Status), Status.Normal));

            return CountAsync(filter);
        }
    }
}
