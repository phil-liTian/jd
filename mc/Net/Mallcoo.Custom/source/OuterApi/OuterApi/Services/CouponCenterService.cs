using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace OuterApi.Services
{
    public static class CouponCenterService
    {
        public static async Task<APIResponse<List<GetMyCouponListModel>>> GetMyCouponListAsync(GetMyCouponListParam param)
        {
            long minId = 0;
            int pageSize = 100;
            param.PageSize = pageSize;
            List<GetMyCouponListModel> list = new List<GetMyCouponListModel>();
        nextPage:
            param.MinID = minId;
            var couponsRes = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(param);
            if (couponsRes.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success && couponsRes.Data != null)
            {
                if (couponsRes.Data.Count != 0)
                {
                    list.AddRange(couponsRes.Data);
                }
                if (couponsRes.Data.Count == pageSize)
                {
                    minId = couponsRes.Data.Last().CouponID;
                    goto nextPage;
                }
            }
            return new APIResponse<List<GetMyCouponListModel>>()
            {
                Code = couponsRes.Code,
                Message = couponsRes.Message,
                Data = list,
            };
        }
    }
}