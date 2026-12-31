using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(WxMiniAppBehavierRepository))]
    public class WxMiniAppBehavierRepository : LiteAppBaseRepository_Mongo<WxMiniAppBehavier, long>
    {
        /// <summary>
        /// 行为列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<WxMiniAppBehavier>> GetWxMiniAppBehaviers(string uuid, int pageSize, int pageIndex)
        {
            var result = new Pager<WxMiniAppBehavier>()
            {
                Data = new List<WxMiniAppBehavier>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(WxMiniAppBehavier.IsDel), false) & Filter.Eq(nameof(WxMiniAppBehavier.UUID), uuid);
            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniAppBehavier.OccurrenceTime));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }
    }
}
