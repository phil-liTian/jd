using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo
{
    /// <summary>
    /// 线下签约相关记录
    /// </summary>
    [DependencyIoc(typeof(IOfflineChannelSignRecordRepository))]
    public class OfflineChannelSignRecordRepository : PayCenterBaseRepository<OfflineChannelSignRecord, string>, IOfflineChannelSignRecordRepository
    {
        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task UpsertRecord(OfflineChannelSignRecord record)
        {
            var filter = Filter.Eq(nameof(OfflineChannelSignRecord.MallId), record.MallId)
                         & Filter.Eq(nameof(OfflineChannelSignRecord.OpenId), record.OpenId)
                   & Filter.Eq(nameof(OfflineChannelSignRecord.OffLinePayChannel), record.OffLinePayChannel);

            if (record.UserId > 0)
            {
                filter = filter & Filter.Eq(nameof(OfflineChannelSignRecord.UserId), record.UserId);
            }
            var update = Update.Set(nameof(OfflineChannelSignRecord.AppId), record.AppId)
                               .Set(nameof(OfflineChannelSignRecord.CreateTime), record.CreateTime);
            //判断授权状态
            if (record.AuthorizeState == AuthorizeState.AUTHORIZED)
            {
                update = update.Set(nameof(OfflineChannelSignRecord.AuthorizeState), record.AuthorizeState);
                update = update.Set(nameof(OfflineChannelSignRecord.AuthorizeTime), record.AuthorizeTime);
            }
            else if (record.AuthorizeState == AuthorizeState.DEAUTHORIZED)
            {
                update = update.Set(nameof(OfflineChannelSignRecord.AuthorizeState), record.AuthorizeState);
                update = update.Set(nameof(OfflineChannelSignRecord.DeauthorizeTime), record.DeauthorizeTime);
            }
            await this.FindOneAndUpdateAsync(filter, update, true);

        }


        /// <summary>
        /// 更新记录授权状态
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task UpsertRecordAuthorizeState(OfflineChannelSignRecord record)
        {
            var filter = Filter.Eq(nameof(OfflineChannelSignRecord.MallId), record.MallId)
                         & Filter.Eq(nameof(OfflineChannelSignRecord.UserId), record.UserId)
                         & Filter.Eq(nameof(OfflineChannelSignRecord.OpenId), record.OpenId)
                   & Filter.Eq(nameof(OfflineChannelSignRecord.OffLinePayChannel), record.OffLinePayChannel);

            var update = Update.Set(nameof(OfflineChannelSignRecord.CardNo), record.CardNo)
                               .Set(nameof(OfflineChannelSignRecord.AppId), record.AppId)
                               .Set(nameof(OfflineChannelSignRecord.AuthorizeState), record.AuthorizeState)
                               .Set(nameof(OfflineChannelSignRecord.UpdateTime), record.UpdateTime)
                               .Set(nameof(OfflineChannelSignRecord.CreateTime), record.CreateTime);
            //判断授权状态
            if (record.AuthorizeState == AuthorizeState.AUTHORIZED)
            {
                update = update.Set(nameof(OfflineChannelSignRecord.AuthorizeTime), record.AuthorizeTime);
            }
            else if (record.AuthorizeState == AuthorizeState.DEAUTHORIZED)
            {
                update = update.Set(nameof(OfflineChannelSignRecord.DeauthorizeTime), record.DeauthorizeTime);
            }
            await this.FindOneAndUpdateAsync(filter, update, true);

        }


        /// <summary>
        /// 根据userId查询签约记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="offLineChannel"></param>
        /// <returns></returns>
        public async Task<OfflineChannelSignRecord> QueryPayChannelSignRecordByUserId(long mallId, long userId, string openId, OffLinePayChannel offLineChannel)
        {
            var filter = Filter.Eq(nameof(OfflineChannelSignRecord.MallId), mallId)
                   & Filter.Eq(nameof(OfflineChannelSignRecord.OpenId), openId)
             & Filter.Eq(nameof(OfflineChannelSignRecord.OffLinePayChannel), offLineChannel);

            if (userId > 0)
            {
                filter = filter & Filter.Eq(nameof(OfflineChannelSignRecord.UserId), userId);
            }
            return await this.GetAsync(filter);
        }
    }
}
