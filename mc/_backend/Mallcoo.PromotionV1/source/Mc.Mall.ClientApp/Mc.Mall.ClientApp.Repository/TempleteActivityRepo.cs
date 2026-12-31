using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 首页活动模板（活动、团购、特卖、美食）
    /// </summary>
    public class TempleteActivityRepo : MallSPBaseRepository_Mongo<TempleteActivity, long>
    {
        /// <summary>
        /// 获取首页活动列表
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="shopId">商户ID</param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="status"></param>
        /// <param name="keyword">主题关键字</param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<TempleteActivity>> GetList(long? mallId = 0, long? shopId = 0, DateTime? startTime = null, DateTime? endTime = null, Status? status = null, string keyword = "", int pageIndex = 1, int pageSize = 10)
        {
            List<FilterDefinition<TempleteActivity>> filterList = new List<FilterDefinition<TempleteActivity>>();

            if (mallId.HasValue && mallId.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(TempleteActivity.MallID),mallId.Value));
            }
            if (shopId.HasValue && shopId.Value > 0)
            {
                filterList.Add(Filter.Eq(nameof(TempleteActivity.ShopID),shopId.Value));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(nameof(TempleteActivity.CreateTime),startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(nameof(TempleteActivity.CreateTime),endTime.Value));
            }
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(nameof(TempleteActivity.Status),status.Value));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                filterList.Add(Filter.Where(x => x.Name.Contains(keyword)));
            }
            var filter = Filter.And(filterList);
            
            return await base.GetListAsync(filter,null,Sort.Descending(a => a.Rank),pageSize,(pageIndex - 1) * pageSize);
        }

        /// <summary>
        /// 获取商场模板活动列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<List<TempleteActivity>> GetList(long mallID, Status status = Status.Normal) {
            var filter = Filter.And(Filter.Where(x => x.MallID == mallID && x.Status == status));
            return await base.GetListAsync(filter, null, Sort.Descending(o => o.Rank));
        }
    }
}
