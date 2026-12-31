using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Apply;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IService;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.SDK.AliPay;
using Mc.PayCenter.Util;
using Mc.PayCenter.Util.Encrypt;
using MongoDB.Bson.Serialization;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 支付合单支付平台账号
    /// </summary>
    [DependencyIoc(typeof(IPlatformAccountService))]
    public class PlatformAccountService : IPlatformAccountService
    {
        //京东聚合支付站点路径
        static readonly string JdAggregateDomainUrl = GlobalConfigContainerUtil.Instance().JdAggregateDomainUrl;
        //代理服务商编号
        static readonly string JdAggregateAgentNum = GlobalConfigContainerUtil.Instance().JdAggregateAgentNum;
        //代理服务商AccessKey
        static readonly string JdAggregateAccessKey = GlobalConfigContainerUtil.Instance().JdAggregateAccessKey;
        //代理服务商SecretKey
        static readonly string JdAggregateSecretKey = GlobalConfigContainerUtil.Instance().JdAggregateSecretKey;


        private IPlatformAccountRepository _platformAccountRepository;
        private IServiceAccountRepository _serviceAccountRepository;
        private IPayChannelRepository payChannelRepository;
        private IShopMallPayChannelConfigRepository _shopMallPayChannelConfigRepository;

        public PlatformAccountService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _platformAccountRepository = ObjectFactory.GetInstance<IPlatformAccountRepository>(_services);
            _serviceAccountRepository = ObjectFactory.GetInstance<IServiceAccountRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
            _shopMallPayChannelConfigRepository = ObjectFactory.GetInstance<IShopMallPayChannelConfigRepository>(_services);
        }





        /// <summary>
        /// 获取平台相关账号，等后期进行账号重新整理，暂时先这样写
        /// </summary>
        public async Task<TAccount> GetPlatfromAccount<TAccount>(long mallId, int channel, long platformId = 0) where TAccount : BasePayAccount
        {
            int[] payChannels = new int[]
            {
                (int)PayChannel.JdaWhiteBill,
                (int)PayChannel.JdaHeLiQrPay,
                (int)PayChannel.JdaHeLiPosPay,
                (int)PayChannel.JdaAliPay,
                (int)PayChannel.JdaWxPay,
               (int) PayChannel.JdAggregate
            };

            if (payChannels.Contains(channel))
            {
                JdaPayAccount JdaPayAccount = new JdaPayAccount()
                {
                    AgentNum = JdAggregateAgentNum,
                    Accesskey = JdAggregateAccessKey,
                    Channel = channel,
                    Description = (await payChannelRepository.GetByEnum(channel)).DetailName,
                    SecretKey = JdAggregateSecretKey,
                    PrivateKey = "MIICdQIBADANBgkqhkiG9w0BAQEFAASCAl8wggJbAgEAAoGBAIvmJlMT5ZObgG6QJlxqrUhn2mZAr9m/aCOWVq0brPLmfAD0Ayew4GBNg/nC40ltJEt5QFxBQmLbIaeal1OXsih/wakD/2jv4LdNjqHQb6+ejnpu9aOXpMi+LBJTOfcUH4IOL3avDPJSjlosn7/6wecS3hfoK4C4yBgcax8TZWedAgMBAAECgYBbQse9aj1ZDRe7CE39+5kOorDWA1yzrylADdJ9GpC346MA/C0St0+ngumVBI1AWPJUScSyad/knQ5XR4FwBoUw7qYtQl4TC1FlsvZLzKv/eNQS5O6KU8HhBXRtFeWJB44ySBFmP2iU4tNpNO6kald0WkzqegqSgZ+mhz3IHK5kAQJBAMrVDJXtOPKL64iEikOqPVs2HCFCOvWS5SvAz7MMZUqsE/6LpxVTo65TeoC7m0c380jywQfpJGp01KqIfL3xTg8CQQCwkgA2DRPEAt+r9ivX7yVlVf+vzM1o5R4pqvUmlNt7IdaM72nxZUHtL7AZvIS+S00q3qn++8U9KaJA/0jhxhuTAkBZ+DLC9hzCiYoKXjAuX38jzFah8gzRDT2WMMpwc1kizD16NVwBu73o/6JhI9Z2uryxaOxyo9nBVt1WX4BliHnFAkA6lebuCD7DrbRrST3Y4ueEjRlOSmTpZgQxDSFUUNXWMC8RCisbxl4uhcEneO6OeUu8aq77BKy4E4VbjZiwGNxzAkAuLrWbjOfA6WwuQKEvfGsxkPVrfO3v2xVokKKr7GNCj0ZuQrsXBVQ2HNDFUjl40+gUH3D0Ha4+f8UgJdU67ATL",
                    PublicKey = "MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCP9OQd3T2FleijDmkPzjgTPJp7iLzwWMwH2oSpIUNCF3xp6wMiufUkbCrg1ZYV1EPpqnIdKanQiPTrvWQagm6LUhxE9VeDBEc5vuEW3S51krhkdA3ZZ8M7ccdVCFrnL8e6yo/9QsM7uM37rZu4bFkdxb7nUL+EhhUdK1j4CPV+HQIDAQAB",
                    Md5Salt = "1uDc795BMT78aGPoBc9735v0",
                    ChannelName = "103002390547",//开通白条渠道号
                    SecondCode = "",//京东白条开通的渠道号
                };
                return JdaPayAccount as TAccount;
            }

            if (platformId <= 0 && mallId <= 0)
            {
                return null;
            }
            //通联支付分账
            if (channel == (int)PayChannel.AllInSharing)
            {
                var shopMallPayChannelConfig = await _shopMallPayChannelConfigRepository.GetEnabledConfigByMallIdAndCategories(mallId, ApplyCategories.AllInSharing);
                if (shopMallPayChannelConfig == null || shopMallPayChannelConfig.Extend == null)
                {
                    return null;
                }
                AllInBaseExt allInExt = BsonSerializer.Deserialize<AllInBaseExt>(shopMallPayChannelConfig.Extend);
                AllInSharingAccount allInSharingAccount = new AllInSharingAccount()
                {
                    OrgId = allInExt.ThirdOrgId,
                    Channel = channel,
                };
                return allInSharingAccount as TAccount;
            }

            PlatformAccount account = await _platformAccountRepository.GetPlatformAccountByPayChannel(platformId, mallId, channel);
            if (account == null)
            {
                return null;
            }
            if (channel == (int)PayChannel.WxPayNew || channel == (int)PayChannel.WxBusinessCirclePay)
            {
                try
                {
                    WxPayNewAccount wxPayNewAccount = new WxPayNewAccount()
                    {
                        ApiSecretKey = account.CertificatePwd,
                        ApiV3SecretKey = account.ApiV3PayKey,
                        AppId = account.AppId,
                        CertificateBytes = account.Certificate,
                        Channel = channel,
                        PlatformSerialNo = account.PayPlatformCertSerialNo,
                        PlatformCert = account.PayPlatformCertificate,
                        ServiceAppId = account.AppId,
                        ServiceMchNo = account.Account,
                        Certificate = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd),
                        SPAccountId = account.ID,
                        PayKey = account.PayKey,
                        IsUsePayPub = account.IsUsePayPub,
                        PlatformPayPublicKey = account.PlatformPayPublicKey,
                        PlatformPayPubKeyId = account.PlatformPayPubKeyId
                    };
                    return wxPayNewAccount as TAccount;
                }
                catch (Exception ex)
                {
                    throw new Exception("支付账号异常");
                }
            }
            else
            {
                throw new Exception("支付账号不支持");
            }
        }

        /// <summary>
        /// 通过服务商Id，获取
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="spAccountId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public async Task<TAccount> GetPlatfromAccountByAccountId<TAccount>(long spAccountId, int channel) where TAccount : BasePayAccount
        {
            if (channel == (int)PayChannel.JdaWhiteBill)
            {
                JdaPayAccount jdaPayaccount = new JdaPayAccount()
                {
                    Accesskey = "",
                    Channel = (int)PayChannel.JdaWhiteBill,
                    Description = "白条聚合支付",
                    SecretKey = "",
                };
                return jdaPayaccount as TAccount;
            }
            var account = await _platformAccountRepository.GetAsync(spAccountId);
            if (channel == (int)PayChannel.WxPayNew || channel == (int)PayChannel.WxBusinessCirclePay)
            {
                WxPayNewAccount wxPayNewAccount = new WxPayNewAccount()
                {
                    ApiSecretKey = account.CertificatePwd,
                    ApiV3SecretKey = account.ApiV3PayKey,
                    AppId = account.AppId,
                    CertificateBytes = account.Certificate,
                    Channel = channel,
                    PlatformSerialNo = account.PayPlatformCertSerialNo,
                    PlatformCert = account.PayPlatformCertificate,
                    ServiceAppId = account.AppId,
                    ServiceMchNo = account.Account,
                    Certificate = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd),
                    SPAccountId = account.ID,
                    PayKey = account.PayKey,
                    IsUsePayPub = account.IsUsePayPub,
                    PlatformPayPublicKey = account.PlatformPayPublicKey,
                    PlatformPayPubKeyId = account.PlatformPayPubKeyId
                };
                return wxPayNewAccount as TAccount;
            }
            else
            {
                throw new Exception("支付账号不支持");
            }
        }

        /// <summary>
        /// 提供服务商相关账号数据查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PayResponse<PlatformAccountResult>> GetPlatformAccounts(PlatformAccountRequest request)
        {
            PayResponse<PlatformAccountResult> result = new PayResponse<PlatformAccountResult>()
            {
                Code = (int)ResponseCode.Success,
                Data = new PlatformAccountResult()
                {
                    PlatformAccounts = new List<PlatformAccountEntity>()
                }
            };

            //先去取老的平台账号
            var serviceAccounts = await _serviceAccountRepository.GetListAsync(null);
            if (serviceAccounts != null && serviceAccounts.Count() > 0)
            {
                foreach (var item in serviceAccounts)
                {
                    result.Data.PlatformAccounts.Add(new PlatformAccountEntity()
                    {
                        Channel = (int)PayChannel.WxMpPay,
                        ChannelName = "猫酷微信支付默认服务商",
                        MchNo = item.ParentMchId
                    });
                }
            }
            //获取微信平台类型账号列表
            var accountList = await _platformAccountRepository.GetPlatformAccountListByMallId(request.MallId);
            if (accountList != null && accountList.Count > 0)
            {
                //电商收付通
                var wxbAccount = accountList.Where(p => !p.BusinessType.HasValue || p.BusinessType == ApplyCategories.WxBusiness).FirstOrDefault();
                if (wxbAccount != null)
                {
                    result.Data.PlatformAccounts.Add(new PlatformAccountEntity()
                    {
                        Channel = (int)PayChannel.WxPayNew,
                        ChannelName = wxbAccount.AccountName,
                        MchNo = wxbAccount.Account
                    });
                }
                //商圈收付通
                var wxbCircleAccount = accountList.Where(p => p.BusinessType.HasValue && p.BusinessType == ApplyCategories.WxBusinessCircle).FirstOrDefault();
                if (wxbCircleAccount != null)
                {
                    result.Data.PlatformAccounts.Add(new PlatformAccountEntity()
                    {
                        Channel = (int)PayChannel.WxBusinessCirclePay,
                        ChannelName = wxbCircleAccount.AccountName,
                        MchNo = wxbCircleAccount.Account
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// 获取平台进件账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="applyChannel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<TAccount> GetPlatfromAccountByApplyChannel<TAccount>(long mallId, ApplyChannelType applyChannel, long platformId = 0) where TAccount : BaseApplyAccount
        {
            ApplyChannelType[] payChannels = new ApplyChannelType[]
            {
                ApplyChannelType.JdaWhiteBill,
                ApplyChannelType.JdaHeLiQrPay,
                ApplyChannelType.JdaHeLiPosPay,
                ApplyChannelType.JdAggregate
            };

            if (payChannels.Contains(applyChannel))
            {
                JdaApplyAccount JdaApplyAccount = new JdaApplyAccount()
                {
                    AgentNum = JdAggregateAgentNum,
                    Accesskey = JdAggregateAccessKey,
                    ApplyChannel = applyChannel,
                    SecretKey = JdAggregateSecretKey
                };
                return JdaApplyAccount as TAccount;
            }
            //通联支付分账
            if (applyChannel == ApplyChannelType.AllInSharing)
            {
                var shopMallPayChannelConfig = await _shopMallPayChannelConfigRepository.GetEnabledConfigByMallIdAndCategories(mallId, ApplyCategories.AllInSharing);
                if (shopMallPayChannelConfig == null || shopMallPayChannelConfig.Extend == null)
                {
                    return null;
                }
                AllInBaseExt allInExt = BsonSerializer.Deserialize<AllInBaseExt>(shopMallPayChannelConfig.Extend);
                AllInApplyAccount allInApplyAccount = new AllInApplyAccount()
                {
                    OrgId = allInExt.ThirdOrgId,
                };
                return allInApplyAccount as TAccount;
            }

            PlatformAccount account;
            if (platformId > 0)
            {
                account = await _platformAccountRepository.GetPlatformAccountByIdAndTypeAsync(platformId, applyChannel);
            }
            else
            {
                account = await _platformAccountRepository.GetPlatformAccountByMallIdAndTypeAsync(mallId, applyChannel);
            }
            if (account == null)
            {
                return null;
            }
            if (applyChannel == ApplyChannelType.WxPayNew || applyChannel == ApplyChannelType.WxBusinessCirclePay)
            {
                try
                {
                    WxBusinessApplyAccount wxApplyAccount = new WxBusinessApplyAccount()
                    {
                        PAccountId = account.ID,
                        ApiSecretKey = account.CertificatePwd,
                        ApiV3SecretKey = account.ApiV3PayKey,
                        AppId = account.AppId,
                        CertificateBytes = account.Certificate,
                        ApplyChannel = applyChannel,
                        PlatformSerialNo = account.PayPlatformCertSerialNo,
                        PlatformCert = account.PayPlatformCertificate,
                        ServiceAppId = account.AppId,
                        ServiceMchNo = account.Account,
                        Certificate = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd),
                        IsUsePayPub = account.IsUsePayPub,
                        PlatformPayPublicKey = account.PlatformPayPublicKey,
                        PlatformPayPubKeyId = account.PlatformPayPubKeyId
                    };
                    return wxApplyAccount as TAccount;
                }
                catch (Exception)
                {
                    throw new Exception("平台账号异常");
                }
            }
            else
            {
                throw new Exception("平台账号不支持");
            }
        }


        /// <summary>
        /// 获取平台进件账号
        /// </summary>
        /// <typeparam name="TAccount"></typeparam>
        /// <param name="mallId"></param>
        /// <param name="relateChannel"></param>
        /// <param name="platformId"></param>
        /// <returns></returns>
        public async Task<TAccount> GetPlatfromAccountByRelateChannel<TAccount>(long mallId, ApplyCategories relateChannel, long platformId = 0) where TAccount : BaseRelateAccount
        {

            if (relateChannel == ApplyCategories.JdAggregate)
            {
                JdaRelateAccount JdaRelateAccount = new JdaRelateAccount()
                {
                    AgentNum = JdAggregateAgentNum,
                    Accesskey = JdAggregateAccessKey,
                    RelateChannel = relateChannel,
                    SecretKey = JdAggregateSecretKey
                };
                return JdaRelateAccount as TAccount;
            }
            //获取电商平台账号
            PlatformAccount account = await _platformAccountRepository.GetPlatformAccountByApplyCategory(platformId, mallId, relateChannel);
            if (account == null)
            {
                return null;
            }
            if (relateChannel == ApplyCategories.WxBusiness || relateChannel == ApplyCategories.WxBusinessCircle)
            {
                try
                {
                    WxBusinessRelateAccount wxApplyAccount = new WxBusinessRelateAccount()
                    {
                        ApiSecretKey = account.CertificatePwd,
                        ApiV3SecretKey = account.ApiV3PayKey,
                        AppId = account.AppId,
                        CertificateBytes = account.Certificate,
                        RelateChannel = relateChannel,
                        PlatformSerialNo = account.PayPlatformCertSerialNo,
                        PlatformCert = account.PayPlatformCertificate,
                        ServiceAppId = account.AppId,
                        ServiceMchNo = account.Account,
                        Certificate = X509Certificate2Store.GetX509Certificate2(account.Certificate, account.CertificatePwd),
                        IsUsePayPub = account.IsUsePayPub,
                        PlatformPayPublicKey = account.PlatformPayPublicKey,
                        PlatformPayPubKeyId = account.PlatformPayPubKeyId
                    };
                    return wxApplyAccount as TAccount;
                }
                catch (Exception)
                {
                    throw new Exception("平台账号异常");
                }
            }
            else
            {
                throw new Exception("平台账号不支持");
            }
        }

    }
}
