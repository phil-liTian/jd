using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.Coupon.API.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 券信息展示
    /// </summary>
    public class CouponInfoController : BaseApiController
    {
        #region 根据发券订单/券码集合，获取对应的券信息整合
        /// <summary>
        /// 根据发券订单/券码集合，获取对应的券信息整合
        /// </summary>
        /// <param name="request">接口入参</param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public async Task<LappResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetInfoGroupModel>>> GetInfoGroup(GetInfoGroupParam request)
        {
            var getInfoGroupRequest = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetInfoGroupParam
            {
                Header = request.Header,
                MallID = request.MallID,
                RuleNo = request.RuleNo,
                UserID = UID,
                BusinessIDList = request.BusinessIDList
            };

            APIResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetInfoGroupModel>> getInfoGroupResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetInfoGroupAsync(getInfoGroupRequest);
            LappResponse<List<Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetInfoGroupModel>> response = new LappResponse<List<Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetInfoGroupModel>>()
            {
                Code = (ClientCode.Code)getInfoGroupResponse.Code,
                Message = getInfoGroupResponse.Message,
                Data = getInfoGroupResponse.Data
            };

            return response;
        }
        #endregion
    }
}