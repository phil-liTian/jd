using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Sharing;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.Sharing;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.SDK.McNotify;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.PaymentProvider.SharingProfitProvider
{
    /// <summary>
    /// 通联支付分账实现
    /// </summary>
    [DependencyIoc(typeof(ICombineSharingProfitProvider), (int)PayChannel.AllInSharing)]
    public class AllinCombineSharingProvider : BaseCombineSharingProfitProvider<AllInSharingAccount>
    {

        //通联支付开关
        static readonly bool AllInPayTransferSwitch = (bool)Util.GlobalConfigContainerUtil.Instance().AllInPayTransferSwitch;
        static readonly int AllInPayTransferAmount = Convert.ToInt32(GlobalConfigContainerUtil.Instance().AllInPayTransferAmount);


        public AllinCombineSharingProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {

        }

        /// <summary>
        /// 创建分账单
        /// </summary>
        /// <param name="orderExtends"></param>
        /// <param name="combineOrder"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitOrderInfo(List<PayOrderExtend> orderExtends, CombinePaymentOrder combineOrder)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            #region 基础数据校验
            //获取手续费费率
            double chargeRate;
            int commissionPeriod;
            int sharingPeriod;
            try
            {
                //获取通联支付账号
                string allinConfigId = $"{combineOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
                //通联支付账号
                AllInBaseExt allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                chargeRate = GetChargeRate(allinMallChannelConfig);
                commissionPeriod = GetShortestCommissionPeriod(allinMallChannelConfig);
                sharingPeriod = GetShortestSharingPeriod(allinMallChannelConfig);
            }
            catch (McPayException ex)
            {
                _log.Error("通联支付分账业务异常:" + ex.Msg);
                result.Message = ex.Msg;
                result.IsSuccess = false;
                return result;
            }
            catch (Exception ex)
            {
                _log.Error("通联支付基础支付账号配置未知异常:" + ex.Message);
                result.Message = "通联支付基础支付账号配置异常：" + ex.Message;
                result.IsSuccess = false;
                return result;
            }
            #endregion

            //支付单列表
            var subOrderList = combineOrder.PaymentOrderList.Where(a => a.MainOrderFlag == 0).ToList();
            var app = await _accountService.GetAccount(subOrderList.FirstOrDefault().PayTarget);
            string appName = app?.IdPre ?? "";
           
            //分账基础订单列表
            List<SharingProfitBaseOrder> sharingBaseOrders = new List<SharingProfitBaseOrder>();
            //分账单列表
            List<SharingProfitOrder> shareProfitOrders = new List<SharingProfitOrder>();
            List<SharingCombineCheckOrderTask> sharingOrderTaskList = new List<SharingCombineCheckOrderTask>();
            DateTime now = DateTime.Now;
            foreach (var orderExtend in orderExtends.Where(a=> !a.IgnoreSharingForAllIn))
            {
                #region 分账单相关信息
                var paymentOrder = subOrderList.FirstOrDefault(l => l.Id == orderExtend.ID);
                //如果需要分账，则设置可以开始分账状态
                if (orderExtend.SharingExtend == null || !orderExtend.SharingExtend.NeedShare)
                {
                    continue;
                }
                //账号id
                List<long> mchIds = new List<long>();
                //添加商户收款账号
                mchIds.Add(orderExtend.SharingExtend.MchId);

                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null && orderExtend.SharingExtend.SharingData.Count > 0)
                {
                    var shareMchIds = orderExtend.SharingExtend.SharingData.Select(p => p.MchId).Distinct().ToList();
                    mchIds.AddRange(shareMchIds);
                }
                //获取商户账号
                List<ShopAccount> shopAccountList = await _ShopAccountRepository.GetShopAccountByIds(mchIds);
                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.SharingData != null && orderExtend.SharingExtend.SharingData.Count > 0)
                {
                    #region 生成抽佣分账订单
                    List<SharingProfitData> commissionSharingDatas = orderExtend.SharingExtend.SharingData.Where(p => p.Type == ProfitShareType.Commission).ToList();
                    //暂定只包含抽佣分账
                    foreach (var shareData in commissionSharingDatas)
                    {
                        var shopAccount = shopAccountList.Where(p => p.ID == shareData.MchId).FirstOrDefault();
                        //佣金分账单
                        SharingProfitBaseOrder commissionBaseOrder = new SharingProfitBaseOrder()
                        {
                            Amount = shareData.Amount,
                            Channel = paymentOrder.Channel,
                            CreateTime = DateTime.Now,
                            Description = shareData.Description,
                            PayOrderId = paymentOrder.Id,
                            UpdateTime = DateTime.Now,
                            MallId = paymentOrder.MallId,
                            TransactionId = paymentOrder.TransactionId,
                            ShareActionType = SharingActionType.Commission,
                            MchId = shareData.MchId,
                            CombineOrderId = paymentOrder.CombineOrderId,
                            BelongMchId = orderExtend.SharingExtend.MchId,
                        };
                        sharingBaseOrders.Add(commissionBaseOrder);

                        //抽佣分账单
                        SharingProfitOrder profitCommissionOrder = new SharingProfitOrder()
                        {
                            ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                            MallId = paymentOrder.MallId,
                            Channel = paymentOrder.Channel,
                            SharingChannel = paymentOrder.SharingChannel,
                            PayOrderId = paymentOrder.Id,
                            TransactionId = paymentOrder.TransactionId,
                            ShareType = shareData.Type,
                            Amount = shareData.Amount,
                            RefundableAmonut = shareData.Amount,
                            Description = string.IsNullOrEmpty(shareData.Description) ? "第三方抽佣" : shareData.Description,

                            PayTarget = paymentOrder.PayTarget,
                            BelongMchId = orderExtend.SharingExtend.MchId,
                            CreateTime = now,
                            UpdateTime = now,
                            MchId = shareData.MchId,
                            MchNo = "",
                            FinancedMchId = orderExtend.SharingExtend.MchId,
                            FinancedMchNo = "",
                            AccountType = shopAccount.AccountType,
                            MerchantName = shopAccount.AccountType == Enum.MerchantAccountType.Shop ? shopAccount.ShopName : shopAccount.AccountType.Description(),
                            CombineOrderId = paymentOrder.CombineOrderId,
                            ShareStatus = SharingProfitStatus.WaitShare,
                            ShareCheckStatus = SharingCheckStatus.Wait,
                            PayTime = paymentOrder.PaymentTime,
                            AsyncCreate = false,
                        };
                        shareProfitOrders.Add(profitCommissionOrder);

                        //新增任务
                        SharingCombineCheckOrderTask shareOrderTask = new SharingCombineCheckOrderTask()
                        {
                            ID = Guid.NewGuid().ToString("N"),
                            Channel = profitCommissionOrder.Channel,
                            MallId = profitCommissionOrder.MallId,
                            SharingOrderId = profitCommissionOrder.ID,
                            PaymentOrderId = paymentOrder.Id,
                            SharingChannel = combineOrder.SharingChannel,
                            Interval = 10,
                            CreateTime = DateTime.Now,
                            UpdateTime = DateTime.Now,
                            NextExeTime = paymentOrder.PaymentTime.AddDays(commissionPeriod),
                        };
                        sharingOrderTaskList.Add(shareOrderTask);
                    }
                    #endregion
                }

                //如果需要异步分账，其他类型分账结束
                if (orderExtend.SharingExtend != null && orderExtend.SharingExtend.NeedAsyncShare)
                {
                    continue;
                }

                //商户收款&手续费
                #region 计算手续费
                //手续费
                long charge = 0;
                //计算手续费，手续费向上取整，取分 
                if (chargeRate > 0)
                {
                    // 计算出带小数的手续费（单位：分）
                    decimal rawCharge = paymentOrder.Amount * Convert.ToDecimal(chargeRate) * Convert.ToDecimal("0.1");
                    // 向上保留两位小数（即：只要第三位有值就进位），结果是以“分”为单位的整数
                    charge = (long)Math.Ceiling(rawCharge);
                }
                #endregion

                //获取收款分账商户账号
                var paymentShopAccount = shopAccountList.Where(p => p.ID == orderExtend.SharingExtend.MchId).FirstOrDefault();
                if (paymentShopAccount == null)
                {
                    continue;
                }

                #region 生成收款分账订单
                //收款账号收款记录
                SharingProfitBaseOrder basePaymentOrder = new SharingProfitBaseOrder()
                {
                    Amount = Convert.ToInt64(paymentOrder.RefundableAmonut * 100),
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.ShopPayment,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                sharingBaseOrders.Add(basePaymentOrder);

                //补差分账基础订单
                SharingProfitBaseOrder baseSubsidyOrder = new SharingProfitBaseOrder()
                {
                    Amount = 0,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.Subsidy,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                //补差金额
                if (orderExtend.SubsidyExtend != null && orderExtend.SubsidyExtend.NeedSubsidy && orderExtend.SubsidyExtend.SubsidyAmount > 0)
                {
                    baseSubsidyOrder.Amount = orderExtend.SubsidyExtend.SubsidyAmount;
                }
                sharingBaseOrders.Add(baseSubsidyOrder);

                //商户收款分账单
                SharingProfitOrder profitShopPayMentOrder = new SharingProfitOrder()
                {
                    ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    MallId = paymentOrder.MallId,
                    Channel = paymentOrder.Channel,
                    SharingChannel = paymentOrder.SharingChannel,
                    PayOrderId = paymentOrder.Id,
                    TransactionId = paymentOrder.TransactionId,
                    ShareType = ProfitShareType.ShopPayment,
                    Description = "商户收款",

                    PayTarget = paymentOrder.PayTarget,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                    CreateTime = now,
                    UpdateTime = now,
                    MchId = orderExtend.SharingExtend.MchId,
                    MchNo = "",
                    FinancedMchId = orderExtend.SharingExtend.MchId,
                    FinancedMchNo = "",
                    AccountType = paymentShopAccount.AccountType,
                    MerchantName = paymentShopAccount.AccountType == Enum.MerchantAccountType.Shop ? paymentShopAccount.ShopName : paymentShopAccount.AccountType.Description(),
                    CombineOrderId = paymentOrder.CombineOrderId,
                    ShareStatus = SharingProfitStatus.WaitShare,
                    ShareCheckStatus = SharingCheckStatus.Wait,
                    PayTime = paymentOrder.PaymentTime,
                    AsyncCreate = false,
                };
                //该笔订单总收款 = 支付金额
                var mallTotalPaymentAmount = basePaymentOrder.Amount;
                //抽佣总价
                var commissionAmount = sharingBaseOrders.Where(p => p.ShareActionType == SharingActionType.Commission).Select(t => t.Amount).Sum();
                if (mallTotalPaymentAmount - commissionAmount - charge == 0)
                {
                    //收款金额 等于 手续费时，去除手续费 
                    profitShopPayMentOrder.Amount = mallTotalPaymentAmount - commissionAmount;
                    charge = 0;
                }
                else if (mallTotalPaymentAmount - commissionAmount - charge > 0) 
                {
                    profitShopPayMentOrder.Amount = mallTotalPaymentAmount - commissionAmount - charge;
                }
                else
                {
                    // 此处会负数 -- 异常数据抛出业务异常
                    throw new McPayException(ResponseCode.OutOfShareAmount);
                }

                profitShopPayMentOrder.RefundableAmonut = profitShopPayMentOrder.Amount;
                shareProfitOrders.Add(profitShopPayMentOrder);

                //新增任务
                SharingCombineCheckOrderTask ShopPayShareOrderTask = new SharingCombineCheckOrderTask()
                {
                    ID = Guid.NewGuid().ToString("N"),
                    Channel = profitShopPayMentOrder.Channel,
                    MallId = profitShopPayMentOrder.MallId,
                    SharingOrderId = profitShopPayMentOrder.ID,
                    PaymentOrderId = paymentOrder.Id,
                    SharingChannel = combineOrder.SharingChannel,
                    Interval = 10,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    NextExeTime = paymentOrder.PaymentTime.AddDays(sharingPeriod),
                };
                sharingOrderTaskList.Add(ShopPayShareOrderTask);
                #endregion

                #region 生成手续费分账订单
                //分账商户手续费
                SharingProfitBaseOrder baseChargeOrder = new SharingProfitBaseOrder()
                {
                    Amount = charge,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.MerchantCharge,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                sharingBaseOrders.Add(baseChargeOrder);

                //分账：平台手续费订单
                SharingProfitBaseOrder basePlatChargeOrder = new SharingProfitBaseOrder()
                {
                    Amount = charge,
                    Channel = paymentOrder.Channel,
                    CreateTime = DateTime.Now,
                    Description = paymentOrder.OrderDes,
                    PayOrderId = paymentOrder.Id,
                    UpdateTime = DateTime.Now,
                    MallId = paymentOrder.MallId,
                    TransactionId = paymentOrder.TransactionId,
                    ShareActionType = Enum.SharingActionType.PlatformCharge,
                    MchId = orderExtend.SharingExtend.MchId,
                    CombineOrderId = paymentOrder.CombineOrderId,
                    BelongMchId = orderExtend.SharingExtend.MchId,
                };
                //添加平台手续费
                sharingBaseOrders.Add(basePlatChargeOrder);

                if (charge >= 1)
                {
                    //手续费
                    SharingProfitOrder profitChargeMentOrder = new SharingProfitOrder()
                    {
                        ID = StringUtils.GenerateId(PayCenterConst.ShareProfitOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                        MallId = paymentOrder.MallId,
                        Channel = paymentOrder.Channel,
                        SharingChannel = paymentOrder.SharingChannel,
                        PayOrderId = paymentOrder.Id,
                        TransactionId = paymentOrder.TransactionId,
                        ShareType = ProfitShareType.TradeCharge,
                        Amount = charge,
                        RefundableAmonut = charge,
                        CreateTime = DateTime.Now,
                        Description = "平台手续费",

                        PayTarget = paymentOrder.PayTarget,
                        BelongMchId = orderExtend.SharingExtend.MchId,
                        UpdateTime = DateTime.Now,
                        MchId = orderExtend.SharingExtend.MchId,
                        MchNo = "",
                        FinancedMchId = orderExtend.SharingExtend.MchId,  //添加分账方商户号（分账出资方）
                        AccountType = paymentShopAccount.AccountType,
                        MerchantName = "",
                        CombineOrderId = paymentOrder.CombineOrderId,
                        ShareStatus = SharingProfitStatus.WaitShare,
                        ShareCheckStatus = SharingCheckStatus.Wait,
                        PayTime = paymentOrder.PaymentTime,
                        AsyncCreate = false,
                    };
                    shareProfitOrders.Add(profitChargeMentOrder);
                }
                #endregion

                #endregion
            }
            //有实际的分账订单的时候
            if (sharingBaseOrders.Count > 0)
            {
                await _sharingProfitBaseOrderRep.InsertManyAsync(sharingBaseOrders);
                await _sharingProfitOrderRep.InsertManyAsync(shareProfitOrders);
                await sharingCombineCheckOrderTaskRep.InsertManyAsync(sharingOrderTaskList);
            }
            return result;
        }

        /// <summary>
        /// 获取手续费率
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private double GetChargeRate(AllInBaseExt allinMallChannelConfig)
        {
            if (allinMallChannelConfig.ChargeRate < 0)
            {
                throw new McPayException(ResponseCode.SharingChargeRateIsError);
            }
            return allinMallChannelConfig.ChargeRate;
        }

        /// <summary>
        /// 获取抽佣最短时间
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private int GetShortestCommissionPeriod(AllInBaseExt allinMallChannelConfig)
        {
            //验证最短抽佣分账期限， 期限不能为0
            if (allinMallChannelConfig.ShortestCommissionPeriod <= 0)
            {
                throw new McPayException(ResponseCode.ExceedShortestCommissionSharingPeriod);
            }
            return allinMallChannelConfig.ShortestCommissionPeriod;
        }

        /// <summary>
        /// 获取收款最短时间
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private int GetShortestSharingPeriod(AllInBaseExt allinMallChannelConfig)
        {
            //验证最短收款分账期限， 期限不能为0
            if (allinMallChannelConfig.ShortestSharingPeriod <= 0)
            {
                throw new McPayException(ResponseCode.ExceedShortestShopPaymentSharingPeriod);
            }
            return allinMallChannelConfig.ShortestSharingPeriod;
        }


        /// <summary>
        /// 检查分账单
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="sharingOrder"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CheckSharingProfitOrderInfo(PayOrderExtend orderExtend, SharingProfitOrder sharingOrder)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            //支付单列表
            var paymentOrder = await _paymentOrderRepository.GetAsync(sharingOrder.PayOrderId);
            string distributedLockKey = $"CombineCheckProfit-{paymentOrder.SharingChannel}-{paymentOrder.Id}";
            TimeSpan distributedLockTime = TimeSpan.FromMinutes(10);
            var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime);
            //没有竞争到锁，延迟再执行分账
            if (!lockResult.GetLockResult())
            {
                result.IsSuccess = false;
                result.Message = "正在处理中，稍后自动重试";
                return result;
            }

            try 
            {
                string payMchNo;
                string recMchNo;
                try
                {
                    //获取通联支付账号
                    string allinConfigId = $"{paymentOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                    var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
                    //通联支付账号
                    AllInBaseExt allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                    //分账校验 1.分账冻结 2.分账最短期限 3.分账账户（付款方）
                    payMchNo = CheckCommissionSharingMallChannelConfig(allinMallChannelConfig, paymentOrder, orderExtend, sharingOrder);
                    //分账账户（收款方）
                    recMchNo = await CheckChannelPayAccountConfig(sharingOrder, paymentOrder);
                }
                catch (McPayException ex)
                {
                    _log.Error("通联支付分账检查业务异常:" + ex.Msg);
                    result.Message = ex.Msg;
                    result.IsSuccess = false;
                    return result;
                }
                catch (Exception ex)
                {
                    _log.Error("通联支付基础支付账号配置未知异常:" + ex.Message);
                    result.Message = "通联支付基础支付账号配置异常：" + ex.Message;
                    result.IsSuccess = false;
                    return result;
                }
                DateTime now = DateTime.Now;
                sharingOrder.CombineSharingOrderId = $"{paymentOrder.MallId}_{payMchNo}_{recMchNo}_{sharingOrder.ShareType}_{now.Year}{now.Month}{now.Day}";
                sharingOrder.MchNo = recMchNo;
                sharingOrder.FinancedMchNo = payMchNo;
                sharingOrder.ShareCheckStatus = SharingCheckStatus.Finished;

                #region  分账任务
                //有实际的分账订单的时候
                var app = await _accountService.GetAccount(paymentOrder.PayTarget);
                string appName = app?.IdPre ?? "";

                //新增聚合单
                SharingCombineProfitOrder sharingCombine = new SharingCombineProfitOrder()
                {
                    ID = sharingOrder.CombineSharingOrderId,
                    MallId = paymentOrder.MallId,
                    Channel = sharingOrder.Channel,
                    ShareType = sharingOrder.ShareType,
                    SharingChannel = paymentOrder.SharingChannel,
                    Amount = sharingOrder.Amount,
                    RefundableAmonut = sharingOrder.RefundableAmonut,
                    Description = sharingOrder.ShareType.Description(),
                    MchNo = recMchNo,
                    FinancedMchNo = payMchNo,
                    // 找到对应的商户ID
                    MchId = sharingOrder.MchId,
                    ShareStatus = SharingProfitStatus.WaitShare,
                    CreateTime = now,
                    UpdateTime = now,
                };
                var orgOrder = await sharingCombineProfitOrderRepository.GetNeedCombineOrderById(sharingCombine.ID);
                if (orgOrder == null)
                {
                    await sharingCombineProfitOrderRepository.InsertAsync(sharingCombine);
                    //新增任务
                    SharingProfitOrderTask shareOrderTask = new SharingProfitOrderTask()
                    {
                        ID = Guid.NewGuid().ToString("N"),
                        Channel = sharingCombine.Channel,
                        MallId = sharingCombine.MallId,
                        SharingOrderId = sharingCombine.ID,
                        SharingChannel = paymentOrder.SharingChannel,
                        Interval = 10,
                        CreateTime = DateTime.Now,
                        UpdateTime = DateTime.Now,
                        LockedTime = DateTime.Now.AddDays(1).Date.AddHours(8),
                        NextExeTime = (sharingOrder.ShareType == ProfitShareType.ShopPayment) ? DateTime.Now.AddDays(1).Date.AddHours(8) : DateTime.Now.AddDays(1).Date.AddHours(9),
                        ShareProfitFlowId = StringUtils.GenerateLengthId(PayCenterConst.ShareProfitFlowOrderPre, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    };
                    await _sharingProfitOrderTaskRep.InsertAsync(shareOrderTask);
                }
                else
                {
                    bool sharingCombineFinish = await sharingCombineProfitOrderRepository.UpdateCombineOrder(sharingCombine, orgOrder);
                    if (!sharingCombineFinish)
                    {
                        result.Message = ResponseCode.DBError.Description();
                        result.IsSuccess = false;
                        return result;
                    }
                }
                #endregion

                await _sharingProfitOrderRep.InsertOrUpdateAsync(sharingOrder, false);
                if (sharingOrder.ShareType == ProfitShareType.ShopPayment)
                {
                    //绑定手续费分账
                    List<SharingProfitOrder> chargeSharingOrders = await _sharingProfitOrderRep.GetByPayOrderIdAndType(sharingOrder.PayOrderId, ProfitShareType.TradeCharge);
                    chargeSharingOrders.ForEach(x => x.CombineSharingOrderId = sharingOrder.CombineSharingOrderId);
                    await _sharingProfitOrderRep.UpdateManyAsync(chargeSharingOrders);
                }
            }
            catch (Exception ex)
            {
                _log.Error("检查分账单未知异常:" + ex.Message);
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            finally
            {
                // 手动释放锁
                lockResult.Dispose();
            }
            return result;
        }

        /// <summary>
        /// 获取分账收款商户号
        /// </summary>
        /// <param name="sharingOrder"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        private async Task<string> CheckChannelPayAccountConfig(SharingProfitOrder sharingOrder, PaymentOrder paymentOrder)
        {
            string mchCongfigId = $"{sharingOrder.MchId}_{(int)paymentOrder.SharingChannel}";
            var mchChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(mchCongfigId);
            if (mchChannelPayAccountConfig == null || string.IsNullOrEmpty(mchChannelPayAccountConfig.MchNum))
            {
                throw new McPayException(ResponseCode.ShareReceiverAccountIsNotExist);
            }
            if (mchChannelPayAccountConfig.IsDel)
            {
                throw new McPayException(ResponseCode.SharingReceiverAccountIsDelete);
            }
            //校验商户账号是否正常
            var shopAccount = await _ShopAccountRepository.GetAsync(sharingOrder.MchId);
            if (shopAccount == null || shopAccount.ShopStatus != ShopState.Normal)
            {
                throw new McPayException(ResponseCode.ShopAccountIsNotExist);
            }
            if (shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }
            return mchChannelPayAccountConfig.MchNum;
        }

        /// <summary>
        /// 获取分账付款商户号
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <param name="paymentOrder"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        public string CheckCommissionSharingMallChannelConfig(AllInBaseExt allinMallChannelConfig, PaymentOrder paymentOrder, PayOrderExtend orderExtend, SharingProfitOrder sharingOrder)
        {
            if (string.IsNullOrEmpty(allinMallChannelConfig.MallAllInSettlementAccountNo))
            {
                throw new McPayException(ResponseCode.SharingPayAccountIsNotExist);
            }

            DateTime beginSharingTime = (DateTime)(orderExtend.UnfreezeTime.HasValue ? orderExtend.UnfreezeTime : paymentOrder.PaymentTime);
            //验证最短抽佣分账期限
            if (sharingOrder.ShareType == ProfitShareType.Commission && (allinMallChannelConfig != null && allinMallChannelConfig.ShortestCommissionPeriod > 0))
            {
                //获取支付订单
                if (beginSharingTime.AddDays(allinMallChannelConfig.ShortestCommissionPeriod) > DateTime.Now)
                {
                    throw new McPayException(ResponseCode.ExceedShortestCommissionSharingPeriod);
                }
            }
            //验证最短收款分账期限
            if (sharingOrder.ShareType == ProfitShareType.ShopPayment && (allinMallChannelConfig != null && allinMallChannelConfig.ShortestSharingPeriod > 0))
            {
                if (beginSharingTime.AddDays(allinMallChannelConfig.ShortestSharingPeriod) > DateTime.Now)
                {
                    throw new McPayException(ResponseCode.ExceedShortestShopPaymentSharingPeriod);
                }
            }
            return allinMallChannelConfig.MallAllInSettlementAccountNo;
        }

        #region 请求分账相关

        /// <summary>
        /// 执行合并分账
        /// </summary>
        /// <param name="shareCombineOrder"></param>
        /// <param name="account"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingResult> CombineOrderSharingExcute(ShopAccount shopAccount, SharingCombineProfitOrder shareCombineOrder, AllInSharingAccount account, string shareFlowId = "")
        {
            SharingResult shareCreateResult = new SharingResult() { Status = CommonResultState.Waiting };
            AllInBaseExt allinMallChannelConfig;
            try
            {
                string allinConfigId = $"{shareCombineOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                //获取通联支付账号
                var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);

                allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                if (string.IsNullOrEmpty(allinMallChannelConfig.MallAllInSettlementAccountNo))
                {
                    shareCreateResult.ErrMsg = ResponseCode.SharingPayAccountIsNotExist.Description();
                    return shareCreateResult;
                }
                if (allinMallChannelConfig.MallAllInSettlementAccountNo != shareCombineOrder.FinancedMchNo)
                {
                    shareCreateResult.ErrMsg = "通联支付结算支付账号不一致";
                    return shareCreateResult;
                }
            }
            catch (Exception ex)
            {
                shareCreateResult.ErrMsg = "通联支付基础支付账号配置异常：" + ex.Message;
                return shareCreateResult;
            }

            //获取分帐方接收方支付账号
            string mchCongfigId = $"{shareCombineOrder.MchId}_{(int)shareCombineOrder.SharingChannel}";
            var mchChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(mchCongfigId);
            if (mchChannelPayAccountConfig == null || string.IsNullOrEmpty(mchChannelPayAccountConfig.MchNum))
            {
                shareCreateResult.ErrMsg = ResponseCode.ShareReceiverAccountIsNotExist.Description();
                return shareCreateResult;
            }
            if (mchChannelPayAccountConfig.IsDel)
            {
                shareCreateResult.ErrMsg = ResponseCode.SharingReceiverAccountIsDelete.Description();
                return shareCreateResult;
            }
            if (mchChannelPayAccountConfig.MchNum != shareCombineOrder.MchNo)
            {
                shareCreateResult.ErrMsg = "通联支付分账收款支付账号不一致";
                return shareCreateResult;
            }

            //先去查询转出账户金额，并且记录相关数据，如果余额足够，就进行分账接口调用
            var preResponse = await ChannelPayService.Instance.GetAllInPayBalance(shareCombineOrder.FinancedMchNo, account.OrgId, shareCombineOrder.SharingChannel.ToString());
            if (preResponse.Code != 1)
            {
                shareCreateResult.ErrCode = preResponse.Code.ToString();
                shareCreateResult.ErrMsg = preResponse.Message;
                shareCreateResult.FailReason = "查询转出账户金额失败";
                return shareCreateResult;
            }
            //判断余额是否足够
            if (preResponse.Data?.AvailableBalance < shareCombineOrder.RefundableAmonut)
            {
                //如果余额不足失败了，只记录后返回结果，自动重试
                shareCreateResult.ErrCode = preResponse.Code.ToString();
                shareCreateResult.ErrMsg = preResponse.Message;
                shareCreateResult.FailReason = "转出余额不足，自动重试:当前余额:" + preResponse.Data?.AvailableBalance;
                return shareCreateResult;
            }

            //添加分账接收方账号
            shareCombineOrder.MchNo = mchChannelPayAccountConfig.MchNum;

            if (!AllInPayTransferSwitch)
            {
                shareCreateResult.ErrMsg = "开关启动，通联分账关闭";
                return shareCreateResult;
            }
            if(AllInPayTransferAmount < shareCombineOrder.RefundableAmonut)
            {
                shareCreateResult.ErrMsg = "超过本次限定通联分账金额（分）" + AllInPayTransferAmount;
                return shareCreateResult;
            }
            //执行分账
            var tupleResponse = await ChannelPayService.Instance.OrderSharingExcute(shareCombineOrder, account, allinMallChannelConfig.MallAllInSettlementAccountNo,
                mchChannelPayAccountConfig.MchNum, shareFlowId);
            var shareResponse = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(shareCombineOrder.ID, HttpType.Sharing, tupleResponse.Item1, shareResponse);
            if (shareResponse.Code == 1)
            {
                shareCreateResult.Status = CommonResultState.Success;
                shareCreateResult.order_id = shareResponse.Data?.TransferTId;
                shareCreateResult.FinancedMchNo = shareResponse.Data?.MerchantId;
                return shareCreateResult;
            }

            //允许重试列表
            shareCreateResult.ErrCode = shareResponse.Code.ToString();
            shareCreateResult.ErrMsg = shareResponse.Message;

            shareCreateResult.Status = CommonResultState.Failed;
            shareCreateResult.RetryType = RetryShareType.Auto;
            shareCreateResult.IsNeedRetryShare = true;
            shareCreateResult.FailReason = shareResponse.Code + ":" + shareResponse.Message;
            return shareCreateResult;
        }

        /// <summary>
        /// 分账合并查询
        /// </summary>
        /// <param name="shareOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<SharingQueryResult> CombineOrderSharingQuery(SharingCombineProfitOrder shareOrder, AllInSharingAccount account)
        {

            SharingQueryResult shareCreateResult = new SharingQueryResult() { Status = CommonResultState.Waiting };

            //执行分账
            var tupleResponse = await ChannelPayService.Instance.OrderSharingQuery(shareOrder, shareOrder.FinancedMchNo, account);
            var queryResponse = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(shareOrder.ID, HttpType.SharingQuery, tupleResponse.Item1, queryResponse);
            if (queryResponse.Code != 1)
            {
                shareCreateResult.Channel = shareOrder.Channel;
                shareCreateResult.ErrCode = queryResponse.Code.ToString();
                shareCreateResult.ErrMsg = queryResponse.Message;
                return shareCreateResult;
            }

            shareCreateResult.TransactionId = queryResponse.Data?.TransferTId;
            shareCreateResult.ChannelShareOrderId = queryResponse.Data?.FlowId;

            shareCreateResult.FinancedMchNo = queryResponse.Data?.MerchantId;
            shareCreateResult.MchNo = queryResponse.Data?.OppositionCusId;
            shareCreateResult.ShareState = queryResponse.Data?.TransferStatus.ToString();
            shareCreateResult.ShareResult = queryResponse.Data?.TransferStatusDesc;
         
            if (queryResponse.Data?.TransferStatus == 2)
            {   
                //执行成功
                shareCreateResult.Status = CommonResultState.Success;
                shareCreateResult.FinishTime = DateTime.Now;
                shareCreateResult.DetailId = queryResponse.Data?.TransferTId;
            }
            else if (queryResponse.Data?.TransferStatus == 3)
            {
                //分账失败
                shareCreateResult.Status = CommonResultState.Failed;
                shareCreateResult.RetryType = RetryShareType.Auto;
                shareCreateResult.IsNeedRetryShare = true;
                shareCreateResult.FailReason = queryResponse.Code.ToString() + ":" + queryResponse.Data?.TransferStatusDesc;
            }
            else 
            {
                shareCreateResult.Channel = shareOrder.Channel;
                shareCreateResult.ErrCode = queryResponse.Code.ToString();
                shareCreateResult.ErrMsg = queryResponse.Message;
                shareCreateResult.FailReason = queryResponse.Data?.TransferStatusDesc;
            }
            return shareCreateResult;
        }

        #endregion


        #region 完结分账相关


        /// <summary>
        /// 完结分账
        /// </summary>
        /// <param name="sharingOrder">完结分账单</param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> FinishOrderSharing(FinishSharingOrder sharingFinishOrder, PaymentOrder payOrder, List<SharingProfitOrder> shareOrderList)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            //订单号下分账单必须都是未分账
            if (shareOrderList != null && shareOrderList.Count > 0 && shareOrderList.Any(p => p.ShareStatus != SharingProfitStatus.WaitShare))
            {
                result.IsSuccess = false;
                result.Message = "订单号下分账单必须都是未分账";
                return result;
            }
            //分账金额对账
            if (shareOrderList.Sum(x => x.RefundableAmonut) != Convert.ToInt64(payOrder.RefundableAmonut * 100)) 
            {
                result.IsSuccess = false;
                result.Message = "订单号下支付可退金额必须等于分账单的总分账金额";
                return result;
            }

            //100%分账信息
            FinishSharingOrder finishSharingOrder = new FinishSharingOrder()
            {
                ID = sharingFinishOrder.ID,
                SharingNo = sharingFinishOrder.SharingOrderNo,
                SharingStatus = SharingStatus.FINISHED,
                ChannelFinishSharing = new ChannelFinishSharing()
                {
                    UpdateTime = DateTime.Now
                }
            };
            await _finishSharingOrderRepository.FillSharingNo(finishSharingOrder.ID, finishSharingOrder);
            //资金全解冻
            await _orderExtendRepository.AllSharingUnfreeze(payOrder.Id);

            return result;
        }

        #endregion



        #region 创建分账回退单

        /// <summary>
        /// 创建分帐回退单
        /// </summary>
        /// <param name="refundOrder"></param>
        /// <param name="refundOrderExtend"></param>
        /// <param name="payOrder"></param>
        /// <param name="shareOrders"></param>
        /// <param name="sharingCreatedOrders"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> CreateSharingProfitReturnOrderInfo(RefundOrder refundOrder, RefundOrderExtend refundOrderExtend, PaymentOrder payOrder, List<SharingProfitOrder> shareOrders, List<SharingProfitReturnOrder> sharingCreatedOrders = null)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            string distributedLockKey = $"CombineCheckProfit-{payOrder.SharingChannel}-{payOrder.Id}";
            TimeSpan distributedLockTime = TimeSpan.FromMinutes(10);
            var lockResult = _cacheService.DistributedLock(distributedLockKey, distributedLockTime);
            //没有竞争到锁，延迟再执行分账
            if (!lockResult.GetLockResult())
            {
                result.IsSuccess = false;
                result.Message = "正在处理中，稍后自动重试";
                return result;
            }

            try
            {
                if (refundOrder?.State != RefundState.PreRefund)
                {
                    result.IsSuccess = false;
                    result.Message = "未找到退款单，或退款单状态不是待退款";
                    return result;
                }

                //验证退款期限
                string allinCircleConfigId = $"{payOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                //获取商圈支付账号
                var allinMallChannelConfig = await _shopMallPayChannelConfigRep.GetAsync(allinCircleConfigId);
                AllInBaseExt allinCircleExt = BsonSerializer.Deserialize<AllInBaseExt>(allinMallChannelConfig.Extend);

                //验证退款期限
                if (allinCircleExt != null && allinCircleExt.RefundPeriod > 0)
                {
                    var orderExtend = await _orderExtendRepository.GetOrderExtendByOrderId(payOrder.Id);
                    DateTime beginSharingTime = (DateTime)(orderExtend.UnfreezeTime.HasValue ? orderExtend.UnfreezeTime : payOrder.PaymentTime);

                    if (beginSharingTime.AddDays(allinCircleExt.RefundPeriod) < DateTime.Now)
                    {
                        await _process.RefundFailed(refundOrder, ResponseCode.RefundPeriodOverConfig);
                        result.IsSuccess = true;
                        result.Message = ResponseCode.RefundPeriodOverConfig.Description();
                        return result;
                    }
                }

                //判断是否有分账成功的订单 -- 特别重要 涉资损
                var shareReturnedOrders = shareOrders.Where(p => p.ShareStatus == SharingProfitStatus.Sharing).ToList();
                if (shareReturnedOrders != null && shareReturnedOrders.Count > 0)
                {
                    result.IsSuccess = false;
                    result.Message = "已经发起分账，不允许再进行分账回退。";
                    return result;
                }
                var notReturnedOrders = shareOrders.Where(p => p.ShareStatus == SharingProfitStatus.Finished).ToList();
                if (notReturnedOrders != null && notReturnedOrders.Count > 0)
                {
                    await _process.RefundFailed(refundOrder, ResponseCode.SharedRefundIsNotAllowed);
                    result.IsSuccess = true;
                    result.Message = ResponseCode.SharedRefundIsNotAllowed.Description();
                    return result;
                }
                var shareCheckReturnedOrders = shareOrders.Where(p => p.ShareCheckStatus == SharingCheckStatus.Finished).ToList();
                if (shareCheckReturnedOrders != null && shareCheckReturnedOrders.Count > 0)
                {
                    result.IsSuccess = false;
                    result.Message = "分账正在处理中，不允许再进行分账回退。";
                    return result;
                }

                //验证分账回退金额
                refundOrderExtend.RefundSharingData.ForEach(shareData =>
                {
                    SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();
                    //分账回退金额 > 分账可回退金额 抛出异常
                    if (shareProfitOrder == null || shareProfitOrder.Amount < shareData.Amount || shareProfitOrder.RefundableAmonut < shareData.Amount)
                    {
                        throw new McPayException(ResponseCode.OutOfShareRefundableAmount);
                    }
                });

                //添加分账回退订单
                List<SharingProfitReturnOrder> sharingReturnOrders = new List<SharingProfitReturnOrder>();
                //本次交易退款金额(以分为单位)
                var TradeRefundFee = Convert.ToInt64(refundOrder.RefundAmount * 100);
                //可退金额
                var returnableTradeFee = Convert.ToInt64(payOrder.RefundableAmonut * 100) + TradeRefundFee;

                //全额退款
                if (TradeRefundFee == returnableTradeFee)
                {
                    #region  全额退款分账回退
                    foreach (var shareProfitOrder in shareOrders)
                    {
                        SharingProfitReturnOrder shareRetrunOrder = await GeneratSharingReturnOrder(refundOrder, shareProfitOrder, shareProfitOrder.RefundableAmonut, "全额回退");
                        sharingReturnOrders.Add(shareRetrunOrder);
                    }
                    #endregion
                }
                else
                {
                    #region  部分退款分账回退
                    //抽佣回退金额
                    long CommissionFee = 0;
                    foreach (var shareData in refundOrderExtend.RefundSharingData)
                    {
                        SharingProfitOrder shareProfitOrder = shareOrders.Where(p => p.MchId == shareData.ReturnMchId).FirstOrDefault();

                        if (shareProfitOrder != null && shareProfitOrder.ShareType == ProfitShareType.Commission)
                        {
                            var returnAmount = Convert.ToInt64(shareData.Amount * 100);

                            SharingProfitReturnOrder shareRetrunOrder = await GeneratSharingReturnOrder(refundOrder, shareProfitOrder, returnAmount, shareData.Description);
                            sharingReturnOrders.Add(shareRetrunOrder);
                            CommissionFee += returnAmount;
                        }
                    }

                    long returnChargeAmount = 0;

                    //交易手续费分账单回退
                    SharingProfitOrder shareChargeOrder = shareOrders.Where(p => p.ShareType == ProfitShareType.TradeCharge).FirstOrDefault();
                    if (shareChargeOrder != null && shareChargeOrder.RefundableAmonut > 0)
                    {
                        //交易手续费已退金额
                        long shareReturnedChargeAmount = 0;
                        if (sharingCreatedOrders != null && sharingCreatedOrders.Count > 0)
                        {
                            shareReturnedChargeAmount = sharingCreatedOrders.Where(p => p.ReturnType == ShareProfitReturnType.TradeCharge).Select(t => t.ReturnAmount).Sum();
                        }
                        //可退手续费 
                        var returnableChargefee = shareChargeOrder.Amount - shareReturnedChargeAmount;
                        if (returnableChargefee > 0)
                        {
                            //手续费回退金额，向下取整，到分
                            returnChargeAmount = (TradeRefundFee * returnableChargefee) / returnableTradeFee;
                            //UNDO手续费小于1，是否展示
                            if (returnChargeAmount > 0)
                            {
                                SharingProfitReturnOrder shareRetrunChargeOrder = await GeneratSharingReturnOrder(refundOrder, shareChargeOrder, returnChargeAmount, "手续费回退");
                                sharingReturnOrders.Add(shareRetrunChargeOrder);
                            }
                        }
                    }

                    //商户收款分账单退回金额
                    SharingProfitOrder sharePaymentOrder = shareOrders.Where(p => p.ShareType == ProfitShareType.ShopPayment).FirstOrDefault();
                    if (sharePaymentOrder != null && sharePaymentOrder.RefundableAmonut >= 0)
                    {
                        //商户回退金额
                        var shopPaymentReturnAmount = TradeRefundFee - returnChargeAmount - CommissionFee;
                        if (shopPaymentReturnAmount > 0 && shopPaymentReturnAmount <= sharePaymentOrder.RefundableAmonut)
                        {
                            SharingProfitReturnOrder shareRetrunPaymentOrder = await GeneratSharingReturnOrder(refundOrder, sharePaymentOrder, shopPaymentReturnAmount, refundOrder.RefundDes);
                            sharingReturnOrders.Add(shareRetrunPaymentOrder);
                        }
                    }
                    #endregion
                }

                if (sharingReturnOrders.Count > 0)
                {
                    //回退单
                    await _sharingProfitReturnOrderRepository.InsertManyAsync(sharingReturnOrders);
                }

                //锁定分账表
                await _sharingProfitOrderRep.LockSharingOrder(payOrder.Id, true);
                //退款任务
                await _process.CreateRefundTask(refundOrder.Id);
            }
            catch (Exception ex)
            {
                _log.Error("创建分账回退单未知异常:" + ex.Message);
                result.IsSuccess = false;
                result.Message = ex.Message;
            }
            finally 
            {
                // 手动释放锁
                lockResult.Dispose();
            }
            return result;
        }

        /// <summary>
        /// 生成回退单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="returnAmount"></param>
        /// <param name="description"></param>
        /// <returns></returns>
        private async Task<SharingProfitReturnOrder> GeneratSharingReturnOrder(RefundOrder refundOrder, SharingProfitOrder order, long returnAmount, string description)
        {
            var appName = await _accountService.GetIdPre(order.PayTarget);
            SharingProfitReturnOrder shareRetrunOrder = new SharingProfitReturnOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.ShareReturnOrderPre, appName, _cacheService.IncByKey(PayCenterConst.RefundOrderIncKey)),
                Channel = order.Channel,
                SharingChannel = order.SharingChannel,
                CreateTime = DateTime.Now,
                UpdateTime = DateTime.Now,
                MallId = order.MallId,
                ShareOrderId = order.ID,
                PayOrderId = order.PayOrderId,
                ShareOrderFlowId = !string.IsNullOrEmpty(order.ShareFlowId) ? order.ShareFlowId : order.ID,
                TransactionId = order.TransactionId,
                PayTarget = order.PayTarget,
                ErrCode = "",
                ErrMsg = "",
                PayRefundOrderId = refundOrder.Id,
                PayRefundOrderNo = refundOrder.RefundNo,
                ReturnType = ConvertToShareReturnType(order.ShareType),
                ReturnMerchantName = order.MerchantName,
                AccountType = order.AccountType,
                ReturnMchId = order.MchId,
                ReturnMchNo = order.MchNo,
                ReturnAmount = returnAmount,
                Decription = description,
                IsCanReturn = true,
                FinancedMchId = order.FinancedMchId,
                FinancedMchNo = order.FinancedMchNo,
                ChannelShareOrderId = order.ChannelOrderId,
                ApplyType = ShareReturnApplyType.UserRefund,
                BelongMchId = order.BelongMchId
            };
            shareRetrunOrder.ReturnStatus = ShareProfitReturnStatus.PreRefund;
            return shareRetrunOrder;
        }

        /// <summary>
        /// 转换分账回退类型
        /// </summary>
        /// <param name="shareType"></param>
        /// <returns></returns>
        private ShareProfitReturnType ConvertToShareReturnType(ProfitShareType shareType)
        {
            ShareProfitReturnType returnType = ShareProfitReturnType.None;
            switch (shareType)
            {

                case ProfitShareType.ShopPayment:
                    returnType = ShareProfitReturnType.ShopPayment;
                    break;
                case ProfitShareType.Commission:
                    returnType = ShareProfitReturnType.Commission;
                    break;
                case ProfitShareType.TradeCharge:
                    returnType = ShareProfitReturnType.TradeCharge;
                    break;
            }

            return returnType;
        }

        #endregion


        #region 分账回退相关
        /// <summary>
        /// 请求分账回退
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override async Task<CommonRspResult> DoOrderSharingRefund(RefundOrder refundOrder, List<SharingProfitReturnOrder> shareReturnOrders, PayOrderExtend orderExtend)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            if (orderExtend.SubsidyExtend != null)
            {
                //解锁补差表
                await _subsidyOrderRepository.SubsidyReturnOrder(refundOrder.PayOrderId, orderExtend.SubsidyExtend.SubsidyReturnableAmonut);
            }

            if (shareReturnOrders != null && shareReturnOrders.Any())
            {
                bool isChoosedShare = true;
                DateTime now = DateTime.Now;
                foreach (var shareReturnOrder in shareReturnOrders)
                {
                    //扣减分账可回退分账金额
                    bool shareReturn = await _sharingProfitOrderRep.ReduceRefundableAmonut(shareReturnOrder.ShareOrderId, shareReturnOrder.ReturnAmount);
                    isChoosedShare = isChoosedShare && shareReturn;
                    //分账退回完成
                    shareReturnOrder.UpdateTime = now;
                    shareReturnOrder.FinishTime = now;
                    shareReturnOrder.ReturnStatus = ShareProfitReturnStatus.Returned;
                }

                if (isChoosedShare)
                {
                    await _sharingProfitReturnOrderRepository.UpdateManyAsync(shareReturnOrders);
                }
            }            

            List<SharingProfitReturnOrder> allShareReturnOrders = await _sharingProfitReturnOrderRepository.GetOrdersByPayOrderId(refundOrder.PayOrderId);
            if (allShareReturnOrders.Where(a => a.ReturnStatus != ShareProfitReturnStatus.Returned).Any()) 
            {
                result.Message = "存在分账未退回成功的分账退回单";
                return result;
            }

            //解锁分账表
            await _sharingProfitOrderRep.LockSharingOrder(refundOrder.PayOrderId, false);
            return result;
        }

        #endregion
    }
}
