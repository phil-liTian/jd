using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 商品评论
    /// </summary>
    public class CommentRepository : ShoppingMallBaseRepository_Mongo<Comment, long>
    {
        /// <summary>
        /// 获取评论列表
        /// </summary>
        /// <param name="commitType"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        public List<Comment> GetList(DateTime startTime, DateTime endTime, CommitType commitType = CommitType.ItemCommit)
        {
            var filter = Filter.Where(x => x.CommitType == commitType && x.CommentTime >= startTime && x.CommentTime <= endTime);
            var sort = Sort.Descending(x => x.CommentTime);

            return GetList(filter, sort: sort);
        }

        /// <summary>
        /// 获取指定商品的评价
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="limit"></param>
        /// <param name="commitType"></param>
        /// <returns></returns>
        public List<Comment> GetListByPid(long productId, int limit, CommitType commitType = CommitType.ItemCommit)
        {
            var filter = Filter.Where(x => x.CommitType == commitType && x.RefID == productId);
            var sort = Sort.Descending(x => x.CommentTime);
            return GetList(filter, sort: sort, limit: limit);
        }
    }
}
