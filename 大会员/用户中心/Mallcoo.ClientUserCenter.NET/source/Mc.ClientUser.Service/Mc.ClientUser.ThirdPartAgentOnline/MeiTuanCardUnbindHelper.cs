using System;
using System.Threading.Tasks;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;

namespace Mc.ClientUser.ThirdPartAgentOnline;

/// <summary>
/// 美团/点评注销解绑共享实现（仅当前 Mall，软删关系与授权 His）。
/// 以 UserSNSInfo 为准：无正常绑定（记录不存在或 UserID 无效）视为已解绑，幂等成功返回，不按 OpenID 兜底查询。
/// </summary>
internal static class MeiTuanCardUnbindHelper
{
    private static readonly Logger Logger = LogManager.GetCurrentClassLogger();

    private static readonly UserSNSInfoRepo userSnsInfoRepo = RepositoryContainer.Resolve<UserSNSInfoRepo>();
    private static readonly MallCardSNSRepo mallCardSnsRepo = RepositoryContainer.Resolve<MallCardSNSRepo>();
    private static readonly MallCardDistributeRecordRepo mallCardDistributeRecordRepo = RepositoryContainer.Resolve<MallCardDistributeRecordRepo>();
    private static readonly MeiTuanMemberPointAuthHisRepo meiTuanMemberPointAuthHisRepo = RepositoryContainer.Resolve<MeiTuanMemberPointAuthHisRepo>();

    public static async Task<ResponseModel> DeleteUserCardAsync(DeleteUserCardRequest request, SNSType snsType)
    {
        var res = new ResponseModel();
        if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.AlipayUID))
        {
            res.Code = CodeEnum.ParamsError.GetValue();
            res.Message = "请求参数异常";
            return res;
        }

        var curTime = DateTime.Now;
        var opUserId = request.AlipayUID;
        var mallId = request.MallID;

        var userSnsInfo = await userSnsInfoRepo.GetAsync(opUserId, snsType, mallId);
        if (userSnsInfo == null || userSnsInfo.UserID <= 0)
        {
            Logger.Info($"美团点评注销解绑无绑定，幂等返回 MallID={mallId}, OpUserId={opUserId}, SNSType={(int)snsType}");
            return res;
        }
        var userId = userSnsInfo.UserID;

        await userSnsInfoRepo.UpdateOneAsync(
            t => t.ID == userSnsInfo.ID,
            UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                .Set(t => t.LogicID, userSnsInfo.ID)
                .Set(t => t.UpdateTime, curTime));

        await mallCardSnsRepo.UpdateManyAsync(
            t => t.MallID == mallId && t.SNSType == snsType && t.Status == Status.Normal && t.UserID == userId,
            MallCardSNSRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, curTime));

        await mallCardDistributeRecordRepo.UpdateManyAsync(
            t => t.MallID == mallId && t.UserID == userId && t.SNSType == snsType && t.Status == Status.Normal,
            MallCardDistributeRecordRepo.Update.Set(t => t.Status, Status.Deleted).Set(t => t.UpdateTime, curTime));

        await meiTuanMemberPointAuthHisRepo.SoftDeleteNormalByUserAsync(mallId, userId, snsType, curTime);

        return res;
    }
}
