using Mc.CatCoupon.Util;
using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;

namespace Mc.CatCoupon.API.Service
{
    /// <summary>
    /// 发券服务
    /// </summary>
    [DependencyIoc(typeof(SendCouponService))]
    public class SendCouponService
    {
        public async Task<APIResponse<List<SendCouponModel>>> SendCoupon(SendCouponParam param)
        {
            try
            {
                var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(param);
                return response;
            }
            catch (Exception ex)
            {
                Util.Log.Error("SendCouponService SendCoupon 发生异常：" + ex.ToString());
                return new APIResponse<List<SendCouponModel>>() { Code = Coupon.API.ClientCode.APIClientCode.Failure, Message = ex.Message };
            }
        }
    }
}
