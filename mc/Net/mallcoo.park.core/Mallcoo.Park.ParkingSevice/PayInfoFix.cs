using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.Park.ParkingSevice
{
    [DisallowConcurrentExecutionAttribute]
    public class PayInfoFix : IJob
    {
        private readonly ILogger _logger = RepositoryContainer.Resolve<ILoggerFactory>().CreateLogger<PayInfoFix>();
        private ParkFeeOrderRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderRepo>();
        private ParkFeeOrderLogRepo parkFeeOrderLogRepo = RepositoryContainer.Resolve<ParkFeeOrderLogRepo>();

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                List<ParkFeeOrder> list = new List<ParkFeeOrder>();
                var orderList = await parkFeeOrderRepo.GetPayList(Mc.Park.Service.ConfigUtil.FixInfoDays);
                var orderList2 = await parkFeeOrderRepo.GetPayList2(Mc.Park.Service.ConfigUtil.FixInfoDays);
                if (orderList?.Count > 0)
                {
                    list.AddRange(orderList);
                }
                if (orderList2?.Count > 0)
                {
                    list.AddRange(orderList2);
                }
                foreach (var order in list)
                {
                    await FixInfo(order);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
            }
        }

        public async Task FixInfo(ParkFeeOrder order)
        {
            try
            {
                //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order.OrderTradeNo, $"信息补齐Test--->{order.OrderTradeNo}"));
                var res =  await Mc.Park.Service.Client.ServiceClient.GetInstance.HanldePayOrderAsync(new Mc.Park.Service.ContractModel.OrderTradeNoRequest() { OrderTradeNo = order.OrderTradeNo });
                //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order.OrderTradeNo, $"信息补齐Test(res)--->{Newtonsoft.Json.JsonConvert.SerializeObject(res)}"));
            }
            catch (Exception ex)
            {
                //await parkFeeOrderLogRepo.InsertAsync(new Mc.Park.Entity.ParkFeeOrderLog(order.OrderTradeNo, $"信息补齐Test(ex)--->{ex.Message}"));
                _logger.LogError(ex.Message);
            }
        }

    }
}
