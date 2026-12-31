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
    /// 绑定车辆
    /// </summary>
    public class CustomBindCarInfoRepo : BaseRepository<Entity.CustomBindCarInfo, string>
    {
        public CustomBindCarInfoRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<CustomBindCarInfo>> GetList(int pageIndex = 1, int pageSize = 10, long mallID = 0, bool? isDel = null)
        {
            var filter = GetFilter(mallID, isDel);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<List<CustomBindCarInfo>> GetListOrderByUID(int pageIndex = 1, int pageSize = 10, long mallID = 0)
        {
            var filter = GetFilter(mallID);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.UID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCount(long mallID = 0)
        {
            var filter = GetFilter(mallID);
            long count = await CountAsync(filter);
            return count;
        }


        public FilterDefinition<CustomBindCarInfo> GetFilter(long mallID = 0, bool? isDel = null)
        {
            List<FilterDefinition<CustomBindCarInfo>> filterList = new List<FilterDefinition<CustomBindCarInfo>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            if(isDel.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsDel == isDel.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
