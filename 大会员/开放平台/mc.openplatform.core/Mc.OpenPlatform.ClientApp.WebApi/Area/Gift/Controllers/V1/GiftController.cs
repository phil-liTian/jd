using Mc.ClientUser.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param;
using Mc.OpenPlatform.ClientApp.Service;
using Mc.OpenPlatform.ClientApp.Service.Gift;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.OpenPlatform.ClientApp.WebApi.Area.Gift.Controllers.V1
{
    /// <summary>
    /// 礼品接口
    /// </summary>
    [Route("Gift/v1")]
    public class GiftController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 活动优惠服务
        /// </summary>
        private static GiftService giftService = new GiftService();
        /// <summary>
        /// 授权登录服务
        /// </summary>
        private static OAuthService oauthService = new OAuthService();
        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        #endregion

        /// <summary>
        /// 获取礼品分类列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetCategoryList")]
        public async Task<APIResponse<List<GiftCategoryModel>>> GetCategoryList([FromBody]GetGiftCategoryListParam param)
        {
            //if (param == null)
            //    return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<GiftCategoryModel>>(ClientCode.BasicInfoIsNull);

            var result = await giftService.GetGiftCategoryList(basicInfo.MallID);
            return result;
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetList")]
        public async Task<APIResponse<List<GiftModel>>> GetList([FromBody]GetGiftListParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<List<GiftModel>>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<List<GiftModel>>(ClientCode.BasicInfoIsNull);

            var result = await giftService.GetGiftList(basicInfo.MallID, param.GiftCategoryID, param.PageIndex, param.PageSize);
            return result;
        }

        /// <summary>
        /// 获取礼品详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("GetDetail")]
        public async Task<APIResponse<GiftDetailModel>> GetDetail([FromBody]GetGiftParam param)
        {
            if (param == null)
                return ResponseBuilder.Create<GiftDetailModel>(ClientCode.ParamsError);

            var basicInfo = GetBasicInfo();
            if (basicInfo == null)
                return ResponseBuilder.Create<GiftDetailModel>(ClientCode.BasicInfoIsNull);

            var result = await giftService.GetGift(param.GiftID, basicInfo.MallID);
            if (result.Code == (int)ClientCode.Success)
                result.Data.PageUrl = $"{Core.WebConfig.SiteDomain_WebSite}a/gift/{basicInfo.MallID}/detail?gid={param.GiftID}";
            return result;
        }

        /// <summary>
        /// 新增大礼包机会
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("AddGiftBagChance")]
        public async Task<APIResponse> AddGiftBagChance([FromBody] AddGiftBagChanceParam request)
        {
            if (string.IsNullOrEmpty(request.Mobile) && string.IsNullOrEmpty(request.MallCardNo) && string.IsNullOrEmpty(request.OpenUserID) && string.IsNullOrEmpty(request.RefID))
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            if (request.PackageRuleID <= 0 || request.Count <= 0)
            {
                return ResponseBuilder.Create(ClientCode.ParamsError);
            }
            var basicInfo = GetBasicInfo();
            if (basicInfo == null || basicInfo.MallID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.Error);
            }
            long userID = 0;

            if (!string.IsNullOrEmpty(request.OpenUserID))
            {
                //查询用户是否存在
                var ou = await oauthService.GetOpenUserByOpenUserID(request.OpenUserID);
                if (ou != null && ou.UserID > 0)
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

            if (user != null && user.UserID > 0)
            {
                userID = user.UserID;
            }
            if (userID <= 0)
            {
                return ResponseBuilder.Create(ClientCode.DataIsNull, ClientCode.DataIsNull.Description() + "，用户数据不存在");
            }

            return await giftService.AddGiftBagChance(basicInfo.MallID,userID, request);
        }
    }
}
