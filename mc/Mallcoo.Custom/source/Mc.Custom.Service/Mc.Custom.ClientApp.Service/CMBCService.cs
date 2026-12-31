using Mc.Custom.ClientApp.Repository.CMBC;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.CMBC;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class CMBCService
    {
        public static CMBCSignRewardBonusRepo cmbcSignRewardBonusRepo => RepositoryContainer.Resolve<CMBCSignRewardBonusRepo>();
        public async static Task<CMBCSignSuccessResponse> SignRewardBonus(CMBCSignSuccessRequest request)
        {
            if (request.MallID == 0 || request.UID == 0)
            {
                return new CMBCSignSuccessResponse { Code = 0, Message = "参数错误" };
            }
            var exConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = request.MallID,
                ConfigKey = "CMBCSign_RewardBonus"
            });
            if (exConfig.Code != 1)
            {
                return new CMBCSignSuccessResponse { Code = 1, Message = "未配置奖励" };
            }
            double bonus = 0;
            double.TryParse(exConfig.Data.ConfigValue, out bonus);
            if (bonus > 0)
            {
                var isReward = await cmbcSignRewardBonusRepo.CountAsync(o => o.MallID == request.MallID && o.UID == request.UID) > 0;
                if (isReward == false)
                {
                    var result = await ClientUser.Service.Client.APIClient.GetInstance.ModifyVipBonusAsync(new ClientUser.Service.ContractModel.BonusPostRequest()
                    {
                        MallID = request.MallID,
                        UserID = request.UID,
                        //业务唯一单号
                        RefID = $"CMBCSign{request.MallID}{request.UID}",
                        BonusTime = DateTime.Now,
                        BonusAction = ClientUser.Enum.BonusAction.Others,
                        Bonus = bonus,
                        Reason = string.Format("招行联名注册送{0}积分", bonus)
                    });
                    if (result.Code == 1)
                    {
                        await cmbcSignRewardBonusRepo.InsertAsync(new Entity.CMBC.CMBCSignRewardBonus()
                        {
                            MallID = request.MallID,
                            UID = request.UID,
                            Bonus = bonus,
                            CreateTime = DateTime.Now
                        });
                        return new CMBCSignSuccessResponse { Code = 1 };
                    }
                    else
                    {
                        if (result.Code == (int)Mall.Code.CodeEnum.RepeatSubmit)
                        {
                            return new CMBCSignSuccessResponse { Code = 1, Message = "已发放奖励" };
                        }
                        return new CMBCSignSuccessResponse { Code = result.Code, Message = result.Message };
                    }
                }
                return new CMBCSignSuccessResponse { Code = 1, Message = "已发放奖励" };
            }
            else
            {
                return new CMBCSignSuccessResponse { Code = -1, Message = "奖励配置错误" };
            }
        }

        public async static Task<ResponseModel<int>> CheckSign(CMBCSignRequest request)
        {
            if (request.MallID == 0 || request.UID == 0)
            {
                return new ResponseModel<int> { Code = 0, Message = "参数错误" };
            }
            var isSign = await PayCenter.Client.PayService.Instance.CmbCheckSignAsync(new PayCenter.Protocol.CmbCheckSignRequest()
            {
                MallID = request.MallID,
                UserID = request.UID
            });
            if (isSign.Code == 1)
            {
                if (isSign.Data.HasSign == true)
                {
                    return new ResponseModel<int> { Data = 1 };
                }
                else
                {
                    return new ResponseModel<int> { Data = 2 };

                }
            }
            return new ResponseModel<int> { Code = -1, Message = isSign.Message };
        }

        public async static Task<CMBCSignResponse> GetSignData(CMBCSignRequest request)
        {
            if (request.MallID == 0 || request.UID == 0)
            {
                return new CMBCSignResponse { Code = 0, Message = "参数错误" };
            }
            var signResult = await PayCenter.Client.PayService.Instance.CmbUserSignAsync(new PayCenter.Protocol.UserSignRequest()
            {
                MallID = request.MallID,
                UserId = request.UID,
                ReturnUrl = request.ReturnUrl
            });
            if (signResult.Data != null)
            {
                return new CMBCSignResponse { Code = signResult.Code, Data = signResult.Data.SubmitHtml, Message = signResult.Message };
            }
            else
            {
                return new CMBCSignResponse { Code = signResult.Code, Message = signResult.Message };
            }
        }
    }
}
