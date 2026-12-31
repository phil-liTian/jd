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
  public  class OcrAutomationTestAmountStatisticsRepo : MallBaseOcrRepository_Mongo<OcrAutomationTestAmountStatistics, long>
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
        public async Task<List<OcrAutomationTestAmountStatistics>> GetExportList(long? TaskID, int pageSize, long? id)
        {
            var filter = GetFilter(TaskID, id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            var rlis = list.ToList();
            return rlis;
        }
        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        public async Task<long> GetCount(long? TaskID)
        {
            var filter = GetFilter(TaskID, null);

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
        private FilterDefinition<OcrAutomationTestAmountStatistics> GetFilter(long? TaskID, long? id)
        {
            List<FilterDefinition<OcrAutomationTestAmountStatistics>> filterList = new List<FilterDefinition<OcrAutomationTestAmountStatistics>>();
            if (TaskID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.AutomationTestTaskID, TaskID.Value));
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
