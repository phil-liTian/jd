using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 勋章活动
    /// </summary>
    public class MemberActivityController : BaseApiController
    {

        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public PageResult<List<GetMedalsDto>> GetMedals( GetMedalsRequest request) {
            return MemberActivityBusiness.GetInstance.GetMedals(request);
        }

        /// <summary>
        /// 保存活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public async Task<Result> Save(SaveMedalActivityRequest request) {
            return  await MemberActivityBusiness.GetInstance.SaveActivity(request,CurrentCMSUser.ID,CurrentCMSUser.Name);
        }


        /// <summary>
        /// 获取相同时段的存在的商品与商户
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        public Result<MemberSamePeriodDTO> GetSamePeriod(MemberSamePeriodRequest request) {
            return MemberActivityBusiness.GetInstance.GetSamePeriod(request);
        }


        /// <summary>
        /// 获取勋章活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result<MedalDto> GetInfo(GetInfoRequest request) {
            return MemberActivityBusiness.GetInstance.GetInfo(request);
        }

        /// <summary>
        /// 获取商场所有可用勋章
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public async Task<Result<List<MallMedalDto>>> GetMallMedals(long mallId) {
            return await MemberActivityBusiness.GetInstance.GetMallMedals(mallId);
        }

        /// <summary>
        /// 上下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result Online(MemberActOnlineRequest request)
        {
            return MemberActivityBusiness.GetInstance.Online(request, CurrentCMSUser.ID, CurrentCMSUser.Name);

        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result DelActivity(MemberActDelRequest request) {
            return MemberActivityBusiness.GetInstance.DelActivity(request, CurrentCMSUser.ID, CurrentCMSUser.Name);
        }

        /// <summary>
        /// 勋章活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public async Task<Result> Export(GetMedalsRequest request)
        {
            return await MemberActivityBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        #region 会员权益活动


        /// <summary>
        /// 获取活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.MemberPromotion)]
        public PageResult<List<GetMedalsDto>> GetListForMemberAct(GetMedalsRequest request)
        {
            return MemberActivityBusiness.GetInstance.GetMedals(request);
        }

        /// <summary>
        /// 保存活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.MemberPromotion)]
        public async Task<Result> SaveMemebrAct(SaveMedalActivityRequest request)
        {
            return await MemberActivityBusiness.GetInstance.SaveActivity(request, CurrentCMSUser.ID, CurrentCMSUser.Name);
        }

        /// <summary>
        /// 获取活动
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.MemberPromotion)]
        public Result<MedalDto> GetMemberAct(GetInfoRequest request)
        {
            return MemberActivityBusiness.GetInstance.GetInfo(request);
        }


        /// <summary>
        /// 上下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.MemberPromotion)]
        public Result OnlineForMemberAct(MemberActOnlineRequest request)
        {
            return MemberActivityBusiness.GetInstance.Online(request, CurrentCMSUser.ID, CurrentCMSUser.Name);

        }

        /// <summary>
        /// 活动删除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUltraVires]
        [CheckPermission(PermissionType.MemberPromotion)]
        public Result DeleteForMemberAct(MemberActDelRequest request)
        {
            return MemberActivityBusiness.GetInstance.DelActivity(request, CurrentCMSUser.ID, CurrentCMSUser.Name);
        }


        /// <summary>
        /// 勋章活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.MemberPromotion)]
        [CheckUltraVires]
        public async Task<Result> ExportForMemberAct(GetMedalsRequest request)
        {
            return await MemberActivityBusiness.GetInstance.Export(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }

        #endregion
    }
}
