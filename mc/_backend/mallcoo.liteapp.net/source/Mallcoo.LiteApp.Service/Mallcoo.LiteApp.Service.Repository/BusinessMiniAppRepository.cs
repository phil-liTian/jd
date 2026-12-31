using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.Service.Repository
{
    [DependencyIoc(typeof(BusinessMiniAppRepository))]
    /// <summary>
    /// 设置业务默认小程序
    /// </summary>
    public class BusinessMiniAppRepository : LiteAppBaseRepository_Mongo<BusinessMiniApp, string>
    {
        /// <summary>
        /// 更新业务和小程序的默认关系
        /// </summary>
        /// <param name="businessMiniApp"></param>
        public async Task SetBusinessDefaultApp(BusinessMiniApp businessMiniApp)
        {
            var filter = Filter.Eq(nameof(BusinessMiniApp.MallId), businessMiniApp.MallId)
                & Filter.Eq(nameof(BusinessMiniApp.CommonCodeBussiness), businessMiniApp.CommonCodeBussiness);
            var update = Update.Set(nameof(BusinessMiniApp.MiniId), businessMiniApp.MiniId)
                .Set(nameof(BusinessMiniApp.Updator), businessMiniApp.Updator)
                .Set(nameof(BusinessMiniApp.LastUpdateTime), DateTime.Now)
                .Set(nameof(BusinessMiniApp.UseEnvironmentType), businessMiniApp.UseEnvironmentType)
                .Set(nameof(BusinessMiniApp.IsDel), false);
            await this.FindOneAndUpdateAsync(filter, update, true);
        }

        /// <summary>
        /// 获取业务小程序配置
        /// </summary>
        /// <returns></returns>
        public async Task<BusinessMiniApp> GetDefaultConfig(long mallId, CommonCodeBussiness commonCodeBussiness)
        {
            var filter = Filter.Eq(nameof(BusinessMiniApp.MallId), mallId)
                           & Filter.Eq(nameof(BusinessMiniApp.CommonCodeBussiness), commonCodeBussiness)
                           & Filter.Eq(nameof(BusinessMiniApp.IsDel), false);
            return await this.GetAsync(filter);
        }
    }
}
