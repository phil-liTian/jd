using Mc.ClientUser.MP.WebSite.Models;
using Mc.OPService.ContractModel;
using Mc.OPService.ContractModel.Ali;
using Mc.OPService.Enum;

namespace Mc.ClientUser.MP.WebSite.Util;

public static class AliPayAppAuthQuery
{
    public static async Task<(AliPayAppAuthListModel Model, string Error)> LoadAsync(long mallId,
        Func<GetAppAuthListRequest, Task<ResponseModel<List<AppAuthDTO>>>> query = null)
    {
        if (mallId <= 0) throw new ArgumentOutOfRangeException(nameof(mallId));
        var request = new GetAppAuthListRequest
        {
            MallID = mallId,
            AppTypes = new() { AliAppBizType.MemberCard, AliAppBizType.MallGroupMemberCard },
            Status = null
        };
        var response = query == null
            ? await Mc.OPService.Client.APIClient.GetInstance.GetAppAuthListAsync(request)
            : await query(request);
        if (response == null || response.Code != Mc.OPService.Code.CodeEnum.Success || response.Data == null)
            return (null, "OP 授权信息查询失败，请刷新重试。");

        var authorizations = new List<AliPayAppAuthModel>();
        foreach (var app in response.Data.Where(a => a != null))
        {
            var types = app.AppTypes?.Count > 0 ? app.AppTypes : new List<AliAppBizType> { app.AppType };
            var names = new List<string>();
            if (types.Contains(AliAppBizType.MemberCard)) names.Add("会员卡");
            if (types.Contains(AliAppBizType.MallGroupMemberCard)) names.Add("集团会员卡");
            if (names.Count == 0) continue;
            authorizations.Add(new AliPayAppAuthModel
            {
                ID = app.ID,
                BusinessType = string.Join("、", names),
                AuthAppID = app.AuthAppId,
                ISVAppID = app.ISVAppID,
                StatusName = app.Status switch
                {
                    Status.Normal => "正常",
                    Status.Freezed => "已冻结",
                    Status.Deleted => "已删除",
                    _ => $"未知（{(int)app.Status}）"
                },
                Actived = app.Actived
            });
        }
        return (new AliPayAppAuthListModel
            { MallID = mallId, QueriedAt = DateTime.Now, Authorizations = authorizations }, null);
    }
}
