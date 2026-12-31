using Mc.Discount.BaseRepository.Mongo;
using Mc.Park.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository
{
    public class DiscountSettingRepo : DiscountBaseRepository_Mongo<DiscountSetting, string>
    {
        public async Task<List<DiscountSetting>> GetList(long mallID, int busiType, string busiID, bool? isOpen = null, List<string> OrderRecords = null)
        {
            var filter = GetFilter(mallID, busiType, busiID, isOpen, OrderRecords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID));
            return list;
        }

        public FilterDefinition<DiscountSetting> GetFilter(long mallID, int busiType, string busiID, bool? isOpen, List<string> OrderRecords = null)
        {
            List<FilterDefinition<DiscountSetting>> filterList = new List<FilterDefinition<DiscountSetting>>();

            if (mallID > 0)
            {
                filterList.Add(Filter.Where(x => x.MallID == mallID));
            }
            filterList.Add(Filter.Where(x => x.BusiType == busiType));
            if(!string.IsNullOrWhiteSpace(busiID))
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

        /// <summary>
        /// C端入口过滤
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="busiType"></param>
        /// <param name="busiID"></param>
        /// <param name="isOpen"></param>
        /// <param name="OrderRecords"></param>
        /// <returns></returns>
        public async Task<List<DiscountSetting>> GetListForCore(long mallID, int busiType, string busiID, bool? isOpen = null, List<string> OrderRecords = null)
        {
            var filter = GetFilter(mallID, busiType, busiID, isOpen, OrderRecords);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.SortWeight).Ascending(x => x.ID), 20, 0);
            return list;
        }
    }
}
