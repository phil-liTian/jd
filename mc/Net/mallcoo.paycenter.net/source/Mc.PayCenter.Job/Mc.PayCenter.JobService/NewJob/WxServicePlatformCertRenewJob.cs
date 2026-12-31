using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 微信服务商平台证书更新任务
    /// </summary>
    [DependencyIoc(typeof(WxServicePlatformCertRenewJob))]
    public class WxServicePlatformCertRenewJob : JobBase<WxServicePlatformCertRenewTask>
    {
        readonly IServiceAccountRepository _serviceAccountRepository;
        readonly IPayAccountConfigRepository _payAccountConfigRep;


        readonly IWxServicePlatformCertRenewTaskRepository _taskRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        readonly IPayAccountConfigExtRepository _configExtRepository;
        public WxServicePlatformCertRenewJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,waitMills: 1000, timeOfLock: 50)
        {

            services = _services;
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            _payAccountConfigRep = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _configExtRepository = ObjectFactory.GetInstance<IPayAccountConfigExtRepository>(_services);
            _taskRepository= ObjectFactory.GetInstance<IWxServicePlatformCertRenewTaskRepository>(_services);
        }

        protected override Task<WxServicePlatformCertRenewTask> GetJobTask(int secons)
        {
            return  _taskRepository.GetOneJob(secons);
        }

        protected override Task RemoveTask(WxServicePlatformCertRenewTask task)
        {
            return _taskRepository.Remove(task.ID);
        }

        protected override async Task<bool> RunTask(WxServicePlatformCertRenewTask task, CancellationTokenSource token)
        {
            if (string.IsNullOrEmpty(task.AccountId))
            {
                return true;
            }
            if (task.RetryCount > 5)
            {
                task.ErrMsg = "超出重试次数";
                await _taskRepository.InsertOrUpdateAsync(task);
                return true;
            }
            try
            {
                //获取电商平台账号信息
                var account = await _payAccountConfigRep.GetAsync(task.AccountId);
                if (account == null || account.AccountGroup.MpPay==null)
                {
                    //返回true，表示该任务可以终结，会调用方法删除task
                    task.ErrMsg = "商户支付账号异常";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                var mpPayAccount = account.AccountGroup.MpPay;

                if (mpPayAccount.IsSubAccount==false|| string.IsNullOrEmpty(mpPayAccount.ParentMchId) || string.IsNullOrEmpty(mpPayAccount.CertificatePwd) || mpPayAccount.Certificate==null || mpPayAccount.Certificate.Length<1)
                {
                    //返回true，表示该任务可以终结，会调用方法删除task
                    task.ErrMsg = "商户支付账号异常";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }

                //进行查询最新的支付平台证书
                WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                //验证证书合法性
                var x509 = X509Certificate2Store.GetX509Certificate2(mpPayAccount.Certificate, mpPayAccount.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    task.ErrMsg = "电商平台账号商户api证书不合法";
                    await _taskRepository.InsertOrUpdateAsync(task);
                    return true;
                }
                GetPayPlatformCertListResponse result = await provider.GetPayPlatformCertList(x509);

                if (result.Data != null && string.IsNullOrEmpty(result.code) && result.Data.Count > 0)
                {
                    var cert = result.Data.OrderByDescending(o => o.Effective_Time).FirstOrDefault();
                    var resultStr = WxAesGcmUtil.AesGcmDecrypt(cert.Encrypt_Certificate.Associated_Data,
                        cert.Encrypt_Certificate.Nonce, cert.Encrypt_Certificate.Ciphertext);
                    //截取私钥
                    string privateKey = resultStr.Replace("-----BEGIN CERTIFICATE-----", "")
                                                  .Replace("-----END CERTIFICATE-----", "")
                                                  .Replace("\n", "");
                    byte[] CertData = Convert.FromBase64String(privateKey);
                    var configExt = await _configExtRepository.GetAsync(account.ID);
                    if (configExt != null)
                    {
                        configExt.AccountExtGroup.WxMpPayAccountExt = new WxMpPayAccountExt();
                        configExt.AccountExtGroup.WxMpPayAccountExt.PlatformCert = CertData;
                        configExt.AccountExtGroup.WxMpPayAccountExt.PlatformCertSerialNo = cert.Serial_no;
                    }
                    else
                    {
                        configExt = new PayAccountConfigExt
                        {
                            ID = account.ID,
                            MallId = account.MallId,
                            CreateTime = DateTime.Now
                        };
                        configExt.AccountExtGroup = new PayAccountExtGroup();
                        configExt.AccountExtGroup.CmbPayAccountExt = new CmbPayAccountExt();
                        configExt.AccountExtGroup.WxMpPayAccountExt = new WxMpPayAccountExt();
                        configExt.AccountExtGroup.WxMpPayAccountExt.PlatformCert = CertData;
                        configExt.AccountExtGroup.WxMpPayAccountExt.PlatformCertSerialNo = cert.Serial_no;
                    }
                    configExt.UpdateTime = DateTime.Now;
                    await _configExtRepository.InsertOrUpdateAsync(configExt, true);
                }
                return true;
            }
            catch (Exception ex)
            {
                task.ErrMsg = ex.Message;
                await IncremTaskCount(task);
                return false;
            }
        }

        protected override Task UnLockTask(WxServicePlatformCertRenewTask task)
        {
            task.Locked = false;
            return _taskRepository.InsertOrUpdateAsync(task, false);
        }


        async Task IncremTaskCount(WxServicePlatformCertRenewTask task)
        {
            task.Interval *= 2;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            try
            {
                await _taskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }
    }
}
