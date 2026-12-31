using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class AliPayCardNotificationService
    {
        public sealed class Operations
        {
            public Func<ApliUserCardNotifyRequest, Task<List<MallCardDistributeRecord>>> LoadRecords { get; set; } = request =>
                RepositoryContainer.Resolve<MallCardDistributeRecordRepo>().GetListAsync(t => t.SNSType == SNSType.AliPay
                    && t.MsgID == request.Biz_Card_No && t.OpenID == request.AlipyUID && t.Status == Status.Normal,
                    limit: 101, readPreference: ReadPreference.Primary);
            public Func<long, Task<AliPayCardScope>> LoadScope { get; set; } = AliPayCardScope.LoadAsync;
            public Func<AliPayCardScope, string, Task<AliPayCardScope.RemoteCardState>> Query { get; set; }
                = (scope, biz) => Task.FromResult(scope.Query(biz));
            public Func<AliPayCardScope, ApliUserCardNotifyRequest, Task<ResponseModel>> Handle { get; set; } = async (scope, request) =>
                await AliPayGroupCardCoordinator.WithLockAsync(scope, request.AlipyUID, async () =>
                {
                    if (request.Card_Status == "NORMAL") return await AliPayOpenCardNotify.OnCardOpened(request, scope);
                    if (scope.IsGroup) return await AliPayGroupCardCoordinator.HandleUnboundAsync(scope, request);
                    await ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.AliPay).DeleteUserCard(new DeleteUserCardRequest
                    { MallID = scope.MallID, AliCardID = request.Biz_Card_No, AlipayUID = request.AlipyUID });
                    return new ResponseModel();
                });
        }

        public static async Task<ResponseModel> TryHandleAsync(ApliUserCardNotifyRequest request, Operations operations = null)
        {
            if (request?.Event_Code != "CARD_STATUS_CHANGE" || (request.Card_Status != "NORMAL" && request.Card_Status != "UNBUND"))
                return null;
            operations ??= new Operations();
            if (string.IsNullOrWhiteSpace(request.ISVAppID))
            {
                if (request.MallID <= 0) return Failed("支付宝卡通知缺少路由身份");
                try
                {
                    return (await operations.LoadScope(request.MallID))?.IsGroup == true
                        ? Failed("支付宝集团通知缺少服务商身份，请升级OP") : null;
                }
                catch (Exception) { return Failed("支付宝通知授权范围未就绪，请重试"); }
            }
            try
            {
                if (string.IsNullOrWhiteSpace(request.Biz_Card_No) || string.IsNullOrWhiteSpace(request.AlipyUID)
                    || string.IsNullOrWhiteSpace(request.TemplateID))
                    return request.MallID > 0 && await operations.LoadScope(request.MallID) == null
                        ? null : Failed("支付宝卡通知缺少卡身份或模板");
                var records = await operations.LoadRecords(request);
                if (records == null || records.Count > 100) return Failed("支付宝领卡记录查询失败或不唯一");
                var targets = new List<AliPayCardScope>();
                foreach (var record in records)
                {
                    if (record.Status != Status.Normal || record.SNSType != SNSType.AliPay
                        || record.MsgID != request.Biz_Card_No || record.OpenID != request.AlipyUID) continue;
                    if (!string.IsNullOrEmpty(record.AliPayISVAppID) && record.AliPayISVAppID != request.ISVAppID) continue;
                    var verified = targets.FirstOrDefault(t => t.IsGroup && t.Matches(record));
                    var scope = verified == null ? await operations.LoadScope(record.MallID) : new AliPayCardScope
                    {
                        MallID = record.MallID, AuthAppID = verified.AuthAppID, ISVAppID = verified.ISVAppID,
                        TemplateID = verified.TemplateID, IsGroup = true, MallIDs = verified.MallIDs.ToList()
                    };
                    if (scope == null || scope.ISVAppID != request.ISVAppID || scope.TemplateID != request.TemplateID
                        || (!string.IsNullOrEmpty(request.AuthAppID) && scope.AuthAppID != request.AuthAppID)) continue;
                    if ((!string.IsNullOrEmpty(record.AliPayAuthAppID) || !string.IsNullOrEmpty(record.AliPayISVAppID))
                        && !scope.Matches(record)) continue;
                    if (scope.IsGroup && !record.AliPayLastOpenAcceptedAt.HasValue)
                        return Failed("支付宝集团领卡尚未受理完成，请重试通知");
                    if (!scope.Matches(record) && string.IsNullOrWhiteSpace(request.AuthAppID))
                        return Failed("支付宝历史记录缺少商户身份，无法安全定位通知");
                    if (!scope.Matches(record) && request.Card_Status == "NORMAL"
                        && await operations.Query(scope, record.MsgID) != AliPayCardScope.RemoteCardState.Present)
                        return Failed("支付宝历史领卡身份尚未确认，请重试通知");
                    if (!scope.Matches(record) && request.Card_Status == "UNBUND" && request.AuthAppID != scope.AuthAppID)
                        continue;
                    targets.Add(scope);
                }
                // 用户直接删除既有共享卡时，该商场可能只有复制关系，没有本商场领卡记录。
                if (targets.Count == 0 && request.Card_Status == "UNBUND" && request.MallID > 0)
                {
                    var scope = await operations.LoadScope(request.MallID);
                    if (scope?.ISVAppID == request.ISVAppID && scope.AuthAppID == request.AuthAppID
                        && scope.TemplateID == request.TemplateID) targets.Add(scope);
                }
                if (targets.Count == 0)
                {
                    var legacy = request.MallID > 0 ? await operations.LoadScope(request.MallID) : null;
                    return request.MallID > 0 && legacy == null ? null : Failed("支付宝卡通知尚未匹配开卡记录，请重试");
                }
                if (targets.Select(t => t.AuthAppID).Distinct().Count() != 1)
                    return Failed("支付宝卡通知匹配到多个商户，未处理");
                if (targets.Select(t => t.MallID).Distinct().Count() > 1 && targets.Any(t => !t.IsGroup))
                    return Failed("支付宝卡通知匹配到多个独立项目，未处理");
                foreach (var scope in targets.GroupBy(t => t.MallID).Select(t => t.First()))
                {
                    var scoped = new ApliUserCardNotifyRequest
                    {
                        MallID = scope.MallID, ISVAppID = scope.ISVAppID, AuthAppID = scope.AuthAppID,
                        TemplateID = request.TemplateID, Biz_Card_No = request.Biz_Card_No, AlipyUID = request.AlipyUID,
                        Event_Code = request.Event_Code, Card_Status = request.Card_Status,
                        Process_Time = request.Process_Time, External_Card_No = request.External_Card_No, CardType = request.CardType,
                        SignatureVerified = request.SignatureVerified
                    };
                    var result = await operations.Handle(scope, scoped);
                    if (result?.Code != 1) return result ?? Failed("支付宝卡通知处理无响应");
                    if (request.Card_Status == "UNBUND") break;
                }
                return new ResponseModel();
            }
            catch (Exception ex)
            {
                LogManager.GetCurrentClassLogger().Error(ex, "支付宝卡通知处理失败 MallID={0}, BizCardNo={1}", request.MallID, request.Biz_Card_No);
                return Failed("支付宝卡通知处理失败，请重试");
            }
        }

        private static ResponseModel Failed(string message) => new ResponseModel { Code = -1, Message = message };
    }
}
