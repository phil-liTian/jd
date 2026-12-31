using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ApiCModel = Mc.ClientUser.API.ContractModel;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    public partial class UserController
    {

        [HttpPost]
        [CheckUserToken]
        [Route("/TD/User/OpenOrBindCard")]
        public async Task<ApiCModel.OpenOrBindPostResponse> OpenOrBindCard_TD(ApiCModel.MallCardPostRequest request)
        {
            ApiCModel.OpenOrBindPostResponse result = new ApiCModel.OpenOrBindPostResponse();
            result.Data = new ContractModel.OpenOrBindCardCModel();

            var businessSourceID = 0;
            int.TryParse(request.BusinessSourceID.ToString(), out businessSourceID);
            request.BusinessSourceID = businessSourceID;

            #region XSS处理
            request.OauthID = Mc.Web.Util.XSSHelper.XSSFilter(request.OauthID);
            request.BusinessSourceData = Mc.Web.Util.XSSHelper.XSSFilter(request.BusinessSourceData);

            try
            {
                request.mcSetting = Mc.Web.Util.XSSHelper.XSSFilter(request.mcSetting);

                //获取会员卡信息
                UserGetRequest reqUser = new UserGetRequest()
                {
                    MallID = request.MallID,
                    UID = UID
                };
                //var resUser = Service.Client.APIClient.GetInstance.GetUser(reqUser);
                var mcCM = JsonConvert.DeserializeObject<ApiCModel.MallCardCModelV2>(request.mcSetting);
                //if (resUser != null && resUser.Code == CodeEnum.Success.GetValue() && resUser.Data != null && mcCM != null)
                //{

                //    var user = resUser.Data;
                //    mcCM.UserName = user.UserName;
                //    mcCM.Gender = user.Gender_New;
                //    mcCM.Age = user.Age_New;
                //    mcCM.Birthday = user.Birthday;
                //    mcCM.IDNum = user.IDNum;
                //    mcCM.Email = user.Email;
                //    mcCM.Education = user.Education;
                //    mcCM.Marital = user.Marital;
                //    mcCM.HasChildren = user.HasChildren;
                //    mcCM.ChildrenCount = user.ChildrenCount_New;
                //    mcCM.
                //}

                //if (mcCM == null)
                //{
                //    return result;
                //}
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            //验证短信验证码
            if (!string.IsNullOrWhiteSpace(request.VCode))
            {
                VerSMSCodeRequest reqSMSCode = new VerSMSCodeRequest()
                {
                    MallID = request.MallID,
                    Mobile = request.Mobile,
                    SMSType = SMSType.Register,
                    VCode = request.VCode
                };
                var resCC = await _CheckCode(reqSMSCode);
                if (resCC.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resCC.Code;
                    result.Message = resCC.Message;
                    return result;
                }
            }

            request.UID = UID;
            var resMC = await _ModifyMallCard(request, false,true);
            if (resMC.Code != CodeEnum.Success.GetValue())
            {
                result.Code = resMC.Code;
                result.Message = resMC.Message;
                return result;
            }
            result.Data.UID = resMC.Data.UID;
            result.Data.Token = resMC.Data.Token;
            result.Data.ProjectType = resMC.Data.ProjectType;

            //注册成功后返回的积分
            GetGainByBonusActionRquest reqBonus = new GetGainByBonusActionRquest()
            {
                MallID = request.MallID,
                BonusAction = BonusAction.NewUser
            };
            var resBonus = await ClientUser.Service.Client.APIClient.GetInstance.GetGainByBonusActionAsync(reqBonus);
            if (resBonus.Code != CodeEnum.Success.GetValue() && resBonus.Code != 1002)
            {
                result.Code = resBonus.Code;
                result.Message = resBonus.Message;
                return result;
            }
            result.Data.Bonus = resBonus.Data;

            return result;
        }

    }
}