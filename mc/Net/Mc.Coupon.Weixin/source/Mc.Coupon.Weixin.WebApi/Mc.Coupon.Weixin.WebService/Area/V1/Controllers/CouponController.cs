using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Model;
using Mc.Coupon.Weixin.ContractModel.V1.Coupon.Param;
using Mc.Coupon.Weixin.WebApi.Business.V1;
using Mc.Coupon.Weixin.WebApi.Code;
using Mc.Coupon.Weixin.WebApi.ContractModel;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using Mc.Coupon.Weixin.WebService.Controllers;
using Mc.Coupon.Weixin.WebService.Core;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Coupon.Weixin.WebService.Area.V1.Controllers
{
    /// <summary>
    /// 微信卡券
    /// </summary>
    [RoutePrefix("")]
    public class CouponController : BaseController
    {
        private static CouponBusiness business = new CouponBusiness();

        #region 券发放相关的接口
        /// <summary>
        /// 发放微信代金券
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Operating/V1/Send")]
        public async Task<APIResponse<List<SendCouponModel>>> SendCoupons(SendCouponParam request)
        {
            return await business.SendCouponsAsync(request);
        }

        /// <summary>
        /// 获取单张券详情
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Query/V1/GetCouponDetail/ByIDOrVCode")]
        public async Task<APIResponse<InnerCouponDetailModel>> CouponDataSync(InnerCouponDetailParam request)
        {
            return await business.CouponDataSync(request);
        }
        #endregion

        #region 目前无需实现的接口
        /// <summary>
        /// 券领取（微信代金券无此功能，默认返回成功）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Operating/v1/Receive/ByVCode")]
        public APIResponse ReceiveByVCode(ReceiveByVCodeParam request)
        {
            return new APIResponse
            {
                Code = APIClientCode.Success,
            };
        }
        /// <summary>
        /// 券合并（微信代金券无此功能，默认返回成功）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Coupon/Operating/V1/Merge")]
        public APIResponse Merge(MergeParam request)
        {
            return new APIResponse
            {
                Code = APIClientCode.Success,
            };
        }
        #endregion

    }
}
