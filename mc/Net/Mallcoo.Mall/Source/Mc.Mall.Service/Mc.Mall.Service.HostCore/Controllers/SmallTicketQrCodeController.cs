using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    /// <summary>
    /// 小票二维码
    /// </summary>
    [TracingLog]
    public class SmallTicketQrCodeController: BaseApiController
    {
        #region 初始化

        /// <summary>
        /// 小票二维码详情服务
        /// </summary>
        private static PQRTService stociService = new PQRTService();

        #endregion

        #region 微信回调接口方法

        /// <summary>
        /// 微信回调接口方法
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<WXCallbackToSendCouponModel>> WXCallback(WXCallbackToSendCouponParam param)
        {
            return stociService.WXCallback(param
                , Util.WebConfig.Site_MP_Home
                , Util.WebConfig.SiteDomain_Hui
                , Util.WebConfig.Site_MP_Home + Util.WebConfig.SendCoupon_WXCallback_Url + "&type=2"
                //, Util.WebConfig.Service_Lottery
                //, Util.WebConfig.Site_MP_Coupon
                );
        }

        #endregion

        #region 获取小票二维码信息
        /// <summary>
        /// 获取小票二维码信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<GetSTQRCodeInfoModel>> GetSTQrCodeInfo(GetSTQRCodeInfoParam param)
        {
            return stociService.GetSTQrCodeInfo(request: param);
        }
        #endregion

        #region 通过发券ID查询券模板信息
        /// <summary>
        /// 通过发券ID查询券模板信息
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<GetPQRTCodeCouponInfoBySTQCIDModel>> GetCardVoucherRuleBySCIID(GetPQRTCodeCouponInfoBySTQCID param)
        {
            return stociService.GetCardVoucherRuleBySCIID(request: param);
        }
        #endregion

        #region 小票二维码发券
        /// <summary>
        /// 小票二维码发券
        /// </summary>
        /// <param name="param">入参</param>
        /// <returns></returns>
        [HttpPost]
        public Task<ResponseModel<SendCouponBySCIIDModel>> SendCouponBySCIID(SendCouponBySCIIDParam param)
        {
            return stociService.SendCouponBySCIID(param: param);
        }
        #endregion

    }
}
