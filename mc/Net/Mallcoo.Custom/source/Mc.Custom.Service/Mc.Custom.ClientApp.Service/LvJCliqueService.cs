using Mc.Custom.ClientApp.Service.ContractModel.LvJClique;
using Mc.MallCardHelper;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public static class LvJCliqueService
    {
        public async static Task<GetUserInfoResponse> GetUserInfo(GetUserInfoRequest request)
        {
            var result = new GetUserInfoResponse();
            var userInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.MallID,
                UID = request.UID
            });
            if (userInfoResult.Code != 1)
            {
                result.Code = 0;
                result.Message = userInfoResult.Message;
                return result;
            }
            result.Data = new ContractModel.LvJClique.UserInfoModel()
            {
                UserName = userInfoResult.Data.UserName
            };
            var cardInfoResult = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                UserID = request.UID,
                ISRealBonus = true,
            });
            if (cardInfoResult.Code != 1)
            {
                result.Code = 0;
                result.Message = cardInfoResult.Message;
            }
            if (cardInfoResult.Data != null)
            {
                result.Data.Bonus = cardInfoResult.Data.Bonus;
                result.Data.CardNo = cardInfoResult.Data.CardNo;
                result.Data.CardLevel = cardInfoResult.Data.CardLevel;
                result.Data.CardTitle = cardInfoResult.Data.CardTitle;
                result.Data.RefID = cardInfoResult.Data.RefID;
                result.Data.Mobile = cardInfoResult.Data.Mobile;
                result.Data.SyncState = cardInfoResult.Data.SyncState;
            }
            return result;
        }

        public async static Task<GetVipSalesTotalBonusResponse> GetVipSalesTotalBonus(GetVipSalesTotalBonusRequest request)
        {
            var result = new GetVipSalesTotalBonusResponse();
            var vipInfoResponse = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetVipSalesTotalBonus",
                Args = new List<string> { request.CardNO }
            })).ConfigureAwait(false);
            if (vipInfoResponse.Code != 1)
            {
                result.Code = 0;
                result.Message = vipInfoResponse.Message;
                return result;
            }
            var vipInfo = JsonConvert.DeserializeObject<VipSalesTotalBonusModel>(vipInfoResponse.Data);
            result.Data = vipInfo;
            return result;
        }
    }
}
