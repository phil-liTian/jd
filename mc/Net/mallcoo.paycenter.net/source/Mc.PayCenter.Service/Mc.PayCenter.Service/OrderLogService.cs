using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    [DependencyIoc(typeof(IOrderLogService))]
    public class OrderLogService : IOrderLogService
    {
        readonly IOrderLogRepository _repository;
        private readonly IPayChannelRepository payChannelRepository;

        public OrderLogService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IOrderLogRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }

        public async Task InsertMany(IEnumerable<OrderLog> logs)
        {
            await _repository.InsertManyAsync(logs);
        }

        public async Task<OrderLog> AddCreateLog(string orderNo, DateTime createTime)
        {
            var log = CreateLog(orderNo, createTime, OrderEvent.Create, RefundType.Reply);
            await _repository.InsertAsync(log);
            return log;
        }

        public async Task<OrderLog> AddPaymentLog(string orderNo, DateTime paymentTime, int channel)
        {
            var log = CreateLog(orderNo, paymentTime, OrderEvent.Payment, RefundType.Reply, channel);
            await _repository.InsertAsync(log);
            return log;
        }

        public async Task AddPaymentLogs(List<Tuple<string, DateTime, int>> orderLogs)
        {
            List<OrderLog> orderLogList = new List<OrderLog>();
            foreach (var item in orderLogs)
            {
                var log = CreateLog(item.Item1, item.Item2, OrderEvent.Payment, RefundType.Reply, item.Item3);
                orderLogList.Add(log);
            }
            await _repository.InsertManyAsync(orderLogList);
        }

        public async Task<OrderLog> AddRefundCreateLog(string orderNo, string refundNo, DateTime createTime, int channel, string remark, RefundType refundType)
        {
            var log = CreateLog(orderNo, createTime, OrderEvent.Refund, refundType, channel, refundNo, "发起退款申请");
            await _repository.InsertAsync(log);
            return log;
        }

        public async Task<OrderLog> AddRefundSucessLog(string orderNo, string refundNo, int channel, DateTime refundTime, RefundType refundType)
        {
            var log = CreateLog(orderNo, refundTime, OrderEvent.RefundSuccess, refundType, channel, refundNo, "退款成功");
            await _repository.InsertAsync(log);
            return log;
        }

        public async Task<OrderLog> AddManualCreateLog(string orderNo, string refundNo, DateTime orderTime, int channel, RefundType refundType, string remark)
        {
            var log = CreateLog(orderNo, orderTime, OrderEvent.RefundManual, refundType, channel, refundNo, remark + "，已转入人工处理退款，如有疑问请联系客服");
            await _repository.InsertAsync(log);
            return log;
        }

        public async Task<OrderLog> AddManualSuccessLog(string orderNo, string refundNo, int channel, DateTime refundTime, RefundType refundType, bool save = true)
        {
            var log = CreateLog(orderNo, refundTime, OrderEvent.ManualSuccess, refundType, channel, refundNo, "退款成功");
            if (save)
                await _repository.InsertAsync(log);
            return log;
        }

        public async Task<OrderLog> AddManualCancelLog(string orderNo, string refundNo, int channel, DateTime refundTime, string remark, RefundType refundType,
            bool save = true)
        {
            var log = CreateLog(orderNo, refundTime, OrderEvent.ManualCanceled, refundType, channel, refundNo, remark + "退款取消");
            if (save)
                await _repository.InsertAsync(log);
            return log;
        }

        public async Task<List<OrderLog>> GetOrderLogsByNo(string orderNo)
        {
            var list = await _repository.GetByNo(orderNo);
            list = list.OrderByDescending(l => l.ID).ToList();
            return list;
        }

        public async Task<List<OrderLog>> GetRefundLogsByNo(string refundNo)
        {
            var list = await _repository.GetByRefundNo(refundNo);
            list = list.OrderByDescending(l => l.ID).ToList();
            return list;
        }

        public Task<List<string>> GetAllOrderNos()
        {
            return _repository.GetAllOrderNo();
        }

        public async Task AddRefundProcessLog(RefundOrder order)
        {
            string channelName = "";
            var channelInfo = await payChannelRepository.GetByEnum(order.Channel);
            if (channelInfo != null && !string.IsNullOrEmpty(channelInfo.DisplayName))
            {
                channelName = channelInfo.DisplayName;
            }
            var remark = $"{channelName}已受理退款，钱款将在1-7个工作日内返还您的账户";
            var log = CreateLog(order.PayOrderId, DateTime.Now, OrderEvent.RefundProcess, order.RefundType, order.Channel, order.RefundNo, remark);
            await _repository.InsertAsync(log);
        }

        private OrderLog CreateLog(string orderNo, DateTime orderTime, OrderEvent orderEvent,
            RefundType refundType, int channel = (int)PayChannel.None, string refundNo = "", string remark = "")
        {
            var flowType = refundType == RefundType.Reply ? OrderFlowType.Normal : OrderFlowType.Exception;
            return new OrderLog
            {
                OrderNo = orderNo,
                RefundNo = refundNo,
                LogTime = DateTime.Now,
                OrderEvent = orderEvent,
                OrderTime = orderTime,
                Remark = remark,
                Channel = channel,
                FlowType = flowType,
            };
        }


    }
}
