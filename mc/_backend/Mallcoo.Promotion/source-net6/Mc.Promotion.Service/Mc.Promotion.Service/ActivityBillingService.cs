using Mc.Promotion.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BillingClient = Mc.InvoiceCenter.Client.APIClient;

namespace Mc.Promotion.Service
{
    /// <summary>
    /// 开票任务查询
    /// </summary>
    public class ActivityBillingService
    {
        #region 仓储
        /// <summary>
        /// 开票结果查询任务
        /// </summary>
        private readonly ActivityBillingTaskRepo billingTaskRepo;
        /// <summary>
        /// 开票记录
        /// </summary>
        private readonly ActivityBillingRecordRepo billingRecordRepo;
        /// <summary>
        /// 构造
        /// </summary>
        public ActivityBillingService(ActivityBillingTaskRepo billingTaskRepo,ActivityBillingRecordRepo billingRecordRepo)
        {
            this.billingTaskRepo = billingTaskRepo;
            this.billingRecordRepo = billingRecordRepo;
        }

        #endregion

        #region 执行
        public async Task Execcute()
        {
            var isExists = await billingTaskRepo.IsExists();
            if (!isExists)
                return;
            var billingTask = await billingTaskRepo.GetBillingTask();
            if (billingTask == null)
                return;

            #region 查询订单数据
            var request = new InvoiceCenter.ClientApp.Service.ContractModel.QueryInvoiceOrderRequest
            {
                MallID= billingTask.MallID,
                UID = billingTask.UserID,
                InvoiceOrderNo = billingTask.InvoiceOrderNo
            };
            #endregion
            try
            {
                var billingResult = await BillingClient.GetInstance.QueryInvoiceOrderAsync(request: request);
                if (billingResult.Code == 1 && billingResult.Data != null)
                {
                    if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceSuccess)
                    {
                        await billingTaskRepo.SuccessfulTask(id: billingTask.ID, mess: "开票成功");
                        await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                                   invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                                   status: 2);
                    }
                    else if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.PreOrderTimeout)
                    {
                        await billingTaskRepo.FailTask(id: billingTask.ID, mess: "预下单超时");
                        await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                                   invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                                   status: 3);
                    }
                    else if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceFail)
                    {
                        await billingTaskRepo.FailTask(id: billingTask.ID, mess: "开票失败");
                        await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                                   invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                                   status: 3);
                    }
                    else if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceApplyFail)
                    {
                        await billingTaskRepo.FailTask(id: billingTask.ID, mess: "申请失败");
                        await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                                   invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                                   status: 3);
                    }
                    else if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceTimeout)
                    {
                        await billingTaskRepo.FailTask(id: billingTask.ID, mess: "开票超时");
                        await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                                   invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                                   status: 3);
                    }
                    else //if (billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.InvoiceOpening ||
                         //   billingResult.Data.InvoiceStatus == InvoiceCenter.Enum.InvoiceStatus.PreOrderSuccess)
                    {
                        // 开票中、预下单成功 重新执行任务Mc.Mall.Code
                        await billingTaskRepo.ResetTask(id: billingTask.ID);
                    }
                }
                else
                {
                    // 重新执行任务
                    await billingTaskRepo.ResetTask(id: billingTask.ID);
                }
            }catch(Exception ex)
            {
                // 重新执行任务
                // await billingTaskRepo.ResetTask(id: billingTask.ID,mess:$"{ex.Message}|{ex.StackTrace}");
                if (billingTask.TryCount > 50)
                {
                    await billingTaskRepo.FailTask(id: billingTask.ID, mess: $"{ex.Message}|{ex.StackTrace}");
                    await billingRecordRepo.ModifyBillingState(mallID: billingTask.MallID,
                                                               invoiceOrderNo: billingTask.InvoiceOrderNo,
                                                               status: 3);
                }
                else
                {
                    // 重新执行任务
                    await billingTaskRepo.ResetTask(id: billingTask.ID, mess: $"{ex.Message}|{ex.StackTrace}");
                }
            }
        }
        #endregion

    }
}
