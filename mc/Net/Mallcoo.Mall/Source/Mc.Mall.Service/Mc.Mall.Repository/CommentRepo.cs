using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.Mall.Repository;

namespace Mc.Mall.MP.Repository
{
    public class CommentRepo : MallSPBaseRepository_Mongo<Comment, long>
    {
        
        #region 获取新增商户评论数量
        /// <summary>
        /// 获取新增商户评论数量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetCommentCount(long mallId)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(Comment.MallID), mallId));
            filter = Filter.And(filter, Filter.Eq(nameof(Comment.CommentType), Mc.Mall.Enum.CommentType.ShopComment));
            filter = Filter.And(filter, Filter.Eq(nameof(Comment.IsReply), false));
            filter = Filter.And(filter, Filter.Eq(nameof(Comment.Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            return count;
        }
        #endregion

    }
}
