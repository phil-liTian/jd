using Mc.PayCenter.Entity.TaskModel;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.PayAccountConfig
{

    [DependencyIoc(typeof(PayAccountConfigExtTaskService))]
    public class PayAccountConfigExtTaskService
    {
        static readonly PayAccountConfigExtTaskRepository _repository =
            GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountConfigExtTaskRepository>();


        static readonly WxServicePlatformCertRenewTaskRepository _wxServicePlatformCertRenewTaskRep=
            GlobalAppContext.ServiceProvider.GetRequiredService<WxServicePlatformCertRenewTaskRepository>();


        //PayAccountService _service = PayAccountService.Instance;

        //static PayAccountConfigExtTaskService _instance;
        //public static PayAccountConfigExtTaskService Instance
        //{
        //    get
        //    {
        //        if (_instance == null)
        //        {
        //            lock (typeof(PayAccountConfigExtTaskService))
        //                _instance = new PayAccountConfigExtTaskService();
        //        }
        //        return _instance;
        //    }
        //}
        /// <summary>
        /// 插入Task
        /// </summary>
        /// <param name="extTask"></param>
        /// <returns></returns>
        public async Task InsertTask(PayAccountConfigExtTask extTask)
        {
            await _repository.InsertAsync(extTask);
        }


        /// <summary>
        /// 插入Task
        /// </summary>
        /// <param name="extTask"></param>
        /// <returns></returns>
        public async Task InsertWxServicePlatformCertRenewTask(WxServicePlatformCertRenewTask task)
        {
            await _wxServicePlatformCertRenewTaskRep.InsertAsync(task);
        }

    }
}
