using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 优惠核心券权益配置
    /// </summary>
    public class CouponRightsSetRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<CouponRightsSet, long>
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
                                Filter.Eq(x => x.Status, 1));
            return await base.GetAsync(filter);
        }
        #endregion
    }
}
