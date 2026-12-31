using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.PayAccountConfig
{
    [DependencyIoc(typeof(PayAccountVersionService))]
    public class PayAccountVersionService
    {
        static PayAccountVersionRepository _repository = GlobalAppContext.ServiceProvider.GetRequiredService<PayAccountVersionRepository>();
        static PayAccountVersionService _instance;
        public static PayAccountVersionService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(PayAccountVersionService))
                        _instance = new PayAccountVersionService();
                }
                return _instance;
            }
        }

        public async Task<PayAccountVersion> GetById(string id)
        {
            return await _repository.GetAsync(id);
        }
    }
}
