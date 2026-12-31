using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Exceptions;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.Subsidies;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.ChannelPay;
using Mc.PayCenter.Util;
using MongoDB.Bson.Serialization;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.SubsidyProvider
{
    /// <summary>
    /// 通联支付补差实现
    /// </summary>
    [DependencyIoc(typeof(ICombineSubsidyProvider), (int)PayChannel.AllInSharing)]
    public class AllinCombineSubsidyProvider : BaseCombineSusbsidyProvider<AllInSharingAccount>
    {
        //通联支付开关
        static readonly bool AllInPayTransferSwitch = (bool)Util.GlobalConfigContainerUtil.Instance().AllInPayTransferSwitch;
        static readonly int AllInPayTransferAmount = Convert.ToInt32(GlobalConfigContainerUtil.Instance().AllInPayTransferAmount);
        

        public AllinCombineSubsidyProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(new Util.Log(nameof(AllinCombineSubsidyProvider)), _services)
        {
        }

        /// <summary>
        /// 补差检查
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="subsidyOrder"></param>
        /// <returns></returns>
        protected override async Task<CommonRspResult> CreateSubsidyOrderInfo(CombinePaymentOrder combinePaymentOrder, List<PaymentOrder> subOrderList, List<PayOrderExtend> orderExtends, List<string> existPayOrderIds)
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            //最短补差期限
            int subsidyPeriod;
            try
            {
                string allinConfigId = $"{combinePaymentOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                //获取通联支付账号
                var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
                //通联支付付款配置
                AllInBaseExt allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                subsidyPeriod = GetShortestSubsidyPeriod(allinMallChannelConfig);
            }
            catch (McPayException ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Msg;
                return result;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message = ex.Message;
                return result;
            }

            var app = await _accountService.GetAccount(subOrderList.FirstOrDefault().PayTarget);
            string appName = app?.IdPre ?? "";

            //添加补差订单和补差任务
            List<SubsidyOrder> subsidyOrders = new List<SubsidyOrder>();
            List<SubsidyCombineCheckOrderTask> subsidyOrderTasks = new List<SubsidyCombineCheckOrderTask>();
            DateTime now = DateTime.Now;
            foreach (var orderExtend in orderExtends.Where(a => !a.IgnoreSharingForAllIn))
            {
                var paymentOrder = subOrderList.FirstOrDefault(l => l.Id == orderExtend.ID);
                if (existPayOrderIds.Contains(paymentOrder.Id))
                {
                    //已生成补差订单
                    continue;
                }
                //如果需要补差，补差数据准备完成，则设置可以开始补差状态
                if (!orderExtend.SubsidyExtend.NeedSubsidy || orderExtend.SubsidyExtend.SubsidyDataStatus != Enum.SubsidyDataStatus.DataComplete)
                {
                    continue;
                }

                //创建补差单
                SubsidyOrder subsidyOrder = CrateSubsidyOrder(paymentOrder, orderExtend, now, appName);
                subsidyOrders.Add(subsidyOrder);
                //创建补差检查任务
                SubsidyCombineCheckOrderTask subsidyOrderTask = CreateSubsidyCheckOrderTask(subsidyOrder, paymentOrder, subsidyPeriod, combinePaymentOrder);
                subsidyOrderTasks.Add(subsidyOrderTask);
            }

            //有实际的补差订单的时候
            if (subsidyOrders.Count > 0)
            {
                await subsidyOrderRepository.InsertManyAsync(subsidyOrders);
                await subsidyCombineCheckOrderTaskRepository.InsertManyAsync(subsidyOrderTasks);
            }
            return result;
        }

        /// <summary>
        /// 创建补差任务
        /// </summary>
        /// <param name="subsidyOrder"></param>
        /// <param name="paymentOrder"></param>
        /// <param name="subsidyPeriod"></param>
        /// <param name="combinePaymentOrder"></param>
        /// <returns></returns>
        private SubsidyCombineCheckOrderTask CreateSubsidyCheckOrderTask(SubsidyOrder subsidyOrder, PaymentOrder paymentOrder, int subsidyPeriod, CombinePaymentOrder combinePaymentOrder)
        {
            SubsidyCombineCheckOrderTask subsidyTask = new SubsidyCombineCheckOrderTask()
            {
                ID = Guid.NewGuid().ToString("N"),
                Channel = subsidyOrder.Channel,
                MallId = subsidyOrder.MallId,
                SubsidyOrderId = subsidyOrder.ID,
                PaymentOrderId = paymentOrder.Id,
                SharingChannel = combinePaymentOrder.SharingChannel,
                Interval = 1800,
                CreateTime = DateTime.Now,
                NextExeTime = paymentOrder.PaymentTime.AddDays(subsidyPeriod),
            };
            return subsidyTask;
        }

        /// <summary>
        /// 创建补差单
        /// </summary>
        /// <param name="paymentOrder"></param>
        /// <param name="orderExtend"></param>
        /// <param name="now"></param>
        /// <param name="appName"></param>
        /// <returns></returns>
        private SubsidyOrder CrateSubsidyOrder(PaymentOrder paymentOrder, PayOrderExtend orderExtend, DateTime now, string appName)
        {
            SubsidyOrder subsidyOrder = new SubsidyOrder()
            {
                ID = StringUtils.GenerateId(PayCenterConst.SubsidyOrderPre, appName, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                MallId = paymentOrder.MallId,
                PayOrderId = paymentOrder.Id,
                CombineOrderId = paymentOrder.CombineOrderId,
                Channel = paymentOrder.Channel,
                //金额 = 业务传入补差金额
                Amount = orderExtend.SubsidyExtend.SubsidyAmount,
                ShopMchId = orderExtend.SharingExtend.MchId,
                SubMchId = orderExtend.SharingExtend.MchNo,
                //SPMchNo = orderExtend.SPMchNo,
                SPMchNo = string.Empty,
                RecMchNo = string.Empty,
                SharingChannel = paymentOrder.SharingChannel,
                Description = orderExtend.SubsidyExtend.SubsidyDescription,
                CanReturnSubsidyAmount = orderExtend.SubsidyExtend.SubsidyAmount,
                SubsidyOrderNo = string.Empty,
                CreateTime = now,
                UpdateTime = now,
                PayChannelSubsidy = new PayChannelSubsidy()
                {
                    Code = "",
                    CreateTime = DateTime.Now,
                    SubsidiesStatus = SubsidiesStatus.None,
                    Message = SubsidiesStatus.None.Description()
                },
                SettlementSubsidy = new SettlementSubsidy()
                {
                    SubsidyBusiness = orderExtend.SubsidyExtend.SubsidyBusiness,
                    SubsidyPlatform = orderExtend.SubsidyExtend.SubsidyPlatform,
                    SubsidyDataStatus = Enum.SubsidyDataStatus.None,
                    Message = Enum.SubsidyDataStatus.None.Description()
                },
            };
            subsidyOrder.SubsidyCombineStatus = SubsidyCombineStatus.SubsidyWait;
            return subsidyOrder;
        }

        /// <summary>
        /// 获取补差最短时间
        /// </summary>
        /// <param name="allinMallChannelConfig"></param>
        /// <returns></returns>
        private static int GetShortestSubsidyPeriod(AllInBaseExt allinMallChannelConfig)
        {
            //验证最短补差期限
            if (allinMallChannelConfig.ShortestSubsidyPeriod <= 0)
            {
                throw new McPayException(ResponseCode.ExceedShortestSubsidyPeriod);
            }
            return allinMallChannelConfig.ShortestSubsidyPeriod;
        }

        /// <summary>
        /// 补差检查
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="subsidyOrder"></param>
        /// <returns></returns>
        protected override async Task<CommonRspResult> CheckSubsidyProfitOrderInfo(PayOrderExtend orderExtend, SubsidyOrder subsidyOrder) 
        {
            CommonRspResult result = new CommonRspResult()
            {
                IsSuccess = true,
                Message = "成功"
            };

            //支付单列表
            var paymentOrder = await _paymentOrderRepository.GetAsync(subsidyOrder.PayOrderId);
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
                    string allinConfigId = $"{paymentOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
                    //获取通联支付账号
                    var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
                    //补差校验 1.补差冻结 2.补差最短期限 3.补差账户（付款方）
                    payMchNo = CheckSubsidyMallChannelConfig(allinPayAccount, paymentOrder, orderExtend);
                    //补差账户（收款方）
                    recMchNo = await CheckChannelPayAccountConfig(subsidyOrder, paymentOrder);
                }
                catch (McPayException ex)
                {
                    _log.Error("通联支付补差检查业务异常:" + ex.Msg);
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
                subsidyOrder.CombineSubsidyOrderId = $"{paymentOrder.MallId}_{payMchNo}_{recMchNo}_{now.Year}{now.Month}{now.Day}";
                subsidyOrder.SPMchNo = payMchNo;
                subsidyOrder.RecMchNo = recMchNo;

                #region  补差任务
                var app = await _accountService.GetAccount(paymentOrder.PayTarget);
                string appName = app?.IdPre ?? "";

                //新增聚合单
                var subsidyCombineOrder = new SubsidyCombineOrder()
                {
                    ID = subsidyOrder.CombineSubsidyOrderId,
                    MallId = paymentOrder.MallId,
                    Amount = subsidyOrder.Amount,
                    CanReturnSubsidyAmount = subsidyOrder.CanReturnSubsidyAmount,
                    SPMchNo = payMchNo,
                    RecMchNo = recMchNo,
                    ShopMchId = subsidyOrder.ShopMchId,
                    SubsidyCombineStatus = SubsidyCombineStatus.SubsidyWait,
                    SharingChannel = paymentOrder.SharingChannel,
                    SubsidyProfitFlowId = StringUtils.GenerateLengthId(PayCenterConst.SubsidyProfitFlowOrderPre, _cacheService.IncByKey(PayCenterConst.PayOrderIncKey)),
                    SubsidyOrderNo = string.Empty,
                    CreateTime = now,
                    UpdateTime = now,
                };

                var orgOrder = await _subsidyCombineOrderRepository.GetNeedCombineOrderById(subsidyCombineOrder.ID);
                if (orgOrder == null)
                {
                    //新增聚合单
                    await _subsidyCombineOrderRepository.InsertAsync(subsidyCombineOrder);
                    //新增任务
                    SubsidyOrderTask subsidyOrderTask = CreateSubsidyOrderTask(subsidyCombineOrder, subsidyOrder, appName);
                    await _subsidyOrderTaskRepository.InsertAsync(subsidyOrderTask);
                }
                else
                {
                    bool subsidyCombineFinish = await _subsidyCombineOrderRepository.UpdateCombineOrder(subsidyCombineOrder, orgOrder);
                    if (!subsidyCombineFinish)
                    {
                        result.Message = ResponseCode.DBError.Description();
                        result.IsSuccess = false;
                        return result;
                    }
                }
                #endregion
                await subsidyOrderRepository.InsertOrUpdateAsync(subsidyOrder, false);
            }
            catch (Exception ex)
            {
                _log.Error("检查补差单未知异常:" + ex.Message);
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

        private SubsidyOrderTask CreateSubsidyOrderTask(SubsidyCombineOrder subsidyCombineOrder, SubsidyOrder subsidyOrder, string appName)
        {
            SubsidyOrderTask subsidyOrderTask = new SubsidyOrderTask()
            {
                ID = subsidyCombineOrder.ID,
                Channel = subsidyOrder.Channel,
                MallId = subsidyOrder.MallId,
                SharingChannel = subsidyCombineOrder.SharingChannel,
                MchNo = subsidyCombineOrder.RecMchNo,
                ShopMchId = subsidyCombineOrder.ShopMchId,
                Creator = appName,//这边可能写业务
                SubsidyProfitFlowId = subsidyCombineOrder.SubsidyProfitFlowId,
                CreatorId = 0,
                SPMchNo = subsidyCombineOrder.SPMchNo,
                Locked = true,
                LockedTime = DateTime.Now.AddDays(1).Date.AddHours(8),
                NextExeTime = DateTime.Now.AddDays(1).Date.AddHours(8),
            };
            return subsidyOrderTask;
        }

        /// <summary>
        /// 通联支付补差收款方校验
        /// </summary>
        /// <param name="orderExtend"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        private async Task<string> CheckChannelPayAccountConfig(SubsidyOrder subsidyOrder, PaymentOrder paymentOrder)
        {
            //获取收款方支付账号 
            string recCongfigId = $"{subsidyOrder.ShopMchId}_{(int)paymentOrder.SharingChannel}";
            var recMallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(recCongfigId);
            if (recMallChannelPayAccountConfig == null || string.IsNullOrEmpty(recMallChannelPayAccountConfig.MchNum))
            {
                throw new McPayException(ResponseCode.SubsidyReceiverAccountIsNotExist);
            }
            if (recMallChannelPayAccountConfig.IsDel)
            {
                throw new McPayException(ResponseCode.SubsidyReceiverAccountIsDelete);
            }
            //校验商户账号是否正常
            var shopAccount = await _ShopAccountRepository.GetAsync(subsidyOrder.ShopMchId);
            if (shopAccount == null || shopAccount.ShopStatus != ShopState.Normal)
            {
                throw new McPayException(ResponseCode.ShopAccountIsNotExist);
            }
            if (shopAccount.PayBusinessStatus != PayBusinessStatus.Normal)
            {
                throw new McPayException(ResponseCode.ShopPayAccountIsError);
            }
            return recMallChannelPayAccountConfig.MchNum;
        }

        /// <summary>
        /// 通联支付补差付款方校验
        /// </summary>
        /// <param name="allinPayAccount"></param>
        /// <param name="paymentOrder"></param>
        /// <param name="orderExtend"></param>
        /// <returns></returns>
        private static string CheckSubsidyMallChannelConfig(ShopMallPayChannelConfig allinPayAccount, PaymentOrder paymentOrder, PayOrderExtend orderExtend)
        {
            //通联支付付款配置
            AllInBaseExt allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
            //验证最短补差期限
            if (allinMallChannelConfig != null && allinMallChannelConfig.ShortestSubsidyPeriod > 0)
            {
                DateTime beginSubsidyTime = (DateTime)(orderExtend.UnfreezeTime.HasValue ? orderExtend.UnfreezeTime : paymentOrder.PaymentTime);
                //获取支付订单
                if (beginSubsidyTime.AddDays(allinMallChannelConfig.ShortestSubsidyPeriod) > DateTime.Now)
                {
                    throw new McPayException(ResponseCode.ExceedShortestSubsidyPeriod);
                }
            }
            //验证补差付款账户
            if (string.IsNullOrEmpty(allinMallChannelConfig.SubsidyAccountNo))
            {
                throw new McPayException(ResponseCode.SubsidyPayAccountIsNotExist);
            }
            return allinMallChannelConfig.SubsidyAccountNo;
        }

        /// <summary>
        /// 补差接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCreatModel> SubsidyCreate(SubsidyOrderTask task, AllInSharingAccount account)
        {
            var subsidyCombineOrder = await subsidyCombineOrderRepository.FindCombineOrderById(task.ID);
            var result = new SubsidyCreatModel()
            {
                IsSuccess = false
            };
            string allinConfigId = $"{subsidyCombineOrder.MallId}_{(int)ApplyCategories.AllInSharing}";
            //获取通联支付账号
            var allinPayAccount = await _shopMallPayChannelConfigRep.GetAsync(allinConfigId);
            //通联支付付款配置
            AllInBaseExt allinMallChannelConfig;
            try
            {
                allinMallChannelConfig = BsonSerializer.Deserialize<AllInBaseExt>(allinPayAccount.Extend);
                if (string.IsNullOrEmpty(allinMallChannelConfig.SubsidyAccountNo))
                {
                    result.Message = "通联支付补差支付账号未配置";
                    return result;
                }
                if (subsidyCombineOrder.SPMchNo != allinMallChannelConfig.SubsidyAccountNo) 
                {
                    result.Message = "通联支付补差支付账号不一致";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Message = "通联支付基础支付账号配置异常：" + ex.Message;
                return result;
            }

            //获取收款方支付账号
            string recCongfigId = $"{subsidyCombineOrder.ShopMchId}_{(int)subsidyCombineOrder.SharingChannel}";
            var recMallChannelPayAccountConfig = await _shopChannelPayAccountConfigRep.GetAsync(recCongfigId);
            if (recMallChannelPayAccountConfig == null || string.IsNullOrEmpty(recMallChannelPayAccountConfig.MchNum))
            {
                result.Message = "收款方支付账号不存在";
                return result;
            }
            if (recMallChannelPayAccountConfig.IsDel)
            {
                result.Message = "收款方支付账号已禁用";
                return result;
            }
            if (subsidyCombineOrder.RecMchNo != recMallChannelPayAccountConfig.MchNum)
            {
                result.Message = "收款方支付账号不一致";
                return result;
            }

            if (!AllInPayTransferSwitch)
            {
                result.Message = "开关启动，通联补差关闭";
                return result;
            }
            if (AllInPayTransferAmount < subsidyCombineOrder.CanReturnSubsidyAmount)
            {
                result.Message = "超过本次限定通联补差金额（分）" + AllInPayTransferAmount;
                return result;
            }
            //请求补差
            var tupleResponse = await ChannelPayService.Instance.SubsidyCreate(subsidyCombineOrder, account, allinMallChannelConfig.SubsidyAccountNo, recMallChannelPayAccountConfig.MchNum);
            var response = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(subsidyCombineOrder.ID, HttpType.Subsidy, tupleResponse.Item1, response);
            if (response.Code == 1)
            {
                //1表示补差成功
                result.IsSuccess = true;
                result.SuccessTime = DateTime.Now;
                result.SubsidyNo = response.Data?.TransferTId;
                result.FinancedMchNo = response.Data?.MerchantId;
                result.Message = "发起补差成功";
                result.Code = response.Code.ToString();
                return result;
            }

            result.Code = response.Code.ToString();
            result.Message = response.Message ?? response.Code.ToString();
            result.Result = response.Data?.TransferStatusDesc ?? response.Code.ToString();
            return result;
        }

        /// <summary>
        /// 补差查询接口
        /// </summary>
        /// <param name="task"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        protected override async Task<SubsidyCreatModel> SubsidyQuery(SubsidyCombineOrder order, AllInSharingAccount account)
        {
            var result = new SubsidyCreatModel()
            {
                IsSuccess = false,
                IsNeedRetryShare = true,
            };

            //查询分账结果
            var tupleResponse = await ChannelPayService.Instance.SubsidyQuery(order, account);
            var queryResponse = tupleResponse.Item2;
            await _httpLogService.AddCreateLog(order.ID, HttpType.SubsidyQuery, tupleResponse.Item1, queryResponse);
            if (queryResponse.Code != 1)
            {
                result.Code = queryResponse.Code.ToString();
                result.Message = queryResponse.Message ?? queryResponse.Code.ToString();
                result.Result = queryResponse.Code + ":" + queryResponse.Message ?? queryResponse.Code.ToString();
                return result;
            }

            if (queryResponse.Data?.TransferStatus == 2)
            {
                //执行成功
                result.IsSuccess = true;
                result.SuccessTime = DateTime.Now;
                result.SubsidyNo = queryResponse.Data?.TransferTId;
                result.Code = queryResponse.Code.ToString();
                result.Message = "补差成功";
            }
            else if (queryResponse.Data?.TransferStatus == 3)
            {
                //分账失败
                result.IsNeedRetryShare = false;
                result.SuccessTime = DateTime.Now;
                result.SubsidyNo = queryResponse.Data?.TransferTId;
                result.Code = queryResponse.Code.ToString();
                result.Message = queryResponse.Data?.TransferStatusDesc ?? queryResponse.Code.ToString();
                result.Result = queryResponse.Data?.TransferStatusDesc ?? queryResponse.Code.ToString();
            }
            else
            {
                result.Code = queryResponse.Code.ToString();
                result.Message = queryResponse.Data?.TransferStatusDesc ?? queryResponse.Code.ToString();
                result.Result = queryResponse.Data?.TransferStatusDesc ?? queryResponse.Code.ToString();
            }
            return result;
        }
    }      
}
