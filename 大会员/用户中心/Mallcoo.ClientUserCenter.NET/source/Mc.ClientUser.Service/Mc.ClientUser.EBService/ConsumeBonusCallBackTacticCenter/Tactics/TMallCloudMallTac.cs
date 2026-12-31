using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using MongoDB.Repository;
using System.Threading.Tasks;
using System.Data;
using System;

namespace Mc.ClientUser.EBService.Tactics
{
    internal class TMallCloudMallTac : ConsumeBonusCallBackTacticSuper
    {
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        public override async Task<ResponseModel> Handling(GetConsumeBonusResponse consBonusRes, Entity.Consumes.Consume consume, bool isover)
        {
            ResponseModel res = new ResponseModel();
            if (consBonusRes.Code == CodeEnum.Success.GetValue())
            {
                if (consBonusRes.Data == null || (consBonusRes.Data.BusinessCode != 11 && consBonusRes.Data.BusinessCode != 12))
                {

                    var usersnninfo =await userSNSInfoRepo.GetAsync(t => t.MallID == consBonusRes.Data.MallID && t.UserID == consBonusRes.Data.UserID && t.SNSEnum == Mall.Enum.SNSType.AliPay && t.Status==Mall.Enum.Status.Normal);
                    if (usersnninfo == null)
                    {
                        res.Code = -1;
                        res.Message = "tmall云mall积分通知失败:" + "无支付宝用户ID";
                        return res;
                    }
                    var resop = Mc.OPService.Client.APIClient.GetInstance.MallPointsNotify(new Mc.OPService.ContractModel.Ali.MallPointsNotifyRequest
                    {
                        MallID = consBonusRes.Data.MallID,
                        BizContent = "{" +
"\"buyer_id\":\""+ usersnninfo.OauthID+ "\"," +
"\"trade_no\":\""+ consBonusRes.Data.TradeSerialNo+ "\"," +
"\"earn_points\":true," +
"\"obtain_points\":"+ consBonusRes.Data.Bonus + "," +
"\"points_update_time\":\"" + consBonusRes.Data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss") + "\"," +
"\"no_points_remarks\":\""+ consBonusRes.Message+ "\"," +
"\"total_points\":"+consBonusRes.Data.CurBonus+
"}"
                    });
                    if (resop.Code != Mc.OPService.Code.CodeEnum.Success)
                    {
                        res.Code = -1;
                        res.Message = "tmall云mall积分通知失败:" + resop.Message;
                    }
                }
            }
            else
            {
                var usersnninfo = await userSNSInfoRepo.GetAsync(t => t.MallID == consBonusRes.Data.MallID && t.UserID == consume.UserID && t.SNSEnum == Mall.Enum.SNSType.AliPay && t.Status == Mall.Enum.Status.Normal);
                if (usersnninfo == null)
                {
                    res.Code = -1;
                    res.Message = "tmall云mall积分通知失败:" + "无支付宝用户ID";
                    return res;
                }
                var resop = Mc.OPService.Client.APIClient.GetInstance.MallPointsNotify(new Mc.OPService.ContractModel.Ali.MallPointsNotifyRequest
                {
                    MallID = consBonusRes.Data.MallID,
                    BizContent = "{" +
"\"buyer_id\":\"" + usersnninfo.OauthID + "\"," +
"\"trade_no\":\"" +consume.TradeSerialNo + "\"," +
"\"earn_points\":true," +
"\"obtain_points\":" +0 + "," +
"\"points_update_time\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\"," +
"\"no_points_remarks\":\"" + consBonusRes.Message + "\"," +
"\"total_points\":" + 0 +
"}"
                });
                if (resop.Code != Mc.OPService.Code.CodeEnum.Success)
                {
                    res.Code = -1;
                    res.Message = "tmall云mall积分通知失败:" + resop.Message;
                }
            }
            return res;
        }

        public override async Task<ResponseModel> PreHandling(Entity.Consumes.Consume consume)
        {
            ResponseModel res = new ResponseModel();
            return res;
        }
    }
}