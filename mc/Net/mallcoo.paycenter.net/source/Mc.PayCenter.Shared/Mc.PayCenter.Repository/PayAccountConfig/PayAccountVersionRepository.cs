using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.PayAccountConfig
{
    [DependencyIoc(typeof(PayAccountVersionRepository))]
    public class PayAccountVersionRepository : BaseRepositoryAsync<PayAccountVersion, String>
    {
        public System.Threading.Tasks.Task RemoveByAccountId(string accountId)
        {
            return DeleteManyAsync(a => a.ID.Contains($"{accountId}_"));
        }

        /// <summary>
        /// 根据mallId和AppId获取账号列表
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<Entity.PayAccountConfig.PayAccountVersion>> GetAccountListByMallIdAndAppId(long mallid,int appId)
        {
            var filter = Filter.Where(x =>  x.MallId == mallid && x.AppId==appId);
            return await this.GetListAsync(filter);
        }

    }
}
