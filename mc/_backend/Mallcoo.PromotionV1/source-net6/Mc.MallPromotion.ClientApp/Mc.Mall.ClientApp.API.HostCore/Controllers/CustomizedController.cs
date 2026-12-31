using Mc.Mall.ClientApp.Service;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.ClientApp.Service.ContractModel.JRX;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Mall.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 定制接口
    /// </summary>
    [Route("[controller]/[action]")]
    [ApiController]
    public class CustomizedController : BaseApiController
    {
        #region 业务
        private readonly CustomizedService customizedService;
        private readonly GHActivityService gHActivityService;
        private readonly JRCActService jRCActService;
        private readonly ActInfoService actInfoService;
        public CustomizedController(CustomizedService customizedService, GHActivityService gHActivityService, JRCActService jRCActService, ActInfoService actInfoService)
        {
            this.customizedService = customizedService;
            this.gHActivityService = gHActivityService;
            this.jRCActService = jRCActService;
            this.actInfoService = actInfoService;
        }
        #endregion

        #region 查询可用场次
        /// <summary>
        /// 查询可用场次
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetSessionListResponse> GetSessionList(GetSessionListRequest request)
        {
            return await customizedService.GetSessionList(request);
        }
        #endregion

        #region 获取实名信息
        /// <summary>
        /// 获取实名信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetOrderRealNameResponse> GetOrderRealName(GetOrderRealNameRequest request)
        {
            return await customizedService.GetOrderRealName(request);
        }
        #endregion

        #region 更改报名信息
        /// <summary>
        /// 更改报名信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<ResponseModel> ChangeSignInformation(ChangeSignInfoRequest request)
        {
            return await customizedService.ChangeSignInformation(request, UID);
        }
        #endregion

        #region 星河集团定制优惠列表接口
        /// <summary>
        /// 星河集团定制优惠列表接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<XHPromotionListResponse> GetXHPromotionList(XHGetPromotionListRequest request)
        {
            return await customizedService.GetXHPromotionList(request: request, userID: UID);
        }
        #endregion

        #region 上海西岸金融城定制优惠接口
        /// <summary>
        /// 上海西岸金融城定制优惠接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<JRCGetPromotionListResponse> GetPromotionList(JRCGetPromotionListReqeust request)
        {
            return await customizedService.GetJRCPromotionList(request: request);
        }
        #endregion

        #region 香港置地中寰项目-西岸金融城 定制活动列表
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<GetJRCActListResponse> GetJRCActList(GetJRCActListRequest request)
        {
            return await jRCActService.GetJRCActList(request: request);
        }
        #endregion

        #region 成都关环购物公园
        /// <summary>
        /// 成都关环购物公园定制活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GHGetActivityListResponse> GetActList(GHGetActivityListRequest request)
        {
            return await gHActivityService.GetActList(request);
        }
        #endregion

        #region zx百联 定制活动列表
        /// <summary>
        /// zx百联 定制活动列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetActListResponseModel> GetZXActList(GetActListRequest request)
        {
            return await actInfoService.GetActList(request: request);
        }
        #endregion
    }
}
