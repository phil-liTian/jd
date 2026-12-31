using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.MP.Service;
using Mc.CardVoucher.Service.HostCore.Core;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.Service.HostCore.Controllers
{
    /// <summary>
    /// 发券
    /// </summary>
    public class SendCouponsController : BaseController
    {
        #region 初始化

        /// <summary>
        /// 发券服务
        /// </summary>
        private static SendCouponService scService = new SendCouponService();

        #endregion

        //#region 发券接口

        ///// <summary>
        ///// 发券接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //[Obsolete("废弃，改到卡券2.0")]
        //public Task<Response<SendCouponModel>> SendCoupon(SendCouponParam param)
        //{
        //    return scService.SendCoupon(param);
        //}

        //#endregion

        #region 修改发券领取状态接口

        ///// <summary>
        ///// 修改发券领取状态
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //public Task<Response> UpdateSendCouponReceiveState(UpdateSendCouponReceiveStateParam param)
        //{
        //    return scService.UpdateSendCouponReceiveState(param);
        //}

        #endregion

        //#region 通过发券ID查询券模板信息接口

        ///// <summary>
        ///// 通过发券ID查询券模板信息接口
        ///// </summary>
        ///// <param name="param"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<GetCardVoucherRuleBySCIIDModel>> GetCardVoucherRuleBySCIID(GetCardVoucherRuleBySCIIDParam param)
        //{
        //    return scService.GetCardVoucherRuleBySCIID(param);
        //}

        //#endregion

        #region 微信回调发券接口

        /// <summary>
        /// 微信回调发券接口
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<Response<WXCallbackToSendCouponModel>> WXCallbackToSendCoupon(WXCallbackToSendCouponParam param)
        {
            var article = new Article();
            article.Description = WebConfig.SendCoupon_WXCallback_Desc;
            article.PicUrl = WebConfig.SendCoupon_WXCallback_PicUrl;
            article.Title = WebConfig.SendCoupon_WXCallback_Title;
            article.Url = WebConfig.Site_MP_Home + WebConfig.SendCoupon_WXCallback_Url + "&type=1";
            return scService.WXCallbackToSendCoupon(param, article);
        }

        #endregion

        //#region 猫管家发券

        ///// <summary>
        ///// 猫管家发券
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<ContractModel.DTO.Lapp.CouponInfoModel>> GetCoupon_MG(GetCoupon_MGParam param)
        //{
        //    return scService.GetCoupon_MG(param);
        //}

        //#endregion

        //#region 微信回调发券测试接口

        ///// <summary>
        ///// 微信回调发券测试接口
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="uid"></param>
        ///// <param name="qrString"></param>
        ///// <returns></returns>
        //[HttpPost]
        //public Task<Response<WXCallbackToSendCouponModel>> WXCallbackToSendCouponTest(long mallID, long uid, string qrString)
        //{
        //    return scService.WXCallbackToSendCouponTest(mallID, qrString, WebConfig.Site_MP_Home + WebConfig.SendCoupon_WXCallback_Url, uid);
        //}

        //#endregion
    }
}
