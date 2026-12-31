using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public partial class MallCardSNSRepo
    {
        public Task<MallCardSNS> GetAliPayRollbackIdentityAsync(long mallId, long userId, long snsId, string refId)
            => GetAsync(t => t.MallID == mallId && t.UserID == userId && t.ID == snsId
                && t.SNSType == SNSType.AliPay && t.RefID == refId, readPreference: ReadPreference.Primary);

        public static FilterDefinition<MallCardSNS> BuildAliPayRollbackConfirmFilter(MallCardSNS card,
            string token, long taskId, DateTime now)
        {
            var filter = Builders<MallCardSNS>.Filter;
            return BuildAliPayIdentityFilter(card.MallID, card.UserID, card.ID, card.RefID)
                & filter.Eq(t => t.AliPayCardUpdateToken, token)
                & filter.Gt(t => t.AliPayCardUpdateExpiresAt, now)
                & filter.Eq(t => t.AliPayCardUpdateVersion, card.AliPayCardUpdateVersion)
                & filter.Eq(t => t.AliPayAppliedTemplateID, card.AliPayAppliedTemplateID)
                & filter.Eq(t => t.AliPayRequiredTemplateID, card.AliPayRequiredTemplateID)
                & filter.Eq(t => t.AliPayNextCompensationTime, card.AliPayNextCompensationTime)
                & (card.AliPayMigrationTaskID == 0
                    ? filter.Or(filter.Exists(t => t.AliPayMigrationTaskID, false), filter.Eq(t => t.AliPayMigrationTaskID, 0L))
                    : filter.Eq(t => t.AliPayMigrationTaskID, card.AliPayMigrationTaskID))
                & filter.Or(filter.Exists(t => t.AliPayMigrationTaskID, false),
                    filter.Eq(t => t.AliPayMigrationTaskID, 0L), filter.Eq(t => t.AliPayMigrationTaskID, taskId))
                & (card.AliPaySourceVersion == 0
                    ? filter.Or(filter.Exists(t => t.AliPaySourceVersion, false), filter.Eq(t => t.AliPaySourceVersion, 0))
                    : filter.Eq(t => t.AliPaySourceVersion, card.AliPaySourceVersion))
                & (card.AliPayMigrationPending
                    ? filter.Eq(t => t.AliPayMigrationPending, true)
                    : filter.Or(filter.Exists(t => t.AliPayMigrationPending, false), filter.Eq(t => t.AliPayMigrationPending, false)));
        }

        public static UpdateDefinition<MallCardSNS> BuildAliPayRollbackConfirmUpdate(MallCardSNS card,
            string templateId, long taskId)
        {
            if (taskId <= 0 || string.IsNullOrWhiteSpace(templateId)
                || (card.AliPayMigrationTaskID != 0 && card.AliPayMigrationTaskID != taskId)
                || (card.AliPaySourceVersion != 0 && card.AliPaySourceVersion != 30))
                throw new ArgumentException("回滚卡来源、轮次或目标无效");
            return Builders<MallCardSNS>.Update.Set(t => t.AliPayAppliedTemplateID, templateId)
                .Set(t => t.AliPayMigrationPending, false)
                .Set(t => t.AliPayMigrationTaskID, 0L)
                .Set(t => t.AliPayRequiredTemplateID, (string)null)
                .Set(t => t.AliPayNextCompensationTime, (DateTime?)null);
        }

        public async Task<bool> ConfirmAliPayRollbackAsync(MallCardSNS card, string token,
            string templateId, long taskId, DateTime now)
        {
            var result = await UpdateOneAsync(BuildAliPayRollbackConfirmFilter(card, token, taskId, now),
                BuildAliPayRollbackConfirmUpdate(card, templateId, taskId), writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1;
        }

        public static UpdateDefinition<MallCardSNS> BuildAliPayMissingRollbackUpdate(MallCardSNS card, long taskId)
        {
            if (taskId <= 0 || (card.AliPayMigrationTaskID != 0 && card.AliPayMigrationTaskID != taskId)
                || (card.AliPaySourceVersion != 0 && card.AliPaySourceVersion != 30))
                throw new ArgumentException("回滚卡来源或轮次无效");
            return Builders<MallCardSNS>.Update.Set(t => t.AliPayAppliedTemplateID, (string)null)
                .Set(t => t.AliPayMigrationPending, false).Set(t => t.AliPayMigrationTaskID, 0L)
                .Set(t => t.AliPayRequiredTemplateID, (string)null)
                .Set(t => t.AliPayNextCompensationTime, (DateTime?)null);
        }

        public async Task<bool> ConfirmAliPayMissingRollbackAsync(MallCardSNS card, string token,
            long taskId, DateTime now)
        {
            var result = await UpdateOneAsync(BuildAliPayRollbackConfirmFilter(card, token, taskId, now),
                BuildAliPayMissingRollbackUpdate(card, taskId), writeConcern: WriteConcern.Acknowledged);
            return result.MatchedCount == 1;
        }
    }
}
