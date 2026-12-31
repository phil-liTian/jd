using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.Custom.ClientApp.Repository
{
    public class MallExtentionConfigRepo
    {
        private static CustomBaseRepository_Mongo<MallExtentionConfig, string> mallExtentionConfigdRepository;
        public MallExtentionConfigRepo(CustomBaseRepository_Mongo<MallExtentionConfig, string> _mallExtentionConfigdRepository)
        {
            mallExtentionConfigdRepository = _mallExtentionConfigdRepository;
        }

        public CustomBaseRepository_Mongo<MallExtentionConfig, string> Repository()
        {
            return mallExtentionConfigdRepository;
        }

        /// <summary>
        /// 根据商场获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallExtentionConfig>> GetListByMallID(long mallID)
        {
            var filter = Builders<MallExtentionConfig>.Filter.Where(x => x.Status == Status.Normal && x.MallID == mallID);
            var sort = Builders<MallExtentionConfig>.Sort.Descending(x => x.CreateTime);
            return await mallExtentionConfigdRepository.GetListAsync(filter, null, sort);
        }

        /// <summary>
        /// 根据商场及配置KEY获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByMallIDAndKey(long mallID, string key)
        {
            var filter = Builders<MallExtentionConfig>.Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key.Trim() && x.MallID == mallID);
            return await mallExtentionConfigdRepository.GetAsync(filter);
        }

        /// <summary>
        /// 根据KEY获取扩展信息配置列表
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByKey(string key)
        {
            var filter = Builders<MallExtentionConfig>.Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key.Trim());
            return await mallExtentionConfigdRepository.GetAsync(filter);
        }

        public async Task<List<MallExtentionConfig>> GetConfigListByKey(string configKey)
        {
            var filter = Builders<MallExtentionConfig>.Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == configKey.Trim());
            return await mallExtentionConfigdRepository.GetListAsync(filter);
        }

    }
}
