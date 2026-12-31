using Mc.ClientUser.Entity;
using Mc.ClientUser.MP.WebSite.Models;
using SNSType = Mc.Mall.Enum.SNSType;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Web;

namespace Mc.ClientUser.MP.WebSite.Util;

public static class AliPayOpenCardParametersBuilder
{
    public static FilterDefinition<MemberCardConfigSNS> TemplateFilter(long mallId, int version, long gradeId = 0)
    {
        var f = Builders<MemberCardConfigSNS>.Filter;
        return f.Eq(t => t.MallID, mallId) & f.Eq(t => t.SNSType, SNSType.AliPay)
            & f.Ne(t => t.IsDeleted, true)
            & (version == 31
                ? f.Eq(t => t.CardVersion, 31) & f.Eq(t => t.MemberCardConfigID, 0)
                : f.Ne(t => t.CardVersion, 31) & f.Eq(t => t.MemberCardConfigID, gradeId));
    }

    public static async Task<AliPayOpenCardParametersModel> BuildAsync(long mallId, int version,
        IEnumerable<MemberCardConfig> cards, IEnumerable<MemberCardConfigSNS> templates, string environmentType,
        Func<GetAppAuthListRequest, Task<ResponseModel<List<AppAuthDTO>>>> query = null,
        Func<AliRequest, Task<ResponseModel<string>>> applyUrl = null)
    {
        if (mallId <= 0 || (version != 30 && version != 31))
            throw new ArgumentOutOfRangeException(nameof(version), "商场或模板版本无效");

        var model = new AliPayOpenCardParametersModel { CardVersion = version };
        var templateId = ResolveTemplate(mallId, version, cards, templates, model.Errors);
        var auth = await LoadAuthorizationAsync(mallId, query, model.Errors);
        var mobileBaseUrl = environmentType == "2" ? "https://m.mallcoo.cn" : "https://m-t.mallcoo.cn";
        var h5Url = $"{mobileBaseUrl}/a/passport/{mallId}/ALi/UnionMemberUser";
        var memberPayCallbackUrl = $"{mobileBaseUrl}/api/user/Alipay/OpenCardFromAli";
        var memberPayOutString = $"{mallId}$10004$支付宝会员卡$27";
        var nativeUrl = await LoadNativeUrlAsync(mallId, version, templateId, auth?.AuthAppId, h5Url, $"{mallId}$5$$21", applyUrl);
        model.Parameters = new()
        {
            Parameter("h5", "H5领卡地址", h5Url),
            Parameter("native", "积分补录入会链接", nativeUrl, true),
            Parameter("pid", "会员卡pid", auth?.AuthPID),
            Parameter("appId", "会员卡应用id", auth?.AuthAppId),
            Parameter("isvAppId", "isv应用id", auth?.ISVAppID),
            Parameter("outString", "OutString（NFC设备会员付）", memberPayOutString),
            Parameter("callback", "Callback地址（会员付）", memberPayCallbackUrl),
            Parameter("mallId", "支付宝商圈ID", auth == null || string.IsNullOrWhiteSpace(AlipayMallId(auth, mallId))
                ? null : AlipayMallId(auth, mallId))
        };
        return model;
    }

    private static async Task<string> LoadNativeUrlAsync(long mallId, int version, string templateId, string appId,
        string callbackUrl, string outString, Func<AliRequest, Task<ResponseModel<string>>> applyUrl)
    {
        if (string.IsNullOrWhiteSpace(templateId) || string.IsNullOrWhiteSpace(appId)) return null;
        try
        {
            var request = new AliRequest
            {
                MallID = mallId,
                PlatForm = PlatForm.Ali,
                AppId = appId,
                BizContent = JsonConvert.SerializeObject(new { template_id = templateId, callback = callbackUrl, out_string = outString })
            };
            var response = applyUrl == null
                ? await Mc.OPService.Client.APIClient.GetInstance.CardActivateurlApplyAsync(request)
                : await applyUrl(request);
            if (response?.Code == Mc.OPService.Code.CodeEnum.Success && !string.IsNullOrWhiteSpace(response.Data))
            {
                var url = HttpUtility.UrlDecode(response.Data);
                if (!string.IsNullOrWhiteSpace(url)) return url;
            }
            NLog.LogManager.GetCurrentClassLogger().Warn("支付宝积分补录入会链接获取失败，MallID={0}，CardVersion={1}，Code={2}",
                mallId, version, response?.Code);
        }
        catch (Exception ex)
        {
            NLog.LogManager.GetCurrentClassLogger().Error(ex, "支付宝积分补录入会链接获取失败，MallID={0}，CardVersion={1}", mallId, version);
        }
        return null;
    }

    private static string ResolveTemplate(long mallId, int version, IEnumerable<MemberCardConfig> cards,
        IEnumerable<MemberCardConfigSNS> templates, List<string> errors)
    {
        long gradeId = 0;
        if (version == 30)
        {
            var defaults = cards?.Where(c => c.MallID == mallId && c.Status == Mc.Mall.Enum.Status.Normal && c.IsDefault)
                .Take(2).ToList() ?? new();
            if (defaults.Count != 1)
            {
                errors.Add(defaults.Count == 0 ? "未配置正常的默认会员等级，无法获取 3.0 积分补录入会链接。"
                    : "存在多个默认会员等级，请核对后重新获取。");
                return null;
            }
            gradeId = defaults[0].ID;
        }
        var matches = templates?.Where(t => t.MallID == mallId && t.SNSType == SNSType.AliPay && !t.IsDeleted
            && t.MemberCardConfigID == gradeId && (version == 31 ? t.CardVersion == 31 : t.CardVersion != 31))
            .Take(2).ToList() ?? new();
        if (matches.Count != 1 || string.IsNullOrWhiteSpace(matches[0].RefID))
        {
            var name = version == 31 ? "3.1 项目模板" : "3.0 默认等级模板";
            errors.Add(matches.Count > 1 ? name + "关联不唯一，请核对后重新获取。" : name + " ID 未配置，无法获取积分补录入会链接。");
            return null;
        }
        return matches[0].RefID;
    }

    private static async Task<AppAuthDTO> LoadAuthorizationAsync(long mallId,
        Func<GetAppAuthListRequest, Task<ResponseModel<List<AppAuthDTO>>>> query, List<string> errors)
    {
        ResponseModel<List<AppAuthDTO>> response;
        try
        {
            var request = new GetAppAuthListRequest
            {
                MallID = mallId,
                AppTypes = new() { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard },
                Status = (int)Status.Normal
            };
            response = query == null ? await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(request) : await query(request);
        }
        catch (Exception ex)
        {
            NLog.LogManager.GetCurrentClassLogger().Error(ex, "支付宝配置参数授权查询失败，MallID={0}", mallId);
            errors.Add("会员卡授权信息查询失败，请重新获取。");
            return null;
        }
        if (response?.Code != Mc.OPService.Code.CodeEnum.Success || response.Data == null)
        {
            errors.Add("会员卡授权信息查询失败，请重新获取。");
            return null;
        }
        var apps = response.Data.Where(a => a != null && a.Status == Status.Normal && a.Actived
            && !string.IsNullOrWhiteSpace(a.AuthAppId)).ToList();
        var candidates = apps.Where(a => HasType(a, AliAppBizType.MallGroupMemberCard)
            && a.MallInfos?.Any(m => m != null && m.MallID == mallId) == true).ToList();
        if (candidates.Count == 0)
            candidates = apps.Where(a => !HasType(a, AliAppBizType.MallGroupMemberCard) && HasType(a, AliAppBizType.MemberCard)
                && (a.MallID == mallId || a.MallInfos?.Any(m => m != null && m.MallID == mallId) == true)).ToList();
        if (candidates.Count == 0)
        {
            errors.Add("未找到本商场正常且已激活的会员卡授权，请先完成授权配置。");
            return null;
        }
        if (candidates.Select(a => new { a.AuthAppId, a.ISVAppID, a.AuthPID, MallID = AlipayMallId(a, mallId) }).Distinct().Count() != 1
            || candidates.Any(a => a.MallInfos?.Where(m => m != null && m.MallID == mallId)
                .Select(m => m.AlipayMallID).Distinct().Count() > 1))
        {
            errors.Add("会员卡授权信息存在冲突，请核对商户、服务商及当前商场的商圈 ID 后重新获取。");
            return null;
        }
        var auth = candidates[0];
        if (string.IsNullOrWhiteSpace(auth.AuthPID)) errors.Add("所选会员卡授权缺少会员卡 pid。");
        if (string.IsNullOrWhiteSpace(auth.ISVAppID)) errors.Add("所选会员卡授权缺少 isv 应用 id。");
        if (string.IsNullOrWhiteSpace(AlipayMallId(auth, mallId))) errors.Add("所选会员卡授权缺少当前商场的支付宝商圈 ID。");
        return auth;
    }

    private static string AlipayMallId(AppAuthDTO app, long mallId)
    {
        var id = app.MallInfos?.FirstOrDefault(m => m != null && m.MallID == mallId)?.AlipayMallID;
        return !string.IsNullOrWhiteSpace(id) ? id
            : !HasType(app, AliAppBizType.MallGroupMemberCard) && app.MallID == mallId ? app.TMallID : null;
    }

    private static bool HasType(AppAuthDTO app, AliAppBizType type) =>
        app.AppTypes?.Count > 0 ? app.AppTypes.Contains(type) : app.AppType == type;

    private static AliPayOpenCardParameterModel Parameter(string key, string name, string value, bool refresh = false) =>
        new() { Key = key, Name = name, Value = value, CanRefresh = refresh };
}
