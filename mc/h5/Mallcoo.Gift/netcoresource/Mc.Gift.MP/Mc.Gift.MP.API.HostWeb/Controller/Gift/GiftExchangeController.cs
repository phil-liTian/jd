using Mc.Gift.ClientApp.ContractModel;
using Mc.Gift.MP.API.HostWeb.Filters;
using Mc.Gift.MP.API.HostWeb.Util;
using Mc.Gift.MP.ContractModel.Base;
using Mc.Gift.MP.ContractModel.Gift.Model.Order;
using Mc.Gift.MP.ContractModel.Gift.Request;
using Mc.Gift.MP.Service.Gift;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Gift.MP.API.HostWeb.Controller.Gift
{
    public class GiftExchangeController : BaseController
    {
        GiftExchangeService giftExchangeService;
        public GiftExchangeController(GiftExchangeService _giftExchangeService)
        {
            giftExchangeService = _giftExchangeService;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MpExchangeGiftList)]
        public async Task<BasePageResponse<GiftInfoModel>> GetExchangePageList(GiftInfoListRequest request)
        {
            return await giftExchangeService.GetExchangePageList(request);
        }

        /// <summary>
        /// 礼品兑换的前置校验（对外）
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MpExchangeGift)]
        public async Task<BaseResponse<object>> PreCheckForExchangeGift(BaseIDRequest request)
        {
            return await giftExchangeService.PreCheckForExchangeGift(request);
        }

        /// <summary>
        /// 礼品兑换
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="gid"></param>
        /// <param name="count"></param>
        /// <param name="cardNo"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MpExchangeGift)]
        public async Task<BaseResponse<DoExchangeModel>> DoExchange(DoExchangeRequest request)
        {
            return await giftExchangeService.DoExchange(request);
        }

        /// <summary>
        /// 获取会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MpExchangeGiftList)]
        public async Task<BaseResponse<object>> GetCardInfo(CardInfoRequest request)
        {
            return await giftExchangeService.GetCardInfo(request);
        }

        /// <summary>
        /// 获取券的状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [CheckPermission(PermissionList.MpExchangeGiftList)]
        public async Task<BaseResponse<object>> GetCouponUseStatus(BaseIDRequest request)
        {
            return await giftExchangeService.GetCouponUseStatus(request);
        }
    }
}
