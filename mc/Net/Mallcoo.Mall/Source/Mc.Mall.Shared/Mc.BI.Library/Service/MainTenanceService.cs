using Mc.BI.Library.Model;
using Mc.BI.Library.Repository;
using Mc.CacheEntity;
using Mc.Mall.Cache;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Cache.MpIndex;
using Mc.Mall.MP.Repository;

namespace Mc.BI.Library.Service
{
    /// <summary>
    /// 维保数据统计
    /// </summary>
    public class MainTenanceService
    {
        /// <summary>
        /// TotalStatsRepository
        /// </summary>
        private TotalStatsRepository totalStatsRepository => RepositoryContainer.Resolve<TotalStatsRepository>();

        /// <summary>
        /// 获取商场总用户数
        /// </summary>
        /// <returns></returns>
        public async Task<long> GetMallTotalUsers(long mallId)
        {
            var TotalUsers = await MainTenanceCache.Instance.GetAsync("TotalUsers" + mallId);
            if (TotalUsers <= 0) {
                var totalStats = await totalStatsRepository.GetByMallID(mallId);
                if (totalStats != null)
                {
                    TotalUsers = totalStats.UserCount;
                    await MainTenanceCache.Instance.SetAsync("TotalUsers" + mallId, TotalUsers);
                }
            }

            return TotalUsers;
        }

    }


}
