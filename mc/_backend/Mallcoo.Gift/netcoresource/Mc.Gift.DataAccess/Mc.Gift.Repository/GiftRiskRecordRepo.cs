using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.Gift.BaseRepository;
using Mc.Gift.BaseRepository.Mongo;
using Mc.Gift.Entity;
using MongoDB.Driver;

namespace Mc.Gift.Repository
{
    public class GiftRiskRecordRepo : GiftBaseRepository_Mongo<GiftRiskRecord, string>
    {
        private IMongoCollection<GiftRiskRecord> Records => Database.GetCollection<GiftRiskRecord>("GiftRiskRecord").WithReadPreference(ReadPreference.Primary);

        public GiftRiskRecordRepo(GiftDataAccess dataAccess, MongoClientOptions options) : base(dataAccess, options)
        {
        }

        public virtual Task CreateAsync(GiftRiskRecord record) => Records.InsertOneAsync(record);
        public virtual Task<GiftRiskRecord> GetEventAsync(string id, long mallID, long uid)
        {
            return Records.Find(x => x.ID == id && x.MallID == mallID && x.UID == uid).FirstOrDefaultAsync();
        }

        public virtual async Task SaveDisposalAsync(GiftRiskRecord record)
        {
            var result = await Records.UpdateOneAsync(x => x.ID == record.ID, Update.Set(x => x.QueryTime, record.QueryTime).Set(x => x.HasResponse, record.HasResponse).Set(x => x.QueryID, record.QueryID).Set(x => x.ResponseTime, record.ResponseTime).Set(x => x.RiskLevel, record.RiskLevel).Set(x => x.DisposalType, record.DisposalType).Set(x => x.DisposalMethod, record.DisposalMethod).Set(x => x.BlockMessage, record.BlockMessage).Set(x => x.VerifyResult, record.VerifyResult).Set(x => x.DisposalTime, record.DisposalTime).Set(x => x.BlockedLossAmount, record.BlockedLossAmount));
            if (result.MatchedCount == 0)
            {
                throw new InvalidOperationException("风控事件不存在");
            }
        }

        public virtual async Task<bool> AssociateOrderAsync(string id, long orderID, string orderNo)
        {
            var result = await Records.UpdateOneAsync(x => x.ID == id, Update.Set(x => x.OrderID, orderID).Set(x => x.OrderNo, orderNo));
            return result.MatchedCount == 1;
        }

        public virtual async Task<bool> SetPaidBonusAsync(string id, decimal amount)
        {
            var result = await Records.UpdateOneAsync(x => x.ID == id, Update.Set(x => x.PaidBonus, amount));
            return result.MatchedCount == 1;
        }

        public virtual async Task<bool> SetPaidMoneyAsync(string id, decimal amount)
        {
            var result = await Records.UpdateOneAsync(x => x.ID == id, Update.Set(x => x.PaidMoney, amount));
            return result.MatchedCount == 1;
        }

        public virtual Task<long> CountRecordsAsync(FilterDefinition<GiftRiskRecord> filter) => Records.CountDocumentsAsync(filter);
        public virtual Task<List<GiftRiskRecord>> QueryAsync(FilterDefinition<GiftRiskRecord> filter, int? skip = null, int? limit = null)
        {
            var query = Records.Find(filter).Sort(Sort.Descending(x => x.QueryTime).Descending(x => x.ID));
            if (skip.HasValue)
            {
                query = query.Skip(skip.Value);
            }

            if (limit.HasValue)
            {
                query = query.Limit(limit.Value);
            }

            return query.ToListAsync();
        }
    }
}
