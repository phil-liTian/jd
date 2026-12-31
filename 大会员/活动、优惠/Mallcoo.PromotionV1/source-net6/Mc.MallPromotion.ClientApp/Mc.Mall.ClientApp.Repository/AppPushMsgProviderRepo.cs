using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// APP 消息推送供应商信息
    /// </summary>
    public class AppPushMsgProviderRepo : MallSPBaseRepository_Mongo<AppPushMsgProvider, string>
    {
        #region 新增
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Insert(AppPushMsgProvider entity)
        {
            var filter = Filter.Eq(nameof(AppPushMsgProvider.AppId), entity.AppId) & Filter.Eq(nameof(AppPushMsgProvider.MallId), entity.MallId);
            await base.FindOneAndUpdateAsync(filter: filter, updateEntity: entity, isUpsert: true);
        }
        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> FindModify(AppPushMsgProvider entity)
        {
            var filter = Filter.Eq(nameof(AppPushMsgProvider.AppId), entity.AppId) & Filter.Eq(nameof(AppPushMsgProvider.MallId), entity.MallId);
            var update = Update.Set(nameof(AppPushMsgProvider.ApnsProvider), entity.ApnsProvider).Set(nameof(AppPushMsgProvider.UmengProvider), entity.UmengProvider);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion

        #region 查询是否存在
        /// <summary>
        /// 查询记录是否存在
        /// </summary>
        /// <param name="appid"></param>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(int appid, long mallid)
        {
            var filter = Filter.Eq(nameof(AppPushMsgProvider.AppId), appid) & Filter.Eq(nameof(AppPushMsgProvider.MallId), mallid);
            return (await base.GetAsync(filter: filter)) != null;
        }
        #endregion 

    }
}
