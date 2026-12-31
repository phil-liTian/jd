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
    /// 可使用的优惠列表
    /// </summary>
    public class ParkDiscountSettingRepo : BaseRepository<ParkDiscountSetting, long>
    {
        public ParkDiscountSettingRepo(IRepositoryModel rModel, OperationLogRepo operationLogRepo) : base(rModel, operationLogRepo)
        {
        }
        public async Task<List<Entity.ParkDiscountSetting>> GetList(long mallID,long parkID,bool? isOpen,List<string> OrderRecords=null)
        {
            if(OrderRecords == null || OrderRecords.Count == 0)
            {
                return new List<ParkDiscountSetting>();
            }
            var projection = Projection.Exclude(x => x.CreateTime);
            var filter = GetFilter(mallID, parkID, isOpen, OrderRecords);
            var list = await GetListAsync(filter: filter, projection: projection, sort: Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
            return list;
        }

        public FilterDefinition<Mc.Park.Entity.ParkDiscountSetting> GetFilter(long mallID, long parkID, bool? isOpen, List<string> OrderRecords = null)
        {
            List<FilterDefinition<Entity.ParkDiscountSetting>> filterList = new List<FilterDefinition<Mc.Park.Entity.ParkDiscountSetting>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }

            if (parkID > 0)
            {
                filterList.Add(Filter.Where(x => x.PID == parkID));
            }
            if (isOpen.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsOpen == isOpen.Value));
            }
            if (OrderRecords != null && OrderRecords.Count > 0)
            {
                filterList.Add(Filter.Where(x => OrderRecords.Contains(x.OrderRecord)));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
