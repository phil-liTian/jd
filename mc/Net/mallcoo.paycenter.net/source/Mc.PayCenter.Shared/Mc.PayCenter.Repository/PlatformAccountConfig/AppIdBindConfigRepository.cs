using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository.PlatformAccountConfig
{
    [DependencyIoc(typeof(AppIdBindConfigRepository))]
    public class AppIdBindConfigRepository : BaseRepositoryAsync<AppIdBindConfig, long>
    {
        /// <summary>
        ///获取列表
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<AppIdBindConfig>> GetListByAccountId(long accountId)
        {
            var f = Filter.Where(x => x.AccountId == accountId);
            //f = Filter.And(f, Filter.Where(x => x.Status  == AppIdConfigStatus.Normal));
            var sort = Sort.Descending(nameof(AppIdBindConfig.ID));
            var list = await GetListAsync(f, null, sort);
            return list;
        }


        public async Task<AppIdBindConfig> GetByAccountId(long accountId)
        {
            var f = Filter.Where(x => x.AccountId == accountId);
            var result = await GetAsync(f);
            return result;
        }
        /// <summary>
        /// 通过appId查询appId配置文件
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<AppIdBindConfig>> GetListByAppId(string appId)
        {
            var f = Filter.Where(x => x.BindAppIdConfigList.Any(p=>p.AppId==appId));
            var sort = Sort.Descending(nameof(AppIdBindConfig.ID));
            var list = await GetListAsync(f, null, sort);
            return list;
        }




        ///// <summary>
        ///// 删除营销活动规则
        ///// </summary>
        ///// <param name="tuanId"></param>
        ///// <param name="activityId"></param>
        ///// <param name="mallId"></param>
        ///// <param name="updator"></param>
        ///// <param name="userId"></param>
        ///// <returns></returns>
        //public async Task<bool> DeleteAppId(long id,long mallId, string updator, long userId)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(AppIdBindConfig.ID), id),
        //        Filter.Eq(nameof(AppIdBindConfig.MallId), mallId),
        //        Filter.Eq(nameof(AppIdBindConfig.Status), AppIdConfigStatus.Normal));
        //    var update = Update.Set(nameof(AppIdBindConfig.Status), AppIdConfigStatus.Deleted)
        //                       .Set(nameof(AppIdBindConfig.DeleteUserID), userId)
        //                       .Set(nameof(AppIdBindConfig.Deleter), updator)
        //                       .Set(nameof(AppIdBindConfig.DeleteTime), DateTime.Now);
        //    var result = (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        //    return result;
        //}
        ///// <summary>
        ///// 删除多条
        ///// </summary>
        ///// <param name="accountId"></param>
        ///// <param name="updator"></param>
        ///// <param name="userId"></param>
        ///// <returns></returns>
        //public async Task<bool> DeleteManyAppId(long accountId, string updator, long userId)
        //{
        //    var filter = Filter.And(
        //        Filter.Eq(nameof(AppIdBindConfig.AccountId), accountId),
        //        Filter.Eq(nameof(AppIdBindConfig.Status), AppIdConfigStatus.Normal));
        //    var update = Update.Set(nameof(AppIdBindConfig.Status), AppIdConfigStatus.Deleted)
        //                       .Set(nameof(AppIdBindConfig.DeleteUserID), userId)
        //                       .Set(nameof(AppIdBindConfig.Deleter), updator)
        //                       .Set(nameof(AppIdBindConfig.DeleteTime), DateTime.Now);
        //    var result = (await base.UpdateManyAsync(filter: filter, update: update)) != null;
        //    return result;
        //}
    }
}
