using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User.Param;
using Mc.OpenPlatform.ClientApp.Service.Common;
using Mc.OpenPlatform.ClientApp.Service.User;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.User.Controllers.V1
{
    /// <summary>
    /// 会员卡
    /// </summary>
    [Route("User/MallCard/v1")]
    public class MallCardController:BaseController
    {
        private OpenUserService openUserService = new OpenUserService();

        #region 手机号直接开通会员卡

        /// <summary>
        /// 会员卡-手机号直接开通会员卡
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Open/ByMobile")]
        public async Task<APIResponse<OpenUserModel>> OpenByMobile([FromBody]OpenByMobileParam param)
        {
            var result = new APIResponse<OpenUserModel>();

            if (param == null)
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);

            if (string.IsNullOrEmpty(param.Mobile))
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.BasicInfoIsNull);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new ClientUser.Service.ContractModel.CreateMallCardForOpenRequest
            {
                DataSource =param.DataSource.HasValue?param.DataSource.Value:Mc.Mall.Enum.DataSource.Web,
                MallID = basicInfo.MallID,
                Mobile = param.Mobile,
                BusinessSourceID = 1,
                BusinessSourceData = basicInfo.AppID
            });

            //根据UID和DevID获取OpenID返回,如果没有生成OpenUID,在返回
            var data = await openUserService.GetOpenUser(response.Data, basicInfo.ProjectID, basicInfo.DevID);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = (int)response.Code;
                result.Message = response.Message;
                result.Data = data;
                return result;
            }

            return ResponseBuilder.Create<OpenUserModel>(ClientCode.Success,data); 
        }


        /// <summary>
        /// 会员卡-根据手机号码和会员的类型来开卡
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Open/ByMallCardTypeID")]
        public async Task<APIResponse<OpenUserModel>> OpenByMallCardTypeID([FromBody] OpenByMallCardTypeIDParam param)
        {
            var result = new APIResponse<OpenUserModel>();

            if (param == null)
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);

            if (string.IsNullOrEmpty(param.Mobile))
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);

            if (!string.IsNullOrEmpty(param.UserInfo) && CommonService.ContainSpecialStr(param.UserInfo))
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.ParamsError);


            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<OpenUserModel>(ClientCode.BasicInfoIsNull);

            var response = await Mc.ClientUser.Service.Client.APIClient.GetInstance.CreateMallCardForOpenAsync(new ClientUser.Service.ContractModel.CreateMallCardForOpenRequest
            {
                DataSource = param.DataSource.HasValue ? param.DataSource.Value : Mc.Mall.Enum.DataSource.Web,
                MallID = basicInfo.MallID,
                Mobile = param.Mobile,
                MemberCardConfigID = param.MallCardTypeID,
                UserInfo = string.IsNullOrEmpty(param.UserInfo)?null:HttpUtility.UrlDecode(param.UserInfo, System.Text.Encoding.UTF8),
                BusinessSourceID = 1,
                BusinessSourceData = basicInfo.AppID
            });

            //根据UID和DevID获取OpenID返回,如果没有生成OpenUID,在返回
            var data = await openUserService.GetOpenUser(response.Data, basicInfo.ProjectID, basicInfo.DevID);

            if (response.Code != (int)ClientCode.Success)
            {
                result.Code = (int)response.Code;
                result.Message = response.Message;
                result.Data = data;
                return result;
            }

            return ResponseBuilder.Create<OpenUserModel>(ClientCode.Success, data);
        }

        #endregion
    }
}
