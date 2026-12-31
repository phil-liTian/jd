using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Repository;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.Mall.Enum;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<User, long>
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
        public async Task<List<User>> GetList(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? userid, long? sourceMallID, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, true);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            //count = await CountAsync(filter);

            var rlis = list.ToList();
            return rlis;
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
        public async Task<Tuple<List<User>, long>> GetTupleList(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? userid, long? sourceMallID, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userid, sourceMallID, true);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);
            return new Tuple<List<User>, long>(list, count);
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
        public async Task<long> GetCount(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? userId, long? sourceMallID)
        {
            var filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, userId, sourceMallID, true);

            long count = await CountAsync(filter);
            return count;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallids"></param>
        /// <param name="nickName"></param>
        /// <param name="mobile"></param>
        /// <param name="applytimestart"></param>
        /// <param name="applytimeend"></param>
        /// <param name="status"></param>
        /// <param name="id"></param>
        /// <param name="isEquserid">为了和 id=LT 区分</param>
        /// <returns></returns>
        private FilterDefinition<User> GetFilter(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, long? id, long? sourceMallID, bool isEquserid = false)
        {
            List<FilterDefinition<User>> filterList = new List<FilterDefinition<User>>();


            if (mallids != null && mallids.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallids)); //Where(x => mallids.Contains(x.MallID)));
                //filterList.Add(Filter.Where(x => x.MallID==mallids.FirstOrDefault()));
            }
            if (!string.IsNullOrEmpty(nickName))
            {
                filterList.Add(Filter.Where(x => x.NickName.Contains(nickName)));
            }
            //if (!string.IsNullOrEmpty(mobile))
            //{
            //    filterList.Add(Filter.Where(x => x.Mobile.Contains(mobile)));
            //}
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (applytimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, applytimestart.Value));
            }
            if (applytimeend.HasValue)
            {
                var endtime = applytimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            else
            {
                filterList.Add(Filter.Ne(x => x.Status, Status.Deleted));
            }
            if (sourceMallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, sourceMallID.Value));
            }
            if (isEquserid)
            {
                if (id.HasValue)
                {
                    filterList.Add(Filter.Eq(x => x.ID, id.Value));
                }
            }
            else
            {
                if (id.HasValue)
                {
                    filterList.Add(Filter.Lt(x => x.ID, id.Value));
                }
            }
            var filter = Filter.And(filterList);

            return filter;
        }


        public async Task<List<User>> GetListExport(List<long> mallids, string nickName, string mobile, DateTime? applytimestart, DateTime? applytimeend, Status? status, int pageSize, long? id, long? sourceMallID, bool ismaxId = false)
        {
            //var userlist = new List<User>();
            FilterDefinition<User> filter;
            if (id.HasValue)
            {
                if (ismaxId)
                {
                    filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, id.Value, sourceMallID, false);
                }
                else
                {
                    filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, id.Value, sourceMallID, true);
                }
            }
            else
            {
                filter = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status, null, sourceMallID);
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);


            //if (list != null && list.Count > 0)
            //{
            //    var id = list[list.Count - 1].ID;
            //    userlist.AddRange(list);
            //    while (true)
            //    {
            //        var filterTT = GetFilter(mallids, nickName, mobile, applytimestart, applytimeend, status,id);
            //        var tlist = await GetListAsync(filterTT, null, Sort.Descending(x => x.ID), 10000);
            //        if (tlist != null && tlist.Count > 0)
            //        {
            //            userlist.AddRange(tlist);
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

        public async Task<List<User>> GetBatchUser(List<long> mallIds, List<long> userIDList, Status? status)
        {
            List<FilterDefinition<User>> filterList = new List<FilterDefinition<User>>();
            if (mallIds != null && mallIds.Count > 0)
            {
                filterList.Add(Filter.In(t => t.MallID, mallIds));
            }
            if (userIDList != null && userIDList.Count > 0)
            {
                filterList.Add(Filter.In(t => t.ID, userIDList));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            var filter = Filter.And(filterList);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Mobile).Include(t => t.Status);
            return await GetListAsync(filter, projection);
        }

        /// <summary>
        /// 批量获取分页用户信息
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="mallIds"></param>
        /// <param name="userIDList"></param>
        /// <param name="status"></param>
        /// <param name="pagingUserID"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<User>> GetBatchPagingUser(long projectType, List<long> mallIds, List<long> userIDList, Status? status, long pagingUserID, int pageSize)
        {
            List<FilterDefinition<User>> filterList = new List<FilterDefinition<User>>();
            if (projectType > 0)
            {
                filterList.Add(Filter.Eq(t => t.ProjectType, projectType));
            }
            if (mallIds != null && mallIds.Count > 0)
            {
                filterList.Add(Filter.In(t => t.MallID, mallIds));
            }
            if (userIDList != null && userIDList.Count > 0)
            {
                filterList.Add(Filter.In(t => t.ID, userIDList));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            if (pagingUserID > 0)
            {
                filterList.Add(Filter.Gt(t => t.ID, pagingUserID));
            }
            var filter = Filter.And(filterList);
            var sort = Sort.Ascending(t => t.ID);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Mobile).Include(t => t.ProjectType);
            return await GetListAsync(filter, projection, sort, pageSize);
        }


        #region 注销用户查询
        public async Task<Tuple<List<User>, long>> GetLoginOffTupleList(List<long> mallids, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? userid, int pageIndex = 1, int pageSize = 0)
        {
            var filter = GetLoginOffFilter(mallids, mobile, applytimestart, applytimeend, loginOffTimeStart, loginOffTimeEnd, userid, true);

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);

            long count = await CountAsync(filter);
            return new Tuple<List<User>, long>(list, count);
        }

        private FilterDefinition<User> GetLoginOffFilter(List<long> mallids, string mobile, DateTime? applytimestart, DateTime? applytimeend, DateTime? loginOffTimeStart, DateTime? loginOffTimeEnd, long? id, bool isEquserid = false)
        {
            List<FilterDefinition<User>> filterList = new List<FilterDefinition<User>>();

            if (mallids != null && mallids.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallids)); //Where(x => mallids.Contains(x.MallID)));
                //filterList.Add(Filter.Where(x => x.MallID==mallids.FirstOrDefault()));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (applytimestart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, applytimestart.Value));
            }
            if (applytimeend.HasValue)
            {
                var endtime = applytimeend.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (loginOffTimeStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.LoginOffTime, loginOffTimeStart.Value));
            }
            if (loginOffTimeEnd.HasValue)
            {
                var endtime = loginOffTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.LoginOffTime, endtime));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ID, id.Value));
            }

            filterList.Add(Filter.Eq(x => x.Status, Status.Deleted));
            filterList.Add(Filter.Eq(x => x.IsUserLoginOff, true));
            var filter = Filter.And(filterList);

            return filter;
        }
        #endregion

        /// <summary>
        /// 获取用户信息列表（分页）(分销app查询条件)
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="mallIds"></param>
        /// <param name="userIDList"></param>
        /// <param name="status"></param>
        /// <param name="pagingUserID"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<User>> GetUserListPaging(long projectType, long invitedUID, DateTime? createStartTime, DateTime? createEndTime, long pagingUserID, int pageSize)
        {
            List<FilterDefinition<User>> filterList = new List<FilterDefinition<User>>();

            filterList.Add(Filter.Eq(t => t.ProjectType, projectType));
            filterList.Add(Filter.Eq(t => t.InvitedUID, invitedUID));

            if (pagingUserID > 0)
            {
                filterList.Add(Filter.Gt(t => t.ID, pagingUserID));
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
            var sort = Sort.Ascending(t => t.ID);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Mobile).Include(t => t.ProjectType).Include(t => t.Avatar).Include(t => t.NickName).Include(t => t.CreateTime);
            return await GetListAsync(filter, projection, sort, pageSize);
        }
        
        /// <summary>
        /// 获取用户信息列表(分销app查询条件)
        /// </summary>
        /// <param name="projectType"></param>
        /// <param name="userIds"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<User>> GetUserListByIds(long projectType, List<long> userIds, Status? status = null)
        {
            var filterList = new List<FilterDefinition<User>>
            {
                Filter.Eq(t => t.ProjectType, projectType)
            };
            if (userIds != null && userIds.Count > 0)
            {
                filterList.Add(Filter.In(t => t.ID, userIds));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(t => t.Status, status.Value));
            }
            var filter = Filter.And(filterList);
            var projection = Projection.Include(t => t.MallID).Include(t => t.ID).Include(t => t.Mobile).Include(t => t.ProjectType).Include(t => t.Avatar).Include(t => t.NickName).Include(t => t.CreateTime);
            return await GetListAsync(filter, projection);
        }

    }
}
