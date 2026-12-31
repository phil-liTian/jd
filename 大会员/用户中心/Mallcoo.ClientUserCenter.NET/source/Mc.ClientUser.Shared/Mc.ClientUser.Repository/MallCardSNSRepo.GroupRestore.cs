using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public partial class MallCardSNSRepo
    {
        public static Expression<Func<MallCardSNS, bool>> AliPayRestoreCurrentCandidate(long mallId,
            long userId, string openId, string authAppId, string isvAppId, string templateId)
            => t => t.MallID == mallId && t.UserID == userId && t.OpenID == openId
                && t.SNSType == SNSType.AliPay && t.Status == Status.Normal
                && t.AliPayAppliedTemplateID == templateId
                && (t.AliPayAuthAppID == null || t.AliPayAuthAppID == "" || t.AliPayAuthAppID == authAppId)
                && (t.AliPayISVAppID == null || t.AliPayISVAppID == "" || t.AliPayISVAppID == isvAppId);

        public async Task<MallCardSNS> GetAliPayRestoreCurrentAsync(long mallId, long userId,
            string openId, string authAppId, string isvAppId, string templateId)
        {
            // 先找当前身份可用的关系，避免旧账号/旧模板记录遮住有效卡；多个候选仍需人工核实。
            var candidates = await GetListAsync(AliPayRestoreCurrentCandidate(mallId, userId, openId,
                authAppId, isvAppId, templateId), limit: 2, readPreference: ReadPreference.Primary);
            if (candidates.Count > 1) throw new InvalidOperationException("支付宝集团现有卡关系不唯一");
            return candidates.Count == 1 ? candidates[0] : await GetAsync(mallId, userId, SNSType.AliPay);
        }

        public static FilterDefinition<MallCardSNS> BuildAliPayAuthorizationRepairFilter(MallCardSNS card, DateTime now)
        {
            var filter = Builders<MallCardSNS>.Filter;
            return BuildAliPayIdentityFilter(card.MallID, card.UserID, card.ID, card.RefID)
                & filter.Eq(t => t.OpenID, card.OpenID)
                & filter.Eq(t => t.CreateTime, card.CreateTime)
                & filter.Eq(t => t.UpdateTime, card.UpdateTime)
                & filter.Eq(t => t.AliPayAuthAppID, card.AliPayAuthAppID)
                & filter.Eq(t => t.AliPayISVAppID, card.AliPayISVAppID)
                & filter.Eq(t => t.AliPayAppliedTemplateID, card.AliPayAppliedTemplateID)
                & filter.Or(filter.Exists(t => t.AliPayMigrationPending, false), filter.Eq(t => t.AliPayMigrationPending, false))
                & filter.Eq(t => t.AliPayRequiredTemplateID, card.AliPayRequiredTemplateID)
                & (card.AliPayMigrationTaskID == 0
                    ? filter.Or(filter.Exists(t => t.AliPayMigrationTaskID, false), filter.Eq(t => t.AliPayMigrationTaskID, 0L))
                    : filter.Eq(t => t.AliPayMigrationTaskID, card.AliPayMigrationTaskID))
                & (card.AliPayCardUpdateVersion == 0
                    ? filter.Or(filter.Exists(t => t.AliPayCardUpdateVersion, false), filter.Eq(t => t.AliPayCardUpdateVersion, 0L))
                    : filter.Eq(t => t.AliPayCardUpdateVersion, card.AliPayCardUpdateVersion))
                & filter.Eq(t => t.AliPayCardUpdateToken, card.AliPayCardUpdateToken)
                & filter.Eq(t => t.AliPayCardUpdateExpiresAt, card.AliPayCardUpdateExpiresAt)
                & filter.Or(filter.Eq(t => t.AliPayCardUpdateExpiresAt, null), filter.Lte(t => t.AliPayCardUpdateExpiresAt, now));
        }

        public async Task<MallCardSNS> RepairAliPayAuthorizationAsync(MallCardSNS card,
            string authAppId, string isvAppId, string templateId)
        {
            var now = DateTime.Now;
            if (card == null || string.IsNullOrWhiteSpace(authAppId) || string.IsNullOrWhiteSpace(isvAppId)
                || string.IsNullOrWhiteSpace(templateId) || string.IsNullOrWhiteSpace(card.RefID)
                || card.AliPayAppliedTemplateID != templateId || card.AliPayMigrationPending
                || !string.IsNullOrEmpty(card.AliPayRequiredTemplateID) || card.AliPayCardUpdateExpiresAt > now
                || (!string.IsNullOrEmpty(card.AliPayAuthAppID) && card.AliPayAuthAppID != authAppId)
                || (!string.IsNullOrEmpty(card.AliPayISVAppID) && card.AliPayISVAppID != isvAppId)) return null;

            // 只补已核验关系的授权字段，保留卡号、归属和升级来源/轮次。
            var result = await UpdateOneAsync(BuildAliPayAuthorizationRepairFilter(card, now),
                Update.Set(t => t.AliPayAuthAppID, authAppId).Set(t => t.AliPayISVAppID, isvAppId)
                    .Set(t => t.UpdateTime, now), writeConcern: WriteConcern.WMajority);
            return result.MatchedCount == 1
                ? await GetAliPayIdentityAsync(card.MallID, card.UserID, card.ID, card.RefID) : null;
        }
    }
}
