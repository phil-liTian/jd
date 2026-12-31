using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.BI;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ReceiveFullGiftService.Repository
{
    public class BIRequestConfigRepository : CustomBaseRepository_Mongo<BIRequestConfig, long>
    {
        /// <summary>
        /// 获取配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<BIRequestConfig>, long>> GetList(long? mallID, string keyWorld, int pageSize, int pageIndex)
        {
            var filter = Filter.Empty;
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrEmpty(keyWorld))
            {
                filter = Filter.And(filter, Filter.Where(x => x.APIKey.Contains(keyWorld)));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<BIRequestConfig>, long>(list, count);
        }

        /// <summary>
        /// 根据商场获取配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<BIRequestConfig>> GetListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var sort = Sort.Ascending(x => x.ID);
            return await base.GetListAsync(filter, null, sort);
        }
        public async Task<List<BIRequestConfig>> GetListByMallID(long mallID, string startWith)
        {
            var filter = Filter.Where(x => x.MallID == mallID);
            var sort = Sort.Ascending(x => x.ID);
            var list = await base.GetListAsync(filter, null, sort);
            if (list != null && list.Count > 0)
            {
                return list.Where(o => o.APIKey.StartsWith(startWith)).ToList();
            }
            return list;
        }

        public async Task<BIRequestConfig> GetConfigByApiKey(long mallId, string apiKey)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && o.APIKey == apiKey));
        }

        /// <summary>
        /// 根据ID获取配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<BIRequestConfig> GetConfigByID(string id)
        {
            return await base.GetAsync(id);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateConfig(BIRequestConfig model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<BIRequestConfig>.Update
                .Set(x => x.Action, model.Action)
                .Set(x => x.APIType, model.APIType)
                .Set(x => x.APIID, model.APIID)
                .Set(x => x.APIKey, model.APIKey)
                .Set(x => x.ProjectId, model.ProjectId)
                .Set(x => x.SelectGroups, model.SelectGroups)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 校验key是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public async Task<bool> IsExistConfigAction(long mallID, List<string> apiKeys)
        {
            var filter = Filter.Where(x => x.MallID == mallID && apiKeys.Contains(x.APIKey));
            return await base.ExistsAsync(filter);
        }

        /// <summary>
        /// 根据商场及配置KEY获取配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<BIRequestConfig> GetConfigByMallIDAndAction(long mallID, string apiKey)
        {
            var filter = Filter.Where(x => x.APIKey == apiKey.Trim() && x.MallID == mallID);
            return await base.GetAsync(filter);
        }
    }
}
