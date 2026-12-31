using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;


namespace Mc.ClientUser.Service.HostWeb.Areas.MeiTuan.Controllers;

/// <summary>
/// 抖音来客会员卡通知
/// </summary>
public class DouyinNotifyController : Controller
{
    [HttpPost]
    public async Task<ResponseModel<DouyinMemberCardCreateModel>> CreateMemberAsync([FromBody] DouyinMemberCardCreateRequest request)
    {
        return await DouyinMemberCardService.OpenMemberCardAsync(request);
    }

    [HttpPost]
    public async Task<ResponseModel> UnBindAsync([FromBody] DouyinLeaveMembershipRequest request)
    {
        return await DouyinMemberCardService.UnBindAsync(request);
    }
}