using Mc.Tuan.BaseRepository;
using Mc.Tuan.Entity;
using Mc.Tuan.Repository.Abstract;
using Mc.Tuan.Util;

namespace Mc.Tuan.Repository
{
    [DependencyIoc(typeof(IGlobalConfigRepository))]
    public class GlobalConfigRepository : BaseRepository_Mongo<GlobalConfig, long>, IGlobalConfigRepository
    {
        /// <summary>
        /// 同步获取全局配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public GlobalConfig GetGlobalConfigSync(long mallID)
        {
            return Get(x => x.MallID == mallID);
        }

        public async Task<GlobalConfig> GetGlobalConfig(long mallID)
        {
            return await GetAsync(x => x.MallID == mallID);
        }

        /// <summary>
        /// 获取全局配置列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<GlobalConfig>> GetGlobalConfigs(List<long> mallIds)
        {
            var filter = Filter.In(nameof(GlobalConfig.MallID), mallIds);
            return await this.GetListAsync(filter);
        }





    }
}
