using Mc.Park.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.MP.Repository
{
    public class DiscountSettingRepo : DiscountBaseRepository_Mongo<DiscountSetting, string>
    {
        public async Task<List<DiscountSetting>> GetSortList(long mallID, int busiType, string busiID = "")
        {
            var filter = GetFilterSort(mallID, busiType, busiID);
            var list = await GetListAsync(filter: filter, sort: Sort.Descending(x => x.IsStandard).Descending(x => x.SortWeight).Descending(x => x.CreateTime));
            return list;
        }

        public FilterDefinition<DiscountSetting> GetFilterSort(long mallID, int busiType, string busiID)
        {
            List<FilterDefinition<DiscountSetting>> filterList = new List<FilterDefinition<DiscountSetting>>();

            filterList.Add(Filter.Where(x => x.MallID == mallID && x.BusiType == busiType));

            if(!string.IsNullOrWhiteSpace(busiID))
            {
                filterList.Add(Filter.Where(x => x.BusiID == busiID));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<DiscountSetting>> GetList(string discoutnName, bool? isOpen = null, int busiType = 0, string busiID = "")
        {
            var filter = GetFilter(discoutnName, isOpen, busiType, busiID);
            var list = await GetListAsync(filter);
            return list;
        }

        public FilterDefinition<DiscountSetting> GetFilter(string discoutnName, bool? isOpen = null, int busiType = 0, string busiID = "")
        {
            List<FilterDefinition<DiscountSetting>> filterList = new List<FilterDefinition<DiscountSetting>>();
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            if (!string.IsNullOrWhiteSpace(busiID))
            {
                filterList.Add(Filter.Where(x => x.BusiID == busiID));
            }
            filterList.Add(Filter.Where(x => x.DiscountName == discoutnName));
            if (isOpen.HasValue)
            {

                filterList.Add(Filter.Where(x => x.IsOpen == isOpen.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<DiscountSetting>> GetListForOrder(long mallID, int busiType, string busiID, bool? isOpen = null, List<string> OrderRecords = null)
        {
            var filter = GetListForOrderFilter(mallID, busiType, busiID, isOpen, OrderRecords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountSetting> GetListForOrderFilter(long mallID, int busiType, string busiID, bool? isOpen, List<string> OrderRecords = null)
        {
            List<FilterDefinition<DiscountSetting>> filterList = new List<FilterDefinition<DiscountSetting>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            if (!string.IsNullOrWhiteSpace(busiID))
            {
                filterList.Add(Filter.Where(x => x.BusiID == busiID));
            }
            if (isOpen.HasValue)
            {
                filterList.Add(Filter.Where(x => x.IsOpen == isOpen.Value));
            }
            if (OrderRecords != null)
            {
                filterList.Add(Filter.Where(x => OrderRecords.Contains(x.OrderRecord)));
            }
            var filter = Filter.And(filterList);
            return filter;
        }

    }
}
