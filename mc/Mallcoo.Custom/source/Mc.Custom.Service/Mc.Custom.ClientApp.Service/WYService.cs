using Mc.Custom.ClientApp.Repository.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MallCard;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class WYService
    {
        #region repo
        public static MallCardGradeChangeBlackListRepo mallcardGradeChangeBlackListRepo => RepositoryContainer.Resolve<MallCardGradeChangeBlackListRepo>();
        #endregion
        static string CDWHWY_WLCard = "CDWHWY_WLCard";
        public static async Task<MQOpenOrBindingMallCardResponse> CDWHWYOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request)
        {
            if (!string.IsNullOrWhiteSpace(request.Data.Address))
            {

                var updateResult = await WLCardUp(request.Data.MallID, request.Data.UID, request.Data.Mobile, request.Data.CardTypeID, request.Data.CardTitle);
                return new MQOpenOrBindingMallCardResponse() { Code = updateResult.Code, Message = updateResult.Message };
            }

            return new MQOpenOrBindingMallCardResponse() { Message = "无地址信息，忽略" };
        }

        public static async Task<MQNoResultResponse> CDWHWYPerfectUserInfo(MQPerfectUserInfoRequest request)
        {
            //获取用户信息
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest()
            {
                MallID = request.Data.MallID,
                UID = request.Data.UserID,
            });
            if (userRes.Code != 1)
            {
                return new MQNoResultResponse()
                {
                    Code = userRes.Code,
                    Message = userRes.Message,
                };
            }
            if (!string.IsNullOrWhiteSpace(userRes.Data.Address))
            {
                //获取会员信息
                var mallcardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = request.Data.MallID,
                    UserID = request.Data.UserID,
                });
                if (mallcardRes.Code != 1)
                {
                    return new MQNoResultResponse()
                    {
                        Code = mallcardRes.Code,
                        Message = mallcardRes.Message,
                    };
                }
                if (!mallcardRes.Data.CardTypeID.HasValue)
                {
                    return new MQNoResultResponse()
                    {
                        Code = 0,
                        Message = "当前无会员等级",
                    };
                }

                //升级
                var updateResult = await WLCardUp(request.Data.MallID, request.Data.UserID, userRes.Data.Mobile, mallcardRes.Data.CardTypeID.Value, mallcardRes.Data.CardTitle);

                return new MQNoResultResponse() { Code = updateResult.Code, Message = updateResult.Message };
            }
            return new MQNoResultResponse() { Message = "无地址信息，忽略" };
        }

        private static async Task<Raven.Rpc.IContractModel.ResponseModel<int>> WLCardUp(long mallId, long uid, string mobile, long cardTypeId, string cardTitle)
        {
            //升级卡
            //获取配置
            var configRes = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = mallId,
                ConfigKey = CDWHWY_WLCard,
            });
            if (configRes.Code != 1)
            {
                return new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 0, Message = "未配置该功能" };
            }
            var configDic = JsonConvert.DeserializeObject<Dictionary<long, long>>(configRes.Data.ConfigValue);
            if (!configDic.ContainsKey(cardTypeId))
            {
                return new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 0, Message = $"未配置该卡级：{cardTitle}" };
            }

            //黑名单
            if (await mallcardGradeChangeBlackListRepo.CheckIsBan(mallId, mobile))
            {
                return new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 2, Message = "已加入黑名单，跳过" };
            }

            var updateResult = await Mc.ClientUser.Service.Client.APIClient.GetInstance.UpdateMallCardAsync(new ClientUser.Service.ContractModel.UpdateMallCardRequest()
            {
                MallID = mallId,
                UID = uid,
                Mobile = mobile,
                UpdateDic = new Dictionary<string, string>()
                    {
                         { "MemberCardConfigID",configDic[cardTypeId].ToString()}
                    }
            });
            return updateResult;
        }
    }
}
