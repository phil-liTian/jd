using Mc.CatCoupon.API.ClientCode;
using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.ClientApp.Service;
using Mc.CatCoupon.ClientApp.Service.Service.Shared;
using Mc.CatCoupon.ClientApp.WebSite.Core;
using Mc.CatCoupon.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;
using CatCouponDTO = Mc.CatCoupon.API.ContractModel.DTO;

namespace Mc.CatCoupon.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 我的券包接口API
    /// </summary>
    public class MyCouponController : ApiControllerBase
    {
        private static MyCouponService myCouponService = new MyCouponService();

        private static MallService mallService = new MallService();

        #region 领取全部券结果界面


        /// <summary>
        /// 领取全部券结果界面
        /// </summary>
        /// 会员卡号 CardNumber
        /// 标识  GUID
        ///   冻结表 ID
        ///   商场ID MallID
        ///   昵称 NickName
        ///   操作人ID   OperatorID
        ///   会员手机号   PhoneNumber
        ///   用户ID  UserID
        /// <returns>  </returns> 
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiResponse<SendCatCouponModel>> ReceiveAllCouponResult(SendCatCouponParam param)
        {
            var result = new ApiResponse<SendCatCouponModel>();
            param.UserID = UID;
            var userData = await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest()
            {
                MallID = param.MallID,
                UID = param.UserID
            });
            param.CardNumber = userData.Data.CardNo;
            param.NickName = userData.Data.NickName;
            param.PhoneNumber = userData.Data.Mobile;

            result.Data = new SendCatCouponModel();
            var resultForAPI = await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.RecieveALLCatCouponAsyn(param);
            if (resultForAPI.Code == CatCoupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = CatCoupon.API.ClientCode.APIClientCode.Success;
                result.Message = CatCoupon.API.ClientCode.APIClientCode.Success.Description();
                result.Data = resultForAPI.Data;
                return result;
            }
            result.Code = resultForAPI.Code;
            result.Message = resultForAPI.Message;
            return result;
        }

        #endregion


        #region 领取全部券前检查
        /// <summary>
        /// 领取全部券前检查
        /// </summary>
        /// 会员卡号 CardNumber
        /// 标识  GUID
        ///   冻结表 ID
        ///   商场ID MallID
        ///   昵称 NickName
        ///   操作人ID   OperatorID
        ///   会员手机号   PhoneNumber
        ///   用户ID  UserID
        /// <returns>  </returns> 
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiResponse<CheckRecieveALLCatCouponModel>> CheckRecieveALLCatCoupon(SendCatCouponParam param)
        {
            var result = new ApiResponse<CheckRecieveALLCatCouponModel>();
            param.UserID = UID;
            var userData = await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest()
            {
                MallID = param.MallID,
                UID = param.UserID
            });
            param.CardNumber = userData.Data.CardNo;
            param.NickName = userData.Data.NickName;
            param.PhoneNumber = userData.Data.Mobile;

            result.Data = new CheckRecieveALLCatCouponModel();
            var resultForAPI = await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.CheckRecieveALLCatCouponAsync(param);
            if (resultForAPI.Code == CatCoupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = CatCoupon.API.ClientCode.APIClientCode.Success;
                result.Message = CatCoupon.API.ClientCode.APIClientCode.Success.Description();
                result.Data = resultForAPI.Data;
                return result;
            }
            result.Code = resultForAPI.Code;
            result.Message = resultForAPI.Message;
            return result;
        }
        #endregion

        #region 领取全部券 券列表界面

        /// <summary>
        /// 领取全部券 券列表界面
        /// </summary>
        /// 标识  GUID
        ///   冻结表 ID
        ///   商场ID MallID
        ///   用户ID UID
        /// <returns>  </returns> 
        [HttpPost]
        [CheckUserToken]
        public async Task<ApiResponse<CatCouponDTO.WXReceiveListModel>> ReceiveCouponList(GetRecieveCatCouponListParam param)
        {
            var result = new ApiResponse<CatCouponDTO.WXReceiveListModel>();
            result.Data = new CatCouponDTO.WXReceiveListModel();

            param.UID = UID;
            var resultAPI = await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.GetRecieveCatCouponListAsync(param);
            if (resultAPI.Code == APIClientCode.Success)
            {
                result.Code = APIClientCode.Success;
                result.Message = APIClientCode.Success.Description();
                result.Data = resultAPI.Data;
                return result;
            }
            result.Code = resultAPI.Code;
            result.Message = resultAPI.Code.GetDesc();
            return result;
        }

        #endregion
    }
}