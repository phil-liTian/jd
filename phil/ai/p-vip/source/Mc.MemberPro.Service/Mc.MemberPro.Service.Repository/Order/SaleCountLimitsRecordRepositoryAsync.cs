using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.MemberPro.Enum;

namespace Mc.MemberPro.Service.Repository
{
    /// <summary>
    /// 限购次数记录-异步仓储
    /// </summary>
    public class SaleCountLimitsRecordRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<SaleCountLimitsRecord, long>
    {
        /// <summary>
        /// 添加限购次数记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="specId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task Add(long mallId, long specId, long userId)
        {
            var record = await Get(mallId, specId, userId);

            //如果不存在，则新增记录
            if (record == null || record.ID < 0)
            {
                SaleCountLimitsRecord rec = new SaleCountLimitsRecord
                {
                    MallID = mallId,
                    SpecID = specId,
                    UserID = userId,
                    Count = 1,
                };

                await base.InsertAsync(rec, WriteConcern.Acknowledged);
            }
            //如果存在，则更新记录，count+=1
            else
            {
                await base.UpdateOneAsync((A => A.MallID == mallId && A.SpecID == specId && A.UserID == userId), A => A.Set(R => R.Count, record.Count += 1));
            }
        }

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
