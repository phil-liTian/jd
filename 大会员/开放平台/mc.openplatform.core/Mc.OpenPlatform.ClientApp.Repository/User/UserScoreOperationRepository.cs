using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Repository.Mongo;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Repository
{
    /// <summary>
    /// 用户积分操作记录表--异步仓储
    /// </summary>
    public class UserScoreOperationRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<UserScoreOperation, string>
    {
        /// <summary>
        /// 查询用户积分操作记录
        /// </summary>
        /// <param name="TransID">事物ID</param>
        /// <param name="AppID">应用ID</param>
        /// <returns></returns>
        public Task<UserScoreOperation> GetUserScoreOperation(string TransID, string AppID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(UserScoreOperation.TransID), TransID),
                Filter.Eq(nameof(UserScoreOperation.AppID), AppID)
                );
            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 查询用户积分操作记录
        /// </summary>
        /// <param name="TransID">事物ID</param>
        /// <param name="AppID">应用ID</param>
        /// <returns></returns>
        public Task<UserScoreOperation> GetUserScoreOperationOfSucceed(string TransID, string AppID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(UserScoreOperation.TransID), TransID),
                Filter.Eq(nameof(UserScoreOperation.AppID), AppID),
                Filter.Eq(nameof(UserScoreOperation.IsSuccess), true)
                );

            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 查询用户积分操作记录
        /// </summary>
        /// <param name="McTradeID">猫酷交易ID</param>
        /// <param name="AppID">应用ID</param>
        /// <returns></returns>
        public Task<UserScoreOperation> GetUserScoreOperationOfSucceedByMcTradeID(string McTradeID, string AppID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(UserScoreOperation.TradeID), McTradeID),
                Filter.Eq(nameof(UserScoreOperation.AppID), AppID),
                Filter.Eq(nameof(UserScoreOperation.IsSuccess), true)
                );

            return this.GetAsync(filter, readPreference: ReadPreference.Primary);
        }

        /// <summary>
        /// 查询列表 分页
        /// </summary>
        /// <returns></returns>
        public Task<List<UserScoreOperation>> GetList(string appID, long? shopID, bool? isSucc = true, ScoreEvent? scoreEvent = ScoreEvent.Cost, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.And(Filter.Eq(nameof(UserScoreOperation.AppID), appID));
            if (isSucc.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(UserScoreOperation.IsSuccess), isSucc));
            }
            if (scoreEvent.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(UserScoreOperation.ScoreEvent), scoreEvent));
            }
            if (shopID.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(nameof(UserScoreOperation.ShopID), shopID.Value));
            }
            return GetListAsync(filter, null, Sort.Descending(nameof(UserScoreOperation.SuccessTime)), pageIndex, pageSize * (pageIndex - 1));
        }

        /// <summary>
        /// 修改用户积分操作状态为成功
        /// </summary>
        /// <param name="id">主键</param>
        /// <returns></returns>
        public Task<UserScoreOperation> UpdateUserScoreOperationState(string id)
        {
            var filter = Filter.Eq(nameof(UserScoreOperation.ID), id);
            var update = Update.Set(nameof(UserScoreOperation.IsSuccess), true)
                .Set(nameof(UserScoreOperation.SuccessTime), DateTime.Now);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 修改用户积分操作状态为失败
        /// </summary>
        /// <param name="id">主键</param>
        /// <param name="ErrorDesc">错误描述</param>
        /// <returns></returns>
        public Task<UserScoreOperation> UpdateUserScoreOperationState(string id, string ErrorDesc)
        {
            var filter = Filter.Eq(nameof(UserScoreOperation.ID), id);
            var update = Update.Set(nameof(UserScoreOperation.ErrorDesc), ErrorDesc);
            return this.FindOneAndUpdateAsync(filter, update);
        }
    }
}
