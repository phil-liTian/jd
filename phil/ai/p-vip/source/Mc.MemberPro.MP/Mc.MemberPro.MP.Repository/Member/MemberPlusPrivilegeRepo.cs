using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class MemberPlusPrivilegeRepo : BaseETCommonRepo<MemberPlusPrivilege, long>
    {
        public MemberPlusPrivilegeRepo(OperationLogRepo operationLogRepo) : base(operationLogRepo)
        {
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public Task<List<MemberPlusPrivilege>> GetList(long mallID,
            string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID);

            SortDefinition<MemberPlusPrivilege> sort = Sort.Ascending(t => t.Del).Descending(t => t.Rank);
            sd = string.IsNullOrEmpty(sd) ? "desc" : sd;
            sort = sd == "desc" ? sort.Descending(t => t.ID) : sort.Ascending(t => t.ID);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }
        public Task<long> GetCount(long mallID)
        {
            var filter = GetListFilter(mallID);
            return CountAsync(filter);
        }

        FilterDefinition<MemberPlusPrivilege> GetListFilter(long mallID)
        {
            var filterList = new List<FilterDefinition<MemberPlusPrivilege>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            return Filter.And(filterList);
        }


        /// <summary>
        /// 获取列表
        /// </summary>
        /// <returns></returns>
        public Task<List<MemberPlusPrivilege>> GetList(long mallID,string name, int? privilegeType,int? status, DateTime? showStartTime, DateTime? showEndTime,
            int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, name, privilegeType, status, showStartTime, showEndTime);

            SortDefinition<MemberPlusPrivilege> sort = Sort.Ascending(t => t.Del).Descending(t => t.Rank);

            sort = sort.Descending(t => t.ID);

            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }

        FilterDefinition<MemberPlusPrivilege> GetListFilter(long mallID, string name, int? privilegeType, int? status, DateTime? showStartTime, DateTime? showEndTime)
        {
            var filterList = new List<FilterDefinition<MemberPlusPrivilege>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (!string.IsNullOrEmpty(name))
            {
                //filterList.Add(Filter.Eq(x => x.Name, name));
                int _id = 0;
                Int32.TryParse(name,out _id);
                filterList.Add(Filter.Or(Filter.Eq(x => x.Name, name), Filter.Eq(x => x.ID, _id)));
            }

            if (privilegeType.HasValue && privilegeType.Value>0)
            {
                filterList.Add(Filter.Eq(x => x.PrivilegeType, (PrivilegeType)privilegeType.Value));
            }

            //-1表示全部， 0表示禁用 1表示启用
            if (status.HasValue && status.Value !=-1)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }

            if (showStartTime.HasValue && showEndTime.HasValue)
            {
                //filterList.Add(Filter.Gte(x => x.ShowStartTime, showStartTime.Value));

                filterList.Add(Filter.Or(
                    Filter.Eq(x=>x.ShowForever,true), 
                    Filter.And(Filter.Lte(x => x.ShowStartTime, showStartTime), Filter.Gte(x => x.ShowEndTime, showEndTime))
                    ));

            }

            return Filter.And(filterList);
        }

        public Task<long> GetCount(long mallID, string name, int? privilegeType, int? status, DateTime? showStartTime, DateTime? showEndTime)
        {
            var filter = GetListFilter(mallID,name,privilegeType,status,showStartTime,showEndTime);
            return CountAsync(filter);
        }

    }
}
