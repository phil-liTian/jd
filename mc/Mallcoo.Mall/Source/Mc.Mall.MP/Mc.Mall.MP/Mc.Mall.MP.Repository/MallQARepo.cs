using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class MallQARepo: MallBase_OPLog_Repository_Mongo<MallQA, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<MallQA>> GetList(long? mallId,long?uid, string userKeyWord, DateTime? beginTime, DateTime? endTime,Boolean? isReply,int status, long labDrop, int SourceType, string phone, int pageIndex = 1, int pageSize = 20)
        {
            var filter = GetFilter(mallId,uid, userKeyWord, beginTime, endTime,isReply,status, labDrop,null, SourceType, phone);
            var list = await GetListAsync(filter, null, Sort.Descending(t => t.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 总条数
        /// </summary>
        /// <returns></returns>

        public async Task<int> GetCount(long? mallId,long?uid, string userKeyWord, DateTime? beginTime, DateTime? endTime, Boolean? isReply,int status, long labDrop,int SourceType,string phone)
        {
            var filter = GetFilter(mallId,uid, userKeyWord, beginTime, endTime,isReply, status,  labDrop, null, SourceType,phone);
            var list = await GetListAsync(filter);
            var count = 0;
            if (list != null && list.Count > 0)
            {
                count = list.Count;
            }
            return count;
        }

        public FilterDefinition<MallQA> GetFilter(long? mallId,long? uid, string userKeyWord, DateTime? beginTime, DateTime? endTime,Boolean? isReply,int status, long labDrop, long? id,int SourceType, string phone)
        {
            List<FilterDefinition<MallQA>> filterList = new List<FilterDefinition<MallQA>>();

            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            else if (!string.IsNullOrEmpty(phone))
            {
                filterList.Add(Filter.Eq(x => x.UserMobile, phone));
            }

            if (!string.IsNullOrEmpty(userKeyWord))
            {
                userKeyWord.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.UserNickName.Contains(userKeyWord) ||x.UserCardNo.Contains(userKeyWord) ||x.UserMobile.Contains(userKeyWord)));
            }

            if (beginTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, beginTime.Value));
            }

            if (endTime.HasValue)
            {
                var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }

            if (isReply.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsReply, isReply.Value));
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
            if (SourceType > 0)
            {
                filterList.Add(Filter.Eq(x => x.SourceType, SourceType));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (labDrop == -1)//全部
            {

            }
            if (labDrop == 0)//没有标签的
            {
                filterList.Add(Filter.Eq(x => x.LableID, null));
            }
            if (labDrop >0)//具体那个标签
            {
                filterList.Add(Filter.Eq("LableID", labDrop));//(Filter.(x => x.LableID,labDrop));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<MallQA>> GetListExport(long? mallId, string userKeyWord, DateTime? beginTime, DateTime? endTime, Boolean? isReply, int status, long labDrop, int pageSize, long? id, int SourceType)
        {
            FilterDefinition<MallQA> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallId, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, id.Value, SourceType,"");
            }
            else
            {
                filter = GetFilter(mallId, null, userKeyWord, beginTime, endTime, isReply, status, labDrop, null, SourceType,"");
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;

        }

        public async Task<List<MallQA>> GetInById(IList<long> id)
        {
            List<FilterDefinition<MallQA>> filterList = new List<FilterDefinition<MallQA>>();
            filterList.Add(Filter.In(x=>x.ID, id));
            var filter = Filter.And(filterList);
            return await GetListAsync(filter);
        }

        #region 获取意见反馈数量
        /// <summary>
        /// 获取意见反馈数量
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<long> GetMallQAReplyCount(long mallId)
        {
            var filter = Filter.Empty;
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.MallID), mallId));
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.IsReply), false));
            filter = Filter.And(filter, Filter.Eq(nameof(MallQA.Status), Status.Normal));
            //查询当前条件下数据的数量
            long count = await this.CountAsync(filter: filter);
            return count;
        }
        #endregion

    }
}
