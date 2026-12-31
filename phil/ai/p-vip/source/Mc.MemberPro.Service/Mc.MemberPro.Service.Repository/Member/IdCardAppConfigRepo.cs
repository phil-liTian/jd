using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Service.Repository
{
    public class IdCardAppConfigRepo : MemberProBaseRepositoryAsync_Mongo<IdCardAppConfig, long>
    {
        /// <summary>
        /// 获取指定商场的可用高级配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<IdCardAppConfig> GetConfigByMall(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == 1 && !x.Del);
            var projection = Projection.Include(x => x.IncomeVisible).Include(x => x.IsCheckIdCard).Include(x => x.DelayRenewInform);

            return await GetAsync(filter, projection);
        }
    }
}
