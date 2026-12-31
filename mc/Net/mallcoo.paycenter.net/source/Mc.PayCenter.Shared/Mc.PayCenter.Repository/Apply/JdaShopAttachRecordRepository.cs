using Mc.PayCenter.Entity;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户附件记录仓储
    /// </summary>
    [DependencyIoc(typeof(JdaShopAttachRecordRepository))]
    public class JdaShopAttachRecordRepository : BaseRepositoryAsync<JdaShopAttachRecord, string>
    {
        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAttachRecordInfo(JdaShopAttachRecord model)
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
                .Set(nameof(JdaShopAttachRecord.UpdateTime), DateTime.Now);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update,isUpsert:true)) != null;
        }

        /// <summary>
        /// 根据ShopId获取商户所有附件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<List<JdaShopAttachRecord>> GetAttachRecordsByShopId(long mallId, long shopId)
        {
            var filter = Filter.Eq(t => t.MallId, mallId)
               & Filter.Eq(t => t.ShopId, shopId);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 重置AttachNum
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<bool> UpdateAttachRecordAttachNum(long mallId, long shopId)
        {
            //JdaMerchantState
            var filter = Filter.Eq(t => t.MallId, mallId)
                & Filter.Eq(t => t.ShopId, shopId);
            var update = Update.Set(nameof(JdaShopAttachRecord.AttachNum), "")
                .Set(nameof(JdaShopAttachRecord.Status), Enum.ApplyAttachUploadState.WaitUpload)
                .Set(nameof(JdaShopAttachRecord.UpdateTime), DateTime.Now);

            var result = (await base.UpdateManyAsync(filter: filter, update: update, isUpsert: false))!=null;

            return result;
        }
    }
}
