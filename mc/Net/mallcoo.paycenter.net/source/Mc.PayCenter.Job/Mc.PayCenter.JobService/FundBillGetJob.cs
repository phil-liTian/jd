using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 账单定时导出--每天上午10点
    /// </summary>
    public class FundBillGetJob : DistributeJob
    {
        readonly Log _log;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly IFundTradeBillRepository _fundTradeBillRepository;
        readonly IMerchantFundFlowBillRepository _merchantFlowBillRep;
        readonly IFundFlowBillRepository _fundFlowBillRepository;
        readonly IShopApplyMentOrderRepository _shopApplyMentOrderRep;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        readonly IWxBusinessLogRepository _wxBusinessLogRepository;
        public FundBillGetJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _log = new Log(nameof(FundBillGetJob));
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _fundTradeBillRepository = ObjectFactory.GetInstance<IFundTradeBillRepository>(_services);
            _merchantFlowBillRep = ObjectFactory.GetInstance<IMerchantFundFlowBillRepository>(_services);
            _fundFlowBillRepository = ObjectFactory.GetInstance<IFundFlowBillRepository>(_services);
            _shopApplyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _wxBusinessLogRepository = ObjectFactory.GetInstance<IWxBusinessLogRepository>(_services);
            services = _services;
        }

        /// <summary>
        /// 执行
        /// </summary>
        /// <param name="context"></param>
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            //账单日期
            string billDate = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

            _log.Info("电商收付通导出开始,账单日期:" + billDate);

            //获得电商平台账号列表
            var platformAccountList = await _platformAccountRepository.GetPlatformAccountListAsync();

            //获取所有进件成功订单
            var shopApplyOrderList = await _shopApplyMentOrderRep.GetAllFinishOrders();
            //进件工单
            ShopApplyMentOrder applyOrder;

            var provider = ObjectFactory.GetInstance<IBillProvider>(services,(int)PayChannel.WxPayNew);

            if (platformAccountList != null && platformAccountList.Count > 0)
            {
                foreach (var platformAccount in platformAccountList)
                {
                    if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Certificate == null || string.IsNullOrEmpty(platformAccount.CertificatePwd))
                    {
                        _log.Info("电商平台账号异常，账号ID为:" + platformAccount.ID);
                        continue;
                    }
                    if (provider != null)
                    {
                        #region 获取资金交易账单                         
                        try
                        {
                            //获取交易账单
                            var result = await provider.FundTradeBillDownLoad(platformAccount, billDate);
                            if (!string.IsNullOrEmpty(result) && result != "false")
                            {
                                string[] tradeList = result.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                                int tradeLen = tradeList.Length;

                                for (int i = 0; i < tradeLen; i++)
                                {
                                    string[] tradeDetailArray = tradeList[i].Replace("`", "").Split(new string[] { "," }, StringSplitOptions.None);

                                    if (i > 0 && i < (tradeLen - 2))
                                    {
                                        FundTradeBill bill = new FundTradeBill();
                                        if (!string.IsNullOrEmpty(tradeDetailArray[0]))
                                        {

                                            var mchId = tradeDetailArray[3];
                                            applyOrder = new ShopApplyMentOrder();
                                            if (!string.IsNullOrEmpty(mchId))
                                            {
                                                applyOrder = shopApplyOrderList.Where(p => p.MchId == mchId).FirstOrDefault();
                                                if (applyOrder != null && applyOrder.ID > 0)
                                                {
                                                    bill.MallId = applyOrder.MallId;
                                                }
                                            }

                                            bill.TradeTime = Convert.ToDateTime(tradeDetailArray[0]);
                                            bill.AppId = tradeDetailArray[1];
                                            bill.MchId = tradeDetailArray[2];
                                            bill.SubMchid = tradeDetailArray[3];
                                            bill.DeviceId = tradeDetailArray[4];
                                            bill.TransactionId = tradeDetailArray[5];
                                            bill.OutTradNo = tradeDetailArray[6];
                                            bill.OpenId = tradeDetailArray[7];

                                            bill.TradeType = tradeDetailArray[8];
                                            bill.TradeState = tradeDetailArray[9];
                                            bill.BankType = tradeDetailArray[10];
                                            bill.FeeType = tradeDetailArray[11];
                                            bill.SettlementTotalFee = Convert.ToDecimal(tradeDetailArray[12]);
                                            bill.CouponFee = Convert.ToDecimal(tradeDetailArray[13]);
                                            bill.RefundId = tradeDetailArray[14];
                                            bill.OutRefundNo = tradeDetailArray[15];
                                            bill.SettlementRefundFee = Convert.ToDecimal(tradeDetailArray[16]);
                                            bill.CouponRefundFee = Convert.ToDecimal(tradeDetailArray[17]);
                                            bill.RefundType = tradeDetailArray[18];
                                            bill.RefundStatus = tradeDetailArray[19];

                                            bill.GoodsName = tradeDetailArray[20];
                                            bill.Attach = tradeDetailArray[21];
                                            bill.Fee = Convert.ToDecimal(tradeDetailArray[22]);
                                            bill.Rate = tradeDetailArray[23];

                                            bill.TotalFee = Convert.ToDecimal(tradeDetailArray[24]);
                                            bill.ApplyRefundFee = Convert.ToDecimal(tradeDetailArray[25]);
                                            bill.RateNote = tradeDetailArray[26];
                                            bill.CreateTime = DateTime.Now;

                                            await _fundTradeBillRepository.InsertAsync(bill);
                                        }
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            _log.Info("微信电商收付通导出异常，交易账单,platformAccount账号:" + platformAccount.ID + ",账单日期:" + billDate);
                            _log.Info(ex.ToString());
                        }

                        #endregion

                        #region 获取商户资金账单

                        try
                        {
                            //获取商户资金账单
                            var merchantFlowresult = await provider.MerchantFundFlowBillDownLoad(platformAccount, billDate);

                            if (!string.IsNullOrEmpty(merchantFlowresult) && merchantFlowresult != "false")
                            {
                                string[] merchantBillList = merchantFlowresult.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                                int merchantBillLen = merchantBillList.Length;

                                for (int i = 0; i < merchantBillLen; i++)
                                {
                                    string[] merchantBillArray = merchantBillList[i].Replace("`", "").Split(new string[] { "," }, StringSplitOptions.None);

                                    if (i > 0 && i < (merchantBillLen - 2))
                                    {
                                        MerchantFundFlowBill merchantBill = new MerchantFundFlowBill();
                                        if (!string.IsNullOrEmpty(merchantBillArray[0]))
                                        {

                                            var mchId = merchantBillArray[11];
                                            applyOrder = new ShopApplyMentOrder();
                                            if (!string.IsNullOrEmpty(mchId))
                                            {
                                                applyOrder = shopApplyOrderList.Where(p => p.MchId == mchId).FirstOrDefault();
                                                if (applyOrder != null && applyOrder.ID > 0)
                                                {
                                                    merchantBill.MallId = applyOrder.MallId;
                                                }
                                            }

                                            merchantBill.TradeTime = Convert.ToDateTime(merchantBillArray[0]);
                                            merchantBill.PaymentNumber = merchantBillArray[1];
                                            merchantBill.TransactionId = merchantBillArray[2];
                                            merchantBill.BusinessName = merchantBillArray[3];
                                            merchantBill.BusinessType = merchantBillArray[4];
                                            merchantBill.InoutType = merchantBillArray[5];

                                            if (merchantBillArray[5].Trim() == "收入")
                                            {
                                                merchantBill.FundInoutType = FundInoutType.Income;
                                            }
                                            else if (merchantBillArray[5].Trim() == "支出")
                                            {
                                                merchantBill.FundInoutType = FundInoutType.Outlay;
                                            }
                                            else
                                            {
                                                merchantBill.FundInoutType = FundInoutType.Undetermined;
                                            }
                                            merchantBill.InoutFee = Convert.ToDecimal(merchantBillArray[6]);
                                            merchantBill.BalanceFee = Convert.ToDecimal(merchantBillArray[7]);

                                            merchantBill.Applicant = merchantBillArray[8];
                                            merchantBill.Remarks = merchantBillArray[9];
                                            merchantBill.VoucherNumber = merchantBillArray[10];
                                            merchantBill.MchId = merchantBillArray[11];
                                            merchantBill.AccountType = merchantBillArray[12];
                                            merchantBill.Channel = (int)PayChannel.WxPayNew;
                                            merchantBill.CreateTime = DateTime.Now;
                                            await _merchantFlowBillRep.InsertAsync(merchantBill);
                                        }
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            _log.Info("微信电商收付通导出异常，商户资金账单,platformAccount账号:" + platformAccount.ID + ",账单日期:" + billDate);
                            _log.Error("微信电商收付通导出异常，商户资金账单,platformAccount账号:" + platformAccount.ID + ",账单日期:" + billDate);
                            _log.Error("微信电商收付通导出异常:", ex);
                            await _wxBusinessLogRepository.InsertAsync(new WxBusinessLog()
                            {
                                ApplyChannel = ApplyMentChannel.WeiXin,
                                RequestType = BusinessRequestType.WxBusinessCircleBill,
                                CreateTime = DateTime.Now,
                                Content = "微信电商收付通导出异常，商户资金账单,platformAccount账号:" + platformAccount.ID + ",账单日期:" + billDate,
                                ResponseInfo = ""
                            });
                        }

                        #endregion

                        #region 获取资金账单


                        try
                        {
                            //获取资金账单
                            var flowResult = await provider.FundFlowBillDownLoad(platformAccount, billDate);

                            if (!string.IsNullOrEmpty(flowResult) && flowResult != "false")
                            {
                                string[] flowBillList = flowResult.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                                int flowLen = flowBillList.Length;

                                for (int i = 0; i < flowLen; i++)
                                {
                                    string[] flowBillArray = flowBillList[i].Replace("`", "").Split(new string[] { "," }, StringSplitOptions.None);

                                    if (i > 0 && i < (flowLen - 2))
                                    {
                                        FundFlowBill flowBill = new FundFlowBill();
                                        if (!string.IsNullOrEmpty(flowBillArray[0]))
                                        {
                                            flowBill.TradeTime = Convert.ToDateTime(flowBillArray[0]);
                                            flowBill.PaymentNumber = flowBillArray[1];
                                            flowBill.TransactionId = flowBillArray[2];
                                            flowBill.BusinessName = flowBillArray[3];
                                            flowBill.BusinessType = flowBillArray[4];
                                            flowBill.InoutType = flowBillArray[5];

                                            if (flowBillArray[5].Trim() == "收入")
                                            {
                                                flowBill.FundInoutType = FundInoutType.Income;
                                            }
                                            else if (flowBillArray[5].Trim() == "支出")
                                            {
                                                flowBill.FundInoutType = FundInoutType.Outlay;
                                            }
                                            else
                                            {
                                                flowBill.FundInoutType = FundInoutType.Undetermined;
                                            }
                                            flowBill.InoutFee = Convert.ToDecimal(flowBillArray[6]);
                                            flowBill.BalanceFee = Convert.ToDecimal(flowBillArray[7]);

                                            flowBill.Applicant = flowBillArray[8];
                                            flowBill.Remarks = flowBillArray[9];
                                            flowBill.VoucherNumber = flowBillArray[10];
                                            flowBill.Channel = (int)PayChannel.WxPayNew;
                                            flowBill.CreateTime = DateTime.Now;
                                            await _fundFlowBillRepository.InsertAsync(flowBill);
                                        }
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            _log.Info("微信电商收付通导出异常，资金账单,platformAccount账号:" + platformAccount.ID + ",账单日期:" + billDate);
                            _log.Info(ex.ToString());
                        }
                        #endregion
                    }
                }
            }
            _log.Info("电商收付通导出结束,账单日期:" + billDate);
        }
    }
}
