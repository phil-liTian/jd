using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.LocalCRM;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User;
using Mc.OpenPlatform.ClientApp.WebApi.Area;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Common;
using Mc.OpenPlatform.Enum;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V2
{
    [Route("User/AdvancedInfo/v2")]
    public class AdvancedInfoV2Controller : BaseController
    {
        /// <summary>
        /// 会员注册事件
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddMallCard")]
        public async Task<APIResponse> AddMallCard([FromBody] AddMallCardParam param)
        {
            var result = new APIResponse();

            try
            {
                if (string.IsNullOrEmpty(param.Mobile) && string.IsNullOrEmpty(param.RefID))
                {
                    return ResponseBuilder.Create(ClientCode.ParamsError);
                }

                var basicInfo = GetBasicInfo();
                if (basicInfo == null)
                {
                    return ResponseBuilder.Create(ClientCode.BasicInfoIsNull);
                }
                int? hjProject=null;
                try
                {
                    hjProject = param.HjProject;
                }
                catch (Exception)
                {
                }

                var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.AddMallCardMQAsync(new ClientUser.Service.ContractModel.LocalCRM.AddMallCardMQRequest
                {
                    RefID = param.RefID,
                    MallID = basicInfo.MallID,
                    Mobile = param.Mobile,
                    Code = param.Code,
                    CardNo = param.CardNo,
                    CardLevel = param.CardLevel,
                    CardTitle = HttpUtility.UrlDecode(param.CardTitle, Encoding.UTF8),
                    CreateTime = param.CreateTime,
                    DataSource = param.DataSource.HasValue ? param.DataSource.Value : Mc.Mall.Enum.DataSource.Web,
                    Bonus = param.Bonus,
                    HjProject= hjProject,
                    UserInfo = param.UserInfo == null ? null : new ClientUser.Service.ContractModel.LocalCRM.UserInfoModel()
                    {
                        UserName = HttpUtility.UrlDecode(param.UserInfo.UserName),
                        Gender = param.UserInfo.Gender,
                        Age = param.UserInfo.Age,
                        Birthday = param.UserInfo.Birthday,
                        Email = param.UserInfo.Email,
                        Education = param.UserInfo.Education,
                        Marital = param.UserInfo.Marital,
                        HasChildren = param.UserInfo.HasChildren,
                        ProvincialAreas = HttpUtility.UrlDecode(param.UserInfo.ProvincialAreas),
                        Address = HttpUtility.UrlDecode(param.UserInfo.Address),
                        Business = HttpUtility.UrlDecode(param.UserInfo.Business),
                        Income = param.UserInfo.Income,
                        Conveyance = param.UserInfo.Conveyance,
                        Wechat = HttpUtility.UrlDecode(param.UserInfo.Wechat),
                        Reference = HttpUtility.UrlDecode(param.UserInfo.Reference),
                        InviteCode = HttpUtility.UrlDecode(param.UserInfo.InviteCode),
                        HobbyList = param.UserInfo.HobbyList,
                        ThirdCardNo = HttpUtility.UrlDecode(param.UserInfo.ThirdCardNo),
                        IsPostal = param.UserInfo.IsPostal,
                        CarNO = HttpUtility.UrlDecode(param.UserInfo.CarNO),
                        IDNum = param.UserInfo.IDNum,
                        CredentialsType = param.UserInfo.CredentialsType,
                        Credentials = HttpUtility.UrlDecode(param.UserInfo.Credentials),
                        ChildrenBirthday1 = param.UserInfo.ChildrenBirthday1,
                        ChildrenBirthday2 = param.UserInfo.ChildrenBirthday2,
                        ChildrenBirthday3 = param.UserInfo.ChildrenBirthday3,
                        ChildrenCount = param.UserInfo.ChildrenCount,
                        FocusInfoList = param.UserInfo.FocusInfoList,
                        AcceptInfoTypeList = param.UserInfo.AcceptInfoTypeList,
                        ShoppingInterestList = param.UserInfo.ShoppingInterestList,
                        ActiveInterestList = param.UserInfo.ActiveInterestList,
                        Remark1 = HttpUtility.UrlDecode(param.UserInfo.Remark1),
                        Remark2 = HttpUtility.UrlDecode(param.UserInfo.Remark2),
                        Remark3 = HttpUtility.UrlDecode(param.UserInfo.Remark3),
                        Remark4 = HttpUtility.UrlDecode(param.UserInfo.Remark4),
                        Remark5 = HttpUtility.UrlDecode(param.UserInfo.Remark5),
                        Remark6 = HttpUtility.UrlDecode(param.UserInfo.Remark6),
                        Remark7 = HttpUtility.UrlDecode(param.UserInfo.Remark7),
                        Remark8 = HttpUtility.UrlDecode(param.UserInfo.Remark8),
                        Remark9 = HttpUtility.UrlDecode(param.UserInfo.Remark9),
                        Remark10 = HttpUtility.UrlDecode(param.UserInfo.Remark10),
                        Remark11 = HttpUtility.UrlDecode(param.UserInfo.Remark11),
                        Remark12 = HttpUtility.UrlDecode(param.UserInfo.Remark12),
                        Remark13 = HttpUtility.UrlDecode(param.UserInfo.Remark13),
                        Remark14 = HttpUtility.UrlDecode(param.UserInfo.Remark14),
                        Remark15 = HttpUtility.UrlDecode(param.UserInfo.Remark15),
                        Remark16 = HttpUtility.UrlDecode(param.UserInfo.Remark16),
                        Remark17 = HttpUtility.UrlDecode(param.UserInfo.Remark17),
                        Remark18 = HttpUtility.UrlDecode(param.UserInfo.Remark18),
                        Remark19 = HttpUtility.UrlDecode(param.UserInfo.Remark19),
                        Remark20 = HttpUtility.UrlDecode(param.UserInfo.Remark20)
                    }
                });

                if (response.Code != (int)ClientCode.Success)
                {
                    result.Code = response.Code;
                    result.Message = response.Message;
                    return result;
                }

                return ResponseBuilder.Create(ClientCode.Success);
            }
            catch (Exception)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
        }
    }
}
