using System;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class AliPayH5OpenCardContinuation
    {
        public static MallCardSNSTask CreateMemberSyncTask(long mallId, long userId, AddMember member)
        {
            return new MallCardSNSTask
            {
                MallID = mallId,
                UserID = userId,
                Act = 2,
                AuthToken = member?.Access_Token ?? "",
                AliPayH5OpenID = member != null && member.MallID == mallId && member.UID == userId
                    && member.Status == Status.Normal && member.SNSType == SNSType.AliPay
                    && !string.IsNullOrWhiteSpace(member.Access_Token)
                    && !string.IsNullOrWhiteSpace(member.OauthID)
                        ? member.OauthID : null
            };
        }

        public static async Task<bool> TryPrepareOpenAsync(MallCardNotifyRequest request, int cardVersion,
            bool hasCardRelation, Func<long, long, string, Task<UserSNSInfo>> loadBinding = null)
        {
            if (cardVersion != 31 || hasCardRelation || request.Act != 2
                || (request.SNSType != 0 && request.SNSType != SNSType.AliPay)
                || request.MallCardSNSID > 0 || !string.IsNullOrWhiteSpace(request.AliPayTargetTemplateID)
                || string.IsNullOrWhiteSpace(request.AliPayH5OpenID)
                || string.IsNullOrWhiteSpace(request.AuthToken))
                return false;

            loadBinding ??= (mallId, userId, openId) => RepositoryContainer.Resolve<UserSNSInfoRepo>().GetAsync(
                t => t.MallID == mallId && t.UserID == userId && t.OauthID == openId
                    && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                readPreference: ReadPreference.Primary);
            var binding = await loadBinding(request.MallID, request.UserID, request.AliPayH5OpenID);
            if (binding == null || binding.MallID != request.MallID || binding.UserID != request.UserID
                || binding.OauthID != request.AliPayH5OpenID || binding.SNSEnum != SNSType.AliPay
                || binding.Status != Status.Normal)
                return false;

            request.Act = 1;
            return true;
        }
    }
}
