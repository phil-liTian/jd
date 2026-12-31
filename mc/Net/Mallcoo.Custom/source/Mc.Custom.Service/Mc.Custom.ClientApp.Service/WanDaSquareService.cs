using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WanDaSquares;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class WanDaSquareService:BaseBusiness
    {
        public static async Task<ResponseModel<WanDaSquaresAuthorizationToPayPointsResponse>> QueryMemberInfoAndAuthorizationToPayPoints(WanDaSquaresAuthorizationToPayPointsRequest request)
        {
            ResponseModel<WanDaSquaresAuthorizationToPayPointsResponse> response = new ResponseModel<WanDaSquaresAuthorizationToPayPointsResponse>();
            try
            {
                WanDaSquaresAuthorizationToPayPointsResponse authorizationToPayPoints = new WanDaSquaresAuthorizationToPayPointsResponse()
                {
                    AliAuth = false,
                    WeiXinAuth = true
                };
                var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest
                {
                    MallID = request.Mallid,
                    UserID = request.UID
                });
                if (cardRes.Code != 1 || cardRes.Data == null)
                {
                    response.Code = cardRes.Code;
                    response.Message = cardRes.Message;
                    return response;
                }
                var snsRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardSNSAsync(new ClientUser.Service.ContractModel.GetMallCardSNSRequest
                {
                    MallID = request.Mallid,
                    UserID = request.UID,
                    SNSType = Mall.Enum.SNSType.AliPay
                });

                if (snsRes.Code == 1 && snsRes.Data != null)
                {
                    if (snsRes.Data.SNSType == Mall.Enum.SNSType.AliPay)
                    {
                        authorizationToPayPoints.AliAuth = true;
                    }
                }
  

                var getConsumeList =await Mc.Consume.Service.Client.APIClient.GetInstance.GetConsumeListAsync(new Consume.Service.ContractModel.GetConsumeListRequest()
                {
                    MallID = request.Mallid,
                    ConsBonusOrigin = ClientUser.Enum.ConsBonusOrigin.WeiXinMall,
                    UserID = request.UID
                });
                if (getConsumeList.Code != 1 || getConsumeList.Data == null || getConsumeList.Data.consumeHistoryList == null || !getConsumeList.Data.consumeHistoryList.Any())
                {
                    authorizationToPayPoints.WeiXinAuth = false;
                }
                else
                {
                    authorizationToPayPoints.WeiXinAuth = true;
                }
                response.Data = authorizationToPayPoints;
                return response;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Code = 0;
                return response;
            }
        }
    }
}
