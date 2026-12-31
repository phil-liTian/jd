using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    /// <summary>
    /// 业务默认小程序配置
    /// </summary>
    [DependencyIoc(typeof(BusinessMiniAppRepository))]
    public class BusinessMiniAppRepository : LiteAppBaseRepository_Mongo<BusinessMiniApp, string>
    {
        /// <summary>
        /// 获取相关关联关系
        /// </summary>
        /// <returns></returns>
        public Task<BusinessMiniApp> GetBusinessMiniApp(long mallID, CommonCodeBussiness commonCodeBussiness)
        {
            var filter = Filter.Eq(nameof(BusinessMiniApp.MallId), mallID)
                & Filter.Eq(nameof(BusinessMiniApp.CommonCodeBussiness), commonCodeBussiness)
                & Filter.Eq(nameof(BusinessMiniApp.IsDel), false);
            return this.GetAsync(filter);
        }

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

        #region 刷数据

        /// <summary>
        /// businessMiniApp刷入默认type
        /// </summary>
        /// <returns></returns>
        public async Task UpdateBusinessMiniApps()
        {
            var list = await this.GetListAsync();
            foreach (var item in list)
            {
                var filter = Filter.Eq(nameof(BusinessMiniApp.ID), item.ID);
                var update = Update.Set(nameof(BusinessMiniApp.UseEnvironmentType), UseEnvironmentType.MiniApp);
                await this.UpdateOneAsync(filter, update);
            }
        }

        #endregion

    }
}
