using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;

namespace Mc.ClientUser.Service
{
    internal static class AliPayH5ReopenService
    {
        internal const string RequestPrefix = "ALI_H5:";
        private static readonly Lazy<CacheBase> Cache = new Lazy<CacheBase>(() => new CacheBase());
        private static readonly NLog.Logger Logger = NLog.LogManager.GetCurrentClassLogger();

        internal static bool IsReopenRequest(MallCardNotifyRequest request)
            => request?.Act == 1 && request.SNSType == SNSType.AliPay && request.MallCardSNSID == 0
                && string.IsNullOrWhiteSpace(request.AliPayTargetTemplateID)
                && request.RefID?.StartsWith(RequestPrefix, StringComparison.Ordinal) == true
                && request.RefID.Length > RequestPrefix.Length;

        internal static async Task<ResponseModel> TryHandleAsync(MallCardNotifyRequest request)
        {
            if (!IsReopenRequest(request)) return null;
            if (request.MallID <= 0 || request.UserID <= 0 || string.IsNullOrWhiteSpace(request.OpenID)
                || string.IsNullOrWhiteSpace(request.AuthToken))
                return Failed("支付宝H5开卡授权信息不完整");

            var snsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
            var cardRepo = RepositoryContainer.Resolve<MallCardRepo>();
            var config = await RepositoryContainer.Resolve<AliPayCRMConfigRepo>().GetAsync(
                t => t.MallID == request.MallID, readPreference: ReadPreference.Primary);
            if (AliPayCardRules.ResolveCardVersion(config != null, config?.CardVersion ?? 0) != 31)
            {
                request.RefID = null;
                var sns = await snsRepo.GetAsync(request.MallID, request.UserID, SNSType.AliPay);
                var card = await cardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID
                    && t.Status == Status.Normal && t.IsBindUser, readPreference: ReadPreference.Primary);
                return sns != null || card == null ? new ResponseModel() : null;
            }

            var bindingRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
            async Task<bool> HasBinding() => await bindingRepo.GetAsync(t => t.MallID == request.MallID
                && t.UserID == request.UserID && t.OauthID == request.OpenID
                && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal, readPreference: ReadPreference.Primary) != null;
            if (!await HasBinding()) return Failed("当前支付宝绑定已变化，请重新授权开卡");
            var template = await RepositoryContainer.Resolve<MemberCardConfigSNSRepo>().GetAliPayProjectTemplateAsync(request.MallID);
            var mallConfig = await RepositoryContainer.Resolve<MallConfigRepo>().GetAsync(t => t.MallID == request.MallID,
                readPreference: ReadPreference.Primary);
            if (string.IsNullOrWhiteSpace(template?.RefID) || mallConfig?.CRMSNSTypeList?.Contains(SNSType.AliPay) != true)
                return Failed("支付宝3.1开卡配置未完成");

            var scope = await AliPayCardScope.LoadAsync(request.MallID);
            var group = scope?.IsGroup == true;
            var cache = Cache.Value.Database;
            var identity = $"UC:AliPayH5Reopen:{request.MallID}:{request.UserID}:{request.OpenID}";
            var key = identity + ":" + Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.RefID)));
            var token = Guid.NewGuid().ToString("N");
            async Task<ResponseModel> Prepare()
            {
                return await PrepareAsync(request, new Operations
                {
                    Scope = group ? scope : null,
                    HasBinding = HasBinding,
                    Query = card => Task.FromResult(scope.Query(card.RefID)),
                    LoadReceipt = async () =>
                    {
                        var value = await cache.StringGetAsync(key);
                        return value.HasValue ? JsonConvert.DeserializeObject<Receipt>(value.ToString()) : null;
                    },
                    SaveReceipt = async receipt =>
                    {
                        if (!await cache.StringSetAsync(key, JsonConvert.SerializeObject(receipt), TimeSpan.FromDays(1)))
                            throw new InvalidOperationException("支付宝H5开卡受理记录保存失败");
                    },
                    LoadCards = () => group
                        ? snsRepo.GetListAsync(t => scope.MallIDs.Contains(t.MallID) && t.UserID == request.UserID
                            && t.SNSType == SNSType.AliPay && t.Status == Status.Normal,
                            limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary)
                        : snsRepo.GetListAsync(t => t.MallID == request.MallID && t.UserID == request.UserID
                            && t.SNSType == SNSType.AliPay && t.Status == Status.Normal,
                            limit: 2, readPreference: ReadPreference.Primary),
                    Retire = snsRepo.RetireAliPayH5Async,
                    HasLocalCard = async () => await cardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID
                        && t.Status == Status.Normal && t.IsBindUser, readPreference: ReadPreference.Primary) != null,
                    Enqueue = async () =>
                    {
                        var tasks = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();
                        var existing = await tasks.GetAsync(t => t.MallID == request.MallID && t.UserID == request.UserID
                            && t.SNSType == SNSType.AliPay && t.Act == 1 && t.OpenID == request.OpenID
                            && t.RefID == request.RefID, readPreference: ReadPreference.Primary);
                        if (existing == null)
                            await tasks.InsertAsync(new MallCardSNSTask
                            {
                                MallID = request.MallID, UserID = request.UserID, SNSType = SNSType.AliPay, Act = 1,
                                OpenID = request.OpenID, AuthToken = request.AuthToken, RefID = request.RefID,
                                AliPayH5OpenID = request.OpenID
                            });
                    },
                    StillOwnsLock = async () =>
                    {
                        if (!group) return await cache.LockQueryAsync(identity + ":lock") == token;
                        await AliPayGroupCardCoordinator.CheckLockAsync();
                        return true;
                    }
                });
            }
            if (group) return await PrepareGroupAsync(request,
                () => AliPayGroupCardCoordinator.WithLockAsync(scope, request.OpenID, Prepare), Task.Delay);
            if (!await cache.LockTakeAsync(identity + ":lock", token, TimeSpan.FromMinutes(2)))
                return Failed("正在受理支付宝开卡，请稍后重试");
            try { return await Prepare(); }
            finally { await cache.LockReleaseAsync(identity + ":lock", token); }
        }

        internal static async Task<ResponseModel> PrepareGroupAsync(MallCardNotifyRequest request,
            Func<Task<ResponseModel>> prepareWithLock, Func<TimeSpan, Task> delay)
        {
            for (var attempt = 0; ; attempt++)
            {
                try { return await prepareWithLock(); }
                catch (AliPayGroupCardBusyException)
                {
                    if (attempt == 0)
                        Logger.Info("支付宝H5受理等待集团卡锁 MallID={0}, UserID={1}", request.MallID, request.UserID);
                    if (attempt >= 8)
                    {
                        Logger.Warn("支付宝H5受理等待集团卡锁超时 MallID={0}, UserID={1}", request.MallID, request.UserID);
                        return Failed("支付宝集团卡仍在处理中，请稍后重试");
                    }
                    await delay(TimeSpan.FromMilliseconds(250));
                }
            }
        }

        internal static async Task<ResponseModel> PrepareAsync(MallCardNotifyRequest request, Operations operations)
        {
            if (operations.Scope != null && !await operations.HasBinding())
                return Failed("当前支付宝绑定已变化，请重新授权开卡");
            var receipt = await operations.LoadReceipt();
            if (receipt?.Completed == true) return new ResponseModel();
            if (receipt == null)
            {
                var cards = await operations.LoadCards();
                var scope = operations.Scope;
                if (cards.Count > (scope?.MallIDs.Count ?? 1) || cards.Select(t => t.RefID).Distinct().Count() > 1
                    || cards.GroupBy(t => t.MallID).Any(t => t.Count() > 1)
                    || cards.Any(t => (scope == null ? t.MallID != request.MallID : !scope.MallIDs.Contains(t.MallID)
                        || t.AliPayAppliedTemplateID != scope.TemplateID
                        || ((!string.IsNullOrEmpty(t.AliPayAuthAppID) || !string.IsNullOrEmpty(t.AliPayISVAppID)) && !scope.Matches(t)))
                    || t.AliPayMigrationPending || !string.IsNullOrEmpty(t.AliPayRequiredTemplateID)
                    || t.UserID != request.UserID
                    || t.SNSType != SNSType.AliPay || t.OpenID != request.OpenID || t.Status != Status.Normal))
                    return Failed("支付宝卡关系不唯一或身份不匹配，未废弃原关系");
                var current = cards.SingleOrDefault(t => t.MallID == request.MallID);
                if (scope != null && current != null && await operations.HasLocalCard())
                {
                    if (cards.Any(t => t.AliPayCardUpdateExpiresAt > DateTime.Now))
                        return Failed("支付宝卡正在更新，请稍后重试");
                    if (!await operations.StillOwnsLock()) return Failed("支付宝开卡受理锁已失效，请重试");
                    var state = await operations.Query(current);
                    if (state != AliPayCardScope.RemoteCardState.Present && state != AliPayCardScope.RemoteCardState.Missing)
                        return Failed("支付宝卡状态暂未确认，请稍后重试");
                    if (state == AliPayCardScope.RemoteCardState.Present)
                    {
                        var latest = await operations.LoadCards();
                        if (!SameCards(cards, latest) || !await operations.HasLocalCard()
                            || !await operations.HasBinding() || !await operations.StillOwnsLock())
                            return Failed("支付宝开卡受理锁、会员或绑定已变化，请重试");
                        await operations.SaveReceipt(new Receipt { Completed = true });
                        Logger.Info("支付宝H5受理复用已开通集团卡 MallID={0}, UserID={1}, MallCardSNSID={2}",
                            request.MallID, request.UserID, current.ID);
                        return new ResponseModel();
                    }
                }
                receipt = new Receipt { Cards = cards };
                await operations.SaveReceipt(receipt);
            }
            foreach (var card in receipt.Cards)
            {
                if (!await operations.StillOwnsLock() || !await operations.Retire(card))
                    return Failed("支付宝卡关系已变化或正在更新，请稍后重试");
            }
            if (!await operations.StillOwnsLock()) return Failed("支付宝开卡受理锁已失效，请重试");
            if (await operations.HasLocalCard()) await operations.Enqueue();
            receipt.Completed = true;
            await operations.SaveReceipt(receipt);
            return new ResponseModel();
        }

        private static bool SameCards(List<MallCardSNS> expected, List<MallCardSNS> current)
            => current.Count == expected.Count && expected.All(old => current.Count(card => card.ID == old.ID
                && card.MallID == old.MallID && card.UserID == old.UserID && card.SNSType == old.SNSType
                && card.OpenID == old.OpenID && card.RefID == old.RefID && card.Status == Status.Normal
                && card.CreateTime == old.CreateTime && card.UpdateTime == old.UpdateTime
                && card.AliPayAuthAppID == old.AliPayAuthAppID && card.AliPayISVAppID == old.AliPayISVAppID
                && card.AliPayAppliedTemplateID == old.AliPayAppliedTemplateID && !card.AliPayMigrationPending
                && string.IsNullOrEmpty(card.AliPayRequiredTemplateID)
                && !(card.AliPayCardUpdateExpiresAt > DateTime.Now)) == 1);

        private static ResponseModel Failed(string message) => new ResponseModel { Code = -1, Message = message };

        internal sealed class Receipt
        {
            public List<MallCardSNS> Cards { get; set; } = new List<MallCardSNS>();
            public bool Completed { get; set; }
        }

        internal sealed class Operations
        {
            public AliPayCardScope Scope { get; set; }
            public Func<Task<bool>> HasBinding { get; set; }
            public Func<MallCardSNS, Task<AliPayCardScope.RemoteCardState>> Query { get; set; }
            public Func<Task<Receipt>> LoadReceipt { get; set; }
            public Func<Receipt, Task> SaveReceipt { get; set; }
            public Func<Task<List<MallCardSNS>>> LoadCards { get; set; }
            public Func<MallCardSNS, Task<bool>> Retire { get; set; }
            public Func<Task<bool>> HasLocalCard { get; set; }
            public Func<Task> Enqueue { get; set; }
            public Func<Task<bool>> StillOwnsLock { get; set; }
        }
    }
}
