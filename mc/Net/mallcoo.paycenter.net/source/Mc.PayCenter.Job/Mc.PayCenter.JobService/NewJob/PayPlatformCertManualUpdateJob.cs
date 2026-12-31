using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Enum.PlatformAccount;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;

namespace Mc.PayCenter.JobService.NewJob
{
    /// <summary>
    /// 电商平台账号更新任务
    /// </summary>
    [DependencyIoc(typeof(PayPlatformCertManualUpdateJob))]
    public class PayPlatformCertManualUpdateJob : JobBase<WxPayPlatformCertUpdateTask>
    {

        readonly IWxPayPlatformCertUpdateTaskRepsitory _wxPayPlatformCerTaskRep = null;
        readonly IPlatformAccountRepository _platformAccountRep;

        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public PayPlatformCertManualUpdateJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services,waitMills: 1000, timeOfLock: 50)
        {
            services = _services;
            _wxPayPlatformCerTaskRep = ObjectFactory.GetInstance<IWxPayPlatformCertUpdateTaskRepsitory>(_services);

            _platformAccountRep = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
        }

        protected override Task<WxPayPlatformCertUpdateTask> GetJobTask(int secons)
        {

            var result = _wxPayPlatformCerTaskRep.GetOneJob(secons);

            return result;
        }
        protected override Task UnLockTask(WxPayPlatformCertUpdateTask task)
        {
            task.Locked = false;
            return _wxPayPlatformCerTaskRep.InsertOrUpdateAsync(task, false);
        }
        protected override async Task<bool> RunTask(WxPayPlatformCertUpdateTask task, CancellationTokenSource token)
        {
            if (task.PlatformAccountId <= 0)
            {
                //返回true，表示该任务可以终结，会调用方法删除task
                return true;
            }
            if (task.RetryCount > 5)
            {
                task.ErrMsg = "超出重试次数";
                await _wxPayPlatformCerTaskRep.InsertOrUpdateAsync(task);
                return true;
            }
            try
            {
                //获取电商平台账号信息
                var account = await _platformAccountRep.GetAsync(task.PlatformAccountId);
                if (account == null || account.Status == AccountState.Deleted || string.IsNullOrEmpty(account.CertificatePwd))
                {
                    //返回true，表示该任务可以终结，会调用方法删除task
                    task.ErrMsg = "电商平台账号被删除或资料异常";
                    await _wxPayPlatformCerTaskRep.InsertOrUpdateAsync(task);
                    return true;
                }
                //进行查询最新的支付平台证书
                WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                //验证证书合法性
                var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
                if (x509 == null || x509.PrivateKey == null)
                {
                    task.ErrMsg = "电商平台账号商户api证书不合法";
                    task.IncreCount();
                    await _wxPayPlatformCerTaskRep.InsertOrUpdateAsync(task);
                    return true;

                }
                GetPayPlatformCertListResponse result = await provider.GetPayPlatformCertList(x509);

                if (result.Data != null && string.IsNullOrEmpty(result.code) && result.Data.Count > 0)
                {
                    var cert = result.Data.OrderByDescending(o => o.Effective_Time).FirstOrDefault();
                    var resultStr = WxAesGcmUtil.AesGcmDecrypt(cert.Encrypt_Certificate.Associated_Data,
                        cert.Encrypt_Certificate.Nonce, cert.Encrypt_Certificate.Ciphertext, account.ApiV3PayKey);
                    //截取私钥
                    string privateKey = resultStr.Replace("-----BEGIN CERTIFICATE-----", "")
                                                  .Replace("-----END CERTIFICATE-----", "")
                                                  .Replace("\n", "");
                    byte[] CertData = Convert.FromBase64String(privateKey);
                    account.PayPlatformCertificate = CertData;
                    account.PayPlatformCertSerialNo = cert.Serial_no;
                    //更新证书
                    await _platformAccountRep.UpdatePlatformCert(account);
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
        protected override Task RemoveTask(WxPayPlatformCertUpdateTask task)
        {
            return _wxPayPlatformCerTaskRep.Remove(task.ID);
        }

        async Task IncremTaskCount(WxPayPlatformCertUpdateTask task)
        {
            task.Interval *= 2;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            try
            {
                await _wxPayPlatformCerTaskRep.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

    }
}