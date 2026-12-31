using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.DataAccess
{

    [DependencyIoc(typeof(WxMiniAppLogInfoRepository))]
    public class WxMiniAppLogInfoRepository : LiteAppBaseRepository_Mongo<WxMiniAppLogInfo, long>
    {
        /// <summary>
        /// 小程序异常列表查询
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<WxMiniAppLogInfo>> GetWxMiniAppLogs(WxMiniAppLogInfo appLog, int pageSize, int pageIndex)
        {
            Pager<WxMiniAppLogInfo> result = new Pager<WxMiniAppLogInfo>()
            {
                Data = new List<WxMiniAppLogInfo>(),
                PageIndex = pageIndex,
                PageSize = pageSize
            };

            var filter = Filter.Eq(nameof(WxMiniAppLogInfo.IsDel), false);
            if (appLog.MallId > 0)
            {
                filter = filter & Filter.Eq(nameof(WxMiniAppLogInfo.MallId), appLog.MallId);
            }
          
            if (!string.IsNullOrEmpty(appLog.UUID))
            {
                filter = filter & Filter.Regex(nameof(WxMiniAppLogInfo.UUID), appLog.UUID);
            }

            var skip = (pageIndex - 1) * pageSize;
            var take = pageSize;
            var sort = Sort.Descending(nameof(WxMiniAppLogInfo.OccurrenceTime));
            result.Data = await this.GetListAsync(filter, null, sort, take, skip);
            result.TotalCount = await this.CountAsync(filter);
            return result;
        }
    }
}
