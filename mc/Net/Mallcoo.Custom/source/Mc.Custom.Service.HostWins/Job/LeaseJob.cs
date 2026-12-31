using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.MP.Repository.Lease;
using Mc.Custom.Enum.Lease;
using Mc.Custom.Entity.Lease;
using MongoDB.Repository;
using Mc.PayCenter.Protocol;

namespace Mc.Custom.Service.HostWins.Job
{
    public class LeaseJob : IJob
    {
        private string updator = "定制站点服务";
        private long updatorID = 0;
        LeaseConfigRepository leaseConfigRepository => RepositoryContainer.Resolve<LeaseConfigRepository>();
        LeaseOrderRepository leaseOrderRepository => RepositoryContainer.Resolve<LeaseOrderRepository>();
        LeaseItemInfoRepository leaseItemInfoRepository => RepositoryContainer.Resolve<LeaseItemInfoRepository>();
        BookStatisticsRepository bookStatisticsRepository = MongoDB.Repository.RepositoryContainer.Resolve<BookStatisticsRepository>();
        public void Execute(IJobExecutionContext context)
        {
            Action ac = async () =>
            {
                try
                {
                    await ExecuteAsync(context);
                }
                catch (Exception ex)
                {
                    Mc.Util.LocalLog.GetInstance.LogError(ex.Message, ex);
                }
            };
            ac.Invoke();
        }

        private async Task ExecuteAsync(IJobExecutionContext context)
        {
            var configs = await leaseConfigRepository.GetListAsync(o => o.MallID > 0);
            foreach (var config in configs)
            {
                //var orderWhere = LeaseOrderRepository.Filter.Where(o => o.MallID == config.MallID);
                //orderWhere = LeaseOrderRepository.Filter.And(orderWhere, LeaseOrderRepository.Filter.In(o => o.Status, new[] { LeaseOrderStatus.Reservation, LeaseOrderStatus.WaitPay, LeaseOrderStatus.WaitLend, LeaseOrderStatus.WaitRemand }));
                //var orders = await leaseOrderRepository.GetListAsync(orderWhere);

                //foreach (var order in orders)
                //{
                //    switch (order.Status)
                //    {
                //        case LeaseOrderStatus.Reservation:
                //            break;
                //        case LeaseOrderStatus.WaitPay: break;
                //        case LeaseOrderStatus.WaitLend: break;
                //        case LeaseOrderStatus.WaitRemand: break;
                //    }
                //}
                //处理未支付订单
                await NotPayOrder(config);
                //处理未租借订单
                await NotLeaseOrder(config);
                //处理归还逾期订单
                await NotRemandOrder(config);
            }
        }

        private async Task NotPayOrder(LeaseConfig config)
        {
            var tagTime = DateTime.Now.AddMinutes(-20);
            var orders = await leaseOrderRepository.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitPay);
            foreach (var order in orders)
            {
                //关闭逾期未支付订单
                if (order.CreateTime < tagTime)
                {
                    order.Status = LeaseOrderStatus.Close;
                    order.Log("业务系统", "支付超时，订单状态变更为:已关闭", updatorID, updator);
                    await leaseOrderRepository.ChangeStatusByOrderNoAsync(order);
                    await RevertStock(config, order);
                }
            }
        }

        private async Task NotLeaseOrder(LeaseConfig config)
        {
            var tagTime = DateTime.Now.AddHours(-config.DeliveryDeadline);
            var orders = await leaseOrderRepository.GetListAsync(o => o.MallID == config.MallID && (o.Status == LeaseOrderStatus.WaitLend || o.Status == LeaseOrderStatus.Reservation));
            foreach (var order in orders)
            {
                ////判断是否超过出借时间
                //var tagTime2 = DateTime.Now.Date + order.LeaseTimeLimit;
                //if (tagTime2 < tagTime)
                //{
                //    tagTime = tagTime2;
                //}
                //关闭逾期未提货订单
                switch (order.Status)
                {

                    case LeaseOrderStatus.Reservation:
                        if (order.CreateTime < tagTime)
                        {
                            order.Status = LeaseOrderStatus.Close;
                            order.Log("业务系统", "提货超时，订单状态变更为:已关闭", updatorID, updator);
                            //更新库存
                            await RevertStock(config, order);
                            await leaseOrderRepository.ChangeStatusByOrderNoAsync(order);
                        }
                        break;
                    case LeaseOrderStatus.WaitLend:
                        if (order.PayTime < tagTime)
                        {
                            order.Status = LeaseOrderStatus.Refunding;
                            //存在支付信息
                            if (!string.IsNullOrEmpty(order.PayOrderID))
                            {
                                //退款
                                order.Status = LeaseOrderStatus.Refunding;
                                var refundOrderID = "ZJ_refund_" + order.OrderNo;
                                order.refundOrderID = refundOrderID;
                                var refundRes = await Mc.PayCenter.Client.PayService.Instance.RefundAsync(new RefundRequest
                                {
                                    Amount = (decimal)order.Amount,
                                    OperatorName = updator,
                                    OperatorUserId = updatorID,
                                    OrderNo = order.PayOrderID,
                                    RefundDes = "提货超时,退还押金",
                                    RefundNo = refundOrderID
                                });

                                order.Log("业务系统", "提货超时，订单状态变更为:退款中", updatorID, updator);
                                if (refundRes.Code == 1)
                                {
                                    await leaseOrderRepository.Refund(order);
                                }
                                else
                                {
                                    order.Status = LeaseOrderStatus.RefundFailed;
                                    order.Log("业务系统", $"退款失败，订单状态变更为:退款失败，{refundRes.Code}:{refundRes.Message}", updatorID, updator);
                                    await leaseOrderRepository.RefundFaild(order);
                                }
                            }
                            else
                            {
                                order.Status = LeaseOrderStatus.Close;
                                order.Log("业务系统", "提货超时，订单状态变更为:已关闭", updatorID, updator);
                                //更新库存
                                await RevertStock(config, order);
                                await leaseOrderRepository.ChangeStatusByOrderNoAsync(order);
                            }
                        }
                        break;
                }
            }
        }

        private async Task NotRemandOrder(LeaseConfig config)
        {
            var orders = await leaseOrderRepository.GetListAsync(o => o.MallID == config.MallID && o.Status == LeaseOrderStatus.WaitRemand);
            if (orders != null && orders.Count > 0)
            {
                var items = await leaseItemInfoRepository.GetListAsync(LeaseItemInfoRepository.Filter.In(o => o.ID, orders.Select(o => o.LID)));
                if (items != null && items.Count > 0)
                {
                    var itemDic = items.ToDictionary(o => o.ID, p => p);
                    foreach (var order in orders)
                    {
                        if (itemDic.ContainsKey(order.LID))
                        {
                            var tagTime = DateTime.Now.Date + itemDic[order.LID].LeaseTimeLimit;
                            if (DateTime.Now > tagTime)
                            {
                                order.Status = LeaseOrderStatus.Close;
                                order.Log("业务系统", "归还超时，订单状态变更为:已关闭", updatorID, updator);
                                await leaseOrderRepository.ChangeStatusByOrderNoAsync(order);
                                //await RevertStock(config, order);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 租借流程-恢复库存
        /// </summary>
        /// <param name="config"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private async Task RevertStock(LeaseConfig config, LeaseOrder order)
        {
            if (order.RemandAddress != null)
            {
                var leaseItem = await leaseItemInfoRepository.IncInventory(order.LID, order.Num, order.RemandAddress.AddressId);
                if (config.LeaseCountLimit > 0)
                {
                    await bookStatisticsRepository.UpdateAllBookCount(order.MallID, order.UID, -order.Num);
                }
                // 租借数量限制
                if (leaseItem.LeaseLimit > 0)
                {
                    await bookStatisticsRepository.UpdateBookCount(order.MallID, order.LID, order.UID, -order.Num);
                }
            }
        }
    }
}
