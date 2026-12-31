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
    /// App 推送消息消费者信息
    /// </summary>
    public class AppPushMsgConsumerRepo : MallSPBaseRepository_Mongo<AppPushMsgConsumer,string>
    {
        #region 新增

        /// <summary>
        /// 找到即修改，否则新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task APMCInsert(AppPushMsgConsumer entity)
        {
            //var filter = Filter.Eq(nameof(AppPushMsgConsumer.MallId), entity.MallId) & Filter.Eq(nameof(AppPushMsgConsumer.IMEI), entity.IMEI) & Filter.Eq(nameof(AppPushMsgConsumer.AppId), entity.AppId);
           //var findEntity= await base.FindOneAndUpdateAsync(filter: filter, updateEntity: entity, isUpsert: true);
            //await base.InsertAsync(entity);
        }

        #endregion

        #region 修改

        /// <summary>
        /// 修改APP推送消息消费者信息
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Modify(AppPushMsgConsumer entity)
        {
            //var filter = Filter.Eq(nameof(AppPushMsgConsumer.MallId), entity.MallId) & Filter.Eq(nameof(AppPushMsgConsumer.IMEI),entity.IMEI) & Filter.Eq(nameof(AppPushMsgConsumer.AppId), entity.AppId);
            //var update = Update.Set(nameof(AppPushMsgConsumer.UserId), entity.UserId).Set(nameof(AppPushMsgConsumer.DeviceToken), entity.DeviceToken).Set(nameof(AppPushMsgConsumer.PushMsgProviderType), entity.PushMsgProviderType).Set(nameof(AppPushMsgConsumer.OSType), entity.OSType).Set(nameof(AppPushMsgConsumer.LastActiveTime), DateTime.Now);
            //return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
            return true;
        }

        #endregion

        #region 查询判断是否已经存在
        /// <summary>
        /// 判断当前商场，当前APP当前设备是否已经存在
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="appid"></param>
        /// <param name="imei"></param>
        /// <returns></returns>
        public async Task<bool> IsExists(long mallid,int appid,string imei)
        {
            //var filter = Filter.Eq(nameof(AppPushMsgConsumer.MallId), mallid) & Filter.Eq(nameof(AppPushMsgConsumer.IMEI), imei) & Filter.Eq(nameof(AppPushMsgConsumer.AppId), appid);
            //return (await base.GetAsync(filter: filter)) != null;
            return true;
        }

        #endregion 
    }
}
