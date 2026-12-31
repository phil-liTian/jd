using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
namespace Mallcoo.LiteApp.Service
{
    public class ConfigService
    {
        private ConfigRepository configRepo = GlobalAppContext.ServiceProvider.GetRequiredService<ConfigRepository>();

        /// <summary>
        /// 添加配置
        /// </summary>
        /// <param name="desc"></param>
        /// <param name="extjson"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Config> AddConfig(string desc, string extjson, string param)
        {
            var config = new Config()
            {
                Desc = desc,
                ExtJson = extjson,
                Params = param,
                Creator = "",
                Updator = "",
                State = State.Enable
            };

            await configRepo.InsertAsync(config);

            return config;
        }

        /// <summary>
        /// 修改配置
        /// </summary>
        /// <param name="desc"></param>
        /// <param name="extjson"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<Config> AddOrUpdateConfig(long id, string desc, string extjson, string param)
        {
            if (id == 0)
            {
                return await AddConfig(desc, extjson, param);
            }

            return await configRepo.FindOneAndUpdateAsync(x => x.ID == id, s => s.Set(x => x.Desc, desc)
            .Set(x => x.ExtJson, extjson)
            .Set(x => x.Params, param)
            .Set(x => x.Updator, "")
            .Set(x => x.LastUpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Config> GetConfig(long id)
        {
            return configRepo.GetAsync(id);
        }

        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="desc"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Config>, long>> GetConfigList(string desc, int pageIndex, int pageSize)
        {
            return await configRepo.GetPageList(desc, pageIndex, pageSize);
        }

        /// <summary>
        /// 删除配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Task<Config> DeleteConfig(long id, string userName, long userId)
        {
            return configRepo.FindOneAndUpdateAsync(x => x.ID == id, s => s.Set(x => x.State, State.Delete)
            .Set(x => x.IsDel, true)
            .Set(x => x.Updator, userName)
            .Set(x => x.LastUpdateTime, DateTime.Now));
        }

        
    }
}
