using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.PayAccountConfig
{

    [DependencyIoc(typeof(ServiceAccountService))]
    public class ServiceAccountService
    {
        static ServiceAccountRepository _repository = GlobalAppContext.ServiceProvider.GetRequiredService<ServiceAccountRepository>();
        static PayAccountRepository _accountRep = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountRepository>();
        static PayAccountVersionRepository _accountVersionRep = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountVersionRepository>();
        //static ServiceAccountService _instance;
        //public static ServiceAccountService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(ServiceAccountService))
        //                _instance = new ServiceAccountService();
        //        }
        //        return _instance;
        //    }
        //}

        public async Task<Tuple<List<ServiceAccount>, long>> GetPage(int pageIndex, int pageSize)
        {
            return await _repository.GetPage(pageIndex, pageSize);
        }

        public async Task<ServiceAccount> GetById(long id)
        {
            return await _repository.GetAsync(id);
        }

        public async Task SaveAccount(ServiceAccount account)
        {
            if (account.ID == 0)
                await _repository.InsertAsync(account);
            else
                await _repository.UpdateOneAsync(a => a.ID == account.ID, account);
        }

        public async Task Remove(long id)
        {
            await _repository.DeleteOneAsync(id);
        }

        public async Task<List<ServiceAccount>> GetAll()
        {
            return await _repository.GetAll();
        }

        /// <summary>
        /// 更新商场的服务商账号信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<string>> UpdateMallServiceAccount()
        {
            var result = new List<string>();

            var serviceAccounts = await _repository.GetListAsync();
            var accounts = await _accountRep.GetListAsync();
            foreach (var account in accounts)
            {
                if (account.AccountGroup?.MpPay?.IsSubAccount == true)
                {
                    if (serviceAccounts.Any(l => l.ParentMchId == account.AccountGroup.MpPay.ParentMchId))
                    {
                        var serviceAccount = serviceAccounts.First(l => l.ParentMchId == account.AccountGroup.MpPay.ParentMchId);
                        //account.AccountGroup.MpPay.ParentAppId = serviceAccount.ParentAppId;
                        //account.AccountGroup.MpPay.ParentPayKey = serviceAccount.ParentPayKey;
                        //account.AccountGroup.MpPay.CertificatePwd = serviceAccount.CertificatePwd;
                        //account.AccountGroup.MpPay.PayKey = serviceAccount.ParentPayKey;
                        if (account.AccountGroup.MpPay.Certificate != serviceAccount.Certificate)
                        {
                            account.AccountGroup.MpPay.Certificate = serviceAccount.Certificate;
                            result.Add(account.ID + "MpPay");
                        }

                    }
                }

                if (account.AccountGroup?.WxMinPayAccount?.IsSubAccount == true)
                {
                    if (serviceAccounts.Any(l => l.ParentMchId == account.AccountGroup.WxMinPayAccount.ParentMchId))
                    {
                        var serviceAccount = serviceAccounts.First(l => l.ParentMchId == account.AccountGroup.WxMinPayAccount.ParentMchId);
                        //account.AccountGroup.WxMinPayAccount.ParentAppId = serviceAccount.ParentAppId;
                        //account.AccountGroup.WxMinPayAccount.ParentPayKey = serviceAccount.ParentPayKey;
                        //account.AccountGroup.WxMinPayAccount.CertificatePwd = serviceAccount.CertificatePwd;
                        //account.AccountGroup.WxMinPayAccount.PayKey = serviceAccount.ParentPayKey;
                        if (account.AccountGroup.WxMinPayAccount.Certificate != serviceAccount.Certificate)
                        {
                            account.AccountGroup.WxMinPayAccount.Certificate = serviceAccount.Certificate;
                            result.Add(account.ID + "WxMinPayAccount");
                        }
                    }
                }

                if (account.AccountGroup?.WxMinPayAccounts?.Count() > 0)
                {
                    foreach (var miniAccount in account.AccountGroup?.WxMinPayAccounts)
                    {
                        if (serviceAccounts.Any(l => l.ParentMchId == miniAccount.ParentMchId))
                        {
                            var serviceAccount = serviceAccounts.First(l => l.ParentMchId == miniAccount.ParentMchId);
                            //miniAccount.ParentAppId = serviceAccount.ParentAppId;
                            //miniAccount.ParentPayKey = serviceAccount.ParentPayKey;
                            //miniAccount.CertificatePwd = serviceAccount.CertificatePwd;
                            //miniAccount.PayKey = serviceAccount.ParentPayKey;
                            if (miniAccount.Certificate != serviceAccount.Certificate)
                            {
                                miniAccount.Certificate = serviceAccount.Certificate;
                                result.Add(account.ID + "WxMinPayAccounts");
                            }
                        }
                    }
                }
                await _accountRep.UpdateOneAsync(x => x.ID == account.ID, account);
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<String>> UpdateAllServiceAccountInVersion()
        {
            var result = new List<string>();
            var serviceAccounts = await _repository.GetListAsync();
            var accountVersions = await _accountVersionRep.GetListAsync();

            foreach (var account in accountVersions)
            {
                bool flag = false;
                if (account.AccountGroup?.MpPay?.IsSubAccount == true)
                {
                    if (serviceAccounts.Any(l => l.ParentMchId == account.AccountGroup.MpPay.ParentMchId))
                    {
                        var serviceAccount = serviceAccounts.First(l => l.ParentMchId == account.AccountGroup.MpPay.ParentMchId);
                        //account.AccountGroup.MpPay.ParentAppId = serviceAccount.ParentAppId;
                        //account.AccountGroup.MpPay.ParentPayKey = serviceAccount.ParentPayKey;
                        //account.AccountGroup.MpPay.CertificatePwd = serviceAccount.CertificatePwd;
                        //account.AccountGroup.MpPay.PayKey = serviceAccount.ParentPayKey;
                        if (account.AccountGroup.MpPay.Certificate != serviceAccount.Certificate)
                        {
                            account.AccountGroup.MpPay.Certificate = serviceAccount.Certificate;
                            result.Add(account.ID + "MpPay");
                            flag = true;
                        }

                    }
                }

                if (account.AccountGroup?.WxMinPayAccount?.IsSubAccount == true)
                {
                    if (serviceAccounts.Any(l => l.ParentMchId == account.AccountGroup.WxMinPayAccount.ParentMchId))
                    {
                        var serviceAccount = serviceAccounts.First(l => l.ParentMchId == account.AccountGroup.WxMinPayAccount.ParentMchId);
                        //account.AccountGroup.WxMinPayAccount.ParentAppId = serviceAccount.ParentAppId;
                        //account.AccountGroup.WxMinPayAccount.ParentPayKey = serviceAccount.ParentPayKey;
                        //account.AccountGroup.WxMinPayAccount.CertificatePwd = serviceAccount.CertificatePwd;
                        //account.AccountGroup.WxMinPayAccount.PayKey = serviceAccount.ParentPayKey;
                        if (account.AccountGroup.WxMinPayAccount.Certificate != serviceAccount.Certificate)
                        {
                            account.AccountGroup.WxMinPayAccount.Certificate = serviceAccount.Certificate;
                            result.Add(account.ID + "WxMinPayAccount");
                            flag = true;
                        }
                    }
                }

                if (account.AccountGroup?.WxMinPayAccounts?.Count() > 0)
                {
                    foreach (var miniAccount in account.AccountGroup?.WxMinPayAccounts)
                    {
                        if (serviceAccounts.Any(l => l.ParentMchId == miniAccount.ParentMchId))
                        {
                            var serviceAccount = serviceAccounts.First(l => l.ParentMchId == miniAccount.ParentMchId);
                            //miniAccount.ParentAppId = serviceAccount.ParentAppId;
                            //miniAccount.ParentPayKey = serviceAccount.ParentPayKey;
                            //miniAccount.CertificatePwd = serviceAccount.CertificatePwd;
                            //miniAccount.PayKey = serviceAccount.ParentPayKey;
                            if (miniAccount.Certificate != serviceAccount.Certificate)
                            {
                                miniAccount.Certificate = serviceAccount.Certificate;
                                result.Add(account.ID + "WxMinPayAccounts");
                                flag = true;
                            }
                        }
                    }
                }
                if (flag)
                {
                    await _accountVersionRep.UpdateOneAsync(x => x.ID == account.ID, account);
                }
            }
            return result;

        }
    }
}
