using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.IService;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Service
{
    /// <summary>
    /// 获取应用账号信息（后续加缓存）
    /// </summary>
    [DependencyIoc(typeof(IAppAccountService))]
    public class AppAccountService:IAppAccountService
    {
        readonly IAppAccountRepository _repository;

        public AppAccountService(Microsoft.Extensions.DependencyInjection.IServiceCollection _services)
        {
            _repository = ObjectFactory.GetInstance<IAppAccountRepository>(_services);
        }

        public async Task<AppAccount> GetAccount(int id)
        {
            return await _repository.GetAsync(id);
        }

        public Task<string> GetIdPre(int id)
        {
            return  _repository.GetAccountIdPre(id);
        }
    }
}
