//using Mc.CardVoucher.Entity.Log;
//using Mc.CardVoucher.Repository.Mongo;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using MongoDB.Driver;

namespace Mc.CardVoucher.MP.Repository.Log
{
    /////// <summary>
    /////// 统计任务日志-异步仓储
    /////// </summary>
    ////public class StatisticsLogRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<StatisticsLog, string>
    ////{

    ////}

    ///// <summary>
    ///// 统计任务日志-异步仓储
    ///// </summary>
    //public class StatisticsLogRepository
    //{
    //    private class StatisticsLogAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<StatisticsLog, string>
    //    {
    //        private static readonly Lazy<StatisticsLogAsync> _lazy = new Lazy<StatisticsLogAsync>(() => { return new StatisticsLogAsync(); });
    //        public static StatisticsLogAsync GetInstance
    //        {
    //            get
    //            {
    //                return _lazy.Value;
    //            }
    //        }
    //        private StatisticsLogAsync() { }
    //    }
    //    public async Task Add(StatisticsLog entity)
    //    {
    //        await StatisticsLogAsync.GetInstance.InsertAsync(entity);
    //    }

    //    public async Task<StatisticsLog> GetLast()
    //    {
    //        var sort = StatisticsLogAsync.Sort.Descending(nameof(StatisticsLog.CreateTime));
    //        var filter = StatisticsLogAsync.Filter.Where(x => x.LastCVIID > 0);
    //        var projection = StatisticsLogAsync.Projection.Include(nameof(StatisticsLog.ID)).Include(nameof(StatisticsLog.LastCVIID));
    //        return await StatisticsLogAsync.GetInstance.GetAsync(filter: filter,sort: sort, projection: projection);
    //    }
    //}
}
