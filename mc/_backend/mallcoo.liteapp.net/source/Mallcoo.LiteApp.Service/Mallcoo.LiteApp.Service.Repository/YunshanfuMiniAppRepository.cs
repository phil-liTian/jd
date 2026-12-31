using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Entity.MiniApp;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;

namespace Mallcoo.LiteApp.Service.Repository
{

    [DependencyIoc(typeof(YunshanfuMiniAppRepository))]
    public class YunshanfuMiniAppRepository : LiteAppBaseRepository_Mongo<YunshanfuMiniApp, long>
    {
        /// <summary>
        /// 查询小程序项目列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<List<YunshanfuMiniApp>> GetYunshanfuMiniAppList(long mallid, bool isPublish = false, List<long> mallIds = null)
        {
            List<long> mallIdList = mallIds;
            if (mallIds == null || mallIds.Count == 0)
            {
                mallIdList = new List<long>() { mallid };
            }
            var filter = Filter.In(nameof(WxMiniApp.Malls) + "." + nameof(MallData.MallId), mallIdList)
            & Filter.Eq(nameof(YunshanfuMiniApp.IsDel), false);

            if (isPublish)
            {
                filter = filter & Filter.Eq(nameof(YunshanfuMiniApp.CurrentState), ReleaseState.Online);
            }

            var result = await this.GetListAsync(filter);
            return result;
        }
    }
}
