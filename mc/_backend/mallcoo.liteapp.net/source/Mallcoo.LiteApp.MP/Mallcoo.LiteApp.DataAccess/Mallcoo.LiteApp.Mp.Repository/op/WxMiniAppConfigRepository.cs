using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using Mallcoo.OPService.Entity;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(WxMiniAppConfigRepository))]
    public class WxMiniAppConfigRepository : OPServiceRepository_Mongo<WxMiniAppConfig, long>
    {
        /// <summary>
        /// 查询小程序配置列表
        /// </summary>
        /// <param name="pageCount"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<WxMiniAppConfig>, long>> GetPageList(int pageIndex, int PageSize,long mallid)
        {
            var filter = Filter.Eq(nameof(WxMiniAppConfig.Status), Status.Normal);

            if (mallid > 0)
            {
                filter = filter & Filter.Eq(nameof(WxMiniAppConfig.MallID), mallid);
            }

            var skip = (pageIndex - 1) * PageSize;
            var limit = PageSize;
            var sort = Sort.Descending(nameof(WxMiniAppConfig.ID));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<WxMiniAppConfig>, long>(list, totalCount);
        }

        /// <summary>
        /// 删除小程序配置
        /// </summary>
        /// <param name="ConfigId"></param>
        /// <returns></returns>
        public async Task DeleteOne(long ConfigId)
        {
            var filter = Filter.Eq(nameof(WxMiniAppConfig.ID), ConfigId);
            var update = Update.Set(nameof(WxMiniAppConfig.Status), Status.Deleted);
            await this.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新元素
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public async Task updateOne(WxMiniAppConfig config)
        {
            var filter = Filter.Eq(nameof(WxMiniAppConfig.ID), config.ID);
            var update = Update.Set(nameof(WxMiniAppConfig.AppID), config.AppID)
                .Set(nameof(WxMiniAppConfig.AppSecrect), config.AppSecrect)
                 .Set(nameof(WxMiniAppConfig.IsOpenGetToken), config.IsOpenGetToken)
                .Set(nameof(WxMiniAppConfig.MallID), config.MallID)
                .Set(nameof(WxMiniAppConfig.Updator), config.Updator)
                .Set(nameof(WxMiniAppConfig.UpdatorID), config.UpdatorID)
                .Set(nameof(WxMiniAppConfig.UpdateTime), config.UpdateTime);
            await this.UpdateOneAsync(filter, update);
        }

        public async Task UpdateIsCanGetToken(long id, bool isOpenGetToken)
        {
            var filter = Filter.Eq(nameof(WxMiniAppConfig.ID), id);
            var update = Update.Set(nameof(WxMiniAppConfig.IsOpenGetToken), isOpenGetToken)
                .Set(nameof(WxMiniAppConfig.UpdateTime), DateTime.Now);
            await this.UpdateOneAsync(filter, update);
        }
    }
}
