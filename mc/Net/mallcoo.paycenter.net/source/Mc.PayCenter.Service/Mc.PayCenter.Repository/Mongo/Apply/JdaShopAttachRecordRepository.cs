using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 京东商户附件记录仓储
    /// </summary>
    [DependencyIoc(typeof(IJdaShopAttachRecordRepository))]
    public class JdaShopAttachRecordRepository : PayCenterBaseRepository<JdaShopAttachRecord, string>, IJdaShopAttachRecordRepository
    {
        /// <summary>
        /// 根据accountId获取商户所有附件
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<JdaShopAttachRecord>> GetAttachRecordsByAccountId(long accountId)
        {
            var filter = Filter.Where(x => x.AccountId == accountId);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 获取待上传的附件
        /// </summary>
        /// <param name="accountId"></param>
        /// <returns></returns>
        public async Task<List<JdaShopAttachRecord>> GetWaitUploadAttachsByAccountId(long accountId)
        {
            var filter = Filter.Where(x => x.AccountId == accountId && x.Status== Enum.ApplyAttachUploadState.WaitUpload);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 根据shopId获取待上传附件
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<JdaShopAttachRecord>> GetWaitUploadAttachsByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopId == shopId && x.Status == Enum.ApplyAttachUploadState.WaitUpload);
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 上传附件成功
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UploadAttachRecordSuccess(JdaShopAttachRecord model)
        {
            //JdaMerchantState
            var filter = Filter.Eq(t => t.ID, model.ID)& Filter.Eq(t => t.MallId, model.MallId)
                & Filter.Eq(t => t.AccountId, model.AccountId)
                              & Filter.Eq(t => t.AttachType, model.AttachType);
            var update = Update.Set(nameof(JdaShopAttachRecord.Status), Enum.ApplyAttachUploadState.Success)
                .Set(nameof(JdaShopAttachRecord.AttachNum), model.AttachNum)
                .Set(nameof(JdaShopAttachRecord.JdUrl), model.JdUrl)
                .Set(nameof(JdaShopAttachRecord.FileName), model.FileName)
                .Set(nameof(JdaShopAttachRecord.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        /// <summary>
        /// 插入或更新附件
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateAttachRecord(JdaShopAttachRecord model)
        {
            //JdaMerchantState
            var filter = Filter.Eq(t => t.MallId, model.MallId)
                & Filter.Eq(t => t.ShopId, model.ShopId)
                              & Filter.Eq(t => t.AttachType, model.AttachType);
            var update = Update.Set(nameof(JdaShopAttachRecord.MallId), model.MallId)
                .Set(nameof(JdaShopAttachRecord.AccountId), model.AccountId)
                .Set(nameof(JdaShopAttachRecord.MallUrl), model.MallUrl)
                .Set(nameof(JdaShopAttachRecord.AttachType), model.AttachType)
                .Set(nameof(JdaShopAttachRecord.ShopId), model.ShopId)
                .Set(nameof(JdaShopAttachRecord.Updator), model.Updator)
                .Set(nameof(JdaShopAttachRecord.UpdatorId), model.UpdatorId)
                .Set(nameof(JdaShopAttachRecord.Status), model.Status)
                .Set(nameof(JdaShopAttachRecord.AttachNum), model.AttachNum)
                .Set(nameof(JdaShopAttachRecord.JdUrl), model.JdUrl)
                .Set(nameof(JdaShopAttachRecord.FileName), model.FileName)
                .Set(nameof(JdaShopAttachRecord.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update, isUpsert: true)) != null;
        }



    }
}
