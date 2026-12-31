using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class UserAuthInfoRepo : BaseRepository.Mongo.ParkBaseRepository_Mongo<Mc.Park.Entity.UserAuthInfo, string>
    {
        public Task<UserAuthInfo> GetUserAuthInfo(long mallID, long uid)
        {
            return GetAsync(x => x.MallID == mallID && x.UID == uid);
        }

        public Task<UserAuthInfo> GetUserAuthInfo(long mallID)
        {
            return GetAsync(x => x.MallID == mallID);
        }

        public async Task<List<Entity.UserAuthInfo>> GetList(long mallID, long? uid, string orderRecords = "", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, uid, orderRecords);
            var list = await GetListAsync(filter, null, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallID, long? uid, string orderRecords = "")
        {
            var filter = GetFilter(mallID, uid, orderRecords);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Mc.Park.Entity.UserAuthInfo> GetFilter(long mallID, long? uid, string orderRecords = "")
        {
            List<FilterDefinition<Entity.UserAuthInfo>> filterList = new List<FilterDefinition<Mc.Park.Entity.UserAuthInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID));
            if (uid.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UID == uid.Value));
            }
            var filterAnd = Filter.And(filterList);

            //或 任意匹配
            List<FilterDefinition<Entity.UserAuthInfo>> filterOrList = new List<FilterDefinition<Mc.Park.Entity.UserAuthInfo>>();
            if (!string.IsNullOrEmpty(orderRecords))
            {
                List<string> orderRecordsList = orderRecords.Split(',').Select(x => x).ToList();
                foreach (var orderRecord in orderRecordsList)
                {
                    filterOrList.Add(Filter.Where(x => x.AllowOrderRecord.Contains(orderRecord)));
                }
            }
            if (filterOrList.Count > 0)
            {
                var filterOr = Filter.Or(filterOrList);
                var filter = Filter.And(filterAnd, filterOr);
                return filter;
            }
            else
            {
                return filterAnd;
            }
        }
    }

    /// <summary>
    /// 隐藏库获取
    /// </summary>
    public class UserAuthInfoHiddenRepo : BaseRepository.Mongo.ParkBaseRepositoryHidden_Mongo<Mc.Park.Entity.UserAuthInfo, string>
    {
        public async Task<List<Entity.UserAuthInfo>> GetList(long mallID, long? uid, string orderRecords = "", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallID, uid, orderRecords);
            var list = pageSize == 0 ? await GetListAsync(filter, null, sort: Sort.Descending(x => x.ID)) : await GetListAsync(filter, null, sort: Sort.Descending(x => x.ID), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallID, long? uid, string orderRecords = "")
        {
            var filter = GetFilter(mallID, uid, orderRecords);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<Mc.Park.Entity.UserAuthInfo> GetFilter(long mallID, long? uid, string orderRecords = "")
        {
            List<FilterDefinition<Entity.UserAuthInfo>> filterList = new List<FilterDefinition<Mc.Park.Entity.UserAuthInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == mallID));
            if (uid.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UID == uid.Value));
            }
            var filterAnd = Filter.And(filterList);

            //或 任意匹配
            List<FilterDefinition<Entity.UserAuthInfo>> filterOrList = new List<FilterDefinition<Mc.Park.Entity.UserAuthInfo>>();
            if (!string.IsNullOrEmpty(orderRecords))
            {
                List<string> orderRecordsList = orderRecords.Split(',').Select(x => x).ToList();
                foreach (var orderRecord in orderRecordsList)
                {
                    filterOrList.Add(Filter.Where(x => x.AllowOrderRecord.Contains(orderRecord)));
                }
            }
            if (filterOrList.Count > 0)
            {
                var filterOr = Filter.Or(filterOrList);
                var filter = Filter.And(filterAnd, filterOr);
                return filter;
            }
            else
            {
                return filterAnd;
            }
        }

    }

}
