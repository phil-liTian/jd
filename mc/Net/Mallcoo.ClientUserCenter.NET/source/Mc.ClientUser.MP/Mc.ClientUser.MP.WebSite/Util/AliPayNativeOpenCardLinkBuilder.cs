using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.AliPay;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Models;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;

namespace Mc.ClientUser.MP.WebSite.Util;

public static class AliPayNativeOpenCardLinkBuilder
{
    public static async Task<AliPayNativeOpenCardLinkModel> BuildAsync(long mallId, AliPayCRMConfig config,
        IEnumerable<MemberCardConfig> cards, IEnumerable<MemberCardConfigSNS> templates, string projectTemplateId,
        Func<GetAppAuthListRequest, Task<ResponseModel<List<AppAuthDTO>>>> query = null)
    {
        var model = new AliPayNativeOpenCardLinkModel
        {
            CardVersion = AliPayCardRules.ResolveCardVersion(config != null, config?.CardVersion ?? 0)
        };
        if (mallId <= 0)
        {
            model.Error = "商场信息无效，请重新进入开卡配置页面。";
            return model;
        }
        if (model.CardVersion == (int)AliPayCardVersion.V3_0)
        {
            var card = cards?.FirstOrDefault(c => c.MallID == mallId && c.IsDefault);
            if (card == null)
            {
                model.Error = "未配置默认会员卡等级，请先在会员等级配置中设置默认等级。";
                return model;
            }
            model.TemplateName = $"3.0 默认等级：{card.Title}";
            model.TemplateID = templates?.FirstOrDefault(t => t.MemberCardConfigID == card.ID)?.RefID;
            if (string.IsNullOrWhiteSpace(model.TemplateID))
                model.Error = "默认等级卡模板 ID 未配置，请先补齐默认等级的支付宝卡模板。";
        }
        else if (model.CardVersion == (int)AliPayCardVersion.V3_1)
        {
            model.TemplateName = "3.1 项目模板";
            model.TemplateID = projectTemplateId;
            if (string.IsNullOrWhiteSpace(model.TemplateID))
                model.Error = "3.1 项目模板 ID 未配置，请先在卡详情配置中完成模板配置。";
        }
        else
            model.Error = "当前卡模板版本无法识别，请联系研发检查配置。";
        if (model.Error != null) return model;

        ResponseModel<List<AppAuthDTO>> response;
        try
        {
            var request = new GetAppAuthListRequest
            {
                MallID = mallId,
                AppTypes = new() { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard },
                Status = (int)Status.Normal
            };
            response = query == null
                ? await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(request)
                : await query(request);
        }
        catch (Exception ex)
        {
            NLog.LogManager.GetCurrentClassLogger().Error(ex, "支付宝原生开卡地址授权查询失败，MallID={0}", mallId);
            model.Error = "会员卡授权信息查询失败，请刷新页面重试。";
            return model;
        }
        if (response == null || response.Code != Mc.OPService.Code.CodeEnum.Success || response.Data == null)
        {
            model.Error = "会员卡授权信息查询失败，请刷新页面重试。";
            return model;
        }
        var apps = response.Data.Where(a => a != null && a.Status == Status.Normal
            && a.Actived && !string.IsNullOrWhiteSpace(a.AuthAppId)).ToList();
        var app = apps.FirstOrDefault(a => HasType(a, AliAppBizType.MemberCard))
            ?? apps.FirstOrDefault(a => HasType(a, AliAppBizType.MallGroupMemberCard));
        if (app == null)
        {
            model.Error = "未找到正常且已激活的会员卡授权，请先完成支付宝会员卡应用授权。";
            return model;
        }
        model.AppID = app.AuthAppId;
        model.ISVAppID = app.ISVAppID;
        if (string.IsNullOrWhiteSpace(model.ISVAppID))
        {
            model.Error = "会员卡授权缺少服务商 AppID，请联系实施人员补齐授权信息。";
            return model;
        }
        var parameters = new Dictionary<string, string>
        {
            ["app_id"] = model.AppID,
            ["template_id"] = model.TemplateID,
            ["webview_options"] = "canPullDown=NO&transparentTitle=auto",
            ["out_string"] = string.Empty,
            ["isv_app_id"] = model.ISVAppID,
            ["callback"] = "https://m.mallcoo.cn/api/user/Alipay/OpenCardFromAli"
        };
        foreach (var address in model.Addresses)
        {
            parameters["out_string"] = $"{mallId}$10004$支付宝会员卡${address.DataSource}";
            address.Url = "https://memberprod.alipay.com/account/openform/activecard.htm?"
                + string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
        }
        return model;
    }

    private static bool HasType(AppAuthDTO app, AliAppBizType type) =>
        app.AppTypes?.Count > 0 ? app.AppTypes.Contains(type) : app.AppType == type;
}
