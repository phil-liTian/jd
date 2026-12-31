using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.Mall.MP.Repository
{
    public class CommentRepo : MallBase_OPLog_Repository_Mongo<Comment, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<Comment>> GetList(long? mallId,CommentType type, long rid, long? uid,int status,DateTime? beginTime,DateTime? endTime,Boolean? isReply, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallId,type, rid, uid,status,beginTime,endTime,isReply);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.CommentTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总条数
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetCount(long? mallId,CommentType type, long rid, long? uid, int status, DateTime? beginTime, DateTime? endTime,Boolean? isReply)
        {
            var filter = GetFilter(mallId,type, rid, uid,status,beginTime,endTime,isReply);
            var list = await GetListAsync(filter);
            var count = 0;
            if (list != null && list.Count > 0)
            {
                count = list.Count;
            }
            return count;
        }

        public FilterDefinition<Comment> GetFilter(long? mallId,CommentType type, long rid,long? uid, int status, DateTime? beginTime, DateTime? endTime,Boolean? isReply)
        {
            List<FilterDefinition<Comment>> filterList = new List<FilterDefinition<Comment>>();

            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            filterList.Add(Filter.Gte(x => x.CommentType, type));

            if (rid != 0)
            {
                filterList.Add(Filter.Eq(x => x.RID, rid));
            }

            if (status != 0)
            {
                if (status == 1)
                {
                    filterList.Add(Filter.Eq(x => x.Status, Status.Normal));
                }
                else if (status == -1)
                {
                    filterList.Add(Filter.Eq(x => x.Status, Status.Deleted));
                }
            }

            if (beginTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CommentTime, beginTime.Value));
            }

            if (endTime.HasValue)
            {
                var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CommentTime, endtime));
            }

            if (isReply.HasValue)
            {
                filterList.Add(Filter.Eq(x=>x.IsReply,isReply.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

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
