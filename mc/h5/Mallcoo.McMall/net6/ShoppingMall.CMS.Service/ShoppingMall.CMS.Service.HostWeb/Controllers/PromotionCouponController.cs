using Microsoft.AspNetCore.Mvc;
using ShoppingMall.CMS.Business;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Service.HostWeb.Filters;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Enum;

namespace ShoppingMall.CMS.Service.HostWeb.Controllers
{
    /// <summary>
    /// 优惠券
    /// </summary>
    public class PromotionCouponController : BaseApiController
    {
        #region 获取数据
        /// <summary>
        /// 获取优惠规则列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result<PromotionCouponDomain> GetCouponList(DiscountCouponSearch search)
        {
            var result = PromotionCouponBusiness.GetInstance.GetCouponList(search);
            return result;
        }
        /// <summary>
        /// 获取实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result<PromotionCouponDto> Get(long mallId, [FromRouteAndQuery] long id)
        {
            var result = PromotionCouponBusiness.GetInstance.Get(mallId, id);
            return result;
        }

        /// <summary>
        /// 获取券模板信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="couponCode"></param>
        /// <param name="couponCategory">1 商场券  2 集团券</param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result<CouponDomain> GetCouponInfo(long mallID, string couponCode, CouponCategoryEnum couponCategory=CouponCategoryEnum.Mall)
        {
            var result = new Result<CouponDomain>();
            if (mallID == 0 || string.IsNullOrEmpty(couponCode))
            {
                result.Code = CodeEnum.Error;
                result.Message = "参数错误";
                return result;
            }
            try
            {
                return PromotionCouponBusiness.GetInstance.GetCouponInfo(mallID, couponCode, couponCategory);
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
                return result;
            }
        }
        
        /// <summary>
        /// 获取券投放配置list
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SendCouponConfig)]
        [CheckUltraVires]
        public Result<DiscountCouponReceiveDomain> GetReceiveList(DiscountCouponReceiveSearch search)
        {
            return PromotionCouponBusiness.GetInstance.GetReceiveList(search);
        }
        #endregion

        #region 保存数据
        /// <summary>
        ///  新增或者修改
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [CheckUltraVires]
        public Result<DiscountCoupon> AddOrUpdate(DiscountCoupon model)
        {
            var result = PromotionCouponBusiness.GetInstance.AddOrUpdate(model);
            return result;
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [CheckUltraVires]
        public Result<bool> UpdateStatus(DiscountCouponUpdateStatus param)
        {
            var result = PromotionCouponBusiness.GetInstance.UpdateStatus(param.MallId, param.Id, param.Status,param.UserId,param.UserName);
            return result;
        }



        /// <summary>
        /// 选择优惠券时 验证是否已经存在
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="couponId"></param>
        /// <returns></returns>
        [HttpGet]
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [CheckUltraVires]
        public Result<bool> CheckCouponExist(long mallId, long couponId)
        {
            var result = PromotionCouponBusiness.GetInstance.CheckCouponExist(mallId, couponId);
            return result;
        }

        /// <summary>
        /// 券投放操作
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.SendCouponPut)]
        [CheckUltraVires]
        public Result<bool> CouponReceive(CouponReceiveParam param)
        {
            var result = new Result<bool>();
            try
            {
                result = PromotionCouponBusiness.GetInstance.CouponReceive(param, param.UserId,param.UserName);
            }
            catch (Exception e)
            {

                result.Code = CodeEnum.Error;
                result.Data = false;
                result.Message = e.Message;
            }
            return result;
        }

        /// <summary>
        /// 开启优惠核心配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cMSUserSModel"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public Result SetPromotionSetting(long mallID, Mc.MPUserIdentity.ContractModel.CMSUserSModel cMSUserSModel) {
            var result = MallConfigBusiness.GetInstance.IsOpenPromotion(mallID, cMSUserSModel);
            if (result.Code==CodeEnum.Success&&result.Data)
            {
                PromotionCouponBusiness.GetInstance.UpdatePromotionSetting(mallID);
            }

            var res = MallConfigBusiness.GetInstance.IsSetPromotionRules(mallID, cMSUserSModel);
            if (res.Code == CodeEnum.Success && res.Data) {
                PromotionCouponBusiness.GetInstance.SetPromotionmulti(mallID);
            }

            return result;
        }
        #endregion

        /// <summary>
        /// 活动导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionType.CouponPromotionList)]
        [CheckUltraVires]
        public async Task<Result> Export(DiscountCouponSearch  request) {
            return await PromotionCouponBusiness.GetInstance.Exprot(request, this.CurrentCMSUser, Core.WebConfig.Export_MaxCount, Core.WebConfig.UploadUrl, Core.WebConfig.UploadBaseKey);
        }


        /// <summary>
        /// 批量上架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result BatchOnline(DiscountCouponBatchRequest request) {
            return PromotionCouponBusiness.GetInstance.BatachOperate(request, this.CurrentCMSUser, true);
        }

        /// <summary>
        /// 批量下架
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckPermission(PermissionType.CouponPromotionEdit)]
        [CheckUltraVires]
        [HttpPost]
        public Result BatchOffline(DiscountCouponBatchRequest request) {
            return PromotionCouponBusiness.GetInstance.BatachOperate(request, this.CurrentCMSUser, false);
        }
    }
}
