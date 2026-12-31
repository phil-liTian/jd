using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.WebSite.Util;
using Mc.Custom.ClientApp.Service.ContractModel.BFC;
using Mc.Custom.ClientApp.Service.ContractModel.Coupons.CouponPackage;
using Mc.PayCenter.Protocol;
using Mc.Mall.Code;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    /// <summary>
    /// 套餐大礼包
    /// </summary>
    public class CouponPackageController : BaseApiController
    {
        /// <summary>
        /// 查询大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<CouponPackageRuleModel>> GetCouponPackage(GetCouponPackageRequest request) {
            return await CouponPackageService.GetCouponPackage(request);
        }

        /// <summary>
        /// 购买大礼包
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<BuyCouponPackageModel>> BuyCouponPackage(BuyCouponPackageRequest request)
        {
            return await CouponPackageService.BuyCouponPackage(request,UID);
        }

        /// <summary>
        /// 大礼包订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<BuyCouponPackageOrderModel>>> GetOrderList(PageRequestModel request)
        {
            return await CouponPackageService.GetOrderList(request, UID);
        }

        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CancelOrder(CancelOrderRequest request)
        {
            return await CouponPackageService.CancelOrder(request, UID);
        }

        /// <summary>
        /// 订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<PackageOrderModel>> OrderDetail(OrderDetailRequest request)
        {
            return await CouponPackageService.OrderDetail(request, UID);
        }

        /// <summary>
        /// 支付中心支付成功回调
        /// </summary>
        /// <param name="notify"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Raven.Rpc.IContractModel.ResponseModel<int>> PayOrderNotifyByPayCenter(AppPayNotify notify)
        {
            Raven.Rpc.IContractModel.ResponseModel<int> result = new Raven.Rpc.IContractModel.ResponseModel<int>() { Code = 1 };
            if (notify == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            return await CouponPackageService.PayOrderNotify(notify);
        }


        /// <summary>
        /// 重新发券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> ReSendCoupon(OrderDetailRequest request)
        {
            return await CouponPackageService.ReSendCoupon(request);
        }

        /// <summary>
        /// 订单超时
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PackageOrderExpired(BaseRequest request)
        {
            return await CouponPackageService.PackageOrderExpired(request);
        }
    }
}
