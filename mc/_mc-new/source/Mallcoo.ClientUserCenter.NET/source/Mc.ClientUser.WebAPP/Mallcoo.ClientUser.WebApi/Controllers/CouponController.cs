using Mc.ClientUser.API.ContractModel;
using Mc.Coupon.API.Client.V1;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 卡券
    /// </summary>
    public class CouponController : BaseApiController
    {
        /// <summary>
        /// 可用券数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [CheckUserToken]
        [HttpPost]
        public ResponseModel<long> GetMyCouponCount(CouponCountRequest request)
        {
            ResponseModel<long> res = new ResponseModel<long>();
            if (request == null)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message= CodeEnum.ParamsError.GetDesc();
                return res;
            }

            Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListBaseParam req = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetMyCouponListBaseParam()
            {
                MallID = request.MallID,
                SearchType = request.SearchType,
                UserID=UID,
            };
            if (request.PlatformTypeList != null && request.PlatformTypeList.Count > 0)
            {
                req.PlatformTypeList = new List<CouponCenter.Enum.PlatformType>();
                request.PlatformTypeList.ForEach(t=>req.PlatformTypeList.Add((CouponCenter.Enum.PlatformType)t));
            }
            res.Data = CouponAPIClient.GetInstance.GetMyCouponCount(req).Data;

            return res;
        }
    }
}
