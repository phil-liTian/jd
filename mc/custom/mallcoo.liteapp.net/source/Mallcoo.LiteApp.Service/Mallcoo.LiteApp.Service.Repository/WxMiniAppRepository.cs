using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(WxMiniAppRepository))]
    public class WxMiniAppRepository : LiteAppBaseRepository_Mongo<WxMiniApp, long>
    {
        /// <summary>
        /// 查询小程序项目列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetWxMiniAppList(long mallid, bool isPublish = false, List<long> mallIds = null)
        {
            List<long> mallIdList = mallIds;
            if (mallIds == null || mallIds.Count() == 0)
            {
                mallIdList = new List<long>() { mallid };
            }
            return await GetWxMiniAppList(mallIdList, isPublish);
        }

        /// <summary>
        /// 查询小程序项目列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        private async Task<List<WxMiniApp>> GetWxMiniAppList(List<long> mallIds, bool isPublish = false)
        {
            var filter = Filter.Or(Filter.In(nameof(WxMiniApp.MallID), mallIds),
                                    Filter.In(nameof(WxMiniApp.Malls) + "." + nameof(MallData.MallId), mallIds))
                                & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            if (isPublish)
            {
                filter = filter & Filter.Ne<string>(nameof(WxMiniApp.Version), null);
            }
            var result = await this.GetListAsync(filter);
            return result;
        }

        /// <summary>
        /// 根据小程序Id查询小程序数据
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        public async Task<WxMiniApp> GetWxMiniApp(string miniAppId)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.AppID), miniAppId) & Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var appList = await this.GetListAsync(filter);
            return appList.FirstOrDefault();
        }

        /// <summary>
        /// 查询所有小程序列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetAllWxMiniAppList()
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            var sort = Sort.Descending(nameof(WxMiniApp.ID));
            var result = await this.GetListAsync(filter, sort: sort);
            return result;
        }


        /// <summary>
        /// 查询小程序项目列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<WxMiniApp>> GetWxMiniAppListByLastUpdateTime(bool isPublish = false,DateTime? startTime=null, DateTime? endTime = null)
        {
            var filter = Filter.Eq(nameof(WxMiniApp.IsDel), false);
            if (isPublish)
            {
                filter = filter & Filter.Ne<string>(nameof(WxMiniApp.Version), null);
            }
            if (startTime!=null&& endTime!=null) 
            {

                filter = filter & Filter.Gte(nameof(WxMiniApp.LastUpdateTime), startTime)& Filter.Lte(nameof(WxMiniApp.LastUpdateTime), endTime);
            }
            var result = await this.GetListAsync(filter,sort:Sort.Ascending(nameof(WxMiniApp.LastUpdateTime)));
            return result;
        }
    }
}
