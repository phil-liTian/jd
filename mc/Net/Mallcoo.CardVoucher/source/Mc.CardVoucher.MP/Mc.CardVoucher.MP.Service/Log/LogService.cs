using Mc.CardVoucher.Entity.Log;
using Mc.CardVoucher.MP.Repository.Log;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service.Log
{
    //public class LogService
    //{
    //    #region Init
    //    private static readonly Lazy<LogService> _lazy = new Lazy<LogService>(() => { return new LogService(); });
    //    public static LogService GetInstance
    //    {
    //        get
    //        {
    //            return _lazy.Value;
    //        }
    //    }
    //    #endregion

    //    private StatisticsLogRepository sLogRep
    //    {
    //        get
    //        {
    //            return RepositoryContainer.Resolve<StatisticsLogRepository>();
    //        }
    //    }

    //    /// <summary>
    //    /// 增加统计日志记录
    //    /// </summary>
    //    /// <param name="entity"></param>
    //    /// <returns></returns>
    //    public async Task AddStatisticsLog(StatisticsLog entity)
    //    {
    //        await sLogRep.Add(entity);
    //    }

    //    /// <summary>
    //    /// 获取最新一条的统计日志
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<StatisticsLog> GetLast()
    //    {
    //        return await sLogRep.GetLast();
    //    }
    //}
}
