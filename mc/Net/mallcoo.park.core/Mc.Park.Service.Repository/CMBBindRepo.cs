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
    /// 招商银行绑定列表
    /// </summary>
    public class CMBBindRepo : BaseRepository<Entity.CMBBind, string>
    {
        public CMBBindRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<CMBBind>> getListByTime(DateTime dateTime, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(dateTime);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.CMBBind> GetFilter(DateTime dateTime)
        {
            List<FilterDefinition<Entity.CMBBind>> filterList = new List<FilterDefinition<Entity.CMBBind>>();
            var start = DateTime.Parse(dateTime.ToString("yyyy-MM-dd") + " 00:00:00");
            var end = DateTime.Parse(dateTime.ToString("yyyy-MM-dd") + " 23:59:59");
            filterList.Add(Filter.Where(x => x.Status == Enum.CUPBindStatus.Normal && x.CreateTime >= start && x.CreateTime <= end && x.isSend == false));
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
