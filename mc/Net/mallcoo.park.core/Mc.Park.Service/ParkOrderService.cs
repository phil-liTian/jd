using Mc.Mall.Code;

using Mc.Park.Service.ContractModel;
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Enum;
using Mc.Park.DiscountService.ContractModel;
using Mc.InvoiceCenter.Client;
using Mc.InvoiceCenter.Enum;
using MongoDB.Driver;
using MongoDB.Bson;
using MallCoo.Framework.MongoDB;
using Mc.PayCenter.Protocol.Std;
using Mc.PayCenter.Client;
using Mc.CouponCenter.Enum;
using System.Runtime;
using Mc.Park.Entity.dingzhi;
using Newtonsoft.Json.Linq;

namespace Mc.Park.Service
{
    public class ParkOrderService : BasicParkService
    {
        protected static ParkDeduService parkDeduService = new ParkDeduService();
        protected static ParkFeeService parkFeeServiceTemp = new ParkFeeService();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<GetPayCenterResponse> HandlePayCenterOrderStateTemp()
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            List<string> orderTradeNoList = "tde_park0_13463B911329371337842,tde_park0_13463B910696371337850,tde_park0_13463B910073371337856,tde_park0_13463B911372371337844,tde_park0_13463B910045371337860,tde_park0_13463B910535371337866,tde_park0_13463B911319371337872,tde_park0_13463B910654371337876,tde_park0_13463B910950371337882,tde_park0_13463B910815371337897,tde_park0_13463B910675371337902,tde_park0_13463B911315371337909,tde_park0_13463B910645371337914,tde_park0_13463B910799371337916,tde_park0_13463B910070371337923,tde_park0_13463B911070371337915,tde_park0_13463B910760371337929,tde_park0_13463B911108371337927,tde_park0_13463B911357371337933,tde_park0_13463B910260371337949,tde_park0_13463B911476371337952,tde_park0_13463B910073371337946,tde_park0_13463B910478371337957,tde_park0_13463B910687371337962,tde_park0_13463B910775371337984,tde_park0_13463B910696371337983,tde_park0_13463B910131371337975,tde_park0_13463B911407371337965,tde_park0_13463B911176371337989,tde_park0_13463B911850371337972,tde_park0_13463B910024371337997,tde_park0_13463B910032371338001,tde_park0_13463B910041371338000,tde_park0_13463B911357371338007,tde_park0_13463B910704371338008,tde_park0_13463B911108371338013,tde_park0_13463B911602371338025,tde_park0_13463B911152371338026,tde_park0_13463B911108371338027,tde_park0_13463B911155371338044,tde_park0_13463B911072371338054,tde_park0_13463B910260371338039,tde_park0_13463B911572371338048,tde_park0_13463B910977371338051,tde_park0_13463B911958371338058,tde_park0_13463B910535371338093,tde_park0_13463B911357371338091,tde_park0_13463B910692371338099,tde_park0_13463B910345371338107,tde_park0_13463B910877371338102,tde_park0_13463B911092371338105,tde_park0_13463B910073371338115,tde_park0_13463B910743371338125,tde_park0_13463B910478371338124,tde_park0_13463B911597371338122,tde_park0_13463B910560371338127,tde_park0_13463B910899371338112,tde_park0_13463B910760371338136,tde_park0_13463BA10694371341805,tde_park0_13463BA11958371341902,tde_park0_13463BA10963371341905,tde_park0_13463BA11273371341910,tde_park0_13463BA10841371341911,tde_park0_13463BA11609371341920,tde_park0_13463BA11592371341934,tde_park0_13463BA10041371341945,tde_park0_13463BA10658371341946,tde_park0_13463BA10963371341956,tde_park0_13463BA11072371341984,tde_park0_13463BA10073371341990,tde_park0_13463BA10260371342001,tde_park0_13463BA10760371342003,tde_park0_13463BA10776371342004,tde_park0_13463BA10440371342012,tde_park0_13463BA10540371342021,tde_park0_13463BA10704371342041,tde_park0_13463BA10260371342045,tde_park0_13463BA11072371342061,tde_park0_13463BA10975371342080,tde_park0_13463BA11291371342090,tde_park0_13463BA11072371342110,tde_park0_13463BA10841371342102,tde_park0_13463BA11321371342107,tde_park0_13463BA10041371342127,tde_park0_13463BA10704371342138,tde_park0_13463BA10208371342139,tde_park0_13463BA11291371342143,tde_park0_13463BA10694371342142,tde_park0_13463BA10126371342144,tde_park0_13463BA10073371342150,tde_park0_13463BA11083371342152,tde_park0_13463BA10554371342156,tde_park0_13463BA10502371342165,tde_park0_13463BA11072371342168,tde_park0_13463BA10799371342179,tde_park0_13463BA11359371342190,tde_park0_13463BA10963371342193,tde_park0_13463BA10024371342234,tde_park0_13463BA10735371342233,tde_park0_13463BA10041371342238".Split(',').ToList();
            StringBuilder sbString = new StringBuilder();
            try
            {
                OrderQueryRequest request = new OrderQueryRequest();
                //根据订单号修改通知状态，然后进行通知（根据支付中心交易情况进行）
                var length = orderTradeNoList.Count;
                for (int i = 0; i < length; i++)
                {
                    var OrderTradeNo = orderTradeNoList[i];
                    //
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == OrderTradeNo && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.Success).Set(u => u.ParkOrderStatus, ParkOrderStatus.Success)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                }
            }
            catch (Exception ex)
            {
            }
            result.Message = sbString.ToString();
            result.Code = -1;
            return result;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<GetPayCenterResponse> HandlePayCenterOrderState()
        {
            List<string> orderTradeNoList = "tde_park0_13463B911329371337842,tde_park0_13463B910696371337850,tde_park0_13463B910073371337856,tde_park0_13463B911372371337844,tde_park0_13463B910045371337860,tde_park0_13463B910535371337866,tde_park0_13463B911319371337872,tde_park0_13463B910654371337876,tde_park0_13463B910950371337882,tde_park0_13463B910815371337897,tde_park0_13463B910675371337902,tde_park0_13463B911315371337909,tde_park0_13463B910645371337914,tde_park0_13463B910799371337916,tde_park0_13463B910070371337923,tde_park0_13463B911070371337915,tde_park0_13463B910760371337929,tde_park0_13463B911108371337927,tde_park0_13463B911357371337933,tde_park0_13463B910260371337949,tde_park0_13463B911476371337952,tde_park0_13463B910073371337946,tde_park0_13463B910478371337957,tde_park0_13463B910687371337962,tde_park0_13463B910775371337984,tde_park0_13463B910696371337983,tde_park0_13463B910131371337975,tde_park0_13463B911407371337965,tde_park0_13463B911176371337989,tde_park0_13463B911850371337972,tde_park0_13463B910024371337997,tde_park0_13463B910032371338001,tde_park0_13463B910041371338000,tde_park0_13463B911357371338007,tde_park0_13463B910704371338008,tde_park0_13463B911108371338013,tde_park0_13463B911602371338025,tde_park0_13463B911152371338026,tde_park0_13463B911108371338027,tde_park0_13463B911155371338044,tde_park0_13463B911072371338054,tde_park0_13463B910260371338039,tde_park0_13463B911572371338048,tde_park0_13463B910977371338051,tde_park0_13463B911958371338058,tde_park0_13463B910535371338093,tde_park0_13463B911357371338091,tde_park0_13463B910692371338099,tde_park0_13463B910345371338107,tde_park0_13463B910877371338102,tde_park0_13463B911092371338105,tde_park0_13463B910073371338115,tde_park0_13463B910743371338125,tde_park0_13463B910478371338124,tde_park0_13463B911597371338122,tde_park0_13463B910560371338127,tde_park0_13463B910899371338112,tde_park0_13463B910760371338136,tde_park0_13463BA10694371341805,tde_park0_13463BA11958371341902,tde_park0_13463BA10963371341905,tde_park0_13463BA11273371341910,tde_park0_13463BA10841371341911,tde_park0_13463BA11609371341920,tde_park0_13463BA11592371341934,tde_park0_13463BA10041371341945,tde_park0_13463BA10658371341946,tde_park0_13463BA10963371341956,tde_park0_13463BA11072371341984,tde_park0_13463BA10073371341990,tde_park0_13463BA10260371342001,tde_park0_13463BA10760371342003,tde_park0_13463BA10776371342004,tde_park0_13463BA10440371342012,tde_park0_13463BA10540371342021,tde_park0_13463BA10704371342041,tde_park0_13463BA10260371342045,tde_park0_13463BA11072371342061,tde_park0_13463BA10975371342080,tde_park0_13463BA11291371342090,tde_park0_13463BA11072371342110,tde_park0_13463BA10841371342102,tde_park0_13463BA11321371342107,tde_park0_13463BA10041371342127,tde_park0_13463BA10704371342138,tde_park0_13463BA10208371342139,tde_park0_13463BA11291371342143,tde_park0_13463BA10694371342142,tde_park0_13463BA10126371342144,tde_park0_13463BA10073371342150,tde_park0_13463BA11083371342152,tde_park0_13463BA10554371342156,tde_park0_13463BA10502371342165,tde_park0_13463BA11072371342168,tde_park0_13463BA10799371342179,tde_park0_13463BA11359371342190,tde_park0_13463BA10963371342193,tde_park0_13463BA10024371342234,tde_park0_13463BA10735371342233,tde_park0_13463BA10041371342238".Split(',').ToList();
            orderTradeNoList = new List<string>()
            {
                "tde_park0_13463B91029610026305"
            };
            GetPayCenterResponse result = new GetPayCenterResponse();
            try
            {
                OrderQueryRequest request = new OrderQueryRequest();
                //根据订单号修改通知状态，然后进行通知（根据支付中心交易情况进行）
                var length = orderTradeNoList.Count;
                for (int i = 0; i < length; i++)
                {
                    var OrderTradeNo = orderTradeNoList[i];
                    //
                    request.OrderNo = OrderTradeNo;
                    var temp = await PayService.Instance.OrderStateQueryAsync(request);
                    result.Code = temp.Code;
                    result.Message = temp.Message;
                    result.Data = new PayCenterOrderStatus()
                    {
                        PayOrderState = Mc.Park.Service.ContractModel.PayState.None,
                        ExternCallStatus = Enum.ExternCallStatus.NotCall,
                        ParkOrderStatus = Enum.ParkOrderStatus.WaitPay
                    };
                    if (temp.Code == 1 && temp.Data != null)
                    {
                        result.Data = new PayCenterOrderStatus()
                        {
                            PayOrderState = (Mc.Park.Service.ContractModel.PayState)(temp.Data.PayOrderState.GetValue()),
                            ExternCallStatus = Enum.ExternCallStatus.NotCall
                        };
                        //订单支付成功状态：支付中心成功和支付中心免密成功
                        var isSuc = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Success || temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.NoSecAccept);
                        if (isSuc)
                        {
                            var notify = temp.Data;
                            var isCalling = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.OrderTradeNo == OrderTradeNo && x.ExternCallStatus == ExternCallStatus.Calling
                , x => x.Set(u => u.ExternCallStatus, ExternCallStatus.NotCall).Set(u => u.OrderStatus, PayOrderStatus.WaitPay)
                .Set(u => u.UpdateTime, DateTime.Now)
                , writeConcern: WriteConcern.Acknowledged);
                            if (isCalling == null)
                            {
                                continue;
                            }
                            await parkFeeServiceTemp.PayParkFeeNotifyV2(OrderTradeNo, (double)(notify.PayOrderAmount * (decimal)100.0), notify.TransactionId, notify.PaymentTime,
                (PayType)notify.Channel, user_id: notify.Buyer, payOrderId: notify.PayOrderId, isParkSelf: true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.Message;
            }
            return result;
        }

        public async Task<GetPayCenterResponse> GetPayCenterOrderState_New(string OrderTradeNo, int Count)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            try
            {
                OrderQueryRequest request = new OrderQueryRequest()
                {
                    OrderNo = OrderTradeNo
                };
                var temp = await PayService.Instance.OrderStateQueryAsync(request);
                result.Code = temp.Code;
                result.Message = temp.Message;
                result.Data = new PayCenterOrderStatus()
                {
                    PayOrderState = Mc.Park.Service.ContractModel.PayState.None,
                    ExternCallStatus = Enum.ExternCallStatus.NotCall,
                    ParkOrderStatus = Enum.ParkOrderStatus.WaitPay
                };
                if (temp.Code == 1 && temp.Data != null)
                {
                    result.Data = new PayCenterOrderStatus()
                    {
                        PayOrderState = (Mc.Park.Service.ContractModel.PayState)(temp.Data.PayOrderState.GetValue()),
                        ExternCallStatus = Enum.ExternCallStatus.NotCall
                    };
                    //订单支付成功状态：支付中心成功和支付中心免密成功
                    var isSuc = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Success || temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.NoSecAccept);
                    var isColsed = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Closed);
                    string desc = $"业务系统--->未收到支付中心支付结果通知，向支付中心发起查询，查询支付结果（{(isSuc ? "已支付" : (isColsed ? "交易关闭" : "未支付"))}）";
                    ParkFeeOrderLog log = new ParkFeeOrderLog(OrderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    if (isSuc)//进行通知
                    {
                        var notify = temp.Data;
                        ParkFeeService parkFeeService = new ParkFeeService();
                        var res = await parkFeeService.PayParkFeeNotifyV2(OrderTradeNo, (double)(notify.PayOrderAmount * (decimal)100.0), notify.TransactionId, notify.PaymentTime,
                (PayType)notify.Channel, user_id: notify.Buyer, payOrderId: notify.PayOrderId, isParkSelf: true);
                        if (res.Code != 0)//通知成功的时候返回的是0
                        {
                            if (res.Code == Code.CodeEnum.NotifyCalling.GetValue())
                            {
                                result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                            }
                            else if (res.Code == Code.CodeEnum.ParkOrderCompleted.GetValue())
                            {
                                var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                result.Data.ExternCallStatus = order.ExternCallStatus;
                                result.Data.ParkOrderStatus = order.ParkOrderStatus;
                            }
                            result.Code = res.Code;
                            return result;
                        }
                    }
                    else if (isColsed)
                    {
                        result.Data.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
                        //修改返回值，提供C端逻辑使用
                        result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                        result.Code = -1;
                        return result;
                    }
                }


                if (Count >= 5)
                {
                    ParkFeeOrder order = new ParkFeeOrder();
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo);

                    //如果订单为非待支付，则返回
                    if (order.ParkOrderStatus != Enum.ParkOrderStatus.WaitPay)
                    {
                        result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                        result.Message = Code.CodeEnum.ParkOrderCompleted.GetDesc();
                        return result;
                    }

                    order.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                    string desc = $"业务系统--->线上停车场订单完结，更新订单状态为：交易失败";
                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(OrderTradeNo, 0, $"交易失败，订单准备回滚", "");

                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 查询支付中心，支付单状态
        /// </summary>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public async Task<GetPayCenterResponse> HandlePayCenterOrderState(string OrderTradeNo)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            try
            {
                OrderQueryRequest request = new OrderQueryRequest()
                {
                    OrderNo = OrderTradeNo
                };
                bool isFinish = false;
                int retryCount = 5;
                for (int i = 0; (i < retryCount) && !isFinish; i++)
                {
                    PayResponse<Mc.PayCenter.Protocol.Std.Responses.PayOrderStatus> temp = new PayResponse<Mc.PayCenter.Protocol.Std.Responses.PayOrderStatus>();
                    try
                    {
                        temp = await PayService.Instance.OrderStateQueryAsync(request);
                        result.Code = temp.Code;
                        result.Message = temp.Message;
                        result.Data = new PayCenterOrderStatus()
                        {
                            PayOrderState = Mc.Park.Service.ContractModel.PayState.None,
                            ExternCallStatus = Enum.ExternCallStatus.NotCall,
                            ParkOrderStatus = Enum.ParkOrderStatus.WaitPay
                        };
                        if (temp.Code == 1 && temp.Data != null)
                        {
                            result.Data = new PayCenterOrderStatus()
                            {
                                PayOrderState = (Mc.Park.Service.ContractModel.PayState)(temp.Data.PayOrderState.GetValue()),
                                ExternCallStatus = Enum.ExternCallStatus.NotCall
                            };
                            //订单支付成功状态：支付中心成功和支付中心免密成功
                            var isSuc = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Success || temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.NoSecAccept);
                            var isColsed = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Closed);
                            string desc = $"业务系统--->未收到支付中心支付结果通知，向支付中心发起查询，查询支付结果（{(isSuc ? "已支付" : (isColsed ? "交易关闭" : "未支付"))}）";
                            ParkFeeOrderLog log = new ParkFeeOrderLog(OrderTradeNo, desc);
                            await parkFeeOrderLogRepo.InsertAsync(log);

                            if (isSuc)//进行通知
                            {
                                var notify = temp.Data;
                                ParkFeeService parkFeeService = new ParkFeeService();
                                var res = await parkFeeService.PayParkFeeNotifyV2(OrderTradeNo, (double)(notify.PayOrderAmount * (decimal)100.0), notify.TransactionId, notify.PaymentTime,
                        (PayType)notify.Channel, user_id: notify.Buyer, payOrderId: notify.PayOrderId, isParkSelf: true, AppId: notify.Buyer);
                                if (res.Code != 0)//通知成功的时候返回的是0
                                {
                                    if (res.Code == Code.CodeEnum.NotifyCalling.GetValue())
                                    {
                                        result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                                        //正在通知，则增加一次查询
                                        retryCount++;
                                        if(retryCount > 15)
                                        {
                                            isFinish = true;
                                            result.Code = -2;//重试次数超过15次
                                            return result;
                                        }
                                    }
                                    else if (res.Code == Code.CodeEnum.ParkOrderCompleted.GetValue())
                                    {
                                        var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                        result.Data.ExternCallStatus = order.ExternCallStatus;
                                        result.Data.ParkOrderStatus = order.ParkOrderStatus;
                                        result.Code = res.Code;//订单已完成 1163
                                        return result;
                                    }
                                    else
                                    {
                                        result.Code = res.Code;
                                        return result;
                                    }
                                }
                                else
                                {
                                    return result;
                                }
                            }
                            else if (isColsed)
                            {
                                isFinish = true;

                                result.Data.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
                                //修改返回值，提供C端逻辑使用
                                result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                                result.Code = -1;
                                return result;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                        result.Message = ex.Message;
                    }

                    //延迟等待
                    if (!isFinish)
                    {
                        await Task.Delay(1200);
                    }
                }
                if(!isFinish && retryCount >= 5)
                {
                    ParkFeeOrder order = new ParkFeeOrder();
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo);

                    //如果订单为非待支付，则返回
                    if (order.ParkOrderStatus != Enum.ParkOrderStatus.WaitPay)
                    {
                        result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                        result.Message = Code.CodeEnum.ParkOrderCompleted.GetDesc();
                        return result;
                    }

                    order.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
                    await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

                    string desc = $"业务系统--->线上停车场订单完结，更新订单状态为：交易失败";
                    ParkFeeOrderLog log = new ParkFeeOrderLog(order, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    // 创建退款单
                    await parkDeduService.CreateRefundOrder(OrderTradeNo, 0, $"交易失败，订单准备回滚", "");

                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }
        /// <summary>
        /// 失败订单处理
        /// </summary>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public async Task<GetPayCenterResponse> HandleFail(string OrderTradeNo)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            ParkFeeOrder order = new ParkFeeOrder();
            order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            //如果订单为非待支付，则返回
            if (order.ParkOrderStatus != Enum.ParkOrderStatus.WaitPay)
            {
                result.Code = Code.CodeEnum.ParkOrderCompleted.GetValue();
                result.Message = Code.CodeEnum.ParkOrderCompleted.GetDesc();
                return result;
            }

            order.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, order, writeConcern: WriteConcern.Acknowledged);

            string desc = $"业务系统--->线上停车场订单完结，更新订单状态为：交易失败";
            ParkFeeOrderLog log = new ParkFeeOrderLog(order, desc);
            await parkFeeOrderLogRepo.InsertAsync(log);
            // 创建退款单
            await parkDeduService.CreateRefundOrder(OrderTradeNo, 0, $"交易失败，订单准备回滚", "");
            return result;
        }

        /// <summary>
        /// 查询支付中心，支付单状态
        /// </summary>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public async Task<GetPayCenterResponse> GetPayCenterOrderState(string OrderTradeNo)
        {
            GetPayCenterResponse result = new GetPayCenterResponse();
            try
            {
                OrderQueryRequest request = new OrderQueryRequest()
                {
                    OrderNo = OrderTradeNo
                };
                var temp = await PayService.Instance.OrderStateQueryAsync(request);
                result.Code = temp.Code;
                result.Message = temp.Message;
                result.Data = new PayCenterOrderStatus()
                {
                    PayOrderState = Mc.Park.Service.ContractModel.PayState.None,
                    ExternCallStatus = Enum.ExternCallStatus.NotCall,
                    ParkOrderStatus = Enum.ParkOrderStatus.WaitPay
                };
                if (temp.Code == 1 && temp.Data != null)
                {
                    result.Data = new PayCenterOrderStatus()
                    {
                        PayOrderState = (Mc.Park.Service.ContractModel.PayState)(temp.Data.PayOrderState.GetValue()),
                        ExternCallStatus = Enum.ExternCallStatus.NotCall
                    };
                    //订单支付成功状态：支付中心成功和支付中心免密成功
                    var isSuc = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Success || temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.NoSecAccept);
                    var isColsed = (temp.Data.PayOrderState == PayCenter.Enum.Std.PayState.Closed);
                    string desc = $"业务系统--->未收到支付中心支付结果通知，向支付中心发起查询，查询支付结果（{(isSuc? "已支付" : (isColsed? "交易关闭" : "未支付"))}）";
                    ParkFeeOrderLog log = new ParkFeeOrderLog(OrderTradeNo, desc);
                    await parkFeeOrderLogRepo.InsertAsync(log);
                    if (isSuc)//进行通知
                    {
                        var notify = temp.Data;
                        ParkFeeService parkFeeService = new ParkFeeService();
                        var res = await parkFeeService.PayParkFeeNotifyV2(OrderTradeNo, (double)(notify.PayOrderAmount * (decimal)100.0), notify.TransactionId, notify.PaymentTime,
                (PayType)notify.Channel, user_id: notify.Buyer, payOrderId: notify.PayOrderId, isParkSelf: true, AppId: notify.AppId);
                        if (res.Code != 0)//通知成功的时候返回的是0
                        {
                            if(res.Code == Code.CodeEnum.NotifyCalling.GetValue())
                            {
                                result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                            }
                            else if (res.Code == Code.CodeEnum.ParkOrderCompleted.GetValue())
                            {
                                var order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                                result.Data.ExternCallStatus = order.ExternCallStatus;
                                result.Data.ParkOrderStatus = order.ParkOrderStatus;
                            }
                            result.Code = res.Code;
                            return result;
                        }
                    }
                    else if(isColsed)
                    {
                        result.Data.ParkOrderStatus = Enum.ParkOrderStatus.Fail;
                        //修改返回值，提供C端逻辑使用
                        result.Data.ExternCallStatus = Enum.ExternCallStatus.Calling;
                        result.Code = -1;
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }
            return result;
        }


        public async Task<GetParkOrderDetailResponse> GetParkFeeOrderDetailV3(long mallID, long orderID, string OrderTradeNo = "", long uid = 0, string UUID = "")
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            //增加OrderTradeNo条件，edit by wulefu 2018-04-26
            if (orderID > 0)
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(OrderTradeNo))
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                }
            }

            if ((order.UID != uid && string.IsNullOrWhiteSpace(UUID)) || (!string.IsNullOrWhiteSpace(UUID) && order.UUID != UUID && order.UID == 0))
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }
            var park = await parkRepo.GetAsync(x => x.ID == order.ParkID && x.MallID == mallID);
            var parktel = park == null || string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();
            result.Data = GetParkFeeOrderDetailData(order, park == null ? 15 : park.DelayTime, parktel);

            if (order.DeductionDetails?.Count > 0)
            {
                result.Data.RightsModelList = new List<RightsModel>();
                foreach (var item in order.DeductionDetails)
                {
                    var ruleName = "";
                    string typeName = "";//兼容2.0订单在3.0缴费详情查看
                    int ruleType = 0;
                    if (!string.IsNullOrWhiteSpace(item.OrderRecord))
                    {
                        typeName = item.OrderRecord;
                    }
                    else
                    {
                        typeName = item.Type.GetValue().ToString();
                        item.OrderRecord = typeName;
                    }

                    //if (item.Amount > 0 || item.Minutes > 0)
                    {
                        if (int.Parse(typeName) <= 10)
                        {
                            ruleName = CommonUtil.GetModelValue($"StandardFeeName{typeName}", order);
                            int.TryParse(CommonUtil.GetModelValue($"StandardFeeRuleShowType{typeName}", order), out ruleType);
                        }
                        else
                        {
                            ruleName = CommonUtil.GetModelValue($"CustomFeeName{typeName}", order);
                            int.TryParse(CommonUtil.GetModelValue($"CustomFeeRuleShowType{typeName}", order), out ruleType);
                        }
                        if (ruleType == 2 || (item.Amount > 0 || item.Minutes > 0))
                        {
                            result.Data.RightsModelList.Add(new RightsModel
                            {
                                OrderRecord = item.OrderRecord,
                                RightsID = item.Identify,
                                RightsName = ruleName,
                                Amount = item.Amount,
                                Minutes = item.Minutes,
                                RuleShowType = ruleType
                            });
                        }
                        
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderDetailResponse> GetParkFeeOrderDetail(long mallID, long orderID, string OrderTradeNo = "", long UID = 0)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            //增加OrderTradeNo条件，edit by wulefu 2018-04-26
            if (orderID > 0)
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(OrderTradeNo))
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                }
            }
            var park = await parkRepo.GetAsync(x => x.ID == order.ParkID && x.MallID == mallID);
            var parktel = park == null || string.IsNullOrWhiteSpace(park.Tel) ? "" : park.Tel.Trim();

            //增加判断，如果不是自己的订单，则显示为空订单 
            //也包括UID=0的情况
            //edit by wulefu 2020 04 22 ,成都万象城由于没有token导致UID获取不到
            //if (order.UID != UID)
            //{
            //    order = new ParkFeeOrder();
            //}

            result.Data = GetParkFeeOrderDetailData(order, park == null ? 15 : park.DelayTime, parktel);

            return result;
        }


        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderDetailLatelResponse> GetParkFeeOrderDetailForDZ(long mallID, long orderID, string OrderTradeNo)
        {
            GetParkOrderDetailLatelResponse result = new GetParkOrderDetailLatelResponse();
            ParkFeeOrder order = new ParkFeeOrder();

            if (orderID > 0)
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.ID == orderID, readPreference: ReadPreference.PrimaryPreferred);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(OrderTradeNo))
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                else
                {
                    order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo, readPreference: ReadPreference.PrimaryPreferred);
                    if (order == null)
                    {
                        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                        return result;
                    }
                }
            }
            var dic = await GetDiscountSetting(mallID);
            result.Data = GetOrderDetailData(order, dic);
            // 只保留积分优惠
            var DiscountList = result.Data.DiscountList;
            if (DiscountList?.Count > 0)
            {
                var tempDisList = new List<OrderDiscount>();
                DiscountList.ForEach(item =>
                {
                    if (item.Name.IndexOf("积分") > -1)
                    {
                        tempDisList.Add(item);
                    }
                });
                result.Data.DiscountList = tempDisList;
            }
            
            return result;
        }

        /// <summary>
        /// 获取缴费列表（仅展示成功的无感停车缴费订单（包含无感停车缴费成功与线下缴费成功的订单），同时展示成功与失败的线上缴费订单）
        /// </summary> 2018.11.1 去除线下成功缴费订单
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListResponse> GetParkOrderListNew(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();
            List<ParkFeeOrder> list = new List<ParkFeeOrder>();
            List<long> invoiceOrderList = new List<long>();
            if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UUID == UUID && x.UID == 0 && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
          || ((x.PayChannel == 2) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

                if (isCheckInvoice)
                {
                    var inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0);
                    inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
                }
            }
            else if (uid > 0)
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
          || ((x.PayChannel == 2) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

                if (isCheckInvoice)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        var inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID));
                        inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
                    }
                    else
                    {
                        var inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid);
                        inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
                    }
                }

            }

            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }
        public async Task<GetParkOrderListResponse> GetListICenter(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();

            List<long> invoiceOrderList = new List<long>();
            List<ParkInvoiceCenter> inoviceList = new List<ParkInvoiceCenter>();
            if (isCheckInvoice)
            {
                if(uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0 && x.InvoiceOrderNo != null && x.InvoiceOrderNo != "" &&
               (x.InvoiceStatus == Enum.InvoiceStatesType.Success || x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess));
                }
                else if (uid > 0)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID) && x.InvoiceOrderNo != null && x.InvoiceOrderNo != "" &&
               (x.InvoiceStatus == Enum.InvoiceStatesType.Success || x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess));
                    }
                    else
                    {
                        inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid && x.InvoiceOrderNo != null && x.InvoiceOrderNo != "" &&
               (x.InvoiceStatus == Enum.InvoiceStatesType.Success || x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess));
                    }
                }
               
                foreach (var x in inoviceList.OrderByDescending(x => x.CreateTime))
                {
                    if (x.InvoiceStatus == Enum.InvoiceStatesType.Success)
                    {
                        invoiceOrderList.AddRange(x.OrderIDs);
                    }
                    else if (x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess)
                    {
                        try
                        {
                            var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                            {
                                MallID = mallID,
                                UID = uid,
                                InvoiceOrderNo = x.InvoiceOrderNo
                            };
                            var res = await APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                            if (res.Code == 1)
                            {
                                var tempStatus = res.Data.InvoiceStatus;
                                //发票中心仍开票中或预下单成功的话，则无法开票，否则修改对应状态
                                if (tempStatus == InvoiceStatus.InvoiceOpening || tempStatus == InvoiceStatus.PreOrderSuccess)
                                {
                                    invoiceOrderList.AddRange(x.OrderIDs);
                                }
                                else
                                {
                                    //发票中心返回成功，则无法开票
                                    if (tempStatus == InvoiceStatus.InvoiceSuccess)
                                    {
                                        invoiceOrderList.AddRange(x.OrderIDs);
                                    }
                                    int status = (int)tempStatus;
                                    if (x.InvoiceStatus != (Enum.InvoiceStatesType)status)
                                    {
                                        x.InvoiceStatus = (Enum.InvoiceStatesType)status;
                                        await iCenterRepo.FindOneAndUpdateAsync(y => y.ID == x.ID, y => y.Set(m => m.InvoiceStatus, x.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            List<ParkFeeOrder> list = new List<ParkFeeOrder>();
            if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UUID == UUID && x.UID == 0 && x.OrderPrice > 0 && !invoiceOrderList.Contains(x.ID) && (x.OrderStatus == PayOrderStatus.Payed && x.ExternCallStatus == Enum.ExternCallStatus.Success && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess) && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
          || ((x.PayChannel == 2) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

            }
            else if (uid > 0)
            {
                if (!string.IsNullOrWhiteSpace(UUID))
                {
                    list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && (x.UID == uid || (x.UUID == UUID && x.UID == 0)) && x.OrderPrice > 0 && !invoiceOrderList.Contains(x.ID) && (x.OrderStatus == PayOrderStatus.Payed && x.ExternCallStatus == Enum.ExternCallStatus.Success && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess) && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
          || ((x.PayChannel == 2) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

                }
                else
                {
                    list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.OrderPrice > 0 && !invoiceOrderList.Contains(x.ID) && (x.OrderStatus == PayOrderStatus.Payed && x.ExternCallStatus == Enum.ExternCallStatus.Success && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess) && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
          || ((x.PayChannel == 2) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

                }
            }
                
            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }

        /// <summary>
        /// 客服台 - 列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="isCheckInvoice"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <param name="UUID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListResponse> InvoiceList(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();

            if (uid == 0 && string.IsNullOrWhiteSpace(UUID))
            {
                return result;
            }

            List<ParkFeeOrder> list = new List<ParkFeeOrder>();
            list = await parkFeeOrderRepo.GetOrderListForInvoice(mallID, uid, UUID, isCheckInvoice, pageIndex, pageSize);

            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderDataForInvoice(item));
            }

            return result;
        }


        public async Task<GetParkOrderListResponse> GetOrderListICenter(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();

            List<long> invoiceOrderList = new List<long>();
            if (isCheckInvoice)
            {
                List<ParkInvoiceCenter> inoviceList = new List<ParkInvoiceCenter>();
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0 && x.InvoiceOrderNo != null && x.InvoiceOrderNo != "" &&
               (x.InvoiceStatus == Enum.InvoiceStatesType.Success || x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess));
                }
                else if (uid > 0)
                {
                    inoviceList = await iCenterRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid && x.InvoiceOrderNo != null && x.InvoiceOrderNo != "" &&
               (x.InvoiceStatus == Enum.InvoiceStatesType.Success || x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess));
                }
                foreach (var x in inoviceList.OrderByDescending(x=>x.CreateTime))
                {
                    if(x.InvoiceStatus == Enum.InvoiceStatesType.Success)
                    {
                        invoiceOrderList.AddRange(x.OrderIDs);
                    }
                    else if(x.InvoiceStatus == Enum.InvoiceStatesType.Opening || x.InvoiceStatus == Enum.InvoiceStatesType.PreOrderSuccess)
                    {
                        try
                        {
                            var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                            {
                                MallID = mallID,
                                UID = uid,
                                InvoiceOrderNo = x.InvoiceOrderNo
                            };
                            var res = await APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                            if (res.Code == 1)
                            {
                                var tempStatus = res.Data.InvoiceStatus;
                                //发票中心仍开票中或预下单成功的话，则无法开票，否则修改对应状态
                                if (tempStatus == InvoiceStatus.InvoiceOpening || tempStatus == InvoiceStatus.PreOrderSuccess)
                                {
                                    invoiceOrderList.AddRange(x.OrderIDs);
                                }
                                else
                                {
                                    //发票中心返回成功，则无法开票
                                    if (tempStatus == InvoiceStatus.InvoiceSuccess)
                                    {
                                        invoiceOrderList.AddRange(x.OrderIDs);
                                    }
                                    int status = (int)tempStatus;
                                    if (x.InvoiceStatus != (Enum.InvoiceStatesType)status)
                                    {
                                        x.InvoiceStatus = (Enum.InvoiceStatesType)status;
                                        await iCenterRepo.FindOneAndUpdateAsync(y => y.ID == x.ID, y => y.Set(m => m.InvoiceStatus, x.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                        // 对应订单进行更新
                                        try
                                        {
                                            for (int i = 0; i < x.OrderIDs.Count; i++)
                                            {
                                                var itemOrder = x.OrderIDs[i];
                                                await parkFeeOrderRepo.FindOneAndUpdateAsync(y => y.ID == itemOrder, y => y.Set(m => m.InvoiceStatus, x.InvoiceStatus), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                                            }
                                        }
                                        catch { }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
            }
            List<ParkFeeOrder> list = new List<ParkFeeOrder>();
            if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == 0 && x.UUID == UUID && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
         || ((x.PayChannel == 2 || x.PayChannel == 1) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }
            else if (uid > 0)
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && ((x.PayChannel == 0 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
         || ((x.PayChannel == 2 || x.PayChannel == 1) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.CreateTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }

            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }
        public async Task<GetParkOrderListResponse> GetParkOrderListForInvoice(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();

            List<long> invoiceOrderList = new List<long>();
            List<ParkFeeInvoice> inoviceList = new List<ParkFeeInvoice>();
            if (isCheckInvoice)
            {
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0);
                }
                else if (uid > 0)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID));
                    }
                    else
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid);
                    }
                }
                
                inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
            }

            //var list = await parkFeeOrderRepo.GetListAsync(x => !invoiceOrderList.Contains(x.ID) && x.MallID == mallID && x.UID == uid && ((x.PayChannel == 1 && (x.ParkOrderStatus == Enum.ParkOrderStatus.Fail || x.ParkOrderStatus == Enum.ParkOrderStatus.Success))
            //|| ((x.PayChannel == 2 || x.PayChannel == 3) && x.ParkOrderStatus == Enum.ParkOrderStatus.Success)), null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

            var list = await parkFeeOrderRepo.GetListAsync(x => !invoiceOrderList.Contains(x.ID) && x.MallID == mallID && x.UID == uid 
            && (x.OrderStatus == PayOrderStatus.Payed || (x.OrderStatus == PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess))
            , null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);

            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }

        /// <summary>
        /// 获取缴费列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListResponse> GetParkOrderList(long mallID, long uid, bool isCheckInvoice = false, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();
            List<ParkFeeOrder> list = new List<ParkFeeOrder>();

            if (uid > 0)
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && (x.OrderStatus == PayOrderStatus.Payed || (x.OrderStatus == PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess)), null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }
            else if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                //&& x.CreateTime > DateTime.Now.AddMonths(-6)
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == 0 && x.UUID == UUID && (x.OrderStatus == PayOrderStatus.Payed || (x.OrderStatus == PayOrderStatus.WaitPay && x.VerifyStatus == Enum.VerifyStatus.VerifySuccess)), null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }

            List<long> invoiceOrderList = new List<long>();
            List<ParkFeeInvoice> inoviceList = new List<ParkFeeInvoice>();
            if (isCheckInvoice)
            {
                if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
                {
                    inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplyUUID == UUID && x.ApplicantID == 0);
                }
                else if (uid > 0)
                {
                    if (!string.IsNullOrWhiteSpace(UUID))
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && (x.ApplicantID == uid || x.ApplyUUID == UUID));
                    }
                    else
                    {
                        inoviceList = await invoiceRepo.GetListAsync(x => x.MallID == mallID && x.ApplicantID == uid);
                    }
                }
                inoviceList.ForEach(x => invoiceOrderList.AddRange(x.OrderIDs));
            }

            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }


        /// <summary>
        /// 获取支付金额大于0，交易成功订单。用于定制开票
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListResponse> GetOrderListForCustom(long mallID, long uid, int pageIndex = 0, int pageSize = 10, string UUID = "")
        {
            GetParkOrderListResponse result = new GetParkOrderListResponse();
            result.Data = new List<ParkOrderModel>();
            List<ParkFeeOrder> list = new List<ParkFeeOrder>();

            if (uid > 0)
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == uid && x.OrderStatus == PayOrderStatus.Payed && x.ParkOrderStatus == ParkOrderStatus.Success && x.OrderPrice > 0, null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }
            else if (uid == 0 && !string.IsNullOrWhiteSpace(UUID))
            {
                list = await parkFeeOrderRepo.GetListAsync(x => x.MallID == mallID && x.UID == 0 && x.UUID == UUID && x.OrderStatus == PayOrderStatus.Payed && x.ParkOrderStatus == ParkOrderStatus.Success && x.OrderPrice > 0, null, x => x.PayTime, SortType.Descending, pageSize, (pageIndex - 1) * pageSize);
            }

            List<long> invoiceOrderList = new List<long>();
          
            foreach (var item in list)
            {
                result.Data.Add(GetParkFeeOrderData(item, invoiceOrderList));
            }

            return result;
        }

        /// <summary>
        /// 取消待支付订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderDetailResponse> CancelParkFeeOrder(long mallID, long uid, long orderID)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.ID == orderID);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            if(order.OrderStatus == PayOrderStatus.Refunding || order.ParkOrderStatus == Enum.ParkOrderStatus.Fail)
            {
                result.Code = Code.CodeEnum.OrderCancel.GetValue();
                result.Message = Code.CodeEnum.OrderCancel.GetDesc();
                return result;
            }

            if (order.OrderStatus == PayOrderStatus.WaitPay && order.VerifyStatus == Enum.VerifyStatus.VerifySuccess)
            {
                var refundOrder = await parkDeduService.CreateRefundOrder("", 0, "业务系统--->用户主动发起取消订单，创建回滚单", "用户主动发起取消订单", order);
                await parkDeduService.ParkDeduPreRollBack(refundOrder.ID, refundOrder);
            }

            return result;
        }

        /// <summary>
        /// 取消待支付订单
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderDetailResponse> CancelParkFeeOrderV3(long mallID, long uid, long orderID)
        {
            GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();

            var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.ID == orderID);
            if (order == null)
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }

            if (order.OrderStatus == PayOrderStatus.Refunding || order.ParkOrderStatus == Enum.ParkOrderStatus.Fail)
            {
                result.Code = Code.CodeEnum.OrderCancel.GetValue();
                result.Message = Code.CodeEnum.OrderCancel.GetDesc();
                return result;
            }

            if (order.OrderStatus == PayOrderStatus.WaitPay && order.VerifyStatus == Enum.VerifyStatus.VerifySuccess)
            {
                var refundOrder = await parkDeduService.CreateRefundOrder("", 0, "业务系统--->用户主动发起取消订单，创建回滚单", "用户主动发起取消订单", order);
                var res = await parkDeduService.ParkDeduPreRollBackV3(refundOrder.ID, refundOrder);
                if (res.Code != 1)
                {
                    await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, Enum.RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now));
                }
            }

            return result;
        }

        //public async Task<GetParkOrderDetailResponse> CreateRefundOrder(long mallID, long uid,string OrderTradeNo)
        //{
        //    GetParkOrderDetailResponse result = new GetParkOrderDetailResponse();

        //    var order = await parkFeeOrderRepo.GetAsync(x => x.MallID == mallID && x.UID == uid && x.OrderTradeNo == OrderTradeNo);
        //    if (order == null)
        //    {
        //        result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
        //        result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
        //        return result;
        //    }

        //    if (order.OrderStatus == PayOrderStatus.Payed && order.ParkOrderStatus == Enum.ParkOrderStatus.Success && order.VerifyStatus == Enum.VerifyStatus.VerifySuccess)
        //    {
        //        var refundOrder = await parkDeduService.CreateRefundOrder(OrderTradeNo, order.OrderPrice, "业务系统--->发起创建回滚单", "创建回滚单", order);
        //        await parkDeduService.ParkDeduPreRollBack(refundOrder.ID, refundOrder);
        //    }

        //    return result;
        //}

        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public ParkOrderModel GetParkFeeOrderData(ParkFeeOrder data, List<long> invoiceOrderIDs = null)
        {
            if (invoiceOrderIDs == null)
                invoiceOrderIDs = new List<long>();

            return new ParkOrderModel()
            {
                ParkID = data.ParkID,
                OrderID = data.ID,
                OrderNo = data.OrderNo,
                OrderTradeNo = data.OrderTradeNo,
                ParkingMinutes = data.ParkingMinutes,
                ParkingTotalFee = data.ParkingTotalFee,
                ParkingFee = data.ParkingFee,
                NeedPayAmount = data.OrderPrice,
                CreateTime = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ParkName = data.ParkName,
                PayTime = data.PayTime.HasValue ? data.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                OrderStatus = (data.OrderStatus == PayOrderStatus.Payed && data.ExternCallStatus == Enum.ExternCallStatus.Success && data.VerifyStatus == Enum.VerifyStatus.VerifySuccess),
                OrderPayStatus = (int)data.OrderStatus,
                InvoiceStatus = invoiceOrderIDs.Contains(data.ID) || (data.InvoiceStatus.HasValue ? data.InvoiceStatus.Value == InvoiceStatesType.Success : false),
                PlateNo = data.PlateNo,
                Barcode = data.Barcode,
                ParkOrderStatus = (int)data.ParkOrderStatus,
                ParkRefundStatus = (int)data.ParkRefundStatus,
                PayChannel = data.PayChannel,
                CarInputType = data.CarInputType
            };
        }


        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public ParkOrderModel GetParkFeeOrderDataForInvoice(ParkFeeOrder data)
        {
            return new ParkOrderModel()
            {
                ParkID = data.ParkID,
                OrderID = data.ID,
                OrderNo = data.OrderNo,
                OrderTradeNo = data.OrderTradeNo,
                ParkingMinutes = data.ParkingMinutes,
                ParkingTotalFee = data.ParkingTotalFee,
                ParkingFee = data.ParkingFee,
                NeedPayAmount = data.OrderPrice,
                CreateTime = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                ParkName = data.ParkName,
                PayTime = data.PayTime.HasValue ? data.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                OrderStatus = (data.OrderStatus == PayOrderStatus.Payed && data.ExternCallStatus == Enum.ExternCallStatus.Success && data.VerifyStatus == Enum.VerifyStatus.VerifySuccess),
                OrderPayStatus = (int)data.OrderStatus,
                InvoiceStatus = data.InvoiceStatus.HasValue ? data.InvoiceStatus.Value == InvoiceStatesType.Success : false,
                PlateNo = data.PlateNo,
                Barcode = data.Barcode,
                ParkOrderStatus = (int)data.ParkOrderStatus,
                ParkRefundStatus = (int)data.ParkRefundStatus,
                PayChannel = data.PayChannel,
                CarInputType = data.CarInputType,
                InvoiceOrderNo = data.InvoiceOrderNo
            };
        }

        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private ParkOrderDetailModel GetParkFeeOrderDetailData(ParkFeeOrder data, double delayTime, string parktel)
        {
            //add by wulefu 2018-01-30
            string FailReason = "";
            if (data.OrderStatus == PayOrderStatus.WaitPay)
            {
                FailReason = "订单状态为待支付，未收到回调";
            }
            else if (data.OrderStatus == PayOrderStatus.Out)
            {
                FailReason = "订单状态为已超时";
            }
            else if (data.VerifyStatus == Enum.VerifyStatus.BounsVerifyFail)
            {
                FailReason = "积分扣缴失败";
            }
            else if (data.VerifyStatus == Enum.VerifyStatus.CouponVerifyFail)
            {
                FailReason = "停车券核销失败";
            }
            else
            {
                FailReason = "通知车场失败";
            }

            string PayChannel = "";
            switch (data.PayChannel)
            {
                case 0:
                    PayChannel = "线上缴费";
                    break;
                case 1:
                    PayChannel = "线下缴费";
                    break;
                case 2:
                    PayChannel = "无感停车";
                    break;
                case 3:
                    PayChannel = "无";
                    break;
            }

            string PayType = "默认";
            switch (data.PayType)
            {
                case Mc.Park.Enum.PayType.AliPay:
                case Mc.Park.Enum.PayType.AliPayWap:
                case Mc.Park.Enum.PayType.AliAppPay:
                case Mc.Park.Enum.PayType.AliWapPay:
                case Mc.Park.Enum.PayType.AliNoSec:
                case Mc.Park.Enum.PayType.AliJsPay:
                case Mc.Park.Enum.PayType.AliMinPay:
                    PayType = "支付宝";
                    break;
                case Mc.Park.Enum.PayType.MpPay:
                case Mc.Park.Enum.PayType.WeixinPay:
                case Mc.Park.Enum.PayType.WxNoSec:
                case Mc.Park.Enum.PayType.WxPointNoSec:
                case Mc.Park.Enum.PayType.WxMin:
                case Mc.Park.Enum.PayType.JsbWxPay:
                case Mc.Park.Enum.PayType.CCBWxMinPay:
                case Mc.Park.Enum.PayType.JsbWxMinPay:
                case Mc.Park.Enum.PayType.AllInWxMin:
                    PayType = "微信";
                    break;
                case Mc.Park.Enum.PayType.EBank:
                case Mc.Park.Enum.PayType.UnionPay:
                case Mc.Park.Enum.PayType.UnionPayControl:
                case Mc.Park.Enum.PayType.UnionPayAllWay:
                    PayType = "银联全渠道";
                    break;
                case Mc.Park.Enum.PayType.Cash:
                    PayType = "现金";
                    break;
                case Mc.Park.Enum.PayType.PaPay:
                    PayType = "平安付";
                    break;
                case Mc.Park.Enum.PayType.WftWx:
                    PayType = "威富通";
                    break;
                case Mc.Park.Enum.PayType.UmsWxPay:
                case Mc.Park.Enum.PayType.UmsMinPay:
                    PayType = "银联商务";
                    break;
                case Mc.Park.Enum.PayType.TenPay:
                    PayType = "财付通";
                    break;
                case Mc.Park.Enum.PayType.BaiDuWapPay:
                    PayType = "百度Wap支付";
                    break;
                case Mc.Park.Enum.PayType.Mobile:
                case Mc.Park.Enum.PayType.CinemaCard:
                    PayType = "其他";
                    break;
                case Mc.Park.Enum.PayType.NoSelect:
                case Mc.Park.Enum.PayType.MemberPoint:
                    PayType = "无";
                    break;
                case Mc.Park.Enum.PayType.CmbNoSecPay:
                case Mc.Park.Enum.PayType.CmbPay:
                case Mc.Park.Enum.PayType.CmbQRPay:
                    PayType = "招行一网通支付";
                    break;
                case Mc.Park.Enum.PayType.JdPay:
                    PayType = "京东白条";
                    break;
                case Mc.Park.Enum.PayType.JdNoSecPay:
                    PayType = "白条无感支付";
                    break;
                case Mc.Park.Enum.PayType.YunShanFuMinPay:
                    PayType = "云闪付";
                    break;
            }
            #region 支付中心枚举提供枚举
            try
            {
                if (PayType == "默认")
                {
                    switch ((Mc.PayCenter.Enum.Std.PayChannel)((int)data.PayType))
                    {
                        case PayCenter.Enum.Std.PayChannel.QmfMinPay:
                            PayType = "银联商务";
                            break;
                    }
                }
            }catch(Exception ex) { }
            #endregion
            return new ParkOrderDetailModel()
            {
                ID = data.ID,
                ParkID = data.ParkID,
                ParkName = data.ParkName,
                PlateNo = string.IsNullOrWhiteSpace(data.PlateNo) ? "" : data.PlateNo,
                Barcode = string.IsNullOrWhiteSpace(data.Barcode) ? "" : data.Barcode,
                EntryTime = data.EntryTime,
                PayTime = data.PayTime.HasValue ? data.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                ParkingMinutes = GetParkMinuteDesc(data.ParkingMinutes),
                MemberRights = data.MemberRights,
                ThirdPrivilegeDescribe = data.ThirdPrivilegeDescribe,
                ThirdPrivileges = data.ThirdPrivileges,
                BonusOffset = data.BonusAmountOffset == 0 ? string.Format("{0}积分抵扣{1}分钟", data.Bonus, data.BonusTimeOffset) : string.Format("{0}积分抵扣{1}元", data.Bonus, data.BonusAmountOffset / (double)100.0),
                CouponAmountOffset = data.CouponAmountOffset,
                MallAllowanceAmount = data.MallAmountOffset,
                ParkingTotalFee = (data.ParkingTotalFee / 100.0),
                ParkingTotalFeeOrigin = data.ParkingTotalFee,
                ParkingFee = data.ParkingFee,
                OrderPrice = data.OrderPrice,
                ChargeAmount = data.ChargeAmount,
                OrderPayStatus = (int)data.OrderStatus,
                OrderStatus = (data.OrderStatus == PayOrderStatus.Payed && data.ExternCallStatus == Enum.ExternCallStatus.Success && data.VerifyStatus == Enum.VerifyStatus.VerifySuccess),
                //FailReason = (data.OrderStatus == PayOrderStatus.WaitPay ? "订单状态为待支付，未收到回调" : (data.VerifyStatus == Enum.VerifyStatus.BounsVerifyFail ? "积分扣缴失败" : (data.VerifyStatus == Enum.VerifyStatus.CouponVerifyFail ? "停车券核销失败" : (data.ExternCallStatus != Enum.ExternCallStatus.Success ? "通知车场失败" : "")))),
                FailReason = FailReason,
                DelayTime = delayTime,
                PayOrderID = data.PayOrderID,
                ParkTel = parktel,
                //ExitTime = !string.IsNullOrWhiteSpace(data.EntryTime) ? DateTime.Parse(data.EntryTime).AddMinutes(data.ParkingMinutes).ToString("yyyy-MM-dd HH:mm:ss") : "",
                ExitTime = data.OutTime.HasValue ? data.OutTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                CreateTime = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                PayType = PayType,//data.PayType.GetDesc(),
                PayChannel = PayChannel,
                MemberRightTimeOffset = data.MemberRightTimeOffset,
                MemberRightAmountOffset = data.MemberRightAmountOffset,
                ThirdPrivilegeTimeOffset = data.ThirdPrivilegeTimeOffset,
                ThirdPrivilegeAmountOffset = data.ThirdPrivilegeAmountOffset,
                BonusTimeOffset = data.BonusTimeOffset,
                BonusAmountOffset = data.BonusAmountOffset,
                CouponTimeOffset = data.CouponTimeOffset,
                MallTimeOffset = data.MallTimeOffset,
                PaidAmount = data.PaidAmount,
                MallName = data.MallName,
                ParkOrderStatus = (int)data.ParkOrderStatus,
                ParkRefundStatus = (int)data.ParkRefundStatus,
                OrderTradeNo = data.OrderTradeNo,
                OrderNo = data.OrderNo,
                ExternCallStatus = (int)data.ExternCallStatus,
                FeeID = data.FeeID,
                FeeAttachID = data.FeeAttachID,
                ThirdParkCode = data.ThirdParkCode,
                CarInputType = data.CarInputType,
            };
        }

        private string GetParkMinuteDesc(int ParkingMinutes)
        {
            var days = ParkingMinutes / 60 / 24;
            var hours = ParkingMinutes / 60 - (24 * days);
            var minutes = ParkingMinutes - (24 * 60 * days) - (60 * hours);
            return string.Format("{0}{1}小时{2}分钟", (days > 0 ? days + "天" : ""), (hours), minutes);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="OrderTradeNo"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> AddParkingFeeDataAfterPayed(AddParkingFeeDataAfterPayedRequest request)
        {
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();

            ParkingFeeLog parkingFeeLog = new ParkingFeeLog
            {
                MallID = request.MallID,
                ParkID =request.ParkID,
                PlateNo =request.PlateNo,
                PayedOrderPrice = request.PayedOrderPrice,
                PayedTime = request.PayedTime,
                TotalFee =request.TotalFee,
                ParkingFee =request.ParkingFee,
                FreeAmount =request.FreeAmount,
            };
            parkingFeeLogRepo.InsertAsync(parkingFeeLog);
            return result;
        }

        #region 获取指定商场下的相关车辆的订单信息（最近7天）

        private async Task<Dictionary<string, ParkDiscountSetting>> GetDiscountSetting(long mallID)
        {
            Dictionary<string, ParkDiscountSetting> dic = new Dictionary<string, ParkDiscountSetting>();
            List<long> parkIDList = new List<long>();
            var parkList = await parkRepo.GetListAsync(x => x.MallID == mallID && x.Status == Park.Enum.Status.Normal);
            if (parkList != null)
            {
                parkIDList = parkList.Select(x => x.ID).ToList();
            }
            List<ParkDiscountSetting> discountSettingList = await parkDiscountSettingRepo.GetListAsync(x => x.MallID == mallID && x.OrderRecord != null);
            foreach (var item in discountSettingList.OrderByDescending(x => x.IsStandard).ThenByDescending(x => x.SortWeight))
            {
                if (item.OrderRecord != null && !dic.Keys.Contains(item.OrderRecord) && parkIDList.Contains(item.PID))
                {
                    dic[item.OrderRecord] = item;
                }
            }
            return dic;
        }


        /// <summary>
        /// 获取指定商场下的相关车辆的订单信息（最近7天）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListLatelyResponse> GetOrderList(long mallID, string plateNo)
        {
            GetParkOrderListLatelyResponse result = new GetParkOrderListLatelyResponse();
            result.Data = new List<OrderDetailModel>();
            try
            {
                var list = await parkFeeOrderRepo.GetOrderListByPlateNo(mallID, plateNo);
                if(list.Count > 0)
                {
                    var dic = await GetDiscountSetting(mallID);
                    foreach (var item in list)
                    {
                        result.Data.Add(GetOrderDetailData(item, dic));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }

            return result;
        } 
        
        
        /// <summary>
        /// 获取指定商场下的相关车辆的订单信息（最多3个月）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<GetParkOrderListLatelyResponse> GetOrderListByTime(long mallID, string plateNo, DateTime startTime, DateTime endTime)
        {
            GetParkOrderListLatelyResponse result = new GetParkOrderListLatelyResponse();
            result.Data = new List<OrderDetailModel>();
            try
            {
                var list = await parkFeeOrderRepo.GetOrderListByTime(mallID, plateNo, startTime, endTime);
                if(list.Count > 0)
                {
                    var dic = await GetDiscountSetting(mallID);
                    foreach (var item in list)
                    {
                        result.Data.Add(GetOrderDetailData(item, dic));
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        #region 转换DTO对象


        /// <summary>
        /// 转换DTO对象
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private OrderDetailModel GetOrderDetailData(ParkFeeOrder data, Dictionary<string, ParkDiscountSetting> dic)
        {
            #region 特殊字段转换
            string FailReason = "";
            if (data.OrderStatus == PayOrderStatus.WaitPay)
            {
                FailReason = "订单状态为待支付，未收到回调";
            }
            else if (data.OrderStatus == PayOrderStatus.Out)
            {
                FailReason = "订单状态为已超时";
            }
            else if (data.VerifyStatus == Enum.VerifyStatus.BounsVerifyFail)
            {
                FailReason = "积分扣缴失败";
            }
            else if (data.VerifyStatus == Enum.VerifyStatus.CouponVerifyFail)
            {
                FailReason = "停车券核销失败";
            }
            else
            {
                FailReason = "通知车场失败";
            }

            string PayChannel = "";
            switch (data.PayChannel)
            {
                case 0:
                    PayChannel = "线上缴费";
                    break;
                case 1:
                    PayChannel = "线下缴费";
                    break;
                case 2:
                    PayChannel = "无感停车";
                    break;
                case 3:
                    PayChannel = "无";
                    break;
            }

            string PayType = "默认";
            switch (data.PayType)
            {
                case Mc.Park.Enum.PayType.AliPay:
                case Mc.Park.Enum.PayType.AliPayWap:
                case Mc.Park.Enum.PayType.AliAppPay:
                case Mc.Park.Enum.PayType.AliWapPay:
                case Mc.Park.Enum.PayType.AliNoSec:
                case Mc.Park.Enum.PayType.AliJsPay:
                case Mc.Park.Enum.PayType.AliMinPay:
                    PayType = "支付宝";
                    break;
                case Mc.Park.Enum.PayType.MpPay:
                case Mc.Park.Enum.PayType.WeixinPay:
                case Mc.Park.Enum.PayType.WxNoSec:
                case Mc.Park.Enum.PayType.WxPointNoSec:
                case Mc.Park.Enum.PayType.WxMin:
                case Mc.Park.Enum.PayType.JsbWxPay:
                case Mc.Park.Enum.PayType.CCBWxMinPay:
                    PayType = "微信";
                    break;
                case Mc.Park.Enum.PayType.EBank:
                case Mc.Park.Enum.PayType.UnionPay:
                case Mc.Park.Enum.PayType.UnionPayControl:
                case Mc.Park.Enum.PayType.UnionPayAllWay:
                    PayType = "银联全渠道";
                    break;
                case Mc.Park.Enum.PayType.Cash:
                    PayType = "现金";
                    break;
                case Mc.Park.Enum.PayType.PaPay:
                    PayType = "平安付";
                    break;
                case Mc.Park.Enum.PayType.WftWx:
                    PayType = "威富通";
                    break;
                case Mc.Park.Enum.PayType.UmsWxPay:
                    PayType = "银联商务";
                    break;
                case Mc.Park.Enum.PayType.TenPay:
                    PayType = "财付通";
                    break;
                case Mc.Park.Enum.PayType.BaiDuWapPay:
                    PayType = "百度Wap支付";
                    break;
                case Mc.Park.Enum.PayType.Mobile:
                case Mc.Park.Enum.PayType.CinemaCard:
                    PayType = "其他";
                    break;
                case Mc.Park.Enum.PayType.NoSelect:
                case Mc.Park.Enum.PayType.MemberPoint:
                    PayType = "无";
                    break;
            }

            string OrderStatus = "";
            switch (data.PayStatus)
            {
                case Mc.Park.Enum.PayOrderStatus.WaitPay:
                    OrderStatus = "未支付";
                    break;
                case Mc.Park.Enum.PayOrderStatus.Payed:
                    OrderStatus = "已支付";
                    break;
                default:
                    OrderStatus = "";
                    break;
            }

            string ParkDiscountStatus = "";
            switch (data.ParkDiscountStatus)
            {
                case Mc.Park.Enum.ParkDiscountStatus.None:
                    ParkDiscountStatus = "无需退权益";
                    break;
                case Mc.Park.Enum.ParkDiscountStatus.MoneyRefunding:
                    ParkDiscountStatus = "待退权益";
                    break;
                case Mc.Park.Enum.ParkDiscountStatus.RefundSuccess:
                    ParkDiscountStatus = "已退权益";
                    break;
                case Mc.Park.Enum.ParkDiscountStatus.RefundFail:
                    ParkDiscountStatus = "退权益失败";
                    break;
            }

            string ParkRefundStatus = data.ParkRefundStatus.GetDesc();
            //switch (data.ParkRefundStatus)
            //{
            //    case Mc.Park.Enum.ParkRefundStatus.None:
            //        ParkRefundStatus = "无需退款";
            //        break;
            //    case Mc.Park.Enum.ParkRefundStatus.MoneyRefunding:
            //        ParkRefundStatus = "待退款";
            //        break;
            //    case Mc.Park.Enum.ParkRefundStatus.RefundSuccess:
            //        ParkRefundStatus = "已退款";
            //        break;
            //    case Mc.Park.Enum.ParkRefundStatus.RefundFail:
            //        ParkRefundStatus = "退款失败";
            //        break;
            //}

            string ParkOrderStatus = "";
            switch (data.ParkOrderStatus)
            {
                case Mc.Park.Enum.ParkOrderStatus.WaitPay:
                    ParkOrderStatus = "未支付";
                    break;
                case Mc.Park.Enum.ParkOrderStatus.Payed:
                    ParkOrderStatus = "已支付";
                    break;
                case Mc.Park.Enum.ParkOrderStatus.Success:
                    ParkOrderStatus = "交易成功";
                    break;
                case Mc.Park.Enum.ParkOrderStatus.Fail:
                    ParkOrderStatus = "交易失败";
                    break;
            }

            #endregion

            #region 优惠
            List<OrderDiscount> DiscountList = new List<OrderDiscount>();
            foreach (var item in dic)
            {
                int or = 0;
                int.TryParse(item.Key, out or);
                string prefix = item.Value.IsStandard ? "StandardFee" : "CustomFee";
                double bousCount = 0;
                double AmountOffest = 0;
                double TimeOffset = 0;
                if (or <= 10 && item.Value.DiscountName.IndexOf("积分") > -1)
                {
                    double.TryParse(CommonUtil.GetModelValue($"{prefix}IDs{item.Key}", data), out bousCount);
                }
                double.TryParse(CommonUtil.GetModelValue($"{prefix}AmountOffest{item.Key}", data), out AmountOffest);
                double.TryParse(CommonUtil.GetModelValue($"{prefix}TimeOffset{item.Key}", data), out TimeOffset);
                OrderDiscount temp = new OrderDiscount()
                {
                    Name = item.Value.DiscountName,
                    Remark = (or <= 10 && item.Value.DiscountName.IndexOf("积分") > -1) ? bousCount.ToString() : "",
                    Amount = AmountOffest,
                    Munite = TimeOffset
                };
                DiscountList.Add(temp);
            }
            #endregion
            return new OrderDetailModel()
            {
                ParkCode = data.ThirdParkCode,
                ParkID = data.ParkID,
                ParkName = data.ParkName,
                OrderTradeNo = data.OrderTradeNo,
                PaymentPlatformTradeNo = data.PaymentPlatformTradeNo,
                FeeID = data.FeeID,
                PlateNo = string.IsNullOrWhiteSpace(data.PlateNo) ? "" : data.PlateNo,
                Barcode = string.IsNullOrWhiteSpace(data.Barcode) ? "" : data.Barcode,
                ParkingMinutes = data.ParkingMinutes,
                CardNo = (data.MemberInfo == null ? "" : (string.IsNullOrEmpty(data.MemberInfo.CardNo) ? "" : data.MemberInfo.CardNo)),
                Mobile = (data.MemberInfo == null ? "" : (string.IsNullOrEmpty(data.MemberInfo.UserMobile) ? "" : data.MemberInfo.UserMobile)),
                ParkingFee = data.ParkingFee,
                OrderPrice = data.OrderPrice,
                PayChannel = PayChannel,
                PayType = PayType,
                OrderPayStatus = OrderStatus,
                PayTime = data.PayTime.HasValue ? data.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                ParkDiscountStatus = ParkDiscountStatus,
                ParkRefundStatus = ParkRefundStatus,
                ParkOrderStatus = ParkOrderStatus,
                CreateTime = data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EntryTime = data.EntryTime,
                //OutTime = data.OutTime.HasValue ? data.OutTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : (!string.IsNullOrWhiteSpace(data.EntryTime) ? DateTime.Parse(data.EntryTime).AddMinutes(data.ParkingMinutes).ToString("yyyy-MM-dd HH:mm:ss") : ""),
                OutTime = data.OutTime.HasValue ? data.OutTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                DiscountList = DiscountList,
                PaidAmount = data.PaidAmount,
                OpenID = data.OpenId
            };
        }

        #endregion

        #endregion

        #region 日志查询接口，针对某笔订单查询缴费日志
        /// <summary>
        /// 日志查询接口，针对某笔订单查询缴费日志
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public async Task<OrderLogResponse> GetOrderLogList(string orderTradeNo)
        {
            OrderLogResponse result = new OrderLogResponse();
            result.Data = new List<OrderLogModel>();
            try
            {
                var list = await parkFeeOrderLogRepo_Backup.GetOrderLogList(orderTradeNo);
                foreach(var item in list)
                {
                    result.Data.Add(new OrderLogModel()
                    {
                        OperationDesc = item.OperationDesc,
                        CreateTime = item.CreateTime
                    });
                }
            }
            catch(Exception ex)
            {
                result.Code = Mc.Park.Code.CodeEnum.Exception.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        #endregion


        #region  查询订单详情

        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<GetParkOrderDetailLatelResponse> GetOrderDetail(long mallID, string plateNo, string OrderTradeNo)
        {
            GetParkOrderDetailLatelResponse result = new GetParkOrderDetailLatelResponse();
            ParkFeeOrder order = new ParkFeeOrder();
            result.Data = new OrderDetailModel();

            if (string.IsNullOrEmpty(OrderTradeNo))
            {
                result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                return result;
            }
            else
            {
                order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == OrderTradeNo && x.MallID == mallID && x.PlateNo == plateNo);
                if (order == null)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                else
                {
                    var dic = await GetDiscountSetting(mallID);
                    result.Data = (GetOrderDetailData(order, dic));
                    result.Data.InvoiceStatus = order.InvoiceStatus.GetValue();
                    // 判断车场是否支持发票
                    var invoice = await parkFeeInvoiceSetRepo.GetModel(mallID);
                    if (invoice != null)
                    {
                        result.Data.IsSupportOpenInvoice = invoice.InvoiceType == Enum.InvoiceType.Electronic;
                        result.Data.UID = order.UID;
                        result.Data.UUID = order.UUID;
                        if (result.Data.IsSupportOpenInvoice)
                        {
                            var linkOld = $"https://m{(ConfigUtil.EnvironmentType == 2 ? "" : "-t")}.mallcoo.cn/v/park/{mallID}/peaceCode/applyInvoice?mid={mallID}&uid={order.UID}&uuid={order.UUID}&oid={order.ID}&pid={order.ParkID}&ispark={invoice.IsParkInvoice}";
                            var linkV_H5 = $"https://m{(ConfigUtil.EnvironmentType == 2 ? "" : "-t")}.mallcoo.cn/v/park/peaceCode/applyInvoice?mid={mallID}&uid={order.UID}&uuid={order.UUID}&oid={order.ID}&pid={order.ParkID}&ispark={invoice.IsParkInvoice}";
                            List<Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeUrlEntity> GetCommonCodeUrlEntities = new List<Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeUrlEntity>();
                            GetCommonCodeUrlEntities.Add(new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeUrlEntity()
                            {
                                Key = "linkInvoice",
                                Url = linkOld
                            });
                            result.Data.MGJInvoiceUrl = linkOld;
                            var tempResUrl = await Mallcoo.LiteApp.API.Client.Std.LiteAppServiceClient.GetInstance.GetCommonCodeAsync(
                                new Mallcoo.LiteApp.Service.ContractModel.Std.DTO.GetCommonCodeRequest()
                                {
                                    MallId = mallID,
                                    CommonCodeBussiness = Mallcoo.LiteApp.Enum.Std.CommonCodeBussiness.Park,
                                    GetCommonCodeUrlEntities = GetCommonCodeUrlEntities
                                }
                            );
                            if (tempResUrl.Code == Mallcoo.LiteApp.Code.Std.ApiReponseCode.Success && tempResUrl.Data != null)
                            {
                                var dataUrl = tempResUrl.Data.GetCommonCodeUrlResponseModels;
                                if (dataUrl?.Count > 0)
                                {
                                    var temp  = dataUrl[0].Url;
                                    if (temp == linkOld)
                                    {
                                        temp = linkV_H5;
                                    }
                                    result.Data.MGJInvoiceUrl = temp;
                                }
                            }
                            else
                            {
                                result.Data.MGJInvoiceUrl = linkV_H5;
                            }

                            if (result.Data.InvoiceStatus.HasValue && (result.Data.InvoiceStatus.Value != InvoiceStatus.InvoiceFail.GetValue() || result.Data.InvoiceStatus.Value != InvoiceStatus.InvoiceSuccess.GetValue()))
                            {
                                try
                                {
                                    var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
                                    {
                                        MallID = mallID,
                                        UID = order.UID,
                                        InvoiceOrderNo = order.InvoiceOrderNo
                                    };
                                    var res = await APIClient.GetInstance.QueryInvoiceOrderAsync(request);
                                    if (res.Code == 1)
                                    {
                                        var tempStatus = res.Data.InvoiceStatus;
                                        result.Data.InvoiceStatus = tempStatus.GetValue();
                                    }
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                        }
                    }
                }
            }
            return result;
        }

        #endregion

        
        public async Task<List<ParkFeeOrder>> GetOrderFeeIds(long mallID)
        {
            DateTime dateTime = DateTime.Now.AddDays(-1);
            return  await parkFeeOrderRepo.GetListAsync(n => n.MallID == mallID && n.CreateTime >= dateTime);
        }
        public async Task UpdateOrderFeeId(long iD, string feeId)
        {
            await parkFeeOrderRepo.UpdateOneAsync(n => n.ID == iD, x => x.Set(f => f.FeeID, feeId), writeConcern: WriteConcern.Acknowledged);
        }
        
        public async Task<List<ParkFeeOrder>> GetOrderFeeIdsMinutes(long mallID)
        {
            DateTime dateTime = DateTime.Now.AddMinutes(-5);
            return  await parkFeeOrderRepo.GetListAsync(n => n.MallID == mallID && n.CreateTime >= dateTime);
        }

        public async Task UpdateUUIDWithOrder(string orderTradeNo, string uuid)
        {
            await parkFeeOrderRepo.UpdateOneAsync(n => n.OrderTradeNo == orderTradeNo, x => x.Set(f => f.UUID, uuid), writeConcern: WriteConcern.Acknowledged);
        }

        #region UUID修复

        #region 重复值实体
        public class DistinctBD
        {
            public BsonDocument Value { get; set; }
            public int Count { get; set; }
        }

        public class Distinct : DistinctBD
        {
            public string UUID { get; set; }
            public DateTime CreateTime { get; set; }
        }
        #endregion

        public async Task FixUUID(DateTime start, DateTime end)
        {
            BsonDocument id = new BsonDocument();
            id.Add(new BsonElement(nameof(UuidInfo.UUID), "$" + nameof(UuidInfo.UUID)));

            var res = await _uuidInfoRepo.AggregateAsync<DistinctBD, BsonDocument>(x => x.CreateTime >= start && x.CreateTime <= end, u => id,
                (g) => new DistinctBD() { Value = g.Key, Count = g.Count() });

            if (res?.Count > 0)
            {
                var list = res.Where(x => x.Count > 1).ToList();
                if (list?.Count > 0)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        var item = list[i];
                        try
                        {
                            string uuid = (string)(item.Value.GetElement(0).Value);
                            if (!string.IsNullOrWhiteSpace(uuid))
                            {
                                var itemD = await _uuidInfoRepo.GetAsync(x => x.UUID == uuid);
                                if (itemD != null)
                                {
                                    await _uuidInfoRepo.DeleteOneAsync(x => x.ID == itemD.ID);
                                }
                            }
                        }
                        catch (Exception)
                        {
                        }
                    }
                }
            }
        }

        #endregion


        #region

        protected static string ids = "644cceb34442bf1b9c829875 ,6459d2f14442bd0b28f13516 ,645b8f074442bf182802fc4c ,645f75a84442be2118a49c9e ,645ce9b44442bc18fccc27b1 ,6460c3c44442bf19f86a514b ,643d40734442ba013c663780 ,6434f4544442bb1f10eb4ee9 ,64281eeb4442bd191c896401 ,645b86c34442bc0180f72372 ,644a108c4442bd057027bf9b ,641e57534442bf1454200450 ,644a0d8a4442be176c765efd ,645254a44442bb182c6da71b ,645f278e4442bc0f84d0f459 ,645b9d524442be03e0376a18 ,643d59be4442be10c8db390e ,644fab524442ba0c90bbed1f ,645b937b4442ba1694e91a52 ,644d156c4442ba079490322b ,6453adc74442be21dc864bde ,643ce6b44442bd14e0d8ad52 ,6434f4454442bf0e1ca38f6b ,644e02644442bc084c609bdf ,644e74834442ba10fcdd60d2 ,644531574442bb1cecf6e306 ,643b766d4442bc0cdc183e4b ,645f28104442be21189f4174 ,645ba3744442bc0b90ac9668 ,642821b64442bd004ca1e53c ,64411d244442ba1e48802381 ,644227d74442bb1f0cf5633d ,645b8a394442bc0180f74ceb ,642c22f84442bc16c0febb1b ,6461fa124442bd1b686e552a ,6434f2654442bd0cc47d4f79 ,6430fcf04442ba190cb9301a ,646222f94442bf0724b4f6b2 ,645349d64442be1db86926ca ,645c64e44442bb1cb4fe0eec ,645f7aef4442bf11548ff60f ,6430fd044442bc11c8e3cd92 ,645b8a1a4442be1ca0cc5b52 ,645486ca4442be03cca7bf44 ,643b93054442bb1dec59db4c ,645b93484442bb23481ec0f5 ,6461c6414442bf1054046151 ,64325aff4442ba1188fde59d ,644b771f4442bc00541f9e07 ,644b72474442be203035a67e ,644e74754442be1838576b19 ,6434f9f94442be13ac66e635 ,6460930d4442bc19e83ac796 ,644fab824442bf1be8ecfd55 ,6460e14a4442be00bcd945d4 ,644fab464442be0e04da5229 ,645b28e54442bb23481a8fcb ,643d57074442bb1b341d01f2 ,6460840d4442ba164435ea9d ,643122da4442be10e4561204 ,6460839a4442bf19f8654c23 ,645f7a714442bf11548feafd ,645f84b24442bd194433d8ab ,6434f40e4442ba1bd0dafb15 ,6460d2724442bd119c85753e ,64607c194442bb0ce44c53bd ,645f75354442bb11306a5fd2 ,643d40384442bf1378752ade ,645f7f994442ba1f7073ad4e ,6441310b4442bc16d41924f7 ,646043894442be00bccdc554 ,644d10a24442bb157c29ed92 ,64315b3d4442ba1e30ad428e ,6461a8554442bb00707ec774 ,645f27f14442be21189f3ec0 ,642d0a5f4442bf19d85f8199 ,644e6c9b4442bc084c686fea ,6455cacb4442bf181018a2e7 ,645b97124442bb23481ee7aa ,644b8c144442bc098430da33 ,643119924442be23b44525a2 ,64195ab44442be1cf09294ee ,645486a24442ba1ed09bb697 ,645348aa4442be1db8691a4f ,644bbe1f4442be203039aaf6 ,64341de54442bb0de478edbd ,64576b654442be0b8cc88da8 ,645e38a14442bf1bac44c2d9 ,643d40284442bb1b341c7643 ,644d204c4442bf1b9c8899da ,646040374442be00bccda7f2 ,645b943d4442be1ca0ccd1eb ,64325b644442bf04cc851e6e ,641be2f74442bd08f8fb7691 ,64327e7c4442bd0cd8fe6f0b ,6434f28e4442ba1bd0dae946 ,642039a74442bb1b44b81405 ,64547c8e4442bc05e8a4c87a ,643a97614442bb1de84aa0cb ,646096f04442ba164436feb7 ,645090334442bb1100e0d10a ,645f89e44442bd1944344e00 ,645380b34442ba1c68bc672a ,6459e6104442bf0450cab9c0 ,6434f4cc4442ba1bd0db041d ,644e64624442bc1bd86aaf1d ,642128de4442bd128ce3ccea ,6441311b4442ba1e4881238f ,644e6b0b4442be03cc8f288d ,643122ca4442be10e4560fc9 ,6434f37d4442bd07ec74a602 ,6460dc284442bd119c863ac6 ,6453a9bc4442bd0f5cd64a2f ,64315db84442ba190cbf8344 ,644246e54442be1e6c2f1dca ,6460e1594442bc043447908a ,6453489b4442be21dc822ec4 ,64609db14442bf18c069c3b7 ,64203b0f4442bf185cc5dac7 ,645ba3e24442ba1694e99854 ,64526a524442ba1910b85774 ,644df6a24442be18384e58a0 ,6455ce364442bf181018c4ab ,645f27a14442bf00b81caea9 ,645f849f4442be1a0ca224ad ,644f58a94442bb218c99703a ,645f84874442bc0f84d76b61 ,643253c14442be128c99e241 ,6460cdf04442bb0ce4529edd ,645f72884442bb11306a28c0 ,644220844442bf1f24fc3ceb ,6419ae4c4442bb04b4512066 ,642193af4442bd0becce08c4 ,64203ec44442bc074c48545d ,6460b7ed4442bf18c06bc45f ,64327e374442bb1a04e191fc ,646086cd4442be00bcd26d5d ,64302ea14442bb09e4041a37 ,64606ba84442bc04343c9bb3 ,643f8fe04442ba1b88bb1984 ,643f90124442bc104c0a7c7f ,643f8ff44442bf15cc77a434 ,645f7ae04442ba1f70733897 ,645ba3604442bc0b90ac95e2 ,6460b7c94442be00bcd63664 ,6458ec8d4442bf0ec4a79f40 ,643d3c864442be10c8da871a ,645b94604442ba1694e92316 ,643ce6964442bf137871e729 ,646085974442ba164436011f ,644e2b4f4442bc084c6387b7 ,64608d124442bd119c7ef295 ,644fab654442bd1754c89180 ,6445258b4442bd0ef84a7f4f ,644e52694442bf1cb0ae0fc4 ,644230424442ba1fc8f78b80 ,645ba3c44442bc0b90ac980b ,643f97ec4442bf18a0a4f539 ,645b8a294442be1ca0cc5c44 ,64315d954442bc11c8ea1d82 ,643d40144442bd0ef88bcff6 ,645f8ab24442ba1f7074a63c ,6460d93f4442bf19f86bde57 ,6454f0604442bc15401e605c ,6434f1704442bb0ba0d7ccc2 ,6434bf484442be1b7cc4ae58 ,644e6c5f4442bf1cb0affdd1 ,64607c284442bd119c7d59d7 ,644fb0f64442ba0c90bc57b4 ,644a0df34442bd057027a447 ,644bbbdf4442bd04d07a8bca ,6453b1284442bb0e18265881 ,6434f3e14442be1b7cc6500a ,64609ae14442bb0e7c2f0adb ,6461c62d4442ba13bc1056c3 ,6430fd1d4442bc11c8e3d056 ,644e206e4442bb031cf36530 ,6456595a4442bd1748cc2cc7 ,645ddaf94442ba19ac5518e5 ,645b81a14442bf0428716b4c ,6453addb4442bb1f90c1b6f5 ,645e43e54442bc10eccc16c4 ,645f89b74442bf115491061a ,6434f4ae4442bc117025ed75 ,645b95064442be03e0371ee8 ,645349e54442ba1c68badf52 ,645e360c4442bb18cc3cadc7 ,64510ce94442bf1fcc011d3d ,6460d16e4442bc19e83e8dcb ,643403be4442bf12083d4afc ,643253d44442bb231c68a8db ,644e6c8b4442be183856ef8a ,643d58564442bf0954d0c904 ,6433fb3a4442bc0710c7ed34 ,643fd6df4442bb1c1cdd4c25 ,644e6b9b4442ba048c3f76d7 ,64324c1d4442bd04a4f6b3c5 ,64315c594442bb12c0839009 ,6453aa704442bc18e8c18179 ,643013274442be1170f19532 ,6430116f4442be1170f1832a ,6435179a4442ba1bd0dc51d7 ,643019084442bc087c476cd3 ,6448be804442bb1d80814f06 ,643a99954442bf1904672f6c ,64290f544442bc14c8c1d17c ,6434f3a54442bc01146ff95c ,645490894442bf170022630a ,643b82204442bf1a0000d7cd ,64301a0b4442bf0f049bc739 ,645f74d64442ba1f70729fd2 ,644dd3a74442ba10fcd29023 ,643d536a4442bf137875a965 ,645b89ed4442bc0180f7492b ,643a45cb4442bf1904616194 ,64324e854442bb1a04de82cb ,6434f3014442ba0fc840b7fa ,6430191b4442bf12085a5a71 ,6450900b4442be158c19ce63 ,6461a4774442bb00707ea8bc ,64452b354442be1cc45ea90d ,645b66de4442bd1bece7cbe7 ,642d0c624442bd07500b5dd3 ,644dfa8b4442bf13747867bb ,644e666e4442ba048c3f1c52 ,644f4e0d4442bb218c989fc6 ,64203fe74442bc074c486b1a ,64607d734442be14dc676ae9 ,644e6b1e4442bd1080d71ec4 ,645ce9a54442bf1514bf1047 ,64606b944442be00bcd0367f ,642911434442bd1b08a4f89a ,643018f84442be0c1094986b ,645fa0694442be1a0ca394c8 ,644bb4514442bc0984333015 ,643254254442ba1188fd8775 ,6444bfbb4442bf112cd7f23b ,64411d104442be1e5417bab9 ,643f93374442bd10980b793f ,644531764442bc1bdcdfa930 ,644fb9de4442ba0c90bcfef8 ,645b89de4442bb1fb450dc86 ,645f8a574442bc0f84d7d5e4 ,646086ec4442bb0e7c2d8e70 ,64324b554442bc17d091d8ca ,64203f1f4442be0d30a85d4b ,6460877d4442ba1644361e68 ,645b89cf4442bb23481e4981 ,645b944c4442bb1fb4515357 ,646081014442bf18c067964d ,64325b784442bb1a04df6571 ,646079814442ba1644354446 ,64301a1b4442bf0f049bc855 ,645721e14442bb1b8c26f15a ,6456603a4442bc175ccf7236 ,643d53794442bb1b341cf730 ,643d3fe24442bb1b341c73fa ,643d53474442be19d0412cd0 ,644e745c4442bf13748128e7 ,644347614442bc16dc6a6abe ,644e686e4442ba10fcdca078 ,6460cddb4442bf18c06d8467 ,645b6fc14442be03e0355d2a ,645f7ac24442be1a0ca16a46 ,643a99504442ba00c0beb00d ,6459ba694442be117c1d8921 ,644cb6d44442bf1b9c80f5a7 ,6434f34b4442bd07ec74a2b0 ,644531434442bf112cdd917c ,6443d91b4442ba0e0848050e ,6450b68a4442bd11e46a4895 ,6443cf2f4442bf0c50fad609 ,6459bb5e4442be117c1d9092 ,645b29c14442bd1bece5c455 ,645b81a14442bf0428716b4b ,642031814442bf185cc52ced ,644223ae4442be1e6c2de3c8 ,644dfb8f4442ba048c37480e ,643401844442bf12083d3551 ,6447d3b74442bb0c806f3cd0 ,645ba3834442be03e037925f ,6460d9254442be14dc6e6702 ,64203dfc4442bb1b44b86024 ,644f4dea4442bd0e6403a3d8 ,6434fa214442bc0114703a29 ,6434f3ff4442bb1f10eb4be8 ,6443cf6f4442bf0c50fadc57 ,645349314442ba0760703a51 ,6427c1594442bc08ecb5d3a3 ,645f8a6b4442bd19d4c86c83 ,6434f3284442bd0cc47d560e ,64452b4a4442bf0180c6bd23 ,644e74924442bf1cb0b079ec ,6450b5b84442bf1fccfaae9a ,6434f4bd4442be1b7cc65810 ,64608d124442bd119c7ef296 ,644d0f3b4442bf1b9c877308 ,641a707f4442be13408d99c4 ,645348824442bd0f5cd17ec0 ,645e35e04442bf16b836e5df ,6460b84b4442bd119c82f3b9 ,6454f5254442ba0804911820 ,644e688b4442bf1cb0afb8d8 ,644532924442bb1cecf6ee94 ,6434f4224442ba0fc840c12b ,64573e2e4442bc08303d1275 ,6460c3b34442bb0ce451c55e ,643b8b7a4442ba026cddbcfd ,64281da14442bf043c3d2756 ,64408f494442be1e5411d4d1 ,644dc8cb4442bb1680b9326b ,6430192a4442bb09e4038343 ,645349bd4442bf0b28b201c2 ,6434f4314442bc117025e97b ,645f27bb4442bd19442beea7 ,6448bda94442ba11cc9d946c ,641d9a534442bf02bc988a9d ,644e6b294442bf1cb0afe741 ,643ce6a54442bd14e0d8acaf ,642abec64442be057ce2c019 ,64609ae14442bb0e7c2f0ada ,645b29d04442bd1bece5c50a ,644525684442bb1cbc10546f ,64413c554442ba1e48819eb9 ,643415ed4442bf1de847247b ,644fabf64442bc1798f5cd14 ,642d09424442bf19d85f6b9c ,643560104442bf08a4f5305e ,6460e16d4442bc04344791e1 ,6460d64c4442bb0e7c339b2d ,645769864442bc08303f8d83 ,643374da4442bb00207700f6 ,643fd6944442bc104c0d470b ,6434f2794442be13ac669cd0 ,645614a44442bd1aac559bb0 ,6461fa124442bd1b686e552b ,645f93d04442ba1f70755185 ,6434f2564442bd0cc47d4e6a ,6454a6374442bd102c6444fb ,643a78534442bd11f4702311 ,644f49674442be1ab0bd9d80 ,643a33c44442bf19046027ab ,6434fa124442bd0cc47d876c ,6434f3b94442bf08a4f138d7 ,6460b7dd4442ba0e2887064e ,64325b2c4442bb1a04df5fd1 ,641d3cd44442be218c767df5 ,6459cda14442bb160c9eee69 ,645f27b54442be21189f39a9 ,641db08c4442bb0714bdddf4 ,642911c54442bc14c8c20524";

        public async Task DLogFix()
        {
            List<string> idList = ids.Split(',').ToList();
            for (int i = 0; i < idList.Count; i++)
            {
                var item = idList[i].Trim();
                await deductionLogRepo.DeleteOneAsync(x => x.ID == item);
            }
        }

        #endregion

        #region  根据订单通知，查询核销记录发券

        /// <summary>
        /// 获取缴费详情
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <returns></returns>
        public async Task<OrderNotifyResponse> OrderNotify(Open.ContractModel.PayParkFeeNotifyPubMsgModel request)
        {
            OrderNotifyResponse result = new OrderNotifyResponse();
            ParkFeeOrder order = new ParkFeeOrder();
            result.Code = 1;

            if (request.ParkOrderStatus == 3)
            {
                // 查订单
                order = await parkFeeOrderRepo.GetAsync(x => x.OrderTradeNo == request.OrderTradeNo);
                if (order == null)
                {
                    result.Message = Code.CodeEnum.OrderNotExsit.GetDesc();
                    return result;
                }
                // 查配置，查核销记录
                var jdCarModel = await jdCarCouponRightSetRepo.GetModel(order.MallID, order.ParkID);
                if (null == jdCarModel)
                {
                    result.Message = "配置不存在";
                    return result;
                }
                var rightModel = await jmRightUseInfoRepo.FindOneAndUpdateAsync(x => x.MallID == order.MallID && x.ParkID == order.ParkID && x.UID == order.UID && x.OrderTradeNo == order.OrderTradeNo && x.DiscountType == 4 && !x.IsSendSuc && !x.IsExclude,
                    x => x.Set(m => m.IsExclude, true));
                if (null == rightModel)
                {
                    result.Code = Code.CodeEnum.OrderNotExsit.GetValue();
                    result.Message = "权益不存在";
                    return result;
                }
                // 发券，并修改[涉及多张券发放]
                if (await SendCoupon(order, jdCarModel, rightModel))
                {
                    await jmRightUseInfoRepo.UpdateOneAsync(x => x.ID == rightModel.ID, x => x.Set(m => m.IsSendSuc, true).Set(m => m.UpdateExcludeTime, DateTime.Now));
                    result.Code = 1;
                    result.Message = "Success";
                }
                else
                {
                    await jmRightUseInfoRepo.UpdateOneAsync(x => x.ID == rightModel.ID, x => x.Set(m => m.IsExclude, false));
                    result.Code = 3;
                    result.Message = "发券失败";
                }
            }
            else
            {
                result.Message = "非成功订单状态";
            }
            return result;
        }

        /// <summary>
        /// 发券
        /// </summary>
        /// <param name="order"></param>
        /// <param name="gift"></param>
        /// <returns></returns>
        private async Task<bool> SendCoupon(ParkFeeOrder order, JDCarCouponRightSet set, JMRightUseInfo rightModel)
        {
            var operationDesc = "";
            bool isSendSuc = false;
            #region 发券
            var couponLog = "";
            try
            {
                var userCouponList = new List<Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo>();
                for (int i = 0; i < set.VoucherCoupons.Count; i++)
                {
                    var coupon = set.VoucherCoupons[i];
                    userCouponList.Add(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCoupon_UserInfo
                    {
                        CardNo = order.MemberInfo.CardNo,
                        Mobile = order.MemberInfo.Mobile,
                        PICMID = long.Parse(coupon.CardVoucherRealID),
                        UserID = order.UID,
                        TraceID = $"{order.ID}-n-{coupon.ID}",
                        BussinessID = order.OrderTradeNo,
                    });
                }
                var bCouponResult = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.SendCoupon(new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.SendCouponParam
                {
                    MallID = order.MallID,
                    ReceiveState = Mc.CouponCenter.Enum.ReceiveState.Receive,
                    ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.ParkingAdditional,
                    IsAllSuccess = true,
                    ChangePlatform = CouponChangePlatformV2.Web,
                    UserList = userCouponList
                });

                #region 领券后逻辑处理
                if (bCouponResult.Code == Coupon.API.ClientCode.APIClientCode.Success)
                {
                    isSendSuc = (bCouponResult.Data.Count(x => x.Code == Coupon.API.ClientCode.APIClientCode.Success) == bCouponResult.Data.Count());
                    if (isSendSuc)
                    {
                        await SendMessage(order, set, rightModel);
                    }
                }
                else
                {
                    couponLog = bCouponResult.Message;
                }
                #endregion
            }
            catch (Exception ex)
            {
            }
            #endregion
            return isSendSuc;
        }

        /// <summary>
        /// 消息中心定制事件
        /// </summary>
        /// <param name="order"></param>
        /// <param name="set"></param>
        /// <param name="rightModel"></param>
        /// <returns></returns>
        private async Task SendMessage(ParkFeeOrder order, JDCarCouponRightSet set, JMRightUseInfo rightModel)
        {
            try
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>();
                parameters.Add("title", rightModel.DiscountName);
                parameters.Add("desc", set.Desc);

                Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.Std.contract.SendMessageRequest
                {
                    Module = "park",
                    Event = "parkingAdditional",
                    MallId = order.MallID,
                    UserAuth = new MessageCenter2.Client.Std.contract.UserAuth()
                    {
                        UserId = order.UID,
                        UserType = 1
                    },
                    Parameters = parameters
                });
            }
            catch { }
        }

        #endregion
    }
}
