using Mc.Mall.Entity;
using Mc.Promotion.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.Repository
{
    /// <summary>
    /// 商场配置
    /// </summary>
    public class MallConfigRepo : MallSPBaseRepository_Mongo<MallConfig, long>
    {
        #region 查询活动积分兑换比例
        /// <summary>
        /// 查询活动积分兑换比例
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<int> GetBonusScaler(long mallID)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            var projection = Projection.Include(x => x.ActivityBonusScaler);
            var configEn = await base.GetAsync(filter,projection);
            if(configEn != null)
            {
                return configEn.ActivityBonusScaler;
            }
            return 0;
        }
        #endregion

        #region 查询活动积分兑换比例
        /// <summary>
        /// 查询活动积分兑换比例
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public int GetBonusScaler1(long mallID)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            var projection = Projection.Include(x => x.ActivityBonusScaler);
            var configEn = base.Get(filter, projection);
            if (configEn != null)
            {
                return configEn.ActivityBonusScaler;
            }
            return 0;
        }
        #endregion
    }
}
