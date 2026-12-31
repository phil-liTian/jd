using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动订单
    /// </summary>
    public class ActOrderService
    {
        #region 
        /// <summary>
        /// 活动订单
        /// </summary>
        private readonly PromotionOrderRepo activityRepo;
        private readonly ActivityOrderService orderSer;
        public ActOrderService(PromotionOrderRepo activityRepo, ActivityOrderService orderSer)
        {
            this.activityRepo = activityRepo;
            this.orderSer = orderSer;
        }
        #endregion


        #region 查询支付结果
        /// <summary>
        /// 查询支付结果
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> GetPayResult(GetPayResultRequest request)
        {
            var result = new ResponseModel();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            var orderEn = await activityRepo.GetOrderByOrderNo(orderNo: request.OrderNo);
            if (orderEn == null)
            {
                result.Code = CodeEnum.ActivityOrderNotExist.GetValue();
                result.Message = CodeEnum.ActivityOrderNotExist.GetDesc();
                return result;
            }
            var getPayOrderStateRequest = new PayCenter.Protocol.Std.OrderQueryRequest()
            {
                MallId = orderEn.MallID,
                OrderNo = orderEn.PayCenterOrderID
            };
            try
            {
                var payResult = await Mc.PayCenter.Client.PayService.Instance.OrderStateQueryAsync(getPayOrderStateRequest);
                if (payResult != null && payResult.Code == 1 && payResult.Data != null) {
                    var callBackRequest = new Mc.PayCenter.Protocol.Std.AppPayNotify()
                    {
                         PayOrderId = orderEn.PayCenterOrderID,
                    };
                    //await orderSer.PayOrderCallBack(payResult.Data);
                }
            }
            catch
            {

            }
            return result;
        }
        #endregion

        
    }
}
