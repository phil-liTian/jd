using Mallcoo.PMS.Client;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.WebSite.Filters;
using Mc.ClientUser.MP.WebSite.Util;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace Mc.ClientUser.MP.WebSite.Controllers;

public partial class AliPayController
{
    [HttpPost]
    [CheckLogin]
    [CheckPermission(PermissionList.AliPayMemberCardConfig)]
    public async Task<IActionResult> AliPayOpenCardParametersView(long mallId, int cardVersion)
    {
        if (!ModelState.IsValid || mallId <= 0 || (cardVersion != 30 && cardVersion != 31))
            return Json(new { success = false, err = "商场或模板版本无效" });
        if (!CheckLoginUtil.CheckCurrentUserHasMallPermission(mallId, Identity.CMSUser))
            return Json(new { success = false, err = "没有权限" });
        try
        {
            var cards = cardVersion == 30
                ? await memberCardConfigRepo.GetCollection(ReadPreference.Primary)
                    .Find(c => c.MallID == mallId && c.Status == Status.Normal && c.IsDefault).Limit(2).ToListAsync()
                : new List<MemberCardConfig>();
            var templates = cardVersion == 31 || cards.Count == 1
                ? await memberCardConfigSNSRepo.GetCollection(ReadPreference.Primary)
                    .Find(AliPayOpenCardParametersBuilder.TemplateFilter(mallId, cardVersion, cards.FirstOrDefault()?.ID ?? 0))
                    .Limit(2).ToListAsync()
                : new List<MemberCardConfigSNS>();
            var model = await AliPayOpenCardParametersBuilder.BuildAsync(mallId, cardVersion, cards, templates, WebConfig.EnvironmentType);
            return PartialView("_AliPayOpenCardParametersTable", model);
        }
        catch (Exception ex)
        {
            NLog.LogManager.GetCurrentClassLogger().Error(ex, "支付宝配置参数获取失败，MallID={0}，CardVersion={1}", mallId, cardVersion);
            return Json(new { success = false, err = "配置参数获取失败，请稍后重新获取" });
        }
    }
}
