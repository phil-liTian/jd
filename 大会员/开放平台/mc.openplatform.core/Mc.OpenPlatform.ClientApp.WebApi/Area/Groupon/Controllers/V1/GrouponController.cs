using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Incentive;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Groupon;
using Mc.OpenPlatform.ClientApp.Service.Incentive;
using Mc.OpenPlatform.ClientApp.Service.Shared;
using Mc.OpenPlatform.ClientApp.Service.ThirdParty;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;



/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/27 13:39:28
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Groupon.Controllers.V1
{

    /// <summary>
    /// 团购
    /// </summary>
    [Route("Groupon/v1")]
    public class GrouponController: BaseController
    {
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();

        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        ///  单日300
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCategoryList")]
        public async Task<APIResponse<List<GrouponCategoryModel>>> GetCategoryList()
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null || basicInfo.MallID<=0)
            {
                return ResponseBuilder.Create<List<GrouponCategoryModel>>(ClientCode.Error);
            }
          //  request.MallID = basicInfo.MallID;
            return await GrouponService.Instance.GetCategoryList(basicInfo.MallID);
        }

        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<GrouponModel>>> GetList([FromBody]GrouponParam request)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null || basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<List<GrouponModel>>(ClientCode.Error);
            }
           // request.MallID = basicInfo.MallID;
            return await GrouponService.Instance.GetList(request, basicInfo.MallID);
        }

        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<GrouponDetailModel>> GetDetail([FromBody]GrouponDetailParam request)
        {
            var basicInfo = GetBasicInfo();
            if (basicInfo == null || basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create<GrouponDetailModel>(ClientCode.Error);
            }
            //request.MallID = basicInfo.MallID;
            return await GrouponService.Instance.GetDetail(request, basicInfo.MallID);
        }

        /// <summary>
        /// 增加用户团购机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddTuanChance")]
        public async Task<APIResponse> AddTuanChance([FromBody] AddTuanChanceParam request)
        {
            if (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.MallCardNo) && string.IsNullOrEmpty(request.OpenUserID) && string.IsNullOrEmpty(request.RefID)) 
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            if (request.ActivityID<=0 || request.Count<=0 || string.IsNullOrEmpty(request.BusinessOrderID)) 
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            var basicInfo = GetBasicInfo();
            if (basicInfo == null || basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
            long userID = 0;

            if (!string.IsNullOrEmpty(request.OpenUserID)) {
                //查询用户是否存在
                var ou = await oauthService.GetOpenUserByOpenUserID(request.OpenUserID);
                if (ou!=null && ou.UserID>0)
                {
                    userID = ou.UserID;
                }
            }
            
            UserBatchCModel user = null;
            if (!string.IsNullOrEmpty(request.Mobile))
            {
                user = await userService.GetUser(basicInfo.MallID, 2, request.Mobile);
            }
            else if (!string.IsNullOrEmpty(request.MallCardNo))
            {
                user = await userService.GetUser(basicInfo.MallID, 3, request.MallCardNo);
            }
            else if (!string.IsNullOrEmpty(request.RefID))
            {
                user = await userService.GetUser(basicInfo.MallID, 4, request.RefID);
            }

            if (user!=null && user.UserID>0) {
                userID = user.UserID;
            }
            if (userID<=0) {
                return ResponseBuilder.Create(ClientCode.DataIsNull, ClientCode.DataIsNull.Description() + "，用户数据不存在");
            }
            
            return await GrouponService.Instance.AddTuanChance(request, userID, basicInfo.MallID);
        }
    }
}
