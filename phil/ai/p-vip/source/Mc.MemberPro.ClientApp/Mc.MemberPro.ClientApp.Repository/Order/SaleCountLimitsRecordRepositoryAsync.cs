using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 限购次数记录-异步仓储
    /// </summary>
    public class SaleCountLimitsRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<SaleCountLimitsRecord, long>
    {

        /// <summary>
        /// 获取限购次数记录
        /// </summary>
        /// <param name="mallId">Mall Id</param>
        /// <param name="specId">Spec Id</param>
        /// <param name="userId">User Id</param>
        /// <returns></returns>
        public async Task<SaleCountLimitsRecord> Get(long mallId, long specId, long userId)
        {
            return await base.GetAsync(A => A.MallID == mallId && A.SpecID == specId && A.UserID == userId);
        }
    }
}
