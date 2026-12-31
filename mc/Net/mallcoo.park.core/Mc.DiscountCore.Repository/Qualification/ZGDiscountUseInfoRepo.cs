using Mc.DiscountCore.BaseRepository.Mongo;
using Mc.Park.Entity.QualificationDiscount;
using Mc.Park.Enum;
using Mc.Park.Enum.QualificationDiscount;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.DiscountCore.Repository.Qualification
{
    /// <summary>
    /// 记录
    /// </summary>
    public class ZGDiscountUseInfoRepo : DiscountCoreBaseRepository_Mongo<ZGDiscountUseInfo, string>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="UUID"></param>
        /// <param name="UID"></param>
        /// <param name="statuses"></param>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public async Task<long> GetUsedCount(long MallID, BusiType BusiType, SceneType SceneType, string BusinessID, string UUID, long UID, List<Status> statuses, DateTime? start, DateTime? end)
        {
            var filter = GetFilter(MallID, BusiType, SceneType, BusinessID, UUID, UID, statuses, start, end);
            return await CountAsync(filter, readPreference: ReadPreference.Primary);
        }

        public FilterDefinition<ZGDiscountUseInfo> GetFilter(long MallID, BusiType BusiType, SceneType SceneType, string BusinessID, string UUID, long UID, List<Status> statuses, DateTime? start, DateTime? end)
        {
            List<FilterDefinition<ZGDiscountUseInfo>> filterList = new List<FilterDefinition<ZGDiscountUseInfo>>();
            filterList.Add(Filter.Where(x => x.MallID == MallID && x.BusiType == BusiType && x.SceneID == SceneType && x.BusinessID == BusinessID && statuses.Contains(x.Status)));
            if (UID > 0)
            {
                filterList.Add(Filter.Where(x => x.UID == UID));
            }
            else
            {
                filterList.Add(Filter.Where(x => x.UUID == UUID));
            }

            if (start.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime >= start.Value));
            }
            if (end.HasValue)
            {
                filterList.Add(Filter.Where(x => x.CreateTime <= end.Value));
            }
            var filter = Filter.And(filterList);
            return filter;
        }
    }
}
