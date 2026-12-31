using Mc.Coupon.API.ContractModel;
using Mc.Mobile.WebSite.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Mc.CardVoucher.ClientApp.WebSite.Controllers
{
    public class SendCouponController : BaseController
    {
        #region 发券页面

        /// <summary>
        /// 发券页面
        /// </summary>
        /// <returns></returns>
        [CheckLogin(businessSourceID: WebConfig.BUSINESS_SOURCE_ID)]
        public async Task<ActionResult> Send(string id, int type = 1)
        {
            APIResponse<Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetCardVoucherRuleBySCIIDModel> result = null;
            try
            {
                var param = new Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon.GetCardVoucherRuleBySCIIDParam();
                param.SCIID = id;
                param.Type = type;
                result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCardVoucherRuleBySCIIDAsync(param);

                if (result.Code == Coupon.API.ClientCode.APIClientCode.ParamError)
                {
                    return GotoError("数据不存在");
                }

                if (result.Code == Coupon.API.ClientCode.APIClientCode.DataError)
                {
                    return GotoError(result.Message);
                }

                if (result.Code == Coupon.API.ClientCode.APIClientCode.CouponReceive)
                {
                    return GotoError("亲，这张券已经被领取过了哦");
                }
            }
            catch (Exception ex)
            {
                return GotoError("获取券信息失败");
            }

            ViewBag.JsonData = JsonConvert.SerializeObject(result.Data);
            ViewBag.Data = result.Data;

            return View();
        }

        #endregion
    }
}