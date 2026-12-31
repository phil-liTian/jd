using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.YDYun;
using Mc.OpenPlatform.ClientApp.Service;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Customization.YDYun.Controllers.V1
{
    /// <summary>
    /// 跑步仓
    /// </summary>
    [Route("Customization/YDYun/v1")]
    public class RunningStoreController : BaseController
    {
        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 添加跑步仓数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddRunningStoreData")]
        public async Task<ContractModel.APIResponse<bool>> AddRunningStoreData([FromBody]AddRunningStoreDataParam param)
        {
            if (param == null || string.IsNullOrEmpty(param.MallCardNo))
                return ResponseBuilder.Create<bool>(ClientCode.ParamsError);

            //获取基础信息
            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<bool>(ClientCode.BasicInfoIsNull);

            var user = await userService.GetUser(basicInfo.MallID, 3, param.MallCardNo);
            if (user == null)
                return ResponseBuilder.Create<bool>(ClientCode.UserIsNull);

            //获取用户信息
            var resUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new ClientUser.Service.ContractModel.GetUserForOpenRequest()
            {
                MallID = basicInfo.MallID,
                UID = user.UserID
            });
            var checkedRes = userService.CheckedUserForOpen<bool>(resUser.Code, resUser.Data);
            checkedRes.Data = true;

            var model = Mc.Util.ModelConverter.ConvertObject<AddRunningStoreDataParam, Custom.ClientApp.Service.ContractModel.RunningStoreRequest>(param);
            model.MallID = basicInfo.MallID;
            model.UID = user.UserID;
            model.Mobile = resUser.Data.Mobile;
            model.CardID = resUser.Data.ThirdCardID;
            model.CardNo = resUser.Data.CardNo;
            var addResult = await Mc.Custom.Client.APIClient.GetInstance.AddRunningStoreDataAsync(model);
            if (addResult.Code != 1)
            {
                checkedRes.Code = addResult.Code;
                checkedRes.Message = addResult.Message;
            }
            return checkedRes;
        }
    }
}
