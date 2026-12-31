using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.Community;
using Mc.Custom.Enum.Lease;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.Community
{
    public class CommunityContentCommentRespository : CustomBaseRepository_Mongo<CommunityContentComment, long>
    {
        public async Task<Tuple<List<CommunityContentComment>, long>> GetListAsync(long mallID, long communityContentID, string nickName, int pageIndex, int pageSize, LeaseItemListSortType sortType, AuditStatus? auditStatus = null)
        {
            var where = Filter.Where(o => o.MallID == mallID  && o.CommunityContentID == communityContentID && o.IsDel == false);
            if (!string.IsNullOrWhiteSpace(nickName))
            {
                where = Filter.And(where, Filter.Where(o => o.NickName.Contains(nickName)));
            }
            if (auditStatus.HasValue) {
                where = Filter.And(where, Filter.Where(o => o.AuditStatus== auditStatus));
            }
            var count = await base.CountAsync(where);
            var sort = Sort.Descending(x => x.CreateTime);
            switch (sortType)
            {
                case LeaseItemListSortType.DateAsc:
                    sort = Sort.Ascending(x => x.CreateTime);
                    break;
                case LeaseItemListSortType.DateDesc:
                    sort = Sort.Descending(x => x.CreateTime);
                    break;
                default:
                    break;
            }
            var list = new List<CommunityContentComment>() { };
            if (pageSize==0) 
            {
                list = await base.GetListAsync(where, null, sort);
            }
            else
            {
                list = await base.GetListAsync(where, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            }
            return new Tuple<List<CommunityContentComment>, long>(list, count);
        }

        public async Task UpdateOneAsync(CommunityContentComment comment)
        {
            await base.UpdateOneAsync(o => o.ID == comment.ID, comment);
        }

       /// <summary>
       /// 根据内容id查询有多少条未审核的评论
       /// </summary>
       /// <param name="mallID"></param>
       /// <param name="communityContentIDs"></param>
       /// <returns></returns>
        public async Task<List<CommentCountModel>> GetCommentCountByContentIDs(long mallID, List<long> communityContentIDs)
        {
            var list = await base.AggregateAsync<CommentCountModel, long>(filter: Filter.Where(x => x.MallID == mallID && communityContentIDs.Contains(x.CommunityContentID)&&x.AuditStatus== AuditStatus.NotAudit), id: x => x.CommunityContentID, group: x => new CommentCountModel()
            {
                ContentId = x.Key,
                Count = x.Count(),
            }, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Descending);
            return list;
        }
    }
}
