using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.MeiTuan.Controllers;

/// <summary>
/// 美团点评会员卡通知
/// </summary>
public class MeiTuanNotifyController : Controller
{
    [HttpPost]
    public async Task<ResponseModel<MeiTuanMemberCardCreateModel>> CreateMemberAsync([FromBody]MeiTuanMemberCardCreateRequest request)
    {
        return await MeiTuanMemberCardService.OpenMemberCardAsync(request);
    }

    [HttpPost]
    public async Task<ResponseModel<MeiTuanMemberPointAuthModel>> MemberPointAuthAsync([FromBody] MeiTuanMemberPointAuthRequest request)
    {
        return await MeiTuanMemberCardService.PointAuthAsync(request);
    }

    [HttpPost]
    public async Task<ResponseModel> CancelMemberAsync([FromBody] MeiTuanMemberCardCancelRequest request)
    {
        return await MeiTuanMemberCardService.CancelMemberAsync(request);
    }
}