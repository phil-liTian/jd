using Mc.Coupon.API.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.CouponWuShang;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using APIResponse = Mc.OpenPlatform.ClientApp.ContractModel.APIResponse;
using WuShangModel = Mc.Coupon.WuShang.ContractModel.Service;

namespace Mc.OpenPlatform.ClientApp.Service.Customization
{
    /// <summary>
    /// 通知service，这个接口很可能有问题，需要重点测试
    /// </summary>
    public class CouponWuShangNotifyService
    {
        #region GetInstance
        private static Lazy<CouponWuShangNotifyService> _lazy = new Lazy<CouponWuShangNotifyService>(() => { return new CouponWuShangNotifyService(); });
        public static CouponWuShangNotifyService GetInstance => _lazy.Value;
        private CouponWuShangNotifyService() { }
        #endregion

        #region Init

        #endregion

        #region 接收武商券核销通知
        /// <summary>
        /// 接收武商券核销通知 这个接口的访问量很大
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> Use(ReceiveUseNotifyParam request)
        {
            if (request == null)
            {
                return ResponseBuilder.Create(Code.ClientCode.ParamsError);
            }

            WuShangModel.V1.Notify.ReceiveUseNotifyParam wushangRequest = Mc.Util.ModelConverter.ConvertObject<ReceiveUseNotifyParam, WuShangModel.V1.Notify.ReceiveUseNotifyParam>(request);
            var wushangResponse = await Mc.Coupon.WuShang.Service.Client.ApiClient.GetInstance.ReceiveUseAsync(wushangRequest);

            return ResponseBuilder.Create((Code.ClientCode)wushangResponse.Code, wushangResponse.Message);
        }
        #endregion
    }
}
