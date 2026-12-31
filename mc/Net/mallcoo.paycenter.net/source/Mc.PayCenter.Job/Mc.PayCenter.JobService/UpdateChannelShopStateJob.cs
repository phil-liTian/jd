using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.Task;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using MongoDB.Bson;
using Quartz;
using System.Text;

namespace Mc.PayCenter.JobService
{
    [DisallowConcurrentExecution]
    public class UpdateChannelShopStateJob : DistributeJob
    {
        readonly IUpdateChannelShopStateTaskRepository _taskRepository;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly IShopApplyMentOrderStateRepository _applyStateRep;
        readonly IShopApplyMentOrderRepository _applyMentOrderRep;
        readonly IShopApplyMentsInfoRepository _shopApplyMentsInfoRep;
        readonly ISyncShopApplyMentInfoTaskRepository _syncTaskRepository;

        //商户支付账号相关
        readonly IShopAccountRepository _shopAccountRepository;
        private IShopApplyRecordRepository _shopApplyRecordRep;
        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;
        private IApplyAccountConfigRepository _applyAccountConfigRep;
        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        static bool _running = false;


        //微信商圈收付通进件工单
        private IShopWxApplyMentOrderRepository _shopWxApplyMentOrderRep;

        //进件状态变更通知任务仓储
        private IApplyMentStateChangeNotifyTaskRepository _applyMentStateChangeNotifyTaskRep;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        /// <summary>
        /// 执行失败重试次数
        /// </summary>
        readonly int _retryCount = 2;
        static Log _log = new Log(nameof(UpdateChannelShopStateJob));

        public UpdateChannelShopStateJob()
        {

            var _services = GlobalAppContext.ServicesCollection;
            _taskRepository = ObjectFactory.GetInstance<IUpdateChannelShopStateTaskRepository>(_services);
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _applyStateRep = ObjectFactory.GetInstance<IShopApplyMentOrderStateRepository>(_services);
            _applyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            _shopApplyMentsInfoRep = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _syncTaskRepository = ObjectFactory.GetInstance<ISyncShopApplyMentInfoTaskRepository>(_services);
            //商户支付账号相关
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _shopApplyRecordRep = ObjectFactory.GetInstance<IShopApplyRecordRepository>(_services);
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);

            _shopWxApplyMentOrderRep = ObjectFactory.GetInstance<IShopWxApplyMentOrderRepository>(_services);
            services = _services;
            _applyMentStateChangeNotifyTaskRep = ObjectFactory.GetInstance<IApplyMentStateChangeNotifyTaskRepository>(_services);
        }


        const int TaskLimit = 10;
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            if (_running)
                return;
            _running = true;
            try
            {
                var list = await _taskRepository.GetPreTasks(TaskLimit);
                if (list.Any())
                {
                    Task.WaitAll(list.Select(DoWork).ToArray());
                }
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
            finally
            {
                _running = false;
            }
        }

        async Task DoWork(UpdateChannelShopStateTask task)
        {

            #region 更新商圈收付通进件工单状态

            _log.Info("立即更新微信商圈收付通进件工单状态任务开启:" + DateTime.Now.ToString());
            try
            {
                //渠道未实现该方法，则终止本次查询，进行下次查询
                IApplyProvider provider = ObjectFactory.GetInstance<IApplyProvider>(services,ApplyChannelType.WxBusinessCirclePay);
                if (provider == null)
                {
                    _log.Info("商圈收付通进件工单状态更新异常,渠道未实现该方法");
                    return;
                }

                //获取所有未完结的进件工单
                var applyOrderList = await _shopWxApplyMentOrderRep.GetUnFinishedOrderList(ApplyCategories.WxBusinessCircle);
                if (applyOrderList != null && applyOrderList.Count > 0)
                {
                    foreach (var applyOrder in applyOrderList)
                    {
                        var response = await provider.QueryApplyState(applyOrder.AccountId, applyOrder.MallId, ApplyChannelType.WxBusinessCirclePay);

                        if (!response.IsSuccess)
                        {
                            _log.Info("商圈收付通进件工单状态更新异常,工单号：{0}，异常原因：{1}:", applyOrder.ID, response.Message);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _log.Info("商圈收付通进件工单状态更新异常:" + ex.Message);
                _log.Error("商圈收付通进件工单状态更新异常:" + ex.Message);
            }
            _log.Info("更新微信商圈收付通进件工单状态任务结束:" + DateTime.Now.ToString());
            #endregion


            _log.Info("更新微信电商收付通进件工单状态任务开启:" + DateTime.Now.ToString());
            //电商收付通
            try
            {
                //获得电商平台账号列表
                var platformAccountList = await _platformAccountRepository.GetPlatformAccountListAsync();
                if (platformAccountList == null || platformAccountList.Count <= 0)
                {
                    _log.Info("微信电商收付通进件工单状态更新任务结束，未配置电商平台账号:" + DateTime.Now.ToString());
                }
                //获取渠道下所有的进件工单
                var applyOrderList = await _applyMentOrderRep.GetUnFinishedOrderList();

                PlatformAccount platformAccount;

                if (applyOrderList != null && applyOrderList.Count > 0)
                {
                    //进行查询最新的支付平台证书
                    WxBusinessPayProvider wxProvider = new WxBusinessPayProvider(services);

                    foreach (var applyOrder in applyOrderList)
                    {
                        platformAccount = new PlatformAccount();

                        var shopAccount = await _shopAccountRepository.GetAsync(applyOrder.ShopAccountId);

                        if (shopAccount == null)
                        {
                            continue;
                        }
                        if (applyOrder.AccountType == MerchantAccountType.MallcooPlatform)
                        {
                            if (shopAccount.PlatformAccountID <= 0)
                            {
                                continue;
                            }
                            platformAccount = platformAccountList.Where(x => x.ID == shopAccount.PlatformAccountID).FirstOrDefault();
                        }
                        else
                        {
                            platformAccount = platformAccountList.Where(x => x.MallIdList.Contains(applyOrder.MallId)).FirstOrDefault();
                        }
                        //获取电商平台账号,得到商户证书
                        if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Certificate == null || string.IsNullOrEmpty(platformAccount.CertificatePwd))
                        {
                            _log.Info("电商平台账号异常或商户api证书未配置，支付账号ID为:" + applyOrder.ShopAccountId);
                            continue;
                        }
                        //验证证书合法性
                        var x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                        if (x509 == null || x509.PrivateKey == null)
                        {
                            _log.Info("电商平台账号商户api证书不合法，账号为:" + platformAccount.Account);
                            continue;
                        }
                        //查询进件
                        var result = await wxProvider.QueryApplyState(x509, applyOrder.ApplyMentOrderId, platformAccount);
                        if (result != null && string.IsNullOrEmpty(result.code))
                        {
                            //原始状态
                            var oldState = applyOrder.WxMerchantState;

                            ShopApplyMentOrderState shopApplyMentOrderState = await _applyStateRep.GetAsync(applyOrder.ApplyMentOrderId);

                            if (shopApplyMentOrderState == null)
                            {
                                shopApplyMentOrderState = new ShopApplyMentOrderState
                                {
                                    ID = applyOrder.ApplyMentOrderId,
                                    ChannelOrderId = applyOrder.ChannelOrderId,
                                    Channel = applyOrder.Channel,
                                    CreateTime = DateTime.Now,
                                };
                            }
                            shopApplyMentOrderState.UpdateTime = DateTime.Now;
                            shopApplyMentOrderState.FinishResult = new FinishResult();
                            shopApplyMentOrderState.RejectedResult = new RejectedResult();
                            shopApplyMentOrderState.FrozenResult = new FrozenResult();
                            shopApplyMentOrderState.SignResult = new SignResult();
                            shopApplyMentOrderState.VerifyResult = new VerifyResult();
                            if (result.applyment_state == "FINISH")
                            {
                                //更新进件工单
                                applyOrder.WxMerchantState = MerchantState.Finish;
                                applyOrder.MchId = result.sub_mchid;
                                await _applyMentOrderRep.UpdateSuccessState(applyOrder);
                                //更新进件工单状态
                                shopApplyMentOrderState.ApplymentState = MerchantState.Finish;
                                shopApplyMentOrderState.FinishResult = new FinishResult
                                {
                                    CreateTime = DateTime.Now,
                                    SubMchid = result.sub_mchid
                                };

                                //只有待激活得商户，需要更新支付业务状态
                                if (shopAccount.PayBusinessStatus == PayBusinessStatus.WaitActive)
                                {
                                    //更改商户表支付业务状态
                                    await _shopAccountRepository.SuccessDoSetShopAccount(applyOrder.ShopAccountId);
                                }

                                //渠道扩展信息
                                WxPayNewExtend wxPayNewExt = new WxPayNewExtend()
                                {
                                    PlatformAccountID = platformAccount.ID
                                };
                                //新增商户渠道支付账号配置
                                ShopChannelPayAccountConfig channelPayAccount = new ShopChannelPayAccountConfig
                                {
                                    ID = $"{applyOrder.ShopAccountId}_{(int)PayChannel.WxPayNew}",
                                    MallId = applyOrder.MallId,
                                    MchNum = applyOrder.MchId,
                                    ShopAccountId = applyOrder.ShopAccountId,
                                    ShopID = applyOrder.ShopID,
                                    Channel = (int)PayChannel.WxPayNew,
                                    CustomerNum = applyOrder.MchId,
                                    UpdateTime = DateTime.Now
                                };
                                await _channelPayAccountConfigRep.InsertOrUpdateApplyAccountConfig(channelPayAccount);

                                //商户渠道进件记录Id
                                string recordId = $"{applyOrder.ShopAccountId}_{(int)ApplyChannelType.WxPayNew}";
                                var applyRecord = await _shopApplyRecordRep.SetMchIdAndMchNum(recordId, applyOrder.MchId, applyOrder.MchId);


                                //获取聚合配置关联关系
                                string relationId = $"{applyOrder.ShopAccountId}_{(int)ApplyCategories.WxBusiness}";
                                var applyConfigRelation = await _shopApplyConfigRelationRep.GetAsync(relationId);
                                if (applyConfigRelation == null)
                                {
                                    //判断进件账号是否存在
                                    var originalApplyAccountConfig = await _applyAccountConfigRep.GetApplyAccountConfig(result.sub_mchid, ApplyCategories.WxBusiness);

                                    if (originalApplyAccountConfig == null)
                                    {
                                        //获取进件信息
                                        var applyMentInfo = await _shopApplyMentsInfoRep.GetInfoByShopAccountId(applyOrder.ShopAccountId);

                                        //渠道扩展信息
                                        WxBusineseAccountExtend wxBusinessExt = new WxBusineseAccountExtend
                                        {
                                            AccountBank = applyMentInfo.AccountBank,
                                            MerchantName = applyMentInfo.MerchantName,
                                            OrganizationType = applyMentInfo.OrganizationType,
                                            ContactName = applyMentInfo.ContactName,
                                            ContactType = applyMentInfo.ContactType
                                        };
                                        string accountNumber = applyMentInfo.AccountNumber;
                                        string showNumber = string.Empty;
                                        if (!string.IsNullOrEmpty(accountNumber) && accountNumber.Length > 4)
                                        {
                                            showNumber = "****" + accountNumber.Substring(accountNumber.Length - 4, 4);
                                        }
                                        wxBusinessExt.BankAccountNum = showNumber;

                                        //添加进件账号配置表
                                        ApplyAccountConfig applyAccountConfig = new ApplyAccountConfig
                                        {
                                            ChannelMerchantNum = result.sub_mchid,
                                            ShopDepositType = ShopDepositType.Mall,
                                            ApplyCategories = ApplyCategories.WxBusiness,
                                            MallId = applyMentInfo.MallId,
                                            UpdateTime = DateTime.Now,
                                            ApplyAccountExtend = wxBusinessExt.ToBsonDocument()
                                        };
                                        //插入数据
                                        await _applyAccountConfigRep.InsertOrUpdateApplyAccountConfig(applyAccountConfig);

                                        //添加关联关系

                                        if (applyAccountConfig.ID > 0)
                                        {
                                            ShopApplyConfigRelation relation = new ShopApplyConfigRelation()
                                            {
                                                ID = $"{applyOrder.ShopAccountId}_{(int)ApplyCategories.WxBusiness}",
                                                ShopAccountId = applyOrder.ShopAccountId,
                                                ApplyConfigId = applyAccountConfig.ID,
                                                MallId = applyOrder.MallId,
                                                ApplyCategories = ApplyCategories.WxBusiness,
                                                UpdateTime = DateTime.Now,
                                                Updator = applyOrder.ApplyUserName,
                                                UpdatorId = applyOrder.ApplyUserId
                                            };
                                            //插入数据
                                            await _shopApplyConfigRelationRep.InsertOrUpdateShopApplyConfigRelation(relation);
                                        }
                                    }
                                }


                                //如果是商户，并且状态更新或状态更新需同步商户信息至商户后台
                                if (applyOrder.AccountType == MerchantAccountType.Shop && (oldState != MerchantState.Finish || !applyOrder.IsOperatedSync.HasValue || applyOrder.IsOperatedSync == false))
                                {
                                    await _syncTaskRepository.InsertAsync(
                                       new Entity.SyncShopApplyMentInfoTask(applyOrder.ShopAccountId, applyOrder.Channel)
                                       );
                                }
                            }
                            else
                            {
                                if (result.applyment_state == "CHECKING")
                                {
                                    applyOrder.WxMerchantState = MerchantState.Checking;
                                }
                                else if (result.applyment_state == "ACCOUNT_NEED_VERIFY")
                                {
                                    applyOrder.WxMerchantState = MerchantState.AccountNeedVerify;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.AccountNeedVerify;
                                    shopApplyMentOrderState.VerifyResult = new VerifyResult
                                    {
                                        LegalValidationUrl = result.legal_validation_url,
                                    };
                                    //添加账户验证截止时间
                                    if (!string.IsNullOrEmpty(result.legal_validation_url) && shopApplyMentOrderState.IsNeedEditVerify.HasValue && shopApplyMentOrderState.IsNeedEditVerify == true)
                                    {
                                        shopApplyMentOrderState.VerifyExpireTime = DateTime.Now.AddDays(9);
                                        shopApplyMentOrderState.IsNeedEditVerify = false;
                                    }
                                    if (result.account_validation != null)
                                    {
                                        shopApplyMentOrderState.VerifyResult.AccountName = result.account_validation.account_name;
                                        shopApplyMentOrderState.VerifyResult.AccountNo = result.account_validation.account_no;
                                        shopApplyMentOrderState.VerifyResult.PayAmount = result.account_validation.pay_amount;
                                        shopApplyMentOrderState.VerifyResult.DestinationAccountNumber = result.account_validation.destination_account_number;
                                        shopApplyMentOrderState.VerifyResult.DestinationAccountName = result.account_validation.destination_account_name;
                                        shopApplyMentOrderState.VerifyResult.DestinationAccountBank = result.account_validation.destination_account_bank;
                                        shopApplyMentOrderState.VerifyResult.City = result.account_validation.city;
                                        shopApplyMentOrderState.VerifyResult.Remark = result.account_validation.remark;
                                        shopApplyMentOrderState.VerifyResult.Deadline = result.account_validation.deadline;
                                    }

                                }
                                else if (result.applyment_state == "AUDITING")
                                {
                                    applyOrder.WxMerchantState = MerchantState.Auditing;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.Auditing;
                                }
                                else if (result.applyment_state == "REJECTED")
                                {
                                    applyOrder.WxMerchantState = MerchantState.Rejected;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.Rejected;
                                    shopApplyMentOrderState.RejectedResult = new RejectedResult
                                    {

                                        CreateTime = DateTime.Now,
                                    };
                                    StringBuilder reason = new StringBuilder();
                                    OrderAuditDetail detail;
                                    shopApplyMentOrderState.RejectedResult.RejectedReason = new List<OrderAuditDetail>();
                                    foreach (var item in result.audit_detail)
                                    {
                                        detail = new OrderAuditDetail();
                                        detail.ParamName = item.param_name;
                                        detail.RejectReason = item.reject_reason;
                                        shopApplyMentOrderState.RejectedResult.RejectedReason.Add(detail);
                                        reason.Append(item.reject_reason);
                                    }
                                    applyOrder.RejectReason = reason.ToString();
                                }
                                else if (result.applyment_state == "CANCELED")
                                {
                                    applyOrder.WxMerchantState = MerchantState.Canceled;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.Canceled;
                                    applyOrder.RejectReason = "此工单已被微信审核作废，请重启提交。";
                                }
                                else if (result.applyment_state == "NEED_SIGN")
                                {
                                    applyOrder.WxMerchantState = MerchantState.NeedSign;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.NeedSign;
                                    shopApplyMentOrderState.SignResult = new SignResult
                                    {

                                        SignUrl = result.sign_url,
                                        SubMchid = result.sub_mchid,
                                        CreateTime = DateTime.Now,
                                    };
                                }
                                else if (result.applyment_state == "FROZEN")
                                {
                                    applyOrder.WxMerchantState = MerchantState.Frozen;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.Frozen;
                                    shopApplyMentOrderState.FrozenResult = new FrozenResult
                                    {
                                        CreateTime = DateTime.Now,
                                        FrozenReason = new List<OrderAuditDetail>()
                                    };
                                    OrderAuditDetail detail;
                                    StringBuilder reason = new StringBuilder();
                                    foreach (var item in result.audit_detail)
                                    {
                                        detail = new OrderAuditDetail();
                                        detail.ParamName = item.param_name;
                                        detail.RejectReason = item.reject_reason;
                                        shopApplyMentOrderState.FrozenResult.FrozenReason.Add(detail);
                                        reason.Append(item.reject_reason);
                                    }
                                    applyOrder.RejectReason = reason.ToString();
                                }
                                else
                                {
                                    //进件工单信息更改
                                    applyOrder.WxMerchantState = MerchantState.UnKnown;
                                    shopApplyMentOrderState.ApplymentState = MerchantState.UnKnown;
                                    applyOrder.RejectReason = result.applyment_state;
                                }
                                //更新进件工单
                                await _applyMentOrderRep.UpdateApplyMentState(applyOrder);
                            }

                            //更新进件状态表
                            await _applyStateRep.InsertOrUpdateAsync(shopApplyMentOrderState);

                            //插入进件状态变更状态通知任务
                            try
                            {
                                if (applyOrder.WxMerchantState != oldState)
                                {
                                    await _applyMentStateChangeNotifyTaskRep.InsertAsync(new ApplyMentStateChangeNotifyTask()
                                    {
                                        MallId = applyOrder.MallId,
                                        ShopId = applyOrder.ShopID,
                                        MchId = applyOrder.ShopAccountId,
                                        PayChannel = (int)PayChannel.WxPayNew
                                    });
                                }
                            }
                            catch { }
                        }
                    }
                }

                task.Desc = "执行成功";
                task.Status = UpdateChannelShopStateTaskStatus.Success;

                await _taskRepository.ExecuteInsertOrUpdateAsync(task, null, false);
            }
            catch (Exception ex)
            {
                task.RetryCount++;

                _log.Error(ex);
                //失败重试次数
                if (task.RetryCount > _retryCount)
                {
                    task.Status = UpdateChannelShopStateTaskStatus.Failure;
                }
                try
                {
                    ExecuteRecord record = new ExecuteRecord();
                    record.Status = task.Status;
                    record.ExecuteTime = DateTime.Now;
                    record.FailReason = ex.Message;

                    if (task.ExecuteRecord == null || task.ExecuteRecord.Count == 0)
                    {
                        task.ExecuteRecord = new System.Collections.Generic.List<ExecuteRecord>();
                    }
                    task.ExecuteRecord.Add(record);
                    await _taskRepository.ExecuteInsertOrUpdateAsync(task, record, false);
                }
                catch (Exception ex1)
                {
                    _log.Error(ex1);
                }
            }

            _log.Info("更新微信电商收付通进件工单状态任务结束:" + DateTime.Now.ToString());

        }

    }
}
