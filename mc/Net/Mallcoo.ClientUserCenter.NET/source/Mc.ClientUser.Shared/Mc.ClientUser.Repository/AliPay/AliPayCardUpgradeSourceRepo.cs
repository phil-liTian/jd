using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MallCoo.Framework.MongoDB;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository.AliPay
{
    public class AliPayCardUpgradeSourceRepo : ClientUserBaseRepository_Mongo<MallCardSNS, long>
    {
        public static FilterDefinition<MallCardSNS> BaseFilter(long mallId) =>
            Builders<MallCardSNS>.Filter.Eq(x => x.MallID, mallId) &
            Builders<MallCardSNS>.Filter.Eq(x => x.SNSType, SNSType.AliPay) &
            Builders<MallCardSNS>.Filter.Eq(x => x.Status, Status.Normal);

        public static FilterDefinition<MallCardSNS> PageFilter(long mallId, long afterId, long upperId) =>
            BaseFilter(mallId) & Builders<MallCardSNS>.Filter.Gt(x => x.ID, afterId) &
            Builders<MallCardSNS>.Filter.Lte(x => x.ID, upperId);

        public async Task<long> GetUpperAsync(long mallId)
        {
            var cards = await GetCollection(ReadPreference.Primary).Find(BaseFilter(mallId))
                .Sort(Sort.Descending(x => x.ID)).Limit(1).Project<MallCardSNS>(Builders<MallCardSNS>.Projection.Include(x => x.ID))
                .ToListAsync();
            return cards.Count == 0 ? 0 : cards[0].ID;
        }

        public Task<long> CountCurrentAsync(long mallId) =>
            GetCollection(ReadPreference.Primary).CountDocumentsAsync(BaseFilter(mallId),
                new CountOptions { MaxTime = TimeSpan.FromSeconds(30) });

        public Task<long> CountSourceAsync(long mallId, long upperId) =>
            GetCollection(ReadPreference.Primary).CountDocumentsAsync(
                BaseFilter(mallId) & Filter.Lte(x => x.ID, upperId),
                new CountOptions { MaxTime = TimeSpan.FromSeconds(30) });

        public Task<List<MallCardSNS>> GetPageAsync(long mallId, long afterId, long upperId, int limit) =>
            GetCollection(ReadPreference.Primary).Find(PageFilter(mallId, afterId, upperId))
                .Sort(Sort.Ascending(x => x.ID)).Limit(Math.Max(1, limit))
                .Project<MallCardSNS>(Builders<MallCardSNS>.Projection.Include(x => x.ID)
                    .Include(x => x.MallID).Include(x => x.UserID).Include(x => x.RefID)
                    .Include(x => x.OpenID).Include(x => x.SNSType).Include(x => x.Status)).ToListAsync();
    }
}
