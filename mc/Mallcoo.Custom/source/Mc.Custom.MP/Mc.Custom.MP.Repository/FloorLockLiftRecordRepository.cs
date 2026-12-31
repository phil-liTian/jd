using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class FloorLockLiftRecordRepository : CustomBaseRepository_Mongo<FloorLockLiftRecord, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public FloorLockLiftRecordRepository() : base()
        {

        }
        #endregion

        /// <summary>
        /// 获取会员降锁记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<FloorLockLiftRecord>, long>> GetFloorLockLiftRecordAsync(long mallID, long? uid, string carNo, int? state, int pageIndex, int pageSize )
        {
            var filter = Filter.Where(o => o.MallID == mallID);
            if (uid.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.UID == uid.Value));
            }
            if (state.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.State == state.Value));
            }
            if (!string.IsNullOrEmpty(carNo))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CarNo.Contains(carNo)));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.CreateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);

            return new Tuple<List<FloorLockLiftRecord>, long>(list, count);
        }

    }
}
