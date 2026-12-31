using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 微信服务商平台证书获取任务
    /// </summary>
    public class WxServicePlatformCertGetJob : DistributeJob
    {
        readonly Log _log;
        readonly IServiceAccountRepository _serviceAccountRepository;
        readonly IPayAccountConfigRepository _payAccountConfigRep;

        readonly IPayAccountConfigExtRepository _configExtRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public WxServicePlatformCertGetJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _serviceAccountRepository =ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            _payAccountConfigRep = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _configExtRepository = ObjectFactory.GetInstance<IPayAccountConfigExtRepository>(_services);
            _log = new Log(nameof(WxServicePlatformCertGetJob));
            services = _services;
        }
        /// <summary>
        /// 执行任务
        /// </summary>
        /// <param name="context"></param>
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            _log.Info("微信服务商支付平台证书更新任务开启:" + DateTime.Now.ToString());
            try
            {
                //先去取老的平台账号
                var serviceAccounts = await _serviceAccountRepository.GetListAsync(null);
                if (serviceAccounts != null && serviceAccounts.Count() > 0)
                {
                    //进行查询最新的支付平台证书
                    WxBusinessPayProvider provider = new WxBusinessPayProvider(services);

                    foreach (var account in serviceAccounts)
                    {
                        if (account.Certificate == null || account.Certificate.Length <= 0 || string.IsNullOrEmpty(account.ParentMchId) || string.IsNullOrEmpty(account.CertificatePwd))
                        {
                            continue;
                        }
                        //获取
                        var payAccounts = await _payAccountConfigRep.GetMpAccountsByParentMchId(account.ParentMchId);
                        if (payAccounts != null && payAccounts.Count > 0)
                        {
                            //验证证书合法性
                            var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
                            if (x509 == null || x509.PrivateKey == null)
                            {
                                _log.Info("微信服务商平台证书不合法，账号为:" + account.ParentMchId);
                                continue;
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

                                var accountsExt = await _configExtRepository.GetExtByIds(payAccounts.Select(p => p.ID).ToList());
                                foreach (var payAccount in payAccounts)
                                {
                                    try
                                    {
                                        var configExt = accountsExt.Where(x => x.ID == payAccount.ID).FirstOrDefault();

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
                                                ID = payAccount.ID,
                                                MallId = payAccount.MallId,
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
                                    catch (Exception ex)
                                    {
                                        _log.Error("账号{0},微信服务商支付平台证书:{1}", payAccount.ID, ex.Message);
                                        _log.Error(ex);
                                    }

                                }
                            }
                        }
                    }
                }
                else
                {
                    _log.Info("微信服务商账号为空");
                }
                _log.Info("定时获取商户微信服务商平台账号结束:" + DateTime.Now.ToString());
            }
            catch (Exception ex)
            {
                _log.Info("微信服务商支付平台证书更新任务异常:" + ex.Message);
            }
        }
    }
}
