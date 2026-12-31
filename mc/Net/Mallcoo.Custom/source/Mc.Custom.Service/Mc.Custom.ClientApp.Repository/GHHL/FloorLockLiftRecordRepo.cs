using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using Mc.Custom.ClientApp.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.GHHL
{
    public class FloorLockLiftRecordRepo : CustomBaseRepository_Mongo<FloorLockLiftRecord, long>
    {
        /// <summary>
        /// 当前会员 升降锁 记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<List<FloorLockLiftRecord>> GetFloorLockLiftRecordAsync(long mallID, long uid)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid);

            return await GetListAsync(filter,sort:Sort.Descending(o=>o.CreateTime));
        }

        /// <summary>
        /// 港汇恒隆地锁 当前会员 升降锁 未完成 记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<List<FloorLockLiftRecord>> GetFloorLockLiftRecordAsyncByGH(long mallID, long uid)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.UID == uid && o.State < 2);

            return await GetListAsync(filter, sort: Sort.Descending(o => o.CreateTime));
        }

    }

}
