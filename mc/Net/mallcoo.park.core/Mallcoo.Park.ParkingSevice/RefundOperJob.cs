using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.Repository;
using MongoDB.Driver;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    /// <summary>
    /// 退款操作服务
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class RefundOperJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<RefundOperJob>();
        private ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        private ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        private ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();
        //重试时间 1s/2s/5s/15s/30s/60s/60s/120s
        private List<int> secondsList = new List<int>()
        {
            1,
            2,
            5,
            15,
            30,
            60,
            60,
            120
        };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                //|| x.RefundStatus == Mc.Park.Enum.RefundStatus.NeedRefundRetry
                var refundOrderList = await parkFeeRefundOrderRepo.GetListAsync(x => x.RefundStatus == Mc.Park.Enum.RefundStatus.WaitRefundAuto  || x.RefundStatus == RefundStatus.MoneyRefunding);
                //log.Error("退款订单 count=" + refundOrderList.Count);
                foreach (var order in refundOrderList)
                {
                    //log.Error("退款订单 s order.ID=" + order.OrderID + " refundOrder.ID=" + order.ID + " Executed=" + order.Executed);
                    //多台部署，防止执行多次，这里需要重试，所以新加字段锁定当前任务，完成后释放
                    var entity = await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && (!x.Executed.HasValue || x.Executed == false), x => x.Set(u => u.Executed, true), writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;
                    //log.Error("退款订单 s order.ID=" + order.OrderID + " refundOrder.ID=" + order.ID + " Executed=" + order.Executed + $"RefundStatus:{entity.RefundStatus}");
                    if (order.RefundStatus == RefundStatus.MoneyRefunding)
                    {
                        if (order.UpdateTime < DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes))
                        {
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.OrderID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.RefundFail).Set(u => u.ParkRefundStatus, ParkRefundStatus.RefundFail).Set(u => u.ParkDiscountStatus, ParkDiscountStatus.RefundFail));//edit by wulefu 2018-04-20
                            await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order.OrderTradeNo, "退款服务--->退款失败"));

                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID, x => x.Set(u => u.RefundStatus, RefundStatus.RefundFail).Set(u => u.UpdateTime, DateTime.Now));
                            await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(order, "退款服务--->退款失败，将退款单状态改为退款失败， 失败原因： 支付中心尝试次数达到上限，退款失败"));
                            //log.Error("退款订单 退款中 已过期 order.ID=" + order.OrderID + " refundOrder.ID=" + order.ID);
                        }
                        //log.Error("退款订单 退款中 order.ID=" + order.OrderID + " refundOrder.ID=" + order.ID);
                    }
                    else if (order.RefundStatus == RefundStatus.NeedRefundRetry)
                    {
                        if (entity.RefundTryTimes >= secondsList.Count ||  (entity.RefundTryTimes < secondsList.Count && entity.ReTryTime.AddSeconds(secondsList[entity.RefundTryTimes]) <= DateTime.Now))
                        {
                            await DoRefundOper(order);
                        }
                        else
                        {
                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == entity.ID, x => x.Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Executed, false), writeConcern: WriteConcern.Acknowledged);
                        }
                    }
                    else
                    {
                        await DoRefundOper(order);
                    }
                    //log.Error("退款订单 e order.ID=" + order.OrderID + " refundOrder.ID=" + order.ID + " Executed=" + entity.Executed);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <returns></returns>
        public async Task DoRefundOper(ParkFeeRefundOrder refundOrder)
        {
            try
            {
                var refund = await Mc.Park.Service.Client.ServiceClient.GetInstance.ParkDeduPreRollBackAsync(new Mc.Park.Service.ContractModel.RefundRequest() { RefundID = refundOrder.ID });
                //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, $"服务Test--->{Newtonsoft.Json.JsonConvert.SerializeObject(refund)}"));
                if (refund.Code == 1)
                {
                    //await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.OrderStatus, Mc.Mall.Enum.PayOrderStatus.RefundSuccess));
                    //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->退款成功，抵扣回滚成功"));

                    //await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.RefundSuccess).Set(u => u.UpdateTime, DateTime.Now));
                    //await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款成功，将退款单状态改为退款成功， 目前尝试次数为{0}次", refundOrder.RefundTryTimes + 1)));
                }
                else if (refund.Code == 2)
                {
                    await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->已向支付中心发起退款请求，等待支付中心回调"));
                    await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, "退款服务--->已向支付中心发起退款请求，等待支付中心回调"));
                }
                else
                {
                    if (refund.Code == 1124 || refund.Code == 1128)
                    {
                        await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.RefundFail).Set(u => u.ParkDiscountStatus, ParkDiscountStatus.RefundFail));//edit by wulefu 2018-04-20
                        await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->退款失败"));

                        await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.RefundFail).Set(u => u.UpdateTime, DateTime.Now));
                        await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款失败，将退款单状态改为退款失败， 目前尝试次数为{0}次,失败原因：{1}", refundOrder.RefundTryTimes + 1, refund.Message)));
                    }
                    else
                    {
                        if (refundOrder.RefundTryTimes < 8)
                        {
                            //await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now));
                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Executed, false), writeConcern: WriteConcern.Acknowledged);
                            //await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.NeedRefundRetry).Set(u => u.UpdateTime, DateTime.Now).Set(u => u.Executed, false));
                            await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款失败，将退款单状态改为需要重试， 目前尝试次数为{0}次,失败原因：{1}", refundOrder.RefundTryTimes + 1, refund.Message)));
                            if(refund.Code == 3)
                            {
                                await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Inc(u => u.RefundTryTimes, 1).Set(u => u.ReTryTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            }
                        }
                        else
                        {
                            await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.OrderID, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.RefundFail).Set(u => u.ParkDiscountStatus, ParkDiscountStatus.RefundFail));//edit by wulefu 2018-04-20
                            await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, "退款服务--->退款失败"));

                            await parkFeeRefundOrderRepo.FindOneAndUpdateAsync(x => x.ID == refundOrder.ID, x => x.Set(u => u.RefundStatus, RefundStatus.RefundFail).Set(u => u.UpdateTime, DateTime.Now));
                            await parkFeeRefundOrderLogRepo.InsertAsync(new ParkFeeRefundOrderLog(refundOrder, string.Format("退款服务--->退款失败，将退款单状态改为退款失败， 目前尝试次数为{0}次,失败原因：{1}", refundOrder.RefundTryTimes + 1, refund.Message)));
                        }
                    }
                }

                //log.Error("退款订单 回滚 order.ID=" + refundOrder.OrderID + " refundOrder.ID=" + refundOrder.ID + " result="+ refund.Code+"|"+refund.Message);
            }
            catch (Exception ex)
            {
                //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(refundOrder.OrderTradeNo, $"服务Exception--->{ex.Message}"));
                _logger.LogError(ex.Message);
            }
        }
    }
}
