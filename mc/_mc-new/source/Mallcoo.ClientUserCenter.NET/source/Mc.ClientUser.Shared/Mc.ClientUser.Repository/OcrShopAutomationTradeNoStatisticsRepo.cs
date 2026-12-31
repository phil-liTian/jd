using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity.OCRTemplate;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
   public class OcrShopAutomationTradeNoStatisticsRepo : MallBaseOcrRepository_Mongo<OcrShopAutomationTradeNoStatistics, long>
    {
        /// <summary>
        /// 获取导出列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<OcrShopAutomationTradeNoStatistics>> GetExportList(long mallID, long? shopID, string shopName, DateTime? exportTime, int pageSize, long? id)
        {
            var filter = GetFilter(mallID, shopID, shopName, exportTime, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 获取导出数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetExportCount(long mallID, long? shopID, string shopName, DateTime? exportTime)
        {
            var filter = GetFilter(mallID, shopID, shopName, exportTime, null);

            long count = await CountAsync(filter);
            return count;
        }
        /// <summary>
        /// 查询条件
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        private FilterDefinition<OcrShopAutomationTradeNoStatistics> GetFilter(long mallID, long? shopID, string shopName, DateTime? exportTime, long? id)
        {
            List<FilterDefinition<OcrShopAutomationTradeNoStatistics>> filterList = new List<FilterDefinition<OcrShopAutomationTradeNoStatistics>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (!string.IsNullOrWhiteSpace(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }
            if (exportTime.HasValue)
            {
                var startDate = exportTime.Value;
                var endDate = exportTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Gte(x => x.StatisticDate, startDate));
                filterList.Add(Filter.Lte(x => x.StatisticDate, endDate));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
