using Mc.ClientUser.Entity.MemberCard;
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


    [HttpPost]
    public async Task<ResponseModel> DouYinAuthNotify([FromBody] DouyinAuthRequest request)
    {
        return await DouyinMemberCardService.DouYinAuthNotify(request);
    }

    [HttpPost]
    public async Task<ResponseModel<DouyinMemberCardConfig>> GetDouyinConfig([FromBody] GetDouyinConfigRequest request)
    {
        return await DouyinMemberCardService.GetDouyinConfig(request);
    }

    /// <summary>
    /// 商家下商场无感积分能力状态变更通知
    /// </summary>
    /// <param name="request">抖音来客原始通知报文</param>
    /// <returns>处理结果，Code=1 表示通知已处理</returns>
    [HttpPost]
    public async Task<ResponseModel> MallPointsStatusNotify([FromBody] DouyinMallPointsStatusNotifyRequest request)
    {
        return await DouyinPointsNotifyService.MallPointsStatusNotifyAsync(request);
    }

    /// <summary>
    /// 商场内可积分门店范围变更通知
    /// </summary>
    /// <param name="request">抖音来客原始通知报文</param>
    /// <returns>处理结果，Code=1 表示通知已处理</returns>
    [HttpPost]
    public async Task<ResponseModel> MallScorableStoreNotify([FromBody] DouyinMallScorableStoreNotifyRequest request)
    {
        return await DouyinPointsNotifyService.MallScorableStoreNotifyAsync(request);
    }

    /// <summary>
    /// 用户自动积分授权状态变更通知
    /// </summary>
    /// <param name="request">抖音来客原始通知报文</param>
    /// <returns>处理结果，Code=1 表示通知已处理</returns>
    [HttpPost]
    public async Task<ResponseModel> PointsAuthNotify([FromBody] DouyinPointsAuthNotifyRequest request)
    {
        return await DouyinPointsNotifyService.PointsAuthNotifyAsync(request);
    }

   
}