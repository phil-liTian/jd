using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class SaleCountLimitsRecordRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<SaleCountLimitsRecord, long>
    {
        /// <summary>
        /// 清空限购次数记录表，Count==0
        /// </summary>
        /// <param name="mallId">Mall Id</param>
        /// <param name="SpecId">Spec Id</param>
        /// <param name="UserId">User Id</param>
        /// <returns></returns>
        public async Task ClearRecord(long mallId, long specId)
        {
            await base.UpdateOneAsync((A => A.MallID == mallId && A.SpecID == specId), A => A.Set(R => R.Count, 0));
        }
    }
}
