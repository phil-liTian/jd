using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 聚合账单历史获取任务
    /// </summary>
    public class JdAggregateFundBillGetHistoryJob : DistributeJob
    {
        readonly Log _log;
        //聚合进件工单
        protected IJdaShopApplyMentOrderRepository _jdaApplyMentOrderRep;

        protected IJdAMerchantFundFlowBillRepository _jdaMerchantBillRep;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public JdAggregateFundBillGetHistoryJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _log = new Log(nameof(JdAggregateFundBillGetJob));
            _jdaApplyMentOrderRep = ObjectFactory.GetInstance<IJdaShopApplyMentOrderRepository>(_services);
            _jdaMerchantBillRep = ObjectFactory.GetInstance<IJdAMerchantFundFlowBillRepository>(_services);
            services = _services;
        }


        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="context"></param>
        public override async Task DistributeExecute(IJobExecutionContext context)
        {

            _log.Info("聚合历史账单开始导出--2021.02.05");
            DateTime acquireTime = new DateTime(2021, 03, 26);

            string billDate = "";

            //获取所有进件成功订单
            var shopApplyOrderList = await _jdaApplyMentOrderRep.GetFinishedOrderList();
            var provider = ObjectFactory.GetInstance<IBillProvider>(services,(int)PayChannel.JdaWhiteBill);
            if (provider != null)
            {
                foreach (var applyOrder in shopApplyOrderList)
                {
                    for (int j = 1; j <= 55; j++)
                    {
                        billDate = acquireTime.AddDays(-j).ToString("yyyy-MM-dd");
                        try
                        {
                            //获取交易账单
                            var merchantBillresult = await provider.ChannelMerchantBillDownLoad(billDate, (int)PayChannel.JdaWhiteBill, 0, applyOrder.ChannelOrderId);

                            if (merchantBillresult.IsSuccess)
                            {
                                string[] merchantBillList = merchantBillresult.JdAResult.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                                int merchantBillLen = merchantBillList.Length;

                                for (int i = 0; i < merchantBillLen; i++)
                                {
                                    string[] merchantBillArray = merchantBillList[i].Replace("`", "").Split(new string[] { "," }, StringSplitOptions.None);

                                    if (i > 0 && i < merchantBillLen)
                                    {
                                        JdAMerchantFundFlowBill merchantBill = new JdAMerchantFundFlowBill();
                                        if (!string.IsNullOrEmpty(merchantBillArray[0]) && applyOrder.ChannelOrderId == merchantBillArray[0])
                                        {
                                            merchantBill.MallId = applyOrder.MallId;
                                            merchantBill.ShopAccountId = applyOrder.ShopAccountId;
                                            merchantBill.CustomerNum = merchantBillArray[0];
                                            merchantBill.MerchantName = merchantBillArray[1];
                                            merchantBill.CompleteTime = Convert.ToDateTime(merchantBillArray[2]);
                                            merchantBill.PayType = merchantBillArray[3];
                                            merchantBill.TransactionId = merchantBillArray[4];
                                            merchantBill.OrderNum = merchantBillArray[5];
                                            merchantBill.RefundOrderNum = merchantBillArray[6];
                                            merchantBill.OrderStatus = merchantBillArray[7];

                                            merchantBill.OrderAmount = merchantBillArray[8];
                                            merchantBill.PlatformSubsidyAmount = merchantBillArray[9];
                                            merchantBill.MerchantDiscountAmount = merchantBillArray[10];
                                            merchantBill.RefundAmount = merchantBillArray[11];
                                            merchantBill.Amount = merchantBillArray[12];
                                            merchantBill.TradeFee = merchantBillArray[13];
                                            merchantBill.SettleableAmount = merchantBillArray[14];
                                            merchantBill.Cashier = merchantBillArray[15];
                                            merchantBill.Taipai = merchantBillArray[16];
                                            merchantBill.ShopNum = merchantBillArray[17];

                                            merchantBill.ShopName = merchantBillArray[18];
                                            merchantBill.PaymentRemarks = merchantBillArray[19];
                                            merchantBill.CollectionRemarks = merchantBillArray[20];
                                            merchantBill.ShareType = merchantBillArray[21];
                                            merchantBill.ShareTotalAmount = merchantBillArray[22];
                                            merchantBill.ShareDetail = merchantBillArray[23];
                                            merchantBill.ShareStatus = merchantBillArray[24];
                                            merchantBill.SettlementFeeCollector = merchantBillArray[25];
                                            merchantBill.ShareRefundDetail = merchantBillArray[26];
                                            merchantBill.CouponType = merchantBillArray[27];
                                            merchantBill.CouponAmount = merchantBillArray[28];
                                            merchantBill.DiscountDetail = merchantBillArray[29];
                                            merchantBill.RequestNum = merchantBillArray[30];

                                            merchantBill.WhiteBillStages = merchantBillArray[31];
                                            merchantBill.WhiteBillFee = merchantBillArray[32];
                                            merchantBill.CreateTime = DateTime.Now;
                                            await _jdaMerchantBillRep.InsertAsync(merchantBill);
                                        }
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                            _log.Info("京东聚合账单导出异常，商户号为{0},异常原因{1}:", applyOrder.ChannelOrderId, ex);
                        }

                    }
                }
            }

            _log.Info("聚合历史账单导出结束");
        }



       
    }
}
