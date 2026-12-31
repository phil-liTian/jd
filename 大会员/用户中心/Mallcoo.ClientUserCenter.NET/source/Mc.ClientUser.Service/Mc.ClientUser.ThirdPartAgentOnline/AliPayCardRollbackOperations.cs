using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public interface IAliPayCardRollbackOperations
    {
        Task<AliPayCRMConfig> LoadConfigAsync(long mallId);
        Task<MallCardSNS> LoadCardAsync(long mallId, long userId, long snsId, string refId);
        Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now);
        Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now);
        Task<MallCard> LoadLocalAsync(MallCardSNS card);
        Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId);
        Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId);
        Task<bool> SendAsync(long mallId, string payload);
        Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now);
        Task<bool> ConfirmMissingAsync(MallCardSNS card, string token, long taskId, DateTime now);
        Task ReleaseAsync(MallCardSNS card, string token);
    }

    public sealed class AliPayCardRollbackOperations : IAliPayCardRollbackOperations
    {
        private readonly IAliPayCardUpdateOperations updates = new AliPayCardUpdateOperations();
        private static MallCardSNSRepo Cards => RepositoryContainer.Resolve<MallCardSNSRepo>();

        public Task<AliPayCRMConfig> LoadConfigAsync(long mallId)
            => RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(t => t.MallID == mallId,
                readPreference: ReadPreference.Primary);

        public Task<MallCardSNS> LoadCardAsync(long mallId, long userId, long snsId, string refId)
            => Cards.GetAliPayRollbackIdentityAsync(mallId, userId, snsId, refId);

        public Task<MallCardSNS> AcquireAsync(MallCardSNS card, string token, DateTime now)
            => updates.AcquireAsync(card, token, now);

        public Task<bool> RenewAsync(MallCardSNS card, string token, DateTime now)
            => updates.RenewAsync(card, token, now);

        public Task<MallCard> LoadLocalAsync(MallCardSNS card) => updates.LoadLocalStateAsync(card);

        public Task<MemberCardConfigSNS> LoadTemplateAsync(long mallId, string templateId)
            => updates.LoadTemplateAsync(mallId, templateId);

        public Task<MemberCardConfigSNS> LoadGradeTemplateAsync(long mallId, long cardTypeId)
            => updates.LoadGradeTemplateAsync(mallId, cardTypeId);

        public Task<bool> SendAsync(long mallId, string payload) => updates.SendAsync(mallId, payload);

        public Task<bool> ConfirmAsync(MallCardSNS card, string token, string templateId, long taskId, DateTime now)
            => Cards.ConfirmAliPayRollbackAsync(card, token, templateId, taskId, now);

        public Task<bool> ConfirmMissingAsync(MallCardSNS card, string token, long taskId, DateTime now)
            => Cards.ConfirmAliPayMissingRollbackAsync(card, token, taskId, now);

        public Task ReleaseAsync(MallCardSNS card, string token) => updates.ReleaseAsync(card, token);
    }
}
