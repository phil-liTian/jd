using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 定时获取招行银行支付公钥
    /// </summary>
    [DisallowConcurrentExecution]
    public class CmbPayKeyGetJob : DistributeJob
    {
        IPayAccountConfigRepository _repository = null;

        IPayAccountVersionRepository _versionRepository = null;

        IPayAccountConfigExtRepository _configExtRepository = null;
        readonly Log _log;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;

        public CmbPayKeyGetJob()
        {

            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _versionRepository= ObjectFactory.GetInstance<IPayAccountVersionRepository>(_services);
            _configExtRepository= ObjectFactory.GetInstance<IPayAccountConfigExtRepository>(_services);
            _log = new Log(nameof(CmbPayKeyGetJob));
            services = _services;
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            _log.Info("招行定时获取公钥开启:"+DateTime.Now.ToString());
            var accounts = await _repository.GetCmbAccounts();
            try
            {
                foreach (var account in accounts)
                {

                    _log.Info("账号:" + account.ID + "定时获取公钥开始");
                    try
                    {
                        if (account.AccountGroup.CmbPayAccount == null)
                        {
                            continue;
                        }
                        //进行查询最新的公钥
                        CmbPayprovider provider = new CmbPayprovider(services);
                        string pubkey = await provider.GetNewPubKey(account.AccountGroup.CmbPayAccount);
                        CmbPayAccountExt accountExt = new CmbPayAccountExt
                        {
                            PublicKey = pubkey
                        };
                        var configExt = await _configExtRepository.GetAsync(account.ID);
                        if (configExt != null)
                        {
                            configExt.AccountExtGroup.CmbPayAccountExt = accountExt;
                        }
                        else
                        {
                            //支付账号扩展信息赋值
                            PayAccountExtGroup accountExtGroup = new PayAccountExtGroup();
                            accountExtGroup.CmbPayAccountExt = accountExt;
                            accountExtGroup.WxMpPayAccountExt = new WxMpPayAccountExt();
                            //更新PayAccountConfigExt公钥信息
                            configExt = new PayAccountConfigExt
                            {
                                ID = account.ID,
                                MallId = account.MallId,
                                CreateTime = DateTime.Now,
                                AccountExtGroup = accountExtGroup
                            };
                        }

                        configExt.UpdateTime = DateTime.Now;
                        await _configExtRepository.changeCmbNewPubKey(configExt);
                        _log.Info("账号:" + account.ID + "定时获取公钥成功结束");

                    }
                    catch (Exception ex)
                    {
                        _log.Info("账号{0},招行定时获取公钥异常:{1}", account.ID, ex.Message);
                        _log.Error("账号{0},招行定时获取公钥异常:{1}",account.ID, ex.Message);
                    }
                }
                _log.Info("招行定时获取公钥结束:" + DateTime.Now.ToString());
            }
            catch (Exception ex)
            {
                _log.Info("招行定时获取公钥异常:" + ex.Message);
                _log.Error("招行定时获取公钥异常:" + ex.Message );
            }

    
        }
    }
}
