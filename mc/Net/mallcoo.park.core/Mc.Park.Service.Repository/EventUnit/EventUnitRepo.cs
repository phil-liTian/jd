using Mc.Park.BaseRepository;
using Mc.Park.BaseRepository.Model;
using Mc.Park.Entity;
using Mc.Park.Entity.dingzhi;
using Mc.Park.Enum;
using Mc.Park.Enum.EventUnit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Repository
{
    /// <summary>
    /// 事件单元
    /// </summary>
    public class EventUnitRepo : BaseRepository<EventUnit, string>
    {
        public EventUnitRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }

        public async Task<List<EventUnit>> getListByTime(DateTime dateTime, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetFilter(dateTime);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.EventUnit> GetFilter(DateTime dateTime)
        {
            List<FilterDefinition<Entity.EventUnit>> filterList = new List<FilterDefinition<Entity.EventUnit>>();
            var start = dateTime.AddDays(-3);
            var end = dateTime;
            filterList.Add(Filter.Where(x => x.Status == Enum.Status.Normal && x.CreateTime >= start && x.CreateTime <= end));
            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<EventUnit>> getListByTimeAndType(DateTime dateTime, int type = 0, int pageIndex = 1, int pageSize = 1000)
        {
            var filter = GetFilterByType(dateTime, type);
            var list = await GetListAsync(filter, null, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.EventUnit> GetFilterByType(DateTime dateTime, int type = 0)
        {
            List<FilterDefinition<Entity.EventUnit>> filterList = new List<FilterDefinition<Entity.EventUnit>>();
            var start = dateTime.AddDays(-3);
            var end = dateTime;
            List<EventUnitType> list = new List<EventUnitType>();
            if (type == 0)
            {
                list.Add(EventUnitType.BindCar);
                list.Add(EventUnitType.UnbindCar);
                list.Add(EventUnitType.OrderSuccess);
            }
            else
            {
                list.Add(EventUnitType.CarIn);
                list.Add(EventUnitType.CarOut);
            }
            filterList.Add(Filter.Where(x => list.Contains(x.Type) && x.Status == Enum.Status.Normal && x.CreateTime >= start && x.CreateTime <= end));
            var filter = Filter.And(filterList);

            return filter;
        }


        public async Task<List<EventUnit>> GetClearNodeList(DateTime dateTime, int pageIndex = 1, int pageSize = 1000)
        {
            var project = Projection.Include(x => x.ID).Include(x => x.CreateTime);
            var filter = GetClearFilter(dateTime);
            var list = await GetListAsync(filter, project, Sort.Ascending(x => x.CreateTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<Entity.EventUnit> GetClearFilter(DateTime dateTime)
        {
            List<FilterDefinition<Entity.EventUnit>> filterList = new List<FilterDefinition<Entity.EventUnit>>();

            filterList.Add(Filter.Where(x => x.Status == Enum.Status.Deleted && x.CreateTime <= dateTime));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
