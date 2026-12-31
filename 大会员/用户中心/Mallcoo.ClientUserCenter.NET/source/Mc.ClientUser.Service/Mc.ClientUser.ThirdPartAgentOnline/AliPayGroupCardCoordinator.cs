using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Mc.ClientUser.Cache;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class AliPayGroupCardCoordinator
    {
        private static readonly Lazy<CacheBase> Cache = new Lazy<CacheBase>(() => new CacheBase());
        private static readonly AsyncLocal<Lease> CurrentLease = new AsyncLocal<Lease>();

        private sealed class Lease
        {
            public string Key;
            public string Token;
            public bool Lost;
        }

        public static string LockKey(AliPayCardScope scope, string openId)
            => $"UC:AliPayGroupCard:{scope.ISVAppID}:{scope.AuthAppID}:{openId}:lock";

        public static async Task<T> WithLockAsync<T>(AliPayCardScope scope, string openId, Func<Task<T>> action)
        {
            if (string.IsNullOrWhiteSpace(openId)) throw new InvalidOperationException("支付宝卡UID缺失");
            var key = LockKey(scope, openId);
            if (CurrentLease.Value?.Key == key)
            {
                await CheckLockAsync();
                return await action();
            }
            var token = Guid.NewGuid().ToString("N");
            var db = Cache.Value.Database;
            if (!await db.LockTakeAsync(key, token, TimeSpan.FromMinutes(2)))
                throw new AliPayGroupCardBusyException();
            var previous = CurrentLease.Value;
            var lease = new Lease { Key = key, Token = token };
            CurrentLease.Value = lease;
            using var stop = new CancellationTokenSource();
            var renewal = RenewAsync(lease, stop.Token);
            try
            {
                var result = await action();
                await CheckLockAsync();
                return result;
            }
            finally
            {
                stop.Cancel();
                await renewal;
                CurrentLease.Value = previous;
                await db.LockReleaseAsync(key, token);
            }
        }

        private static async Task RenewAsync(Lease lease, CancellationToken stop)
        {
            try
            {
                while (true)
                {
                    await Task.Delay(TimeSpan.FromSeconds(20), stop);
                    if (!await Cache.Value.Database.LockExtendAsync(lease.Key, lease.Token, TimeSpan.FromMinutes(2)))
                    {
                        lease.Lost = true;
                        return;
                    }
                }
            }
            catch (OperationCanceledException) when (stop.IsCancellationRequested) { }
            catch (Exception) { lease.Lost = true; }
        }

        public static async Task CheckLockAsync()
        {
            var lease = CurrentLease.Value;
            if (lease != null && (lease.Lost || await Cache.Value.Database.LockQueryAsync(lease.Key) != lease.Token))
                throw new InvalidOperationException("支付宝集团卡处理锁已失效，请重试");
        }

        public static async Task<MallCard> FindMemberAsync(AliPayCardScope scope, long userId)
        {
            if (scope?.IsGroup != true) return null;
            var ids = await AliPayCardScope.MemberMallIDsAsync(scope, userId);
            return await RepositoryContainer.Resolve<MallCardRepo>().GetAsync(t => ids.Contains(t.MallID)
                && t.UID == userId && t.Status == Status.Normal && t.IsBindUser && t.CardNo != null && t.CardNo != "",
                readPreference: ReadPreference.Primary);
        }

        public static Task<MallCardSNS> TryRestoreAsync(long mallId, long userId, string openId = null, AliPayCardScope scope = null)
            => TryRestoreAsync(mallId, userId, openId, scope, false);

        public static async Task<MallCardSNS> TryRestoreAsync(long mallId, long userId, string openId,
            AliPayCardScope scope, bool deferWhenBusy)
        {
            scope ??= await AliPayCardScope.LoadAsync(mallId);
            if (scope?.IsGroup != true) return null;
            var bindings = RepositoryContainer.Resolve<UserSNSInfoRepo>();
            var binding = await bindings.GetAsync(t => t.MallID == mallId && t.UserID == userId
                && t.Status == Status.Normal && t.SNSEnum == SNSType.AliPay
                && (openId == null || t.OauthID == openId), readPreference: ReadPreference.Primary);
            if (string.IsNullOrWhiteSpace(binding?.OauthID)) return null;
            var cards = RepositoryContainer.Resolve<MallCardSNSRepo>();
            var memberIds = await AliPayCardScope.MemberMallIDsAsync(scope, userId);
            if (!memberIds.Contains(mallId)) return null;
            if (await RepositoryContainer.Resolve<MallCardRepo>().GetAsync(t => t.MallID == mallId && t.UID == userId
                && t.Status == Status.Normal && t.IsBindUser, readPreference: ReadPreference.Primary) == null) return null;
            return await RestoreWithLockAsync(scope, userId, binding.OauthID,
                new RestoreOperations
                {
                    WithLock = action => WithLockAsync(scope, binding.OauthID, action),
                    LoadCurrent = () => cards.GetAliPayRestoreCurrentAsync(mallId, userId, binding.OauthID,
                        scope.AuthAppID, scope.ISVAppID, scope.TemplateID),
                    LoadSources = () => cards.GetListAsync(t => memberIds.Contains(t.MallID) && t.MallID != mallId
                        && t.UserID == userId && t.OpenID == binding.OauthID && t.SNSType == SNSType.AliPay
                        && t.Status == Status.Normal && t.AliPayAppliedTemplateID == scope.TemplateID,
                        limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary),
                    HasBinding = async id => await bindings.GetAsync(t => t.MallID == id && t.UserID == userId
                        && t.OauthID == binding.OauthID && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                        readPreference: ReadPreference.Primary) != null,
                    Query = card => Task.FromResult(scope.Query(card.RefID)),
                    CanRestore = async source =>
                    {
                        var current = await cards.GetAliPayIdentityAsync(source.MallID, source.UserID, source.ID, source.RefID);
                        return current != null && current.OpenID == binding.OauthID
                            && current.AliPayAppliedTemplateID == scope.TemplateID && !current.AliPayMigrationPending
                            && string.IsNullOrEmpty(current.AliPayRequiredTemplateID)
                            && !(current.AliPayCardUpdateExpiresAt > DateTime.Now)
                            && current.AliPayAuthAppID == source.AliPayAuthAppID
                            && current.AliPayISVAppID == source.AliPayISVAppID
                            && current.AliPayCardUpdateVersion == source.AliPayCardUpdateVersion;
                    },
                    RepairAuthorization = async existing =>
                    {
                        await CheckLockAsync();
                        return await cards.RepairAliPayAuthorizationAsync(existing,
                            scope.AuthAppID, scope.ISVAppID, scope.TemplateID);
                    },
                    Save = async candidate =>
                    {
                        await CheckLockAsync();
                        return await cards.EnsureAliPayAsync(candidate);
                    }
                }, deferWhenBusy);
        }

        public static async Task<MallCardSNS> RestoreWithLockAsync(AliPayCardScope scope, long userId,
            string openId, RestoreOperations operations, bool deferWhenBusy = false)
        {
            try
            {
                return await operations.WithLock(() => RestoreAsync(scope, userId, openId, operations));
            }
            catch (AliPayGroupCardBusyException) when (deferWhenBusy)
            {
                NLog.LogManager.GetCurrentClassLogger().Info("支付宝集团卡关系恢复暂缓，卡正在处理 MallID={0}, UserID={1}", scope.MallID, userId);
                return null;
            }
        }

        public sealed class RestoreOperations
        {
            public Func<Func<Task<MallCardSNS>>, Task<MallCardSNS>> WithLock { get; set; }
            public Func<Task<MallCardSNS>> LoadCurrent { get; set; }
            public Func<Task<List<MallCardSNS>>> LoadSources { get; set; }
            public Func<long, Task<bool>> HasBinding { get; set; }
            public Func<MallCardSNS, Task<AliPayCardScope.RemoteCardState>> Query { get; set; }
            public Func<MallCardSNS, Task<bool>> CanRestore { get; set; }
            public Func<MallCardSNS, Task<MallCardSNS>> RepairAuthorization { get; set; }
            public Func<MallCardSNS, Task<MallCardSNS>> Save { get; set; }
        }

        public static async Task<MallCardSNS> RestoreAsync(AliPayCardScope scope, long userId, string openId, RestoreOperations operations)
        {
            var existing = await operations.LoadCurrent();
            if (existing != null)
            {
                if (existing.MallID != scope.MallID || existing.UserID != userId || existing.OpenID != openId
                    || existing.SNSType != SNSType.AliPay || existing.Status != Status.Normal
                    || !HasCompatibleAuthorization(scope, existing))
                    throw new InvalidOperationException("支付宝集团现有卡身份不匹配");
                if (scope.Matches(existing)) return existing;

                // 升级历史卡可能已生效当前模板，却从未写入商户/ISV。远端确认后原地补齐。
                if (existing.AliPayMigrationPending || !string.IsNullOrEmpty(existing.AliPayRequiredTemplateID)
                    || existing.AliPayCardUpdateExpiresAt > DateTime.Now || string.IsNullOrWhiteSpace(existing.RefID)
                    || !await operations.HasBinding(scope.MallID) || !await operations.CanRestore(existing)) return null;
                if (await operations.Query(existing) != AliPayCardScope.RemoteCardState.Present) return null;
                if (!await operations.HasBinding(scope.MallID) || !await operations.CanRestore(existing)) return null;
                var repaired = await operations.RepairAuthorization(existing);
                if (repaired != null && (repaired.ID != existing.ID || repaired.MallID != scope.MallID
                    || repaired.UserID != userId || repaired.OpenID != openId || repaired.RefID != existing.RefID
                    || repaired.SNSType != SNSType.AliPay || repaired.Status != Status.Normal || !scope.Matches(repaired)))
                    throw new InvalidOperationException("支付宝集团卡关系修复冲突");
                return repaired;
            }
            if (!await operations.HasBinding(scope.MallID)) return null;
            var sources = await operations.LoadSources();
            if (sources == null || sources.Count == 0) return null;
            if (sources.Count > scope.MallIDs.Count || sources.GroupBy(t => t.MallID).Any(t => t.Count() > 1)
                || sources.Any(t => !scope.MallIDs.Contains(t.MallID)
                || t.UserID != userId || t.OpenID != openId || t.SNSType != SNSType.AliPay || t.Status != Status.Normal
                || t.AliPayAppliedTemplateID != scope.TemplateID || t.AliPayMigrationPending
                || !string.IsNullOrEmpty(t.AliPayRequiredTemplateID)
                || t.AliPayCardUpdateExpiresAt > DateTime.Now || string.IsNullOrWhiteSpace(t.RefID)
                || !HasCompatibleAuthorization(scope, t))
                || sources.Select(t => t.RefID).Distinct().Count() != 1)
                throw new InvalidOperationException("支付宝集团卡关系冲突或正在迁移，无法复用");
            var source = sources[0];
            if (!await operations.HasBinding(source.MallID) || !await operations.CanRestore(source)) return null;
            if (await operations.Query(source) != AliPayCardScope.RemoteCardState.Present) return null;
            if (!await operations.HasBinding(scope.MallID) || !await operations.HasBinding(source.MallID)
                || !await operations.CanRestore(source)) return null;
            var card = new MallCardSNS
            {
                MallID = scope.MallID, UserID = userId, OpenID = openId, RefID = source.RefID,
                SNSType = SNSType.AliPay, AliPaySourceVersion = 31
            };
            scope.Stamp(card);
            var saved = await operations.Save(card);
            if (saved != null && (saved.UserID != userId || saved.OpenID != openId || !scope.Matches(saved)))
                throw new InvalidOperationException("支付宝集团卡关系保存冲突");
            return saved;
        }

        private static bool HasCompatibleAuthorization(AliPayCardScope scope, MallCardSNS card)
            => scope.MallIDs.Contains(card.MallID) && card.AliPayAppliedTemplateID == scope.TemplateID
                && (string.IsNullOrEmpty(card.AliPayAuthAppID) || card.AliPayAuthAppID == scope.AuthAppID)
                && (string.IsNullOrEmpty(card.AliPayISVAppID) || card.AliPayISVAppID == scope.ISVAppID);

        public static async Task<List<MallCardDistributeRecord>> LoadAcceptedAsync(AliPayCardScope scope, string bizCardNo, string openId = null)
        {
            var records = await RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetListAsync(t =>
                scope.MallIDs.Contains(t.MallID) && t.MsgID == bizCardNo && t.SNSType == SNSType.AliPay
                && t.Status == Status.Normal && t.AliPayAuthAppID == scope.AuthAppID && t.AliPayISVAppID == scope.ISVAppID
                && t.AliPayTemplateID == scope.TemplateID && (openId == null || t.OpenID == openId),
                limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary);
            if (records.Count > scope.MallIDs.Count) throw new InvalidOperationException("支付宝集团领卡记录不唯一");
            return records;
        }

        public sealed class LifecycleOperations
        {
            public Func<Task<MallCardSNS>> LoadCurrent { get; set; }
            public Func<Task<List<MallCardSNS>>> LoadReferences { get; set; }
            public Func<DateTime, Task<bool>> HasNewAcceptance { get; set; }
            public Func<DateTime, Task<bool>> HasCurrentOwnerAcceptance { get; set; } = _ => Task.FromResult(false);
            public Func<Task<AliPayCardScope.RemoteCardState>> Query { get; set; }
            public Func<Task<ResponseModel>> Delete { get; set; }
            public Func<MallCardSNS, Task<bool>> Retire { get; set; }
            public Func<Task> ClearBindings { get; set; }
        }

        private static async Task<bool> HasNewAcceptanceAsync(AliPayCardScope scope, string bizCardNo, DateTime since, MallCardSNS owner = null)
        {
            var records = await LoadAcceptedAsync(scope, bizCardNo);
            foreach (var record in records.Where(t => t.AliPayLastOpenAcceptedAt >= since
                && (owner == null || (t.UserID == owner.UserID && t.OpenID == owner.OpenID))))
                if (!string.IsNullOrWhiteSpace(record.OpenID)
                    && await RepositoryContainer.Resolve<UserSNSInfoRepo>().GetAsync(t => t.MallID == record.MallID
                        && t.UserID == record.UserID && t.OauthID == record.OpenID && t.SNSEnum == SNSType.AliPay
                        && t.Status == Status.Normal, readPreference: ReadPreference.Primary) != null)
                    return true;
            return false;
        }

        public static async Task<ResponseModel> TryDeleteAsync(MallCardSNS card, DateTime? taskTime)
        {
            var scope = await AliPayCardScope.LoadAsync(card.MallID);
            if (scope?.IsGroup != true) return null;
            if (card.AliPayAppliedTemplateID != scope.TemplateID
                || ((!string.IsNullOrEmpty(card.AliPayAuthAppID) || !string.IsNullOrEmpty(card.AliPayISVAppID)) && !scope.Matches(card)))
                return new ResponseModel { Code = -1, Message = "支付宝卡原商户授权或模板已变化，停止删卡" };
            var repo = RepositoryContainer.Resolve<MallCardSNSRepo>();
            return await WithLockAsync(scope, card.OpenID, () => DeleteAsync(card, taskTime, new LifecycleOperations
            {
                LoadCurrent = () => repo.GetAliPayIdentityAsync(card.MallID, card.UserID, card.ID, card.RefID),
                LoadReferences = () => LoadCardReferencesAsync(scope, card.RefID, card.OpenID),
                HasNewAcceptance = since => HasNewAcceptanceAsync(scope, card.RefID, since),
                HasCurrentOwnerAcceptance = since => HasNewAcceptanceAsync(scope, card.RefID, since, card),
                Query = () => Task.FromResult(scope.Query(card.RefID)),
                Retire = repo.RetireAliPayH5Async,
                Delete = () =>
                {
                    var response = OPService.Client.APIClient.GetInstance.CardDelete(new OPService.ContractModel.Ali.AliRequest
                    {
                        MallID = scope.MallID, AppId = scope.AuthAppID,
                        BizContent = Newtonsoft.Json.JsonConvert.SerializeObject(new
                        {
                            out_serial_no = Guid.NewGuid().ToString("N"), target_card_no = card.RefID,
                            target_card_no_type = "BIZ_CARD", reason_code = "USER_UNBUND"
                        })
                    });
                    return Task.FromResult(new ResponseModel
                    {
                        Code = response?.Code == OPService.Code.CodeEnum.Success ? 1 : -1,
                        Message = response?.Message ?? "支付宝集团删卡无响应"
                    });
                }
            }));
        }

        public static async Task<ResponseModel> DeleteAsync(MallCardSNS snapshot, DateTime? taskTime, LifecycleOperations operations)
        {
            if (!taskTime.HasValue) return new ResponseModel { Code = -1, Message = "集团删卡缺少原任务时间" };
            var current = await operations.LoadCurrent();
            if (current == null || current.CreateTime >= taskTime || current.OpenID != snapshot.OpenID
                || current.ID != snapshot.ID || current.UserID != snapshot.UserID || current.RefID != snapshot.RefID)
                return new ResponseModel { Message = "支付宝原卡关系已变化，跳过删卡" };
            if (await operations.HasNewAcceptance(taskTime.Value))
            {
                if (await operations.HasCurrentOwnerAcceptance(taskTime.Value))
                    return new ResponseModel { Message = "集团同卡已被当前用户重新领卡，保留有效关系" };
                await CheckLockAsync();
                return await operations.Retire(current)
                    ? new ResponseModel { Message = "集团同卡已重新领卡，仅清理精确旧关系" }
                    : new ResponseModel { Code = -1, Message = "集团旧关系正在更新，请重试" };
            }
            var references = await operations.LoadReferences();
            await CheckLockAsync();
            var response = await operations.Delete();
            if (response?.Code != 1 && await operations.Query() != AliPayCardScope.RemoteCardState.Missing)
                return response ?? new ResponseModel { Code = -1, Message = "支付宝集团删卡无响应" };
            foreach (var old in references.Where(t => t.CreateTime < taskTime))
            {
                await CheckLockAsync();
                if (!await operations.Retire(old))
                    return new ResponseModel { Code = -1, Message = "集团删卡成功，本地关系待重试清理" };
            }
            return new ResponseModel();
        }

        public static async Task<List<MallCardSNS>> LoadCardReferencesAsync(AliPayCardScope scope, string bizCardNo, string openId)
        {
            var cards = await RepositoryContainer.Resolve<MallCardSNSRepo>().GetListAsync(t => scope.MallIDs.Contains(t.MallID)
                && t.RefID == bizCardNo && t.OpenID == openId && t.SNSType == SNSType.AliPay && t.Status == Status.Normal,
                limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary);
            if (cards.Count > scope.MallIDs.Count || cards.GroupBy(t => t.MallID).Any(t => t.Count() > 1)
                || cards.Any(t => t.AliPayMigrationPending
                || !string.IsNullOrEmpty(t.AliPayRequiredTemplateID) || t.AliPayCardUpdateExpiresAt > DateTime.Now
                || t.AliPayAppliedTemplateID != scope.TemplateID
                || ((!string.IsNullOrEmpty(t.AliPayAuthAppID) || !string.IsNullOrEmpty(t.AliPayISVAppID)) && !scope.Matches(t))))
                throw new InvalidOperationException("集团卡关系冲突、迁移中或正在更新，请重试");
            return cards;
        }

        public static Task<ResponseModel> HandleUnboundAsync(AliPayCardScope scope, ApliUserCardNotifyRequest request)
        {
            var repo = RepositoryContainer.Resolve<MallCardSNSRepo>();
            return UnboundAsync(scope, request, new LifecycleOperations
            {
                LoadReferences = () => LoadCardReferencesAsync(scope, request.Biz_Card_No, request.AlipyUID),
                Query = () => Task.FromResult(scope.Query(request.Biz_Card_No)),
                HasNewAcceptance = since => HasNewAcceptanceAsync(scope, request.Biz_Card_No, since),
                Retire = repo.RetireAliPayH5Async,
                ClearBindings = () => ClearUnboundBindingsAsync(scope, request.AlipyUID)
            });
        }

        public static async Task<ResponseModel> UnboundAsync(AliPayCardScope scope, ApliUserCardNotifyRequest request,
            LifecycleOperations operations)
        {
            if (scope?.IsGroup != true || request?.Event_Code != "CARD_STATUS_CHANGE" || request.Card_Status != "UNBUND"
                || request.MallID != scope.MallID || scope.MallIDs?.Contains(request.MallID) != true
                || string.IsNullOrWhiteSpace(request.AuthAppID) || request.AuthAppID != scope.AuthAppID
                || string.IsNullOrWhiteSpace(request.ISVAppID) || request.ISVAppID != scope.ISVAppID
                || string.IsNullOrWhiteSpace(request.TemplateID) || request.TemplateID != scope.TemplateID
                || string.IsNullOrWhiteSpace(request.Biz_Card_No) || string.IsNullOrWhiteSpace(request.AlipyUID))
                return new ResponseModel { Code = -1, Message = "支付宝集团解绑通知身份不匹配，请重试通知" };
            if (request.Process_Time == default || request.Process_Time > DateTime.Now)
                return new ResponseModel { Code = -1, Message = "支付宝集团解绑通知时间无效，请重试通知" };
            var cards = await operations.LoadReferences();
            var remote = await operations.Query();
            if (await operations.HasNewAcceptance(request.Process_Time))
                return remote == AliPayCardScope.RemoteCardState.Present
                    ? new ResponseModel { Message = "已重新领卡，忽略旧删卡通知" }
                    : new ResponseModel { Code = -1, Message = "重领卡状态尚未确认，请重试通知" };
            if (remote != AliPayCardScope.RemoteCardState.Missing
                && !(request.SignatureVerified && remote == AliPayCardScope.RemoteCardState.CardNumberOnly))
                return new ResponseModel { Code = -1, Message = "尚未确认支付宝卡已删除，请重试通知" };
            if (cards.Any(t => t.CreateTime >= request.Process_Time))
                return new ResponseModel { Code = -1, Message = "支付宝卡关系不早于解绑通知，请重试通知" };
            foreach (var card in cards)
            {
                await CheckLockAsync();
                if (!await operations.Retire(card))
                    return new ResponseModel { Code = -1, Message = "集团卡关系已变化，请重试通知" };
            }
            await CheckLockAsync();
            await operations.ClearBindings();
            return new ResponseModel();
        }

        private static async Task ClearUnboundBindingsAsync(AliPayCardScope scope, string openId)
        {
            var repo = RepositoryContainer.Resolve<MallCardSNSRepo>();
            var bindings = RepositoryContainer.Resolve<UserSNSInfoRepo>();
            var items = await bindings.GetListAsync(t => scope.MallIDs.Contains(t.MallID) && t.OauthID == openId
                && t.SNSEnum == SNSType.AliPay && t.Status == Status.Normal,
                limit: scope.MallIDs.Count + 1, readPreference: ReadPreference.Primary);
            if (items.Count > scope.MallIDs.Count) throw new InvalidOperationException("集团支付宝绑定不唯一");
            foreach (var item in items)
            {
                var remaining = await repo.GetAsync(t => scope.MallIDs.Contains(t.MallID) && t.UserID == item.UserID
                    && (t.OpenID == openId || t.OpenID == null || t.OpenID == "")
                    && t.SNSType == SNSType.AliPay && t.Status == Status.Normal, readPreference: ReadPreference.Primary);
                if (remaining != null) continue;
                await CheckLockAsync();
                await bindings.UpdateOneAsync(t => t.ID == item.ID && t.UserID == item.UserID && t.OauthID == item.OauthID
                    && t.Status == Status.Normal && t.UpdateTime == item.UpdateTime,
                    UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.LogicID, item.ID)
                        .Set(t => t.UpdateTime, DateTime.Now), writeConcern: WriteConcern.WMajority);
            }
        }
    }
}
