using Mc.Coupon.API.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.CouponCenter.Enum;
using Mc.Tuan.Repository;
using Mc.Tuan.Service.Abstract;
using Mc.Tuan.Util;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.Tuan.Service.Host.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class DevController : ControllerBase
    {
        /// <summary>
        /// 删除退款单
        /// </summary>
        /// <param name="orderId"></param>
        /// <remarks>
        /// 本接口用于修复发券失败的订单，做以下操作
        /// 1、删除退款单
        /// </remarks>
        /// <returns></returns>
        [HttpGet]
        public async Task<string> DeleteRefundOrder(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
                return "orderId null";

            OrderRepository orderRepository = new OrderRepository();
            var order = await orderRepository.GetOrderAsync(orderId);
            if (order == null)
                return "order null";
            if (string.IsNullOrEmpty(order.SystemRefundOrderId))
                return "refund order id null";
            string refundOrderId = order.SystemRefundOrderId;
            RefundOrderRepository refundOrderRepository = new RefundOrderRepository();
            await refundOrderRepository.DeleteRefundOrder(refundOrderId);
            return "success";
        }

        /// <summary>
        /// 重新发券，发送的券是未领取状态，需要更新领取状态后再核销
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns>输出重发结果，并且输出券信息</returns>
        /// <remarks>
        /// 修复发券失败的订单，做以下操作
        /// 1、重新发券
        /// </remarks>
        [HttpGet]
        public Raven.Rpc.IContractModel.ResponseModel<List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponModel>, int> ReDeliveryCoupon(string orderId)
        {
            OrderCommonService service = GlobalAppContext.ServiceProvider.GetRequiredService<IOrderCommonService>() as OrderCommonService;
            return  service.ReDeliveryCoupon(orderId);
        }

        /// <summary>
        /// 更新券领取状态并核销卡券
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="mallName"></param>
        /// <param name="cvrID">券规则id</param>
        /// <param name="mobile"></param>
        /// <param name="opId">操作人id</param>
        /// <param name="opName">操作人名</param>
        /// <param name="shopId">核销店铺id，核销商场券是请传0</param>
        /// <param name="shopName">核销店铺名</param>
        /// <param name="vcode">核销码</param>
        /// <param name="verificationSource"></param>
        /// <returns></returns>
        /// <remarks>
        /// 执行以下操作
        /// 1、设置券领取状态
        /// 2、核销券
        /// </remarks>
        [HttpGet]
        public async Task<string> UseCoupon(long mallId, string mallName, long cvrID, string mobile, long opId, string opName, long shopId, string shopName, string vcode, string verificationSource)
        {
            if (mallId <= 0)
                return "mallId wrong";
            if (string.IsNullOrEmpty(mallName))
                return "mallName wrong";
            if (cvrID <= 0)
                return "cvrID wrong";
            if (opId <= 0)
                return "opId wrong";
            if (string.IsNullOrEmpty(opName))
                return "opName wrong";
            if (string.IsNullOrEmpty(shopName))
                return "shopName wrong";
            if (string.IsNullOrEmpty(vcode))
                return "vcode wrong";
            if (string.IsNullOrEmpty(verificationSource))
                return "verificationSource wrong";
            //2.0升级 VerificationSource 改成CouponChangeChannelV2
            Mc.CouponCenter.Enum.CouponChangeChannelV2 v = CouponChangeChannelV2.None;
            if (!System.Enum.TryParse<CouponChangeChannelV2>(verificationSource, out v))
                return "verificationSource wrong";
            //2.0升级
            var param = new ReceiveByVCodeParam()
            {
                MallID = mallId,
                VCodeList = new List<string>() { vcode }
            };
            Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.ReceiveByVCode(param);
            //Mc.CardVoucher.Service.Client.APIClient.GetInstance.UpdateReceiveStateSync(vcode, cvrID, mallId);

            //2.0升级  需要dataSourceId，默认web
            //Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(dataSourceId) 获取ChangePlatform
            var response = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(new UseCouponParam()
            {
                MallID = mallId,
                MallName = mallName,
                UseShopID = shopId,
                UseShopName = shopName,
                ChangeChannel = v,
                ChangePlatform = CouponChangePlatformV2.Web,
                UseInfoList = new List<UseCoupon_Input> { new UseCoupon_Input { VCode = vcode } },
                OperatorID = opId,
                OperatorName = opName
            }
            );
            var res = new 
            {
                Code = (Coupon.API.ClientCode.APIClientCode)response.Code,
                response.Message
            };
           
            //var res1 = Mc.CardVoucher.Service.Client.APIClient.GetInstance.VerificationSync(new CardVoucher.ContractModel.VerificationParam()
            //{
            //    mallID = mallId,
            //    mobile = mobile,
            //    operatorID = opId,
            //    operatorMallID = mallId,
            //    operatorMallName = mallName,
            //    operatorName = opName,
            //    operatorShopID = shopId,
            //    operatorShopName = shopName,
            //    vcode = vcode,
            //    verificationSource = v
            //});
            return Newtonsoft.Json.JsonConvert.SerializeObject(res);
        }

        /// <summary>
        /// 更新券领取状态
        /// </summary>
        /// <param name="vcode"></param>
        /// <param name="cvrID"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpGet]
        public APIResponse UpdateCouponReceiveState(string vcode, long cvrID, long mallId)
        {
            //2.0升级
            var param = new ReceiveByVCodeParam()
            {
                MallID = mallId,
                VCodeList = new List<string>() { vcode }
            };
            var result = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.ReceiveByVCode(param);
            return result;
        }
    }
}
