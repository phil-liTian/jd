using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class InternalController: BaseApiController
    {
        /// <summary>
        /// 重庆IFS扫码记录消费信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> QrSendCoupon(QrSendCouponRequest request)
        {
            return await InternalService.QrSendCoupon(request);
        }

        /// <summary>
        /// 查询优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ThirdPartyDiscountResponse> GetThirdPartyDiscount(ThirdPartyDiscountRequest request)
        {
            return await InternalService.GetThirdPartyDiscount(request);
        }


        /// <summary>
        /// 开放平台使用
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> GetOrAddThirdPartyDiscount(GetOrAddThirdPartyDiscountRequest request)
        {
            return await InternalService.GetOrAddThirdPartyDiscount(request);
        }

        /// <summary>
        /// 核销三方优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyThirdPartyDiscount(VerifyThirdPartyDiscountRequest request)
        {
            return await InternalService.VerifyThirdPartyDiscount(request);
        }


        /// <summary>
        /// 线下使用优惠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel> VerifyThirdPartyOfflineDiscount(VerifyThirdPartyDiscountOfflineRequest request)
        {
            return await InternalService.VerifyThirdPartyOfflineDiscount(request);
        }

        /// <summary>
        /// 查询商城商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetEShopGoodsModelResponse> GetEShopGoodsList(GetEShopGoodsModelRequest request)
        {
            return await InternalService.GetEShopGoodsList(request);
        }

        /// <summary>
        /// 查询团购商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListModelResponse> GetTuanListByKeyWord(TuanListRequest request)
        {
            return await InternalService.GetTuanListByKeyWord(request);
        }

        /// <summary>
        /// 查询团购商品信息列表（详细信息）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanListModelResponse> GetTuanList(TuanListRequest request)
        {
            return await InternalService.GetTuanListDetail(request);
        }

        /// <summary>
        /// 查询团购分类信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<TuanCategoryListModelResponse> GetTuanCategory(TuanListRequest request)
        {
            return await InternalService.GetTuanCategory(request);
        }
    }
}
