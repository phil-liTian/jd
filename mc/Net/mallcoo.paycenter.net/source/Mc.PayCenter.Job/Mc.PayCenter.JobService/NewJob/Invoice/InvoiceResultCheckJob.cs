using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 开票结果查询任务
    /// </summary>
    [DependencyIoc(typeof(InvoiceResultCheckJob))]
    public class InvoiceResultCheckJob : JobBase<InvoiceResultCheckTask>
    {

        readonly IInvoiceResultCheckTaskRepository _taskRepository;

        readonly IInvoiceOrderRepository _invoiceOrderRep;

        protected readonly ISharingProfitOrderRepository _sharingProfitOrderRep;

        public InvoiceResultCheckJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, 10, 200, 20)
        {
            _taskRepository = ObjectFactory.GetInstance<IInvoiceResultCheckTaskRepository>(_services);
            _invoiceOrderRep = ObjectFactory.GetInstance<IInvoiceOrderRepository>(_services);
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
        }

        protected override async Task<InvoiceResultCheckTask> GetJobTask(int secons)
        {
            return await _taskRepository.GetOneTask(secons);
        }

        protected override async Task RemoveTask(InvoiceResultCheckTask task)
        {
            await _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(InvoiceResultCheckTask task, CancellationTokenSource token)
        {

            var invoiceOrder = await _invoiceOrderRep.GetAsync(task.ID);


            var result = await Mc.InvoiceCenter.Client.APIClient.GetInstance.QueryInvoiceOrderAsync(new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest()
            {
                InvoiceOrderNo = invoiceOrder.InvoiceOrderNo,
                MallID = invoiceOrder.MallId,
                ShopID = invoiceOrder.ShopId
            });

            if (result.Code == 1 && result.Data != null)
            {
                bool flag = false;

                var invoiceFailStatusList = new InvoiceCenter.Enum.InvoiceStatus[] { InvoiceCenter.Enum.InvoiceStatus.InvoiceFail, InvoiceCenter.Enum.InvoiceStatus.PreOrderTimeout, InvoiceCenter.Enum.InvoiceStatus.InvoiceTimeout ,
                InvoiceCenter.Enum.InvoiceStatus.InvoiceApplyFail};

                InvoiceStatus invoiceStatus = InvoiceStatus.Invoicing;

                if (result.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceSuccess)
                {
                    invoiceOrder.Status = InvoiceOrderStatus.InvoiceSuccess;
                    invoiceOrder.StatusDesc = InvoiceOrderStatus.InvoiceFail.Description();
                    flag = true;
                    invoiceStatus = InvoiceStatus.Invoiced;
                }
                else if (invoiceFailStatusList.Contains(result.Data.InvoiceStatus))
                {
                    invoiceOrder.Status =InvoiceOrderStatus.InvoiceFail;
                    invoiceOrder.StatusDesc = InvoiceOrderStatus.InvoiceFail.Description();
                    flag = true;
                    invoiceStatus = InvoiceStatus.NotInvoiced;
                }
                task.ErrMsg = (int)result.Data.InvoiceStatus + ":" + result.Data.InvoiceStatus_S;
                if (flag)
                {
                    var orderIds = invoiceOrder.PayOrderIdList.Distinct().ToList();

                    var chargeOrderList = await _sharingProfitOrderRep.GetOrdersByPayOrderIds(orderIds, invoiceOrder.MchId,
                        invoiceOrder.Channel, SharingProfitStatus.Finished
                        );
                    if (chargeOrderList != null && chargeOrderList.Count > 0)
                    {
                        foreach (var item in chargeOrderList)
                        {
                            item.InvoiceStatus = invoiceStatus;
                        }
                        await _sharingProfitOrderRep.UpdateManyAsync(chargeOrderList);
                    }
                    await _invoiceOrderRep.InsertOrUpdateAsync(invoiceOrder, false);
                    return true;
                }

            }
            else
            {
                task.ErrMsg = result.Message;
            }
            await IncremTaskCount(task);
            return false;
        }

        protected override Task UnLockTask(InvoiceResultCheckTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }

        async Task IncremTaskCount(InvoiceResultCheckTask task)
        {
            try
            {
                task.RetryCount++;
                task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
