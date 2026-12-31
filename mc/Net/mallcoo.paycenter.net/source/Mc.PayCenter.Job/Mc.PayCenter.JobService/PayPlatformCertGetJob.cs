using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.SDK.WxBusinessPay.Response;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using Newtonsoft.Json;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 定时获取微信支付平台证书
    /// </summary>
    [DisallowConcurrentExecution]
    public class PayPlatformCertGetJob: DistributeJob
    {
        readonly Log _log;
        readonly IPlatformAccountRepository _platformAccountRepository;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public PayPlatformCertGetJob()
        {

            var _services = GlobalAppContext.ServicesCollection;
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _log = new Log(nameof(PayPlatformCertGetJob));
            services = _services;
        }
        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            _log.Info("微信支付平台证书更新任务开启:" + DateTime.Now.ToString());
            try
            {
                //获得电商平台账号列表
                var platformAccountList = await _platformAccountRepository.GetPlatformAccountListAsync();
                if (platformAccountList != null && platformAccountList.Count > 0)
                {
                    //进行查询最新的支付平台证书
                    WxBusinessPayProvider provider = new WxBusinessPayProvider(services);
                    foreach (var account in platformAccountList)
                    {
                        //验证证书合法性
                        var x509 = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd);
                        if (x509 == null || x509.PrivateKey == null)
                        {
                            _log.Info("电商平台账号商户api证书不合法，账号为:" + account.Account);
                            continue;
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
                            await _platformAccountRepository.UpdatePlatformCert(account);
                        }
                    }
                }
                else
                {
                    _log.Info("电商平台账号为空");
                }
            }
            catch (Exception ex)
            {
                _log.Info("微信支付平台证书更新任务异常:" + ex.Message);
            }
        }
    }
}
