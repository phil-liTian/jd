using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.PaymentProvider;
using Mc.PayCenter.PaymentProvider.Providers;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.JobService.NewJob
{

    [DependencyIoc(typeof(PayAccountConfigExtUpdateJob))]
    public class PayAccountConfigExtUpdateJob : JobBase<PayAccountConfigExtTask>
    {
        readonly IPayAccountConfigExtTaskRepository  _ExtTaskRepository;
        readonly IMcPayProcess _process;
        readonly IPayAccountConfigExtRepository _configExtRepository = null;
        readonly  IPayAccountConfigRepository _repository = null;
        readonly Microsoft.Extensions.DependencyInjection.IServiceCollection services;
        public PayAccountConfigExtUpdateJob(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services, waitMills: 1000, timeOfLock: 50)
        {
            _ExtTaskRepository = ObjectFactory.GetInstance<IPayAccountConfigExtTaskRepository>(_services);
            _process = ObjectFactory.GetInstance<IMcPayProcess>(_services);
            _repository = ObjectFactory.GetInstance<IPayAccountConfigRepository>(_services);
            _configExtRepository = ObjectFactory.GetInstance<IPayAccountConfigExtRepository>(_services);
            services = _services;
        }
        protected override Task<PayAccountConfigExtTask> GetJobTask(int secons)
        {

            var result= _ExtTaskRepository.GetOneJob(secons);

            return result;
        }
        protected override Task UnLockTask(PayAccountConfigExtTask task)
        {
            task.Locked = false;
            return _ExtTaskRepository.InsertOrUpdateAsync(task, false);
        }
        protected override async Task<bool> RunTask(PayAccountConfigExtTask task, CancellationTokenSource token)
        {
            try
            {
                if (string.IsNullOrEmpty(task.AccountId))
                {
                    //返回true，表示该任务可以终结，会调用方法删除task
                    return true;
                }
                //获取支付账号信息
                var account = await _repository.GetAsync(task.AccountId.ToString());
                if (account==null || account.AccountGroup.CmbPayAccount==null)
                {
                    //返回true，表示该任务可以终结，会调用方法删除task
                    return true;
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
                return true;
            }
            catch (Exception ex)
            {
                await IncremTaskCount(task);
                _log.Error(ex.ToString());
                return false;
            }
        }
        protected override Task RemoveTask(PayAccountConfigExtTask task)
        {
            return _ExtTaskRepository.Remove(task.ID);
        }

        async Task IncremTaskCount(PayAccountConfigExtTask task)
        {
            task.Interval *= 2;
            task.NextExeTime = DateTime.Now.AddSeconds(task.Interval);
            try
            {
                await _ExtTaskRepository.InsertOrUpdateAsync(task);
            }
            catch (Exception ex)
            {
                _log.Error(ex);
            }
        }

    }
}
