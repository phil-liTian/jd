using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data;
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

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 商户进件记录表
    /// </summary>
    [DependencyIoc(typeof(IShopApplyRecordRepository))]
    public class ShopApplyRecordRepository : PayCenterBaseRepository<ShopApplyRecord, string>, IShopApplyRecordRepository
    {
        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopApplyRecord> GetApplyRecordById(string id)
        {
            return await GetAsync(id);
        }

        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetShopApplyRecordByMchId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 查询多个商户进件记录列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> QueryListByMchIds(List<long> mchIds)
        {
            var filter = Filter.Where(l => mchIds.Contains(l.ShopAccountId));
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 根据进件渠道和账号类型获取进件记录
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetRecordByChannelAndType(ApplyChannelType applyChannel, MerchantAccountType accountType, long mallId = 0)
        {
            var filter = Filter.Where(x => x.ApplyChannel == applyChannel && x.AccountType == accountType && x.ApplyMentStatus == ApplyMentStatus.ApplyFinished);
            if (mallId > 0)
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.MallId == mallId));
            }
            else
            {
                filter = Filter.And(filter,
                 Filter.Where(x => x.MallId <= 0));
            }
            var projection = Projection.Include(nameof(ShopApplyRecord.ChannelMchId))
             .Include(nameof(ShopApplyRecord.ShopAccountId));
            return await GetListAsync(filter);
        }



        /// <summary>
        /// 更新渠道进件记录
        /// </summary>
        /// <param name="record"></param>
        /// <param name="isUpsert"></param>
        /// <returns></returns>
        public async Task<bool> InsertOrUpdateChannelApplyRecord(ShopApplyRecord record, bool isUpsert = true)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == record.ID, record, isUpsert)) != null;
        }
        /// <summary>
        /// 进件成功处理
        /// </summary>
        /// <param name="id"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        public async Task<bool> SuccessDoSetApplyRecord(string id, string channelMchId)
        {
            UpdateDefinitionBuilder<ShopApplyRecord> Update = new UpdateDefinitionBuilder<ShopApplyRecord>();
            var update = Update.Set(x => x.ApplyMentStatus, Enum.ApplyMentStatus.ApplyFinished)
                               .Set(x => x.ChannelMchId, channelMchId)
                               .Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        /// <param name="record"></param>
        /// <returns></returns>
        public async Task<bool> SetMerchantInfo(ShopApplyRecord record)
        {
            UpdateDefinitionBuilder<ShopApplyRecord> Update = new UpdateDefinitionBuilder<ShopApplyRecord>();
            var update = Update.Set(x => x.ChannelMerchantNum, record.ChannelMerchantNum)
                               .Set(x => x.ChannelShopNum, record.ChannelShopNum)
                               .Set(x => x.ChannelSettleNum, record.ChannelSettleNum)
                               .Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == record.ID, update: update);
        }
        /// <summary>
        /// 设置冗余的渠道商户号和渠道商编
        /// </summary>
        /// <param name="id"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        public async Task<bool> SetMchIdAndMchNum(string id, string channelMchId, string channelMchNum)
        {
            UpdateDefinitionBuilder<ShopApplyRecord> Update = new UpdateDefinitionBuilder<ShopApplyRecord>();
            var update = Update.Set(x => x.ApplyMentStatus, Enum.ApplyMentStatus.ApplyFinished)
                               .Set(x => x.ChannelMchId, channelMchId)
                               .Set(x => x.ChannelMerchantNum, channelMchNum)
                               .Set(x => x.UpdateTime, DateTime.Now);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
        }

        /// <summary>
        /// 获取进件记录列表
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetApplyRecordList(ApplyChannelType applyChannel, long mallId = 0,string name = "", MerchantAccountType accountType = MerchantAccountType.None)
        {
            var filter = Filter.Where(x => x.ApplyChannel == applyChannel && x.ApplyMentStatus == ApplyMentStatus.ApplyFinished);
            if (mallId > 0)
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.MallId == mallId));
            }
            else
            {
                filter = Filter.And(filter,
                 Filter.Where(x => x.MallId <= 0));
            }
            if (accountType != MerchantAccountType.None)
            {
                filter = Filter.And(filter,
              Filter.Where(x => x.AccountType == accountType));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.Name.Contains(name)));
            }
            var projection = Projection.Include(nameof(ShopApplyRecord.ChannelMchId))
                .Include(nameof(ShopApplyRecord.AccountType))
             .Include(nameof(ShopApplyRecord.ShopAccountId));
            return await GetListAsync(filter);
        }

    }
}
