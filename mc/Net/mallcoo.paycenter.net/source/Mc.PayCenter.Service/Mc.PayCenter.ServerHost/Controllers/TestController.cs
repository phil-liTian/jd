using Mc.PayCenter.BaseRepository.EntityFramework;
using Mc.PayCenter.Data;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Models;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace Mc.PayCenter.ServerHost.Controllers
{

    [Route("[controller]/[action]")]
    public class TestController : ApiControllerBase
    {
        readonly IPaymentOrderRepository _repository;
        readonly IRefundOrderRepository _refundRepository;
        //readonly IPaymentProviderFactory _factory;
        readonly IRefundOrderService _refundService;

        readonly PaymentProviderFactory paymentProviderFactory = null;

        public TestController(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _refundRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);
            _refundService = ObjectFactory.GetInstance<IRefundOrderService>(_services);
            //_factory = ObjectFactory.GetInstance<IPaymentProviderFactory>();

            paymentProviderFactory = ObjectFactory.GetInstance<PaymentProviderFactory>(_services);
        }

        [HttpGet]
        public IActionResult Invoke()
        {
            return new JsonResult("OK");
        }
        [HttpGet]
        public async Task<bool> OrderQuery(string orderNo, int payTarget)
        {
            if (await _repository.Exists(orderNo, payTarget)) 
            {
                var order = await _repository.GetByOrderNo(orderNo, 0);
                var refundorder = (await _refundRepository.GetRefundOrderByOrderNo(order.Id, order.MallId)).FirstOrDefault();
                using (var conn = new PayCenterConnection())
                {
                    var tran = conn.BeginTransaction();
                    order.OrderDes = order.OrderDes + 1;
                    try
                    {
                        await conn.UpdateAsync(order, tran);
                        await conn.UpdateAsync(refundorder, tran);
                        tran.Commit();
                        return true;
                    }
                    catch (Exception e) 
                    {
                        tran.Rollback();
                    }
                }
                return false;
            }
            SearchPaymentOrderModel searchPaymentOrderModel = new SearchPaymentOrderModel() { MallID = 10296 };
            var orders = await _repository.GetPage(searchPaymentOrderModel, 100, 1);
            return orders.Any();
        }
        [HttpGet]
        public async Task<bool> OrderQueryTest(string orderNo, int channel)
        {
            var order = await _repository.GetAsync(orderNo);
            var task = new OrderQueryTask
            {
                ID = $"{orderNo}_{channel}_{order.PayAccountVersion}",
                OrderId = order.Id,
                AccountVersion = order.PayAccountVersion,
                Channel = (int)channel,
            };
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            await provider.OrderQuery(task);
            return true;
        }
        [HttpGet]
        public async Task<bool> RefundQuery(string refundNo, int channel)
        {
            var order = await _refundRepository.GetAsync(refundNo);
            var provider = await paymentProviderFactory.GetPayProvider(channel);
            await provider.RefundQuery(order);
            return true;
        }
        [HttpGet]
        public async Task<bool> DoRefund(string refundNo)
        {
            var order = await _refundRepository.GetAsync(refundNo);
            var provider = await paymentProviderFactory.GetPayProvider(order.Channel);
            await provider.DoOrderRefund(order);
            return true;
        }
        [HttpGet]
        public async Task<bool> Refund(string refundNo, string orderno, decimal amount, int appid)
        {
            var result = await _refundService.RefundCreate(new RefundRequest
            {
                OrderNo = orderno,
                Amount = amount,
                AppId = appid,
                Header = null,
                OperatorName = "system",
                OperatorUserId = 0,
                RefundNo = refundNo,
                RefundDes = "test refund"
            });
            return await DoRefund(result.RefundId);
        }
        public string Index()
        {
            var a = GetName().Result;
            return a;
        }
        async Task<string> GetName()
        {
            var client = new HttpClient();
            var result = await client.GetAsync("http://www.baidu.com/");
            return result.Content.ReadAsStringAsync().Result;
        }
    }
}
