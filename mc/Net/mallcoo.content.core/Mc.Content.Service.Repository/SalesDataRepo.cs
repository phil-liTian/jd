using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Sales;

namespace Mc.Content.Service.Repository
{
    /// <summary>
    /// 销售数据仓储
    /// </summary>
    public class SalesDataRepo: ContentBaseRepository_Mongo<SalesData, long>
    {
        /// <summary>
        /// 时间查询销售数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="startTime">查询开始时间</param>
        /// <param name="endTime">查询结束时间</param>
        /// <returns></returns>
        public Task<List<SalesData>> GetSalesDataByTime(long mallID, DateTime? startTime, DateTime? endTime)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            if (startTime.HasValue)
            {
                filter = filter & Filter.Gte(x => x.UpdateTime, startTime.Value);
            }
            if (endTime.HasValue)
            {
                filter = filter & Filter.Lt(x => x.UpdateTime, endTime.Value);
            }
            return base.GetListAsync(filter);
        }
    }
}
