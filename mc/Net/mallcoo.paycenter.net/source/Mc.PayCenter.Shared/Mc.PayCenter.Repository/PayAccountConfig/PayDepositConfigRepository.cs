using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(PayDepositConfigRepository))]
    public class PayDepositConfigRepository : BaseRepositoryAsync<PayDepositConfig, long>
    {

        /// <summary>
        /// 获取商场保证金配置
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<PayDepositConfig>> GetMallPayDepositConfigs()
        {
            return await GetListAsync(null);
        }

    }
}
