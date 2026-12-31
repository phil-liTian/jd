
using Mc.ClientUser.Entity;
using Mc.ClientUser.BaseRepository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    public class MallCardRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<MallCard, long>
    {
        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Mc.ClientUser.Entity.MallCard>> GetList(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd,long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID,activeTimeStart,activeTimeEnd, null);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
        }

        public async Task<Tuple<List<Mc.ClientUser.Entity.MallCard>, long>> GetTupleList(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd,long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd,sourceMallID, activeTimeStart, activeTimeEnd, null);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);

            return new Tuple<List<MallCard>, long>(list, count);
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd,long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd)
        {
            var filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID, activeTimeStart, activeTimeEnd, null);

            long count = await CountAsync(filter);
            return count;
        }

        private FilterDefinition<Mc.ClientUser.Entity.MallCard> GetFilter(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd, long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, long? id)
        {
            List<FilterDefinition<Mc.ClientUser.Entity.MallCard>> filterList = new List<FilterDefinition<Mc.ClientUser.Entity.MallCard>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (uid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UID, uid.Value));
            }
            if (!string.IsNullOrEmpty(cardno))
            {
                filterList.Add(Filter.Where(x => x.CardNo.Contains(cardno)));
                //filterList.Add(Filter.Eq(x => x.CardNo, cardno));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Where(x => x.Mobile.Contains(mobile)));
            }
            if (cardtypeid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CardTypeID, cardtypeid.Value));
            }
            if (applytimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ApplyTime, applytimeStart.Value));
            }
            if (applytimeEnd.HasValue)
            {
                var endtime = applytimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.ApplyTime, endtime));
            }
            if (bonusstart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.Bonus, bonusstart.Value));
            }
            if (bonusend.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.Bonus, bonusend.Value));
            }
            if (isbinduser.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.IsBindUser, isbinduser.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            if (dataSource.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DataSource, dataSource.Value));
            }
            if (!string.IsNullOrEmpty(refid))
            {
                filterList.Add(Filter.Eq(x => x.RefID, refid));
            }
            if (createtimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createtimeStart.Value));
            }
            if (createtimeEnd.HasValue)
            {
                var endtime = createtimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (sourceMallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.SourceMallID, sourceMallID.Value));
            }
            if (activeTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.BISyncTime, activeTimeStart.Value));
            }
            if (activeTimeEnd.HasValue)
            {
                var endtime = activeTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.BISyncTime, endtime));
            }
            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<Mc.ClientUser.Entity.MallCard>> GetListExport(long? mallID, long? uid, string cardno, string mobile, int? cardtypeid, DateTime? applytimeStart, DateTime? applytimeEnd, double? bonusstart, double? bonusend, bool? isbinduser, Status? status, DataSource? dataSource, string refid, DateTime? createtimeStart, DateTime? createtimeEnd,long? sourceMallID, DateTime? activeTimeStart, DateTime? activeTimeEnd, int pageSize, long? id)
        {
            //var mallcardlist = new List<MallCard>();
            FilterDefinition<MallCard> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID,activeTimeStart,activeTimeEnd, id.Value);
            }
            else
            {
                filter = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, isbinduser, status, dataSource, refid, createtimeStart, createtimeEnd, sourceMallID,activeTimeStart,activeTimeEnd, null);
            }
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);


            //if (list != null && list.Count > 0)
            //{
            //    var id = list[list.Count - 1].ID;
            //    mallcardlist.AddRange(list);
            //    while (true)
            //    {
            //        var filterTT = GetFilter(mallID, uid, cardno, mobile, cardtypeid, applytimeStart, applytimeEnd, bonusstart, bonusend, status, id);
            //        var tlist = await GetListAsync(filterTT, null, Sort.Descending(x => x.ID), 10000);
            //        if (tlist != null && tlist.Count > 0)
            //        {
            //            mallcardlist.AddRange(tlist);
            //            id = tlist[tlist.Count - 1].ID;
            //        }
            //        else
            //        {
            //            break;
            //        }
            //    }
            //}
            return list;

        }


        /// <summary>
        /// 通过商场id和卡号获取会员信息
        /// </summary>
        /// <param name="mallid">商场id</param>
        /// <param name="cardNo">会员卡卡号</param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Entity.MallCard> Get(long mallid, string cardNo)
        {
            var model = await GetAsync(t => t.MallID == mallid && t.CardNo == cardNo && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            return model;
        }

        /// <summary>
        /// 通过商场id和卡号或手机获取会员信息
        /// </summary>
        /// <param name="mallid">商场id</param>
        /// <param name="cardNoMobile">会员卡卡号</param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Entity.MallCard> GetByCardNoMobile(long mallid, string cardNoMobile)
        {
            var model = await GetAsync(t => t.MallID == mallid && t.Mobile == cardNoMobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            if (model == null)
            {
                model = await GetAsync(t => t.MallID == mallid && t.CardNo == cardNoMobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
            }
            return model;
        }

        /// <summary>
        /// 通过商场id和卡号或手机获取会员信息
        /// </summary>
        /// <param name="mallid">商场id</param>
        /// <returns></returns>
        public async Task<Mc.ClientUser.Entity.MallCard> GetByCardNoOrMobile(long mallid, string cardNo, string Mobile)
        {
            if (!string.IsNullOrWhiteSpace(cardNo))
            {
                var model = await GetAsync(t => t.MallID == mallid && t.CardNo == cardNo && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                if (model != null)
                {
                    return model;
                }
            }
            if (!string.IsNullOrWhiteSpace(Mobile))
            {
                var model = await GetAsync(t => t.MallID == mallid && t.Mobile == Mobile && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true);
                if (model != null)
                {
                    return model;
                }
            }
            return null;
        }

        /// <summary>
        /// 批量获取会员信息
        /// </summary>
        /// <param name="uids"></param>
        /// <param name="mallId"></param>
        /// <param name="status"></param>
        /// <param name="isBindUser"></param>
        /// <returns></returns>
        public async Task<List<MallCard>> GetBatchMallCard(IEnumerable<long> cardTypeIDList, IEnumerable<long> uids, long mallId, GenderType? gender, DateTime? startTime, DateTime? endTime, Status? status, bool? isBindUser)
        {
            List<FilterDefinition<MallCard>> filterList = new List<FilterDefinition<MallCard>>();
            if (cardTypeIDList != null && cardTypeIDList.ToList().Count > 0)
            {
                filterList.Add(Filter.In(nameof(MallCard.CardTypeID), cardTypeIDList));
            }
            if (uids != null && uids.ToList().Count > 0)
            {
                filterList.Add(Filter.In(t => t.UID, uids));
            }
            if (mallId > 0)
            {
                filterList.Add(Filter.Eq(t => t.MallID, mallId));
            }
            if (gender.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Gender, gender.Value));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gt(t => t.Birthday, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lt(t => t.Birthday, endTime.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            if (isBindUser.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.IsBindUser, isBindUser.Value));
            }

            var filter = Filter.And(filterList);
            //var fields = Projection.Include(nameof(MallCard.UID)).Include(nameof(MallCard.CardTypeID)).Include(nameof(MallCard.MallID));
            var projection = Projection.Include(t => t.MallID).Include(t => t.UID).Include(t => t.CardTypeID);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 根据卡样ID批量获取会员信息
        /// </summary>
        /// <param name="cardTypeIDList"></param>
        /// <param name="mallId"></param>
        /// <param name="pageSize"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<List<MallCard>> GetBatchPagingMallCard(IEnumerable<long> cardTypeIDList, long mallId, int pageSize, long? userID)
        {
            var filter = Filter.Eq(nameof(MallCard.MallID), mallId);
            if (userID > 0)
                filter = Filter.And(filter, Filter.Gt(nameof(MallCard.UID), userID.Value));
            filter = Filter.And(filter, Filter.In(nameof(MallCard.CardTypeID), cardTypeIDList), Filter.Eq(nameof(MallCard.Status), Mall.Enum.Status.Normal), Filter.Eq(nameof(MallCard.IsBindUser), true));
            //var projection = Projection.Include(nameof(MallCard.UID));
            var sort = Sort.Ascending(nameof(MallCard.UID));
            var projection = Projection.Include(t => t.MallID).Include(t => t.UID).Include(t => t.CardTypeID);
            return await GetListAsync(filter, projection, sort, pageSize);
        }

        /// <summary>
        /// 定制导出列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createtimeStart"></param>
        /// <param name="createtimeEnd"></param>
        /// <param name="pageSize"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<Mc.ClientUser.Entity.MallCard>> GetListProjectExport(long? mallID, DateTime? createtimeStart, DateTime? createtimeEnd, int pageSize, long? id)
        {
            FilterDefinition<MallCard> filter;
            if (id.HasValue)
            {
                filter = GetFilterProject(mallID, createtimeStart, createtimeEnd, id.Value);
            }
            else
            {
                filter = GetFilterProject(mallID, createtimeStart, createtimeEnd, null);
            }
            var projection = Projection.Include(t => t.MallID).Include(t => t.UID).Include(t => t.CreateTime);
            var list = await GetListAsync(filter, projection, Sort.Descending(x => x.ID), pageSize);

            return list;
        }

        /// <summary>
        /// 定制导出总数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createtimeStart"></param>
        /// <param name="createtimeEnd"></param>
        /// <returns></returns>
        public async Task<long> GetCountProject(long? mallID, DateTime? createtimeStart, DateTime? createtimeEnd)
        {
            var filter = GetFilterProject(mallID, createtimeStart, createtimeEnd, null);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 定制导出
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="createtimeStart"></param>
        /// <param name="createtimeEnd"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        private FilterDefinition<Mc.ClientUser.Entity.MallCard> GetFilterProject(long? mallID, DateTime? createtimeStart, DateTime? createtimeEnd, long? id)
        {
            List<FilterDefinition<Mc.ClientUser.Entity.MallCard>> filterList = new List<FilterDefinition<Mc.ClientUser.Entity.MallCard>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }

            if (createtimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createtimeStart.Value));
            }
            if (createtimeEnd.HasValue)
            {
                var endtime = createtimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            filterList.Add(Filter.Eq(x => x.IsBindUser, true));
            var filter = Filter.And(filterList);

            return filter;
        }

        /// <summary>
        /// 获取会员信息列表（分页）(分销app查询条件)
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="invitedUID"></param>
        /// <param name="createStartTime"></param>
        /// <param name="createEndTime"></param>
        /// <param name="pagingID"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<MallCard>> GetUserListPaging(long projectType, long invitedUID, DateTime? createStartTime, DateTime? createEndTime, long pagingID, int pageSize)
        {
            var filterList = new List<FilterDefinition<MallCard>>();

            filterList.Add(Filter.Eq(t => t.ProjectType, projectType));
            filterList.Add(Filter.Eq(t => t.InvitedUID, invitedUID));

            if (pagingID > 0)
            {
                filterList.Add(Filter.Gt(t => t.ID, pagingID));
            }

            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }

            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }

            var filter = Filter.And(filterList);
            var sort = Sort.Ascending(t => t.CreateTime);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Mobile).Include(t => t.UID).Include(t => t.ProjectType).Include(t => t.CreateTime);
            return await GetListAsync(filter, projection, sort, pageSize);
        }
    }
}
