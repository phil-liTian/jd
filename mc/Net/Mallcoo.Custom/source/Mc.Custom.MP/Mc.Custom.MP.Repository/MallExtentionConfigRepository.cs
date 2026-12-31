using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.Entity.MallExtentionConfig;
using Mc.Mall.Enum;

namespace Mc.Custom.MP.Repository
{
    /// <summary>
    /// 商场扩展信息配置仓储
    /// </summary>
    public class MallExtentionConfigRepository : ConfigBaseRepository_Mongo<MallExtentionConfig, string>
    {
        #region 构造函数
        ///// <summary>
        ///// 构造函数 使用标准版 Config库
        ///// </summary>
        //public MallExtentionConfigRepository() : base("Config")
        //{

        //}
        #endregion

        /// <summary>
        /// 获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MallExtentionConfig>, long>> GetList(long? mallID, string keyWorld, int pageSize, int pageIndex)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal);
            if (mallID.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(x => x.MallID == mallID));
            }
            if (!string.IsNullOrEmpty(keyWorld))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Description.Contains(keyWorld) || x.ConfigKey.Contains(keyWorld) || x.ConfigValue.Contains(keyWorld)));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<MallExtentionConfig>, long>(list, count);
        }

        /// <summary>
        /// 根据商场获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallExtentionConfig>> GetListByMallID(long mallID)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.MallID == mallID);
            var sort = Sort.Descending(x => x.CreateTime);
            return await base.GetListAsync(filter, null, sort);
        }

        /// <summary>
        /// 根据MallID和Key获取扩展信息配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByKey(long mallId, string key)
        {
            return await base.GetAsync(Filter.Where(o => o.MallID == mallId && o.ConfigKey == key));
        }

        /// <summary>
        /// 根据ID获取扩展信息配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByID(string id)
        {
            return await base.GetAsync(id);
        }

        /// <summary>
        /// 删除配置信息
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task RmoveConfig(MallExtentionConfig model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<MallExtentionConfig>.Update.Set(x => x.Status, Status.Deleted)
                .Set(x => x.Updator, model.Updator).Set(x => x.UpdatorID, model.UpdatorID).Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 删除配置信息
        /// </summary>
        /// <param name="key"></param>
        /// <param name="mallID"></param>
        /// <param name="updatorId"></param>
        /// <param name="updatorName"></param>
        /// <returns></returns>
        public async Task RmoveConfig(string key, long mallID, long updatorId, string updatorName)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ConfigKey == key);
            var update = Builders<MallExtentionConfig>.Update.Set(x => x.Status, Status.Deleted)
                .Set(x => x.Updator, updatorName).Set(x => x.UpdatorID, updatorId).Set(x => x.UpdateTime, DateTime.Now);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateConfig(MallExtentionConfig model, bool isUpdateDescription = true, bool isUpdateValueType = false)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            if (string.IsNullOrEmpty(model.ID))
            {
                filter = Filter.Where(x => x.MallID == model.MallID && x.ConfigKey == model.ConfigKey);
            }
            var update = Builders<MallExtentionConfig>.Update
                .Set(x => x.ConfigKey, model.ConfigKey)
                .Set(x => x.Status, model.Status)
                .Set(x => x.ConfigValue, model.ConfigValue)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            if (isUpdateDescription == true)
            {
                update = update.Set(x => x.Description, model.Description);
            }
            if (isUpdateValueType == true)
            {
                update = update.Set(x => x.ValueType, model.ValueType);
            }
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RemoveConfigList(long mallID, long updatorId, string updatorName, List<string> ids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && !ids.Contains(x.ID));
            var update = Builders<MallExtentionConfig>.Update.Set(x => x.Status, Status.Deleted)
                .Set(x => x.UpdatorID, updatorId).Set(x => x.Updator, updatorName).Set(x => x.UpdateTime, DateTime.Now);
            await base.UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 校验key是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public async Task<bool> IsExistConfigKey(long mallID, List<string> keys)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && keys.Contains(x.ConfigKey));
            return await base.ExistsAsync(filter);
        }

        /// <summary>
        /// 根据商场及配置KEY获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<MallExtentionConfig> GetConfigByMallIDAndKey(long mallID, string key)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key.Trim() && x.MallID == mallID);
            return await base.GetAsync(filter);
        }

        public async Task<List<MallExtentionConfig>> GetListByMallIDAndKey(long mallID, List<string> keys)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.Status == Status.Normal && keys.Contains(x.ConfigKey));
            var sort = Sort.Descending(x => x.CreateTime);
            return await base.GetListAsync(filter, null, sort);
        }

        public async Task InserExtentionConfigtList(List<MallExtentionConfig> extentionConfigs)
        {
            var list = new List<MallExtentionConfig>();
            foreach (var item in extentionConfigs)
            {
                var ext = await GetConfigByMallIDAndKey(item.MallID, item.ConfigKey);
                if (ext == null)
                {
                    list.Add(item);
                }
            }
            if (list.Any())
            {
                await base.InsertBatchAsync(list);
            }
        }

        /// <summary>
        /// 根据key获取扩展信息配置列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<MallExtentionConfig>> GetListByKey(string key, List<string> excludeIDs = null)
        {
            var filter = Filter.Where(x => x.Status == Status.Normal && x.ConfigKey == key);
            if (excludeIDs != null && excludeIDs.Count > 0)
            {
                filter = Filter.And(filter, Filter.Where(e => !excludeIDs.Contains(e.ID)));
            }
            var sort = Sort.Descending(x => x.CreateTime);
            return await base.GetListAsync(filter, null, sort);
        }
        /// <summary>
        /// 批量删除
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RemoveConfigListbyKey(string key, long updatorId, string updatorName, List<long> mallids)
        {
            var filter = Filter.Where(x => x.ConfigKey == key && x.Status == Status.Normal && !mallids.Contains(x.MallID));
            var update = Builders<MallExtentionConfig>.Update.Set(x => x.Status, Status.Deleted)
                .Set(x => x.UpdatorID, updatorId).Set(x => x.Updator, updatorName).Set(x => x.UpdateTime, DateTime.Now);
            await base.UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 校验key是否已存在
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keys"></param>
        /// <returns></returns>
        public async Task<bool> IsExistConfigKeyBykey(string key, List<long> mallids)
        {
            var filter = Filter.Where(x => x.ConfigKey == key && x.Status == Status.Normal && mallids.Contains(x.MallID));
            return await base.ExistsAsync(filter);
        }
    }
}
