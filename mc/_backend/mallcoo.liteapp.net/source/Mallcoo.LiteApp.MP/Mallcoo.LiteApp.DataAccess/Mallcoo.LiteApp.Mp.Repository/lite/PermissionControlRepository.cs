using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity.Control;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Mp.Repository.lite
{
    /// <summary>
    /// 权限
    /// </summary>

    [DependencyIoc(typeof(PermissionControlRepository))]
    public  class PermissionControlRepository : LiteAppBaseRepository_Mongo<PermissionControl, long>
    {
        /// <summary>
        /// 获取权限
        /// 根据appid，小程序类型，控制类型
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="appType"></param>
        /// <param name="eventType"></param>
        /// <returns></returns>
        public async Task<List<PermissionControl>> getPermissionControl(long miniAppId, int miniAppType, MiniAppEventType eventType)
        {
            var filter = Filter.Eq(nameof(PermissionControl.IsDel), false)
                & Filter.Eq(nameof(PermissionControl.MiniAppId), miniAppId)
                & Filter.Eq(nameof(PermissionControl.MiniAppType), miniAppType)
                & Filter.In(nameof(PermissionControl.EventType), new MiniAppEventType[] { MiniAppEventType.Release});
            var list = await this.GetListAsync(filter, null);
            return list;
        }

        /// <summary>
        ///添加权限
        /// </summary>
        /// <returns></returns>
        public async Task addOne(PermissionControl control)
        {
            await this.InsertAsync(control);
        }

        /// <summary>
        /// 更新权限(添加用户)
        /// </summary>
        /// <returns></returns>
        public async Task<PermissionControl> addUser(long id,string userName,string updator)
        {
            var filter = Filter.Eq(nameof(PermissionControl.ID),id);
            var update = Update.Push(nameof(PermissionControl.Users),userName)
                .Set(nameof(PermissionControl.Updator), updator)
                .Set(nameof(PermissionControl.LastUpdateTime), DateTime.Now);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 移除用户
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<PermissionControl> removeUser(long id, string userName, string updator)
        {
            var filter = Filter.Eq(nameof(PermissionControl.ID), id);
            var update = Update.Pull(nameof(PermissionControl.Users), userName)
                .Set(nameof(PermissionControl.Updator), updator)
                .Set(nameof(PermissionControl.LastUpdateTime), DateTime.Now);
            return await this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 移除用户
        /// </summary>
        /// <param name="id"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public async Task<PermissionControl> removeAll(long id,string updator)
        {
            var filter = Filter.Eq(nameof(PermissionControl.ID), id);
            var update = Update.Set(nameof(PermissionControl.IsDel), true)
                .Set(nameof(PermissionControl.Updator), updator)
                .Set(nameof(PermissionControl.LastUpdateTime), DateTime.Now);
            return await this.FindOneAndUpdateAsync(filter, update);
        }
    }
}
