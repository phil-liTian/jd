using Mc.ClientUser.Entity.MemberCard;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.Service.HostWeb.Areas.MeiTuan.Controllers;

/// <summary>
/// 美团点评会员卡
/// </summary>
public class MeiTuanMemberCardController : Controller
{
    [HttpPost]
    public async Task<ResponseModel<MeiTuanMemberCardConfig>> GetConfigAsync([FromBody]MeiTuanMemberCardConfigRequest request)
    {
        return await MeiTuanMemberCardService.GetConfigAsync(request);
    }
    
}