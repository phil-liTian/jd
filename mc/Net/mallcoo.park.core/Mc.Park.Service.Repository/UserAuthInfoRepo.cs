using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using Mc.Park.Enum.Task;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 用户授权信息（权益使用）
    /// </summary>
    public class UserAuthInfoRepo : BaseRepository<Entity.UserAuthInfo, string>
    {
        public UserAuthInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public Task<UserAuthInfo> GetUserAuthInfo(long mallID, long uid)
        {
            return GetAsync(x => x.MallID == mallID && x.UID == uid);
        }

        public async Task<List<UserAuthInfo>> GetList(int pageIndex = 1, int pageSize = 10, List<long> mallIDList = null, bool? isExceptDeductionType = null, DateTime? UpdateTime = null)
        {
            var filter = GetFilter(mallIDList, isExceptDeductionType, UpdateTime);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(List<long> mallIDList = null, bool? isExceptDeductionType = null)
        {
            var filter = GetFilter(mallIDList, isExceptDeductionType);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<UserAuthInfo> GetFilter(List<long> mallIDList = null, bool? isExceptDeductionType = null, DateTime? UpdateTime = null)
        {
            List<FilterDefinition<UserAuthInfo>> filterList = new List<FilterDefinition<UserAuthInfo>>();

            if(mallIDList != null &&　mallIDList.Count >0)
            {
                filterList.Add(Filter.Where(x=> mallIDList.Contains(x.MallID)));
            }
            if (isExceptDeductionType.HasValue && isExceptDeductionType.Value)
            {
                filterList.Add(Filter.Where(x => x.AllowDeductionTypes != null && x.AllowDeductionTypes.Count > 0));
            }
            else if(isExceptDeductionType.HasValue && !isExceptDeductionType.Value)
            {
                filterList.Add(Filter.Where(x => x.AllowDeductionTypes == null || x.AllowDeductionTypes.Count == 0));
            }

            if (UpdateTime.HasValue)
            {
                filterList.Add(Filter.Where(x => x.UpdateTime < UpdateTime.Value));
            }
            
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
