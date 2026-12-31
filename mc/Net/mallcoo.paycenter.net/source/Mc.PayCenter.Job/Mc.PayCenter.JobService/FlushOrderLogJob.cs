using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MySqlRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;
using System.Timers;

namespace Mc.PayCenter.JobService
{
    public class FlushOrderLogJob
    {
        private readonly IOrderLogService _logService;
        private readonly IPaymentOrderRepository _orderRepository;
        private readonly IRefundOrderRepository _refundOrderRepository;
        private readonly IManualRefundOrderRepository _manualRepository;
        readonly int _pageSize=100;
        private System.Timers.Timer _timer;
        readonly Log _log;
        public FlushOrderLogJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _logService = ObjectFactory.GetInstance<IOrderLogService>(_services);
            _orderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _manualRepository = ObjectFactory.GetInstance<IManualRefundOrderRepository>(_services);
            _timer=new System.Timers.Timer();
            _log=new Log(nameof(FlushOrderLogJob));
        }
        /// <summary>
        /// 开启刷支付单日志
        /// </summary>
        public  void Start()
        {
            //取配置文件是否允许刷日志
            var needExcuteStr = GlobalConfigContainerUtil.Instance().FlushOrderLog;
            bool needExcute;
            if (!bool.TryParse(needExcuteStr, out needExcute))
                return;
            if (!needExcute)
                return;
            //开启计时器
            _timer = new System.Timers.Timer
            {
                Interval = 500,
                AutoReset = false
            };
            _timer.Elapsed += DoJob;
            _timer.Start();
        }
        /// <summary>
        /// 执行刷支付单日志
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
          async void DoJob(object sender,ElapsedEventArgs e)
         {
             _timer.Enabled = false;
            //取出所有已有的日志的订单号
            var oids = (await _logService.GetAllOrderNos()).Distinct().ToList();
            List<PaymentOrder> list;
            string lastId = "";
            try
            {
                
                    //分页取出支付单数据
                    list = (await _orderRepository.GetOrdersExceptNo(oids, lastId, _pageSize)).ToList();
                    //如果没有取到，直接跳出
                    if (list.Count == 0)
                        return;
                    var ids = list.Select(a => a.Id).ToList();
                    //取退款单列表
                    var refundList = (await _refundOrderRepository.GetRefundOrderByOrderIds(ids)).ToList();
                    //遍历每条支付单数据，进行相关处理
                    foreach (var order in list)
                    {
                        //首先创建订单创建日志
                        await _logService.AddCreateLog(order.Id, order.CreateTime);
                        //如果订单为已支付，创建订单支付日志，其它情况则不处理（如：关闭或支付中）
                        if (order.PayState == PayState.Success)
                            await _logService.AddPaymentLog(order.Id, order.UpdateTime, order.Channel);
                        //从退款单列表中取出本支付单的所有退款数据
                        var refundOrders = refundList.Where(o => o.PayOrderId == order.Id).ToList();
                        //如果没有，则本次循环结束
                        if (!refundOrders.Any())
                            continue;
                        var refundIds = refundOrders.Select(a => a.Id).ToList();
                        //取出本支付单的手动退款单数据
                        var manualOrders = await _manualRepository.GetOrderByIds(refundIds);
                        //遍历退款单作相关处理
                        foreach (var refundOrder in refundOrders)
                        {
                            //首先创建 创建退款单日志
                            await
                                _logService.AddRefundCreateLog(refundOrder.PayOrderId, refundOrder.Id, refundOrder.CreateTime,refundOrder.Channel,
                                    refundOrder.RefundDes, refundOrder.RefundType);
                            //如果退款单状态为待处理或退款中，则跳出本次退款单处理循环
                            if (refundOrder.State == RefundState.PreRefund || refundOrder.State == RefundState.Refunding)
                                continue;
                            //已退款的情况，添加 退款成功日志
                            if (refundOrder.State == RefundState.Refunded)
                            {
                                await
                                    _logService.AddRefundSucessLog(refundOrder.PayOrderId, refundOrder.Id,
                                        refundOrder.Channel, refundOrder.UpdateTime, refundOrder.RefundType);
                                continue;
                            }
                            //转为手动退款（退款失败）
                            if (refundOrder.State == RefundState.Manual)
                            {
                                //取手动退款单（一张退款单只会对应一张手动退款单）
                                var manual = manualOrders.FirstOrDefault(a => a.Id == refundOrder.Id);
                                if (manual != null)
                                {
                                    //添加手动退款单创建
                                    await
                                        _logService.AddManualCreateLog(order.Id, manual.Id, manual.CreateTime,manual.Channel,
                                            manual.RefundType, manual.RefundFailDes);
                                    //如果手动退款单还在处理中，跳出本次循环，不作处理
                                    if (manual.State == ManualRefundState.Processing)
                                        continue;
                                    //如果为已取消，添加手动退款单取消日志
                                    if (manual.State == ManualRefundState.Canceled)
                                    {
                                        await
                                            _logService.AddManualCancelLog(order.Id, manual.Id, manual.Channel,
                                                manual.RefundTime, manual.Remark, manual.RefundType);
                                        continue;
                                    }
                                    //添加手动退款单完成日志
                                    if (manual.State == ManualRefundState.Processed)
                                        await
                                            _logService.AddManualSuccessLog(order.Id, manual.Id, manual.Channel,
                                                manual.RefundTime, manual.RefundType);
                                }
                            }
                        }
                    }
                    //将分页ID置为列表最后一条支付单ID
                    lastId = list.Last().Id;
               
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
           
        }
    }
}
