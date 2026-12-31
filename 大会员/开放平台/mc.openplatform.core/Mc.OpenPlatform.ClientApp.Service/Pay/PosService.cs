using EmitMapper;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Entity;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Param;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Protocol.LaKaLa.Std;

namespace Mc.OpenPlatform.ClientApp.Service.Pay
{
    public class PosService
    {
        #region 实例化
       
        private static readonly Lazy<PosService> lazy = new Lazy<PosService>(()=> { return new PosService(); });
        public static PosService Instance {
            get
            {
                return lazy.Value;
            }
        }
        #endregion

        #region 1.创建订单【OrderAdd】
        /// <summary>
        /// 生成拉卡拉订单  一天2300次
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse<PosOrderModel>> OrderAdd(PosOrderParam request)
        {
            var response = new APIResponse<PosOrderModel>() { Code = (int)ClientCode.Success };
            try
            {
                var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaCreate(new PayCenter.Protocol.LaKaLa.Std.CreateOrderRequest()
                {
                    Amount = request.Amount,
                    PosId = request.PosID,
                    CashierId = request.CashierID,
                    DevelopShopid = request.DevShopID,
                    MallCardNo = request.MallCardNo,
                    PosOrderId = request.PosOrderID,
                    MallId=request.MallID,
                });
                response.Code = PayResponse.Code;
                response.Message = PayResponse.Message;
                if (PayResponse.Code != (int)ClientCode.Success || PayResponse.Data == null)
                {
                    return response;
                }
                response.Data = new PosOrderModel()
                {
                    CreatedTime = PayResponse.Data.CreateTime,
                    OrderID = PayResponse.Data.OrderId
                };
                return response;
            }
            catch (Exception ex)
            {

                throw;
            }
           
        }
        #endregion

        #region  2.订单同步【OrderSync】
        /// <summary>
        /// 同步订单信息  一天2000次
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> OrderSync(SyncOrderParam request)
        {
            var response = new APIResponse() { Code = (int)ClientCode.Success };
            List<PayCenter.Protocol.LaKaLa.Std.Coupon> couponList = null;
            if (request.CouponList != null && request.CouponList.Count > 0)
            {
                couponList = new List<PayCenter.Protocol.LaKaLa.Std.Coupon>();
                foreach (var item in request.CouponList)
                {
                    couponList.Add(new Mc. PayCenter.Protocol.LaKaLa.Std.Coupon() { Discount = item.Discount, VCode = item.VCode });
                }
            }
            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaSyncOrder(new PayCenter.Protocol.LaKaLa.Std.SyncOrderRequest()
            {
                Coupons = couponList,
                OrderId = request.OrderID,
                PayableAmount = request.PayableAmount,
                TotalDiscount = request.TotalDiscount
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            return response;
        }

        #endregion

        #region 3.订单支付结果通知【OrderInform】
        /// <summary>
        /// 订单支付结果通知  一天2000次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> OrderInform(OrderInformParam request)
        {
            var response = new APIResponse() { Code = (int)ClientCode.Success };
           
            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaSyncPayResult(new SyncPayResultRequest()
            {
                OrderId=request.OrderID,
                PaymentAmount=request.PaymentAmount,
                PayMethod=request.PayMethod,
                PayTime=request.PayTime,
                PayType=request.PayType,
                TradeSerialNo=request.TradeSerialNo,
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            return response;
        }
        #endregion

        #region 4.订单查询【OrderRecords】
        /// <summary>
        /// 订单查询  一天500次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>

        public async Task<APIResponse<OrderInfoResponseModel>> OrderRecords(OrderRecordsParam request)
        {
            var response = new APIResponse<OrderInfoResponseModel>() { Code = (int)ClientCode.Success };
            var req = new OrderQueryRequest()
            {
                DevelopShopId = request.DevShopID,
                MinId = request.MinID,
                TradeSerialNo = request.TradeSerialNo,
                OrderId = request.OrderID,
                PageSize = request.PageSize,
                PayEndTime = request.PayEndTime,
                PayMethod = request.PayMethod,
                PayStartTime = request.PayStartTime,
                PosId = request.PosID,
                SearchEndTime = request.SearchEndTime,
                SearcStartTime = request.SearchStartTime,
                Statues = request.Status,
                 PayType=request.PayType,
            };

            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaOrderQuery(req);
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            if (PayResponse.Code != (int)ClientCode.Success || PayResponse.Data == null)
            {
                return response;
            }
            var model = new OrderInfoResponseModel();
            if (PayResponse.Data.Data == null || PayResponse.Data.Data.Count <= 0)
            {
                model.Count = 0;
                model.OrderInfoList = null;
                response.Data = model;
                response.Message = "暂无数据！";
                return response;
            }

          
            model.Count= PayResponse.Data.Count;
            model.OrderInfoList= PayResponse.Data.Data.Select(x => new OrderInfoModel()
            {
                DevShopID = x.DevelopShopId,
                Amount = x.Amount,
                CashierID = x.CashierId,
                CouponList = (x.Coupons == null || x.Coupons.Count <= 0) ? null : x.Coupons.Select(y => new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Pay.Entity.Coupon() { Discount = y.Discount, VCode = y.VCode }).ToList(),
                CreatTime = x.CreatTime,
                MallCardNo = x.MallCardNo,
                OrderID = x.OrderId,
                PayableAmount = x.PayableAmount,
                PaymentAmount = x.PaymentAmount,
                PayMethod = x.PayMethod,
                PayTime = x.PayTime,
                PayType = x.PayType,
                PosOrderID = x.PosOrderId,
                PostID = x.PostId,
                Status = x.Statues,
                TotalDiscount = x.TotalDiscount,
                TradeSerialNo = x.TradeSerialNo,
            }).ToList();
            response.Data = model;
            return response;
        }
        #endregion

        #region 5.退款单创建【RefundAdd】
        /// <summary>
        /// 退款单创建  一天10次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>

        public async Task<APIResponse<RefundModel>> RefundAdd(RefundParam request)
        {
            var response = new APIResponse<RefundModel>() { Code = (int)ClientCode.Success };
            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaRefund(new RefundRequest()
            {
                CashierId=request.CashierID,
                DevelopShopId=request.DevShopID,
                OrderId=request.OrderID,
                OutRefundId=request.OutRefundID,
                PosId=request.PosID,
                ReturnAmount=request.ReturnAmount,
                ReturnMethod=request.ReturnMethod,
                MallId=request.MallID,
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            if (PayResponse.Code != (int)ClientCode.Success || PayResponse.Data == null)
            {
                return response;
            }
            response.Data = new RefundModel() { CreateTime=PayResponse.Data.CreateTime, RefundID=PayResponse.Data.RefundId };
            return response;
        }
        #endregion

        #region 6.退款单退款结果通知【RefundInform】
        /// <summary>
        /// 退款单退款结果通知  一天10次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>

        public async Task<APIResponse> RefundInform(RefundResultParam request)
        {
            var response = new APIResponse() { Code = (int)ClientCode.Success };

            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaSyncRefundResult(new RefundResultRequest()
            {
                 RefundId=request.RefundID,
                 RefundOrderId=request.RefundOrderID,
                 Statues=request.Status
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            return response;
        }
        #endregion

        #region 7.退款单查询【RefundRecords】
        /// <summary>
        /// 退款单查询  一天10次
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>

        public async Task<APIResponse<RefundInfoResponseModel>> RefundRecords(RefundQueryParam request)
        {
            var response = new APIResponse<RefundInfoResponseModel>() { Code = (int)ClientCode.Success };
            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaRefundQuery(new RefundQueryRequest()
            {
                RefundId=request.RefundID,
                DevlopShopId=request.DevShopID,
                MinId=request.MinID,
                PageSize=request.PageSize,
                PosId=request.PosID,
                ReturnId=request.ReturnID,
                SearchEndTime=request.SearchEndTime,
                SearchStartTime=request.SearchStartTime,
                Statues=request.Status,
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            if (PayResponse.Code != (int)ClientCode.Success || PayResponse.Data == null)
            {
                return response;
            }
            var model = new RefundInfoResponseModel();
            if (PayResponse.Data.Data == null || PayResponse.Data.Data.Count <= 0)
            {
                model.Count = 0;
                model.OrderInfoList = null;
                response.Data = model;
                response.Message = "暂无数据！";
                return response;
            }
            model.Count= PayResponse.Data.Count;
            model.OrderInfoList= PayResponse.Data.Data.Select(x => new RefundInfoModel()
            {
                Status = x.Statues,
                ReturnID = x.ReturnId,
                PosID = x.PosId,
                CashierID = x.CashierId,
                CreateTime = x.CreateTime,
                DevShopID = x.DevlopShopId,
                OutRefundID = x.OutRefundId,
                RefundAmount = x.RefundAmount,
                RefundOrderID = x.RefundOrderId,
                ReturnMethod = x.ReturnMethod,
            }).ToList();

            response.Data = model;
          
            return response;
        }
        #endregion

        #region 8.订单取消

        /// <summary>
        /// 同步订单信息  一天200次
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<APIResponse> OrderCancel(OrderCancelParam request)
        {
            var response = new APIResponse() { Code = (int)ClientCode.Success };
            var PayResponse = await Mc.PayCenter.Client.PayService.Instance.LakalaCancelOrder(new CancelOrderRequest()
            {
                OrderId = request.OrderID
            });
            response.Code = PayResponse.Code;
            response.Message = PayResponse.Message;
            return response;
        }



        #endregion
    }
}
