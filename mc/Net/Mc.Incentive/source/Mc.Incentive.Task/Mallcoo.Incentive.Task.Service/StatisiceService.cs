using Mc.Incentive.Entity;
using Mc.Incentive.Task.Repository.Statistics;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Task.Service
{
    public class StatisiceService
    {
        #region 仓储实例化

        /// <summary>
        /// 满赠总的每日统计-异步仓储
        /// </summary>
        private static TotalStatisiceRepositoryAsync totalSRepAsync
        {
            get { return RepositoryContainer.Resolve<TotalStatisiceRepositoryAsync>(); }
        }

        /// <summary>
        /// 满赠分满赠的总统计-异步仓储
        /// </summary>
        private static DailyStatisiceRepositoryAsync dailySRepAsync
        {
            get { return RepositoryContainer.Resolve<DailyStatisiceRepositoryAsync>(); }
        }
        #endregion

        #region Init
        private static readonly Lazy<StatisiceService> _lazy = new Lazy<StatisiceService>(() => { return new StatisiceService(); });
        public static StatisiceService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }

        private StatisiceService() { }
        #endregion

        /// <summary>
        /// 满赠参加数量的每日统计更新（如果没有则新增）
        /// </summary>
        /// <param name="entity">每日统计实体</param>
        /// <returns></returns>
        public async Task<bool> DailyUpdateOrInsert(DailyStatisice entity)
        {
            return await dailySRepAsync.UpdateOrInsert(entity);
        }

        /// <summary>
        /// 修改总统计数量（没有则新增）
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> TotalUpdateOrInsert(TotalStatisice entity)
        {
            return await totalSRepAsync.UpdateOrInsert(entity);
        }
    }
}
