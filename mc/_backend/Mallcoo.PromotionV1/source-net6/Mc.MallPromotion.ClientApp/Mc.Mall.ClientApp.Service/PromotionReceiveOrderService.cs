using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
//using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 优惠领券相关
    /// </summary>
    public class PromotionReceiveOrderService
    {
        private readonly PromotionUserReceiveOrderRepo promotionUserReceiveOrderRepo;

        private readonly PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo;
        public PromotionReceiveOrderService(PromotionUserReceiveOrderRepo promotionUserReceiveOrderRepo,
            PromotionUserReceiveDetailRepo promotionUserReceiveDetailRepo)
        {
            this.promotionUserReceiveOrderRepo = promotionUserReceiveOrderRepo;
            this.promotionUserReceiveDetailRepo = promotionUserReceiveDetailRepo;
        }

        #region 查询用户优惠领取情况
        /// <summary>
        /// 查询用户优惠领取情况
        /// </summary>
        /// <param name="request">领取入参</param>
        /// <returns></returns>
        public async Task<GetReceiveOrderResponse> GetUserReceiveStatus(GetReceiveOrderRequest request,long userID)
        {
            var result = new GetReceiveOrderResponse();
            var model = new GetReceiveOrderModel();
            model.ReceiveStatus = 4;
            #region 参数判断
            if (request == null || request.ReceiveOrderID < 1 || string.IsNullOrEmpty(request.BussinessID) || userID < 1)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #endregion

            #region 查询订单详细
            var receiveOrder = await promotionUserReceiveOrderRepo.GetAsync(request.ReceiveOrderID);
            if(receiveOrder != null && receiveOrder.ID > 0)
            {
                if(receiveOrder.UserID != userID || !receiveOrder.BussinessID.Equals(request.BussinessID))
                {
                    result.Code = CodeEnum.ParamsError.GetValue();
                    result.Message = CodeEnum.ParamsError.GetDesc();
                    return result;
                }
                if(receiveOrder.ExecuteStatus == Enum.PromotionExecuteStatus.Queue || receiveOrder.ExecuteStatus == Enum.PromotionExecuteStatus.Executing)
                {
                    model.ReceiveStatus = 4;
                }
                else if(receiveOrder.ExecuteStatus == Enum.PromotionExecuteStatus.Failure)
                {
                    model.ReceiveStatus = 2;
                }
                else
                {
                    var receiveDetailList = await promotionUserReceiveDetailRepo.GetListByOrderID(request.ReceiveOrderID, receiveOrder.MallID, receiveOrder.UserID);
                    if( receiveDetailList!=null && receiveDetailList.Count > 0)
                    {
                        if(receiveDetailList.Exists(x => x.ReceiveStatus == Enum.PromotionExecuteStatus.Queue || x.ReceiveStatus == Enum.PromotionExecuteStatus.Executing))
                        {
                            model.ReceiveStatus = 4;
                        }
                        else if(receiveDetailList.Count(x => x.ReceiveStatus == Enum.PromotionExecuteStatus.Success) == receiveDetailList.Count)
                        {
                            model.ReceiveStatus = 1;
                        }
                        else if (receiveDetailList.Count(x => x.ReceiveStatus == Enum.PromotionExecuteStatus.Failure) == receiveDetailList.Count)
                        {
                            model.ReceiveStatus = 2;
                        }
                        else
                        {
                            model.ReceiveStatus = 3;
                        }
                    }
                }
            }
            #endregion

            result.Data = model;

            return result;
        }
        #endregion

    }
}
