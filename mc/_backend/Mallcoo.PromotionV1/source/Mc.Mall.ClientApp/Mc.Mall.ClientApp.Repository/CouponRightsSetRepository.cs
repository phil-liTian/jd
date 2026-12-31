using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 优惠核心券权益配置
    /// </summary>
    public class CouponRightsSetRepository : MallSPBaseRepository_Mongo<CouponRightsSet, long>
    {
        #region 根据商场查询数据
        /// <summary>
        /// 根据商场查询数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<CouponRightsSet> GetByMallID(long mallID)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallID, mallID),
                                Filter.Eq(x => x.Status, Enum.Status.Normal));
            return await base.GetAsync(filter);
        }
        #endregion
    }
}
