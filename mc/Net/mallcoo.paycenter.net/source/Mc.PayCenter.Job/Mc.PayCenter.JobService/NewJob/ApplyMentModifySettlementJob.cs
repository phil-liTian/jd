using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using System.Security.Cryptography.X509Certificates;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 查询结算信息任务
    /// </summary>
    [DependencyIoc(typeof(ApplyMentModifySettlementJob))]
    public class ApplyMentModifySettlementJob : JobBase<ApplyMentQuerySettlementTask>
    {
        readonly IApplyMentQuerySettlementTaskRepository _taskRepository;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly IShopApplyMentsInfoRepository _applyMentsInfoRepository;
        readonly IShopApplyMentOrderRepository _applyMentOrderRep;
        //商户支付账号相关
        readonly IShopAccountRepository _shopAccountRepository;
        private IShopApplyConfigRelationRepository _shopApplyConfigRelationRep;
        private IApplyAccountConfigRepository _applyAccountConfigRep;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public ApplyMentModifySettlementJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _taskRepository = ObjectFactory.GetInstance<IApplyMentQuerySettlementTaskRepository>(_services);
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _applyMentsInfoRepository = ObjectFactory.GetInstance<IShopApplyMentsInfoRepository>(_services);
            _applyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            //商户账号
            _shopAccountRepository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _shopApplyConfigRelationRep = ObjectFactory.GetInstance<IShopApplyConfigRelationRepository>(_services);
            _applyAccountConfigRep = ObjectFactory.GetInstance<IApplyAccountConfigRepository>(_services);
            services = _services;
        }

        protected override Task<ApplyMentQuerySettlementTask> GetJobTask(int timeOfLock)
        {
            return _taskRepository.GetOneTask(timeOfLock);
        }

        protected override async Task<bool> RunTask(ApplyMentQuerySettlementTask task, CancellationTokenSource token)
        {
            bool IsModifySuccess = false;
            try
            {
                if (task.RetryCount >= 50)
                {
                    task.ErrMsg = "超出重试次数";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                if (task.ShopAccountId <= 0)
                {
                    task.ErrMsg = "参数异常";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                var shopAccount = await _shopAccountRepository.GetAsync(task.ShopAccountId);
                if(shopAccount == null)
                {
                    task.ErrMsg += ResponseCode.ShopPayAccountIsNotExist.Description() + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
                //申请进件信息
                var applyMentInfo = await _applyMentsInfoRepository.GetInfoByShopAccountId(task.ShopAccountId);
                if (applyMentInfo == null)
                {
                    task.ErrMsg += ResponseCode.ApplyMentInfoNotFound.Description() + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }

                //获取进件工单
                ShopApplyMentOrder order = await _applyMentOrderRep.GetOrderByShopAccountId(applyMentInfo.AccountId);
                if (order == null)
                {
                    task.ErrMsg += ResponseCode.ApplyMentOrderNotFound.Description() + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
                if (order.WxMerchantState != MerchantState.Finish)
                {
                    task.ErrMsg = "进件工单状态异常,此时状态为:" + order.WxMerchantState.Description();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                PlatformAccount platformAccount = new PlatformAccount();
                X509Certificate2 x509;
                if (shopAccount.AccountType == MerchantAccountType.MallcooPlatform)
                {
                    platformAccount = await _platformAccountRepository.GetPlatformAccountByIdAndTypeAsync(shopAccount.PlatformAccountID,ApplyChannelType.WxPayNew);
                }
                else
                {
                    platformAccount = await _platformAccountRepository.GetPlatformAccountByMallIdAndTypeAsync(shopAccount.MallId, ApplyChannelType.WxPayNew);
                }

                if (platformAccount == null || platformAccount.ID <= 0 || platformAccount.Status != Enum.PlatformAccount.AccountState.Enabled)
                {
                    task.ErrMsg += "支付账号绑定电商平台账号失败";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                //验证证书合法性
                x509 = X509Certificate2Store.GetX509Certificate2(platformAccount.Certificate, platformAccount.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    task.ErrMsg += ResponseCode.MerchantCertIsIllegal.Description() + "\r\n";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                //调用微信接口，查询结算信息
                var result = await provider.QuerySettlementInfo(x509, order.MchId, platformAccount);
                if (result != null)
                {
                    if (string.IsNullOrEmpty(result.code))
                    {
                        if (!string.IsNullOrEmpty(result.verify_result))
                        {
                            if (result.verify_result == "VERIFY_FAIL")
                            {
                                order.SettleMentAuditDetail = "系统汇款失败，该账户无法发起提现，请检查修改。";
                                order.SettleMentStatus = ModifySettlementStatus.Failed;

                                //修改进件工单，结算信息状态
                                await _applyMentOrderRep.UpdateSettleMentStatus(order);

                                applyMentInfo.SettleMentStatus = ModifySettlementStatus.Failed;
                                applyMentInfo.SettleMentAuditDetail = "系统汇款失败，该账户无法发起提现，请检查修改。";
                                //修改进件信息结算信息状态
                                await _applyMentsInfoRepository.UpdateSettleMentStatus(applyMentInfo);

                                return true;
                            }
                            else if (result.verify_result == "VERIFY_SUCCESS")
                            {
                                order.SettleMentAuditDetail = "系统成功汇款，该账户可正常发起提现。";
                                order.SettleMentStatus = ModifySettlementStatus.Success;
                                //修改进件工单，结算信息状态
                                await _applyMentOrderRep.UpdateSettleMentStatus(order);

                                applyMentInfo.SettleMentStatus = ModifySettlementStatus.Success;
                                applyMentInfo.SettleMentAuditDetail = "系统成功汇款，该账户可正常发起提现。";
                                //修改进件信息结算信息状态
                                await _applyMentsInfoRepository.UpdateSettleMentStatus(applyMentInfo);

                                return true;
                            }
                            else
                            {
                                task.ErrMsg += "汇款验证中" + "\r\n";
                                task.IncreCount();
                                await _taskRepository.InsertOrUpdateAsync(task);
                                return false;
                            }
                            //VERIFYING  汇款验证中，不改变值
                        }
                    }
                    else
                    {
                        //查询结算信息失败
                        task.ErrMsg += "查询结算信息失败" + result.message+ "\r\n";
                        task.IncreCount();
                        await _taskRepository.InsertOrUpdateAsync(task);
                        return false;
                    }
                }
                else
                {
                    task.ErrMsg += "接口调用失败" + "\r\n";
                    task.IncreCount();
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return false;
                }
            }
            catch (Exception ex)
            {
                task.ErrMsg += ex.Message + "---\r\n";
                task.IncreCount();
                await _taskRepository.InsertOrUpdateAsync(task);
                return false;
            }
            task.IncreCount();
            return false;
        }
        protected override Task RemoveTask(ApplyMentQuerySettlementTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override Task UnLockTask(ApplyMentQuerySettlementTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }
    }
}
