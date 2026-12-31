using Mc.CardVoucher.Entity.CouponCenter;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TS.Repository.CouponCenter
{
    /// <summary>
    /// 券即将过期时间记录表 仓储
    /// </summary>
    public class CouponBeToExpireTimeRecordRepository : CouponCenterRepositoryAsync_Mongo<CouponBeToExpireTimeRecord, string>
    {
        /// <summary>
        /// 批量新增
        /// </summary>
        /// <param name="entityList"></param>
        /// <returns></returns>
        public async Task AddBatch(List<CouponBeToExpireTimeRecord> entityList)
        {
            await InsertBatchAsync(entityList);
        }
    }
}
