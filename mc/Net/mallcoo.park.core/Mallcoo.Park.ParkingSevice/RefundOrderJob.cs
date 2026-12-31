using Mc.Park.Entity;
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
    /// 订单处理服务
    /// </summary>
    [DisallowConcurrentExecutionAttribute]
    public class RefundOrderJob : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<RefundOrderJob>();
        private ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();
        private ParkFeeRefundOrderRepo parkFeeRefundOrderRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderRepo>();
        private ParkFeeRefundOrderLogRepo parkFeeRefundOrderLogRepo = RepositoryContainer.Resolve<ParkFeeRefundOrderLogRepo>();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="context"></param>
        public async Task Execute(IJobExecutionContext context)
        {
            var waitPayOrderList = await parkFeeOrderRepo.GetListAsync(x => x.MallID > 0 && DateTime.Now.AddMinutes(-Mc.Park.Service.ConfigUtil.ExpireMinutes) > x.CreateTime && x.CreateTime > DateTime.Now.AddMinutes(-35) && x.OrderStatus == Mc.Park.Enum.PayOrderStatus.WaitPay
            && x.VerifyStatus == Mc.Park.Enum.VerifyStatus.VerifySuccess);
            //log.Error("过期订单 count=" + waitPayOrderList.Count);
            foreach (var order in waitPayOrderList)
            {
                try
                {
                    //log.Error("过期订单插入RefundOrder s order.ID=" + order.ID+" OrderStatus="+order.OrderStatus);
                    //多台部署，防止执行多次
                    var entity = await parkFeeOrderRepo.FindOneAndUpdateAsync(x => x.ID == order.ID && x.OrderStatus == Mc.Park.Enum.PayOrderStatus.WaitPay, x => x.Set(u => u.OrderStatus, Mc.Park.Enum.PayOrderStatus.Refunding).Set(u => u.ParkOrderStatus, Mc.Park.Enum.ParkOrderStatus.Fail), writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;
                    await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order, $"退款服务--->订单有效期内未收到支付成功通知，线上停车场订单超时关闭,更新订单状态：交易失败"));

                    var refundOrder = new Mc.Park.Entity.ParkFeeRefundOrder(order, memo: "订单超时关闭");
                    refundOrder.RefundOrderNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderNo(order.MallID);
                    refundOrder.RefundOrderTradeNo = await Mc.Park.Service.IncrementedService.GetInstance.GetRefundOrderTradeNo(order.MallID, order.PayType);
                    await parkFeeRefundOrderRepo.InsertAsync(refundOrder);
                    await parkFeeRefundOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeRefundOrderLog(refundOrder, "退款服务--->交易失败，订单准备回滚"));

                    //log.Error("过期订单插入RefundOrder e order.ID=" + order.ID + " OrderStatus=" + entity.OrderStatus);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.Message);
                }
            }
        }
    }
}
