using Mc.Promotion.MPAPI.ContractModel;
using Mc.Promotion.MPAPI.ContractModel.Request_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model;
using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using Mc.Promotion.MPAPI.HostCore.Core;
using Mc.Promotion.MPAPI.HostCore.Filter;
using Mc.Promotion.MPAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Promotion.MPAPI.HostCore.Controllers
{
    /// <summary>
    /// 活动
    /// </summary>
	[Route("Activity/[action]")]
    [ApiController]
    public class ActivityController : BaseController
    {
        #region 构造
        private readonly ActivityService activityService;
        private readonly ActivityCategoryService activityCategoryService;
        private readonly ActivitySessionService activitySessionService;
        private readonly ActivitySignService activitySignService;
        private readonly ActivityOrderService activityOrderService;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityController(ActivityService activityService, ActivityCategoryService activityCategoryService, ActivitySessionService activitySessionService,
            ActivitySignService activitySignService, ActivityOrderService activityOrderService)
        {
            this.activityService = activityService;
            this.activityCategoryService = activityCategoryService;
            this.activitySessionService = activitySessionService;
            this.activitySignService = activitySignService;
            this.activityOrderService = activityOrderService;
        }
        #endregion

        #region 查询活动分类列表
        /// <summary>
        /// 查询活动分类列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<GetCategoryListResponse>> GetCategoryList(GetCategoryListRequest request)
        {
            return await activityCategoryService.GetCategoryList(request);
        }
        #endregion

        #region 获取商场会员卡
        /// <summary>
        /// 获取会员卡等级
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<UserMemberModel>>> GetCardMemberList(GetCategoryListRequest request)
        {
            return await activityCategoryService.GetCardMemberList(request);
        }
        #endregion

        #region 获取积分兑换比例
        /// <summary>
        /// 获取积分兑换比例
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost()]
        public async Task<MPResponse<int>> GetBonusScaler(GetCategoryListRequest request)
        {
            return await activityCategoryService.GetBonusScaler(request);
        }
        #endregion

        #region 查询活动列表
        /// <summary>
        /// 查询活动列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ActivityMerchantCreation)]
        public async Task<MPResponse<GetActivityListResponse>> GetActivityList(GetActivityListRequest request)
        {
            return await activityService.GetActivityList(request);
        }
        #endregion

        #region 活动删除
        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ActivityMerchantCreation)]
        public async Task<MPResponse> DelActivity(DelActivityRequest request)
        {
            return await activityService.DelActivity(request, Identity.CMSUser.Name, Identity.CMSUser.ID);
        }
        #endregion

        #region 查询活动详细
        /// <summary>
        /// 查询活动详细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ActivityMerchantCreation)]
        public async Task<MPResponse<GetActInfoResponse>> GetActInfo(GetActInfoRequest request)
        {
            return await activityService.GetActInfo(request);
        }
        #endregion

        #region 查询活动下场次信息集合
        /// <summary>
        /// 查询活动下场次信息集合
        /// </summary>
        /// <param name="actID">活动ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<List<GetSessionsModel>>> GetSessions(long actID, long mallID)
        {
            return await activitySessionService.GetSessions(actID: actID, mallID: mallID);
        }
        #endregion

        #region 活动注册
        /// <summary>
        /// 活动注册
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.ActivityMerchantCreation)]
        public async Task<MPResponse<long>> ActivityRegister(RegisterActivityRequest request)
        {
            return await activityService.ActivityRegister(request, mallName: Identity.MallName, shopName: Identity.ShopName, userID: Identity.CMSUser.ID, userName: Identity.CMSUser.Name);
        }
        #endregion

        #region 上线活动
        /// <summary>
        /// 上线活动
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<bool>> OnLineActivity(MerchantStatusRequest reqeust)
        {
            return await activityService.OnLineActivity(reqeust);
        }
        #endregion

        #region 下线活动
        /// <summary>
        /// 下线活动
        /// </summary>
        /// <param name="reqeust"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<bool>> OffLineActivity(MerchantStatusRequest reqeust)
        {
            return await activityService.OffLineActivity(reqeust);
        }
        #endregion

        #region 报名记录列表
        /// <summary>
        /// 报名记录列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<GetSignListResponse>> GetSignList(GetSignListRequest request)
        {
            return await activitySignService.GetSignList(request);
        }

        #endregion

        #region 活动订单列表
        /// <summary>
        /// 活动订单列表
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MPResponse<GetOrderListResponse>> GetOrderList(GetOrderListRequest request)
        {
           return await activityOrderService.GetOrderList(request);
        }
        #endregion

    }
}
