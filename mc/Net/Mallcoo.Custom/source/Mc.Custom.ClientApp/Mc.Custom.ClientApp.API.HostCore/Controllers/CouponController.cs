using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.LH;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class CouponController : BaseApiController
    {
        private static CouponService couponService = new CouponService();

        /// <summary>
        /// 积分兑换明细列表
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [HttpPost]
        [CheckUserToken]
        public async Task<GetCouponListResponse> GetCouponList(/*[FromUri]*/GetCouponListRequest request)
        {
            //request.UID = UID;
            var res = await couponService.GetCouponList(request);
            return res;
        }

        #region 第三方券查询
        /// <summary>
        /// 查询第三方券列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponListResponse> GetThirdCouponList(GetThirdCouponListRequest request)
        {
            request.UID = UID;
            return await couponService.GetThirdCouponList(request);
        }

        /// <summary>
        /// 查询第三方券详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponDetailResponse> GetThirdCouponDetail(GetThirdCouponDetailRequest request)
        {
            request.UID = UID;
            return await couponService.GetThirdCouponDetail(request);
        }

        /// <summary>
        /// 查询券商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetThirdCouponProductDetailResponse> GetThirdCouponProductDetail(GetThirdCouponProductDetailRequest request)
        {
            return await couponService.GetThirdCouponProductDetail(request);
        }
        #endregion

        #region 龙湖礼品券(定制)
        [HttpPost]
        [CheckUserToken]
        public async Task<LhCouponListResponse> GetLHCouponList(LhCouponListRequest request)
        {
            request.UID = UID;
            var res = await couponService.GetLHCouponList(request);
            return res;
        }
        #endregion

        #region 中信泰富
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.DLYY.DLYYCouponListReponse> GetZxtfCouponList(Service.ContractModel.DLYY.DLYYCouponListRequest request)
        {
            request.UID = UID;
            return await couponService.GetZxtfCouponList(request);
        }
        #endregion
    }
}
