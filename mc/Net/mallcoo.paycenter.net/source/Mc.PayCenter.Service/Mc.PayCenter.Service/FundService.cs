using Mc.PayCenter.Data;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Data.MongoRepositorys.Fund;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Fund;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Util;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 相关资金管理的接口
    /// </summary>
    [DependencyIoc(typeof(IFundService))]
    public class FundService : IFundService
    {
        private readonly IFundWithdrawRepository fundWithdrawRepository;
        private readonly ISubsidyOrderRepository subsidyOrderRepository;
        private readonly ISubsidyReturnOrderRepository subsidyReturnOrderRepository;
        readonly IFundDetailExportTaskRepository _fundDetailExportTaskRep;
        protected readonly IShopAccountRepository _shopAccountRepository;

        private readonly IPaymentOrderRepository _payorOrderRepository;
        private readonly IRefundOrderRepository _refundOrderRepository;
        private readonly IPayChannelRepository payChannelRepository;

        private readonly IAppAccountRepository _appAccountRep;

        readonly ICacheService _cacheService;

        //分账相关
        protected ISharingProfitOrderRepository _sharingProfitOrderRep;
        protected ISharingProfitReturnOrderRepository _sharingProfitReturnOrderRep;
        private readonly IShopMallPayChannelConfigRepository _mallShopPayChannelConfigRep;


        //资金出境相关
        private readonly IFundOverseaPayOrderRepository _fundOverseaPayOrderRep;


        private IApplyAccountConfigRepository _applyAccountConfigRep;
        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        private Microsoft.Extensions.DependencyInjection.IServiceCollection services = null;
        public FundService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            services = _services;

            fundWithdrawRepository = ObjectFactory.GetInstance<IFundWithdrawRepository>(_services);
            _cacheService = ObjectFactory.GetInstance<ICacheService>(_services);
            subsidyOrderRepository = ObjectFactory.GetInstance<ISubsidyOrderRepository>(_services);
            subsidyReturnOrderRepository = ObjectFactory.GetInstance<ISubsidyReturnOrderRepository>(_services);
            _fundDetailExportTaskRep = ObjectFactory.GetInstance<IFundDetailExportTaskRepository>(_services);
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);

            _payorOrderRepository = ObjectFactory.GetInstance<IPaymentOrderRepository>(_services);
            _refundOrderRepository = ObjectFactory.GetInstance<IRefundOrderRepository>(_services);

            //分账相关
            //分账单
            _sharingProfitOrderRep = ObjectFactory.GetInstance<ISharingProfitOrderRepository>(_services);
            _sharingProfitReturnOrderRep = ObjectFactory.GetInstance<ISharingProfitReturnOrderRepository>(_services);

            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);

            _mallShopPayChannelConfigRep = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
            _appAccountRep = ObjectFactory.GetInstance<IAppAccountRepository>(_services);


            _fundOverseaPayOrderRep = ObjectFactory.GetInstance<IFundOverseaPayOrderRepository>(_services);

            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
        }

        /// <summary>
        /// 查询店铺相关情况
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundBalanceQueryResult>> FundBalanceQuery(FundBalanceQueryRequest request)
        {
            PayResponse<FundBalanceQueryResult> result = new PayResponse<FundBalanceQueryResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundBalanceQueryResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            IFundProvider provider = ObjectFactory.GetInstance<IFundProvider>(services, request.Channel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }
            var response = await provider.FundBalanceQuery(request.MchId, request.ShopId, request.MallId, request.Channel);
            result.Data = new FundBalanceQueryResult()
            {
                ChannelBalance = new List<ChannelBalance>() { new ChannelBalance() {
                    Channel = request.Channel,
                    AccountBalance  =  response.available_amount + response.pending_amount,
                    BankCardNo = Util.Common.EncodeBankCardNo(response.BankCardNo,4,4),
                    BankType = response.BankType,
                    CanWithdrawAmount =response.available_amount>response.DepositAmount?(response.available_amount-response.DepositAmount):0,
                    DepositAmount = response.DepositAmount,
                    FreezeAmount = response.pending_amount,
                    MchNo = response.MchNo,
                    PendingAmount = response.pending_amount,
                    CanGetAmount = response.CanGetAmount,
                    CanGetFundDetail = response.CanGetFundDetail,
                    CanWithdrawal = response.CanWithdrawal,
                    Remark = response.Remark,
                    TransferDays = 1,
                    CanGetPaymentDetail=response.CanGetPaymentDetail,
                    CanGetReceivedAmount=response.CanGetReceivedAmount,
                    ReceivedAmount=response.ReceivedAmount,
                    CanGetInvoiceDetail=response.CanGetInvoiceDetail,
                    CanGetFundOverseaDetail=response.CanGetFundOverseaDetail,
                    FundOverseaAmount=response.FundOverseaAmount,
                } },
                DayBalance = new DayBalance() { ReceiptCount = 0, ReciptAmount = 0M },
                MonthBalance = new MonthBalance() { ReceiptCount = 0, ReciptAmount = 0M },
                TotalBalance = response.available_amount + response.pending_amount
            };
            return result;
        }

        public async Task<PayResponse<string>> MerchantFundBalanceQuery(MerchantFundBalanceRequest request)
        {
            PayResponse<string> payResponse = new PayResponse<string>()
            {
                Code = 1,
                Data = string.Empty
            };
            IFundProvider provider = ObjectFactory.GetInstance<IFundProvider>(services, request.Channel);
            var response = await provider.MerchantFundBalanceQuery(request.MallId, request.Channel);
            payResponse.Data = response;
            return payResponse;
        }

        /// <summary>
        /// 资金提现
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithdrawResult>> FundWithdraw(FundWithdrawRequest request)
        {
            PayResponse<FundWithdrawResult> result = new PayResponse<FundWithdrawResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundWithdrawResult() { }
            };
            //查询当前数据是否已经创建
            FundWithdraw withdraw = null;
            withdraw = await fundWithdrawRepository.GetFundWithdrawByBussinessNo(request.ShopId, request.MallId, request.BusinessNo);
            if (withdraw != null)
            {
                result.Data = new FundWithdrawResult()
                {
                    WithdrawNo = withdraw.WithdrawNo,
                    WithdrawOutNo = withdraw.ID
                };
            }
            else
            {
                string distributedLockKey = "DK-Withdraw-" + request.MallId + "-" + request.ShopId;
                TimeSpan distributedLockTime = new TimeSpan(0, 1, 0);
                using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
                {
                    if (!lockResult.GetLockResult())
                    {
                        throw new Entity.Exceptions.McPayException(ResponseCode.FundWithdrawTimeSpan);
                    }
                    withdraw = await fundWithdrawRepository.GetFundWithdrawByBussinessNo(request.ShopId, request.MallId, request.BusinessNo);
                    if (withdraw != null)
                    {
                        result.Data = new FundWithdrawResult()
                        {
                            WithdrawNo = withdraw.WithdrawNo,
                            WithdrawOutNo = withdraw.ID
                        };
                    }

                    //查询商户最后一次提现的记录，如果低于15s，就不可以提现
                    var lastWithdraw = await fundWithdrawRepository.GetLastFundWithdraw(request.ShopId, request.MallId, request.Channel);
                    if (lastWithdraw != null && (DateTime.Now - lastWithdraw.WithdrawDate).Ticks < new TimeSpan(0, 0, 15).Ticks)
                    {
                        throw new Entity.Exceptions.McPayException(ResponseCode.FundWithdrawTimeSpan);
                    }

                    IFundProvider provider = ObjectFactory.GetInstance<IFundProvider>(services, request.Channel);
                    if (provider == null)
                    {
                        result.Code = (int)ResponseCode.ChannelNotSupportFund;
                        result.Message = ResponseCode.ChannelNotSupportFund.Description();
                        return result;
                    }
                    withdraw = new Entity.FundWithdraw()
                    {
                        Amount = request.WithdrawAmount,
                        BussinessNo = request.BusinessNo,
                        Remark = request.Remark,
                        MallId = request.MallId,
                        ShopId = request.ShopId,
                        Channel = request.Channel
                    };
                    if (request.Channel == (int)PayChannel.AllInSharing)
                    {
                        withdraw.ID = StringUtils.GenerateLengthId(PayCenterConst.WithdrawOrderPre, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                    }
                    else
                    {
                        withdraw.ID = StringUtils.GenerateId(PayCenterConst.WithdrawOrderPre, "", _cacheService.IncByKey(PayCenterConst.PayOrderIncKey));
                    }
                    var response = await provider.FundWithdraw(withdraw);
                    result.Data = new FundWithdrawResult()
                    {
                        WithdrawNo = response.WithdrawNo,
                        WithdrawOutNo = response.WithdrawOutNo
                    };
                }
            }
            return result;
        }

        /// <summary>
        /// 提现记录，支持分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithDrawRecordResult>> FundWithDrawRecord(FundWithDrawRecordRequest request)
        {
            PayResponse<FundWithDrawRecordResult> result = new PayResponse<FundWithDrawRecordResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundWithDrawRecordResult() { FundWithDrawRecord = new List<Protocol.FundWithDrawRecord>() }
            };
            var response = await fundWithdrawRepository.GetFundWithdraws(request.ShopId, request.MallId, request.Channel, request.PageSize, request.PageIndex);
            response.ForEach(l =>
            {
                result.Data.FundWithDrawRecord.Add(new Protocol.FundWithDrawRecord()
                {
                    Amount = l.Amount,
                    BankCardNo = Util.Common.EncodeBankCardNo(l.BankCardNo, 4, 4),
                    BankType = l.BankType,
                    Date = l.WithdrawDate,
                    RecordId = l.ID,
                    State = l.State,
                    WithdrawNo = l.WithdrawNo
                });
            });
            return result;
        }

        /// <summary>
        /// 查询单次提现的明细数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundWithDrawRecordDetailResult>> FundWithDrawRecordDetail(FundWithDrawRecordDetailRequest request)
        {
            PayResponse<FundWithDrawRecordDetailResult> result = new PayResponse<FundWithDrawRecordDetailResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundWithDrawRecordDetailResult()
            };
            var response = await fundWithdrawRepository.GetFundWithdraw(request.ShopId, request.MallId, request.RecordId);
            if (response == null)
            {
                result.Code = (int)ResponseCode.FundWithdrawNotFound;
                result.Message = ResponseCode.FundWithdrawNotFound.Description();
                return result;
            }

            result.Data = new FundWithDrawRecordDetailResult()
            {
                Date = response.WithdrawDate,
                FailDescription = response.FailDescription,
                FundAccount = new FundAccount()
                {
                    BankCardNo = Util.Common.EncodeBankCardNo(response.BankCardNo, 4, 4),
                    BankType = response.BankType
                },
                OutOrderNo = response.ID,
                Remark = response.Remark,
                State = response.State,
                UpdateTime = response.UpdateTime,
                WithdrawAmount = response.Amount,
                WithdrawFee = response.Fee,
                ReceiveAmount = response.Amount - response.Fee,
                WithdrawOrderNo = response.WithdrawNo,
            };
            return result;
        }

        /// <summary>
        /// 结算中心资金使用确认
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<SettlementConfirmResult>> SettlementConfirm(SettlementConfirmRequest request)
        {
            var result = new PayResponse<SettlementConfirmResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new SettlementConfirmResult() { SettlementTransaction = SettlementTransaction.Unkonw }
            };
            string orderId = request.RefID;
            if (request.PreType == SettlementOperateType.Use)
            {
                var subsidyOrder = await subsidyOrderRepository.GetAsync(orderId);
                //如果为null，这笔数据不管
                if (subsidyOrder != null)
                {
                    var subsidyStatus = subsidyOrder.PayChannelSubsidy.SubsidiesStatus;
                    var commitStatus = new SubsidiesStatus[] { SubsidiesStatus.SUCCESS };
                    var roolBackStatus = new SubsidiesStatus[] { SubsidiesStatus.FAIL, SubsidiesStatus.REFUND };

                    if (commitStatus.Contains(subsidyStatus))
                    {
                        result.Data.SettlementTransaction = SettlementTransaction.Commit;
                    }
                    if (roolBackStatus.Contains(subsidyStatus))
                    {
                        result.Data.SettlementTransaction = SettlementTransaction.RollBack;
                    }
                }
            }

            //退回的时候暂时不考虑回滚业务逻辑
            if (request.PreType == SettlementOperateType.UseReturn)
            {
                result.Data.SettlementTransaction = SettlementTransaction.Commit;
            }
            return result;
        }

        /// <summary>
        /// 商户交易账单导出
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<bool>> CreateMerchantBillExportTask(BillExportRequest request)
        {
            PayResponse<bool> payResponse = new PayResponse<bool>()
            {
                Code = 1,
                Data = false
            };
            if (string.IsNullOrEmpty(request.Email) || !Regex.IsMatch(request.Email, @"^\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$"))
            {
                payResponse.Code = -1;
                payResponse.Message = "参数异常";
                return payResponse;
            }

            string distributedLockKey = "DK-FundBill-" + request.MallId + "-" + request.ShopId;
            TimeSpan distributedLockTime = new TimeSpan(0, 0, 15);
            using (var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime))
            {
                if (!lockResult.GetLockResult())
                {
                    throw new Entity.Exceptions.McPayException(ResponseCode.FundWithdrawTimeSpan);
                }

                DateTime beginTime = DateTime.Now;
                DateTime endTime = DateTime.Now;
                //月份时间段描述
                string exportMonthDesc = "";

                //判断导出类型
                if (request.TimeRangeType == ExportTimeRangeType.CustomizePeriod)
                {
                    //转换时间
                    if (!DateTime.TryParse(request.BeginTime, out beginTime) || !DateTime.TryParse(request.EndTime, out endTime))
                    {
                        payResponse.Code = -1;
                        payResponse.Message = "参数异常";
                        return payResponse;
                    }
                }
                else if (request.TimeRangeType == ExportTimeRangeType.AllTime)
                {
                    beginTime = DateTime.MinValue;
                    endTime = DateTime.MinValue;
                }

                else if (request.TimeRangeType == ExportTimeRangeType.MonthSpan)
                {
                    //转换时间
                    if (!DateTime.TryParse(request.BeginTime, out beginTime) || !DateTime.TryParse(request.EndTime, out endTime))
                    {
                        payResponse.Code = -1;
                        payResponse.Message = "参数异常";
                        return payResponse;
                    }
                    exportMonthDesc = request.MonthTime;
                }
                else
                {
                    //获取时间
                    DateTime acquireTime;
                    if (DateTime.TryParse(request.MonthTime, out acquireTime))
                    {
                        //获取月份第一天
                        beginTime = new DateTime(acquireTime.Year, acquireTime.Month, 1);
                        //获取本月截止时间
                        endTime = beginTime.AddMonths(1).AddDays(-1);
                        exportMonthDesc = request.MonthTime;
                    }
                    else
                    {
                        payResponse.Code = -1;
                        payResponse.Message = "参数异常";
                        return payResponse;
                    }
                }
                //插入导出Task
                FundDetailExportTask task = new FundDetailExportTask()
                {
                    MallId = request.MallId,
                    ShopId = request.ShopId,
                    TimeRangeType = request.TimeRangeType,
                    ApplyUserId = request.ApplyUserId,
                    ApplyUserName = request.ApplyUserName,
                    ApplyAccount = request.ApplyAccount,
                    BeginTime = beginTime,
                    EndTime = endTime,
                    BillExportTaskType = request.Type,
                    Channel = request.Channel,
                    ExportMonthDesc = exportMonthDesc,
                    ReceiveEmail = request.Email,
                    ShopName = request.ShopName,
                    MallName = request.MallName,
                    FilterExp = request.FilterExp,
                };
                var result = await _fundDetailExportTaskRep.InsertAsync(task);

                payResponse.Data = result;
            }
            return payResponse;
        }

        /// <summary>
        /// 资金账单获取记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<BillAcquireRecordResult>> GetBillAcquireRecord(BillRecordRequest request)
        {
            PayResponse<BillAcquireRecordResult> result = new PayResponse<BillAcquireRecordResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new BillAcquireRecordResult() { BillAcquireRecords = new List<BillAcquireRecord>() }
            };
            var response = await _fundDetailExportTaskRep.GetTradeBillAcquireRecord(request.ShopId, request.MallId, request.Channel, request.PageSize, request.PageIndex);

            string title = "";

            response.ForEach(l =>
            {
                //根据时间类型
                if (l.TimeRangeType == ExportTimeRangeType.CustomizePeriod)
                {
                    title = string.Format("{0}~{1}", l.BeginTime.ToString("yyyy-MM-dd"), l.EndTime.ToString("yyyy-MM-dd"));
                }
                else if (l.TimeRangeType == ExportTimeRangeType.AllTime)
                {
                    title = "全部";
                }
                else
                {
                    title = l.ExportMonthDesc;
                }
                result.Data.BillAcquireRecords.Add(new BillAcquireRecord()
                {
                    Email = l.ReceiveEmail,
                    CreateTime = l.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Status = l.Status,
                    Title = title
                });
            });
            return result;
        }

        /// <summary>
        /// 交易账单渠道信息查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ChannelAccountInfoResult>> ChannelAccountInfoQuery(ChannelAccountInfoRequest request)
        {
            PayResponse<ChannelAccountInfoResult> result = new PayResponse<ChannelAccountInfoResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ChannelAccountInfoResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }

            IBillProvider provider = ObjectFactory.GetInstance<IBillProvider>(services, request.Channel);
            if (provider == null)
            {
                result.Code = (int)ResponseCode.ChannelNotSupportFund;
                result.Message = ResponseCode.ChannelNotSupportFund.Description();
                return result;
            }
            var response = await provider.ChannelAccountInfoQuery(request.MchId, request.ShopId, request.MallId, request.Channel);
            var channelInfo = await payChannelRepository.GetByEnum(request.Channel);
            result.Data = new ChannelAccountInfoResult()
            {
                ChannelAccountData = new List<ChannelAccountData>() { new ChannelAccountData() {
                    Channel = response.Channel,
                    IconUrl  =  response.IconUrl,
                    ChannelName = channelInfo.DetailName,
                    MchNo=response.MchNo,
                    Extension=response.Extension
                } },
                ServiceTimestamp = Util.Common.ConvertDateTimeInt(DateTime.Now)
            };
            return result;
        }

        /// <summary>
        /// 查询商户收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<FundReceiptExpenseQueryResult>> FundReceiptExpenseQuery(FundReceiptExpenseQueryRequest request)
        {
            PayResponse<FundReceiptExpenseQueryResult> result = new PayResponse<FundReceiptExpenseQueryResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new FundReceiptExpenseQueryResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }
            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                result.Code = (int)ResponseCode.CurrentShopAccountNotFoundOrComplete;
                result.Message = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                return result;
            }
            //拼接accountId
            string accountId = "ISV" + "_" + request.MallId + "_" + shopAccount.ID.ToString();
            //当前时间
            DateTime nowTime = DateTime.Now;

            //获取月份第一天
            var beginTime = new DateTime(nowTime.Year, nowTime.Month, 1);
            //本月支付订单表
            var monthPayOrders = await _payorOrderRepository.GetOrdersByAccountIdAndTime(request.MallId, beginTime.ToString("yyyy-MM-dd"), nowTime.ToString("yyyy-MM-dd"), accountId);
            //本月退款订单表
            var monthRefundOrders = await _refundOrderRepository.GetOrdersByAccountIdAndTime(request.MallId, beginTime.ToString("yyyy-MM-dd"), nowTime.ToString("yyyy-MM-dd"), accountId);

            //本月补差订单
            var monthSubsidyOrders = await subsidyOrderRepository.GetCompleteSubsidyOrders(request.MallId, beginTime.ToString("yyyy-MM-dd"), nowTime.ToString("yyyy-MM-dd"), shopAccount.ID);
            //本月补差回退订单
            var monthSubsidyRefundOrders = await subsidyReturnOrderRepository.GetCompleteSubsidyReturnOrders(request.MallId, beginTime.ToString("yyyy-MM-dd"), nowTime.ToString("yyyy-MM-dd"), shopAccount.ID);

            //本月补差收款
            var monthSubsidyRecipt = monthSubsidyOrders.ToList().Count > 0 ? monthSubsidyOrders.Sum(a => a.Amount) : 0;
            //本月补差回退支出
            var monthSubsidyReturnExpense = monthSubsidyRefundOrders.ToList().Count > 0 ? monthSubsidyRefundOrders.Sum(a => a.ReturnAmount) : 0;

            //本月收款
            var monthOrderRecipt = monthPayOrders.ToList().Count > 0 ? monthPayOrders.Sum(a => a.Amount) : 0;
            //本月支出
            var monthOrderExpense = monthRefundOrders.ToList().Count > 0 ? monthRefundOrders.Sum(a => a.RefundAmount) : 0;

            result.Data = new FundReceiptExpenseQueryResult()
            {
                MonthReceiptExpense = new ReceiptExpenseDetail()
                {
                    ReceiptCount = monthPayOrders.ToList().Count + monthSubsidyOrders.ToList().Count,
                    ReceiptAmount = monthOrderRecipt + Convert.ToDecimal(monthSubsidyRecipt / 100.0),
                    ExpenseCount = monthRefundOrders.ToList().Count + monthSubsidyRefundOrders.ToList().Count,
                    ExpenseAmount = monthOrderExpense + Convert.ToDecimal(monthSubsidyReturnExpense / 100.0),
                },
                DayReceiptExpense = new ReceiptExpenseDetail()
                {
                    ReceiptCount = 0,
                    ReceiptAmount = 0M,
                    ExpenseCount = 0,
                    ExpenseAmount = 0M
                },
            };
            return result;
        }

        /// <summary>
        /// 查询商户收支详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<ShopPaymentDetailResult>> GetShopPaymentDetail(ShopPaymentDetailRequest request)
        {
            PayResponse<ShopPaymentDetailResult> result = new PayResponse<ShopPaymentDetailResult>()
            {
                Code = (int)ResponseCode.Success,
                Message = ResponseCode.Success.Description(),
                Data = new ShopPaymentDetailResult()
            };
            if (!request.Validate())
            {
                result.Code = (int)ResponseCode.InvalidParam;
                result.Message = ResponseCode.InvalidParam.Description();
                return result;
            }
            //获取商户支付账号
            var shopAccount = await _shopAccountRepository.GetAccountByShopId(request.MchId, request.ShopId);
            if (shopAccount == null || shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                result.Code = (int)ResponseCode.CurrentShopAccountNotFoundOrComplete;
                result.Message = ResponseCode.CurrentShopAccountNotFoundOrComplete.Description();
                return result;
            }

            //当前时间
            DateTime nowTime = DateTime.Now;

            //拼接accountId
            string accountId = "ISV" + "_" + request.MallId + "_" + shopAccount.ID.ToString();
            string beginTimeStr = "";
            string endTimeStr = "";

            //累计从7月1日开始
            if (request.Type == ReceiptStatisticTimeRangeType.Accumulate)
            {
                //获取开始时间
                var beginTime = new DateTime(2021, 7, 1);
                beginTimeStr = beginTime.ToString("yyyy-MM-dd");
                endTimeStr = nowTime.ToString("yyyy-MM-dd");
            }
            //本月
            else
            {
                //获取月份第一天
                var beginTime = new DateTime(nowTime.Year, nowTime.Month, 1);
                beginTimeStr = beginTime.ToString("yyyy-MM-dd");
                endTimeStr = nowTime.ToString("yyyy-MM-dd");
            }


            //获取归属商户分账单
            var belongShareOrders = await _sharingProfitOrderRep.GetOrdersByBelongMchIdChannelAndTime(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay, beginTimeStr, endTimeStr);

            //获取归属商户分账回退单
            var belongReturnOrders = await _sharingProfitReturnOrderRep.GetReturnOrdersByBelongMchIdChannelTime(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay, beginTimeStr, endTimeStr);

            //商户分账单
            var shopShareOrders = await _sharingProfitOrderRep.GetOrdersByMchIdChannelTime(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay, beginTimeStr, endTimeStr);


            //商户分账回退单
            var shopReturnOrders = await _sharingProfitReturnOrderRep.GetReturnOrdersByMchIdAndChannelTime(shopAccount.ID, (int)PayChannel.WxBusinessCirclePay, beginTimeStr, endTimeStr);


            //商户分账收款
            var shopShareRecipt = shopShareOrders.ToList().Count > 0 ? shopShareOrders.Sum(a => a.Amount) : 0;
            //商户分账回退支出
            var shopShareReturnExpense = shopReturnOrders.ToList().Count > 0 ? shopReturnOrders.Sum(a => a.ReturnAmount) : 0;

            //手续费支出
            var shopBearChargeShareOrders = belongShareOrders.Where(p => p.ShareType == ProfitShareType.TradeCharge).ToList();
            var chargeExpense = shopBearChargeShareOrders.Count > 0 ? shopBearChargeShareOrders.Sum(a => a.Amount) : 0;
            //手续费分账回退
            var shopBearChargeShareReturnOrders = belongReturnOrders.Where(p => p.ReturnType == ShareProfitReturnType.TradeCharge).ToList();
            var chargeReturn = shopBearChargeShareReturnOrders.Count > 0 ? shopBearChargeShareReturnOrders.Sum(a => a.ReturnAmount) : 0;
            //实收金额
            var actualCollectedAmount = shopShareRecipt - shopShareReturnExpense;
            //手续费支出
            var chargeFeeExpense = chargeExpense - chargeReturn;
            //应收金额
            var receivableAmount = actualCollectedAmount + chargeFeeExpense;

            result.Data = new ShopPaymentDetailResult()
            {
                ActualCollectedAmount = actualCollectedAmount > 0 ? actualCollectedAmount : 0,
                ChargeFeeExpense = chargeFeeExpense > 0 ? chargeFeeExpense : 0,
                FreezeAmount = 0,
                ReceivableAmount = receivableAmount > 0 ? receivableAmount : 0
            };
            return result;
        }

    }
}
