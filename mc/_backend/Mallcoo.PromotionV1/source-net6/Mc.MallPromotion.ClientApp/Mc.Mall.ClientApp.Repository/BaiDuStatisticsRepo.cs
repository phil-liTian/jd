using Mc.Config.Entity;
using Mc.Mall.ClientApp.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 百度统计
    /// </summary>
    public class BaiDuStatisticsRepo : ConfigRepository_Mongo<BaiDuStatistics, long>
    {
        public async Task<BaiDuStatistics> GetByMallID(long mallID)
        {
            List<FilterDefinition<BaiDuStatistics>> filterList = new List<FilterDefinition<BaiDuStatistics>>();
            filterList.Add(Filter.Eq(nameof(BaiDuStatistics.MallID), mallID));

            return await base.GetAsync(Filter.And(filterList));
        }
    }
}
