using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.BaseRepository.Mongo;
using Mc.AppStore.Code;
using Mc.AppStore.Entity;
using MongoDB.Driver;
using System.Diagnostics;

namespace Mc.AppStore.MP.Repository
{
    /// <summary>
    /// 插件操作
    /// </summary>
    public class PlugInRepository : AppStoreBaseRepository_Mongo<Plugin, long>
    {
        /// <summary>
        /// 根据ID查询实体
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Plugin> GetModelByID(long id)
        {
            var filter = Filter.Where(e=>e.ID == id);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 查询商场有效的插件
        /// </summary>
        /// <returns></returns>
        public async Task<List<Plugin>> GetPlugInList()
        {
            var filter = Filter.Where(e => e.Status == PlugInStatus.Normal);
            return await base.GetListAsync(filter, sort:Sort.Descending(e=>e.Rank).Descending(e => e.CreateTime));
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Add(Plugin model)
        {
          await  base.InsertAsync(model);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task Update(Plugin model)
        {
            await base.UpdateOneAsync(Filter.Where(e=>e.ID == model.ID),model);
        }

        /// <summary>
        /// 创建ID
        /// </summary>
        /// <returns></returns>
        public async Task<long> CreateIncIDAsync()
        {
            return await base.CreateIncIDAsync();
        }

        /// <summary>
        /// 查询插件列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<Plugin>>> GetPluginList(string twoPluginTypeID, string name, PlugInStatus? status, string pluginTypeID, string sortBy, string sortDir, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e => e.Status != PlugInStatus.Delete || e.Status != PlugInStatus.Freezed);
            if (status.HasValue)
            {
                filter = Filter.Where(e => e.Status == status);
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(name.Trim())));
            }
            if (!string.IsNullOrEmpty(pluginTypeID) && !string.IsNullOrEmpty(twoPluginTypeID))
            {
                filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID && e.SubPluginTypeID == twoPluginTypeID));
            }
            else if (!string.IsNullOrEmpty(pluginTypeID) && string.IsNullOrEmpty(twoPluginTypeID))
            {
                filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID));
            }


            var sort = Sort.Descending(e => e.Rank);
            if (!string.IsNullOrEmpty(sortBy) && !string.IsNullOrEmpty(sortDir))
            {
                sort = (sortDir == "desc" ? Sort.Descending(sortBy) : Sort.Ascending(sortBy));
            }
            var count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<Plugin>>(count, list);
        }

        /// <summary>
        /// 查询插件列表
        /// </summary>
        /// <param name="name"></param>
        /// <param name="status"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<Plugin>>> GetPluginList(string pluginName,string pluginTypeID,string subPluginTypeID, bool isHotPlugin, List<long> pluginIDS, int pageIndex = 1, int pageSize = 10)
        {
            var filter = Filter.Where(e => e.Status == PlugInStatus.Normal);

            if (!string.IsNullOrEmpty(pluginName)) {
                filter = Filter.And(filter, Filter.Where(e => e.Name.Contains(pluginName)));
            }

            if (isHotPlugin)
            {
                filter = Filter.And(filter, Filter.Where(e => pluginIDS.Contains(e.ID)));
            }
            else {
                if (!string.IsNullOrEmpty(pluginTypeID) && !string.IsNullOrEmpty(subPluginTypeID))
                {
                    filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID && e.SubPluginTypeID == subPluginTypeID));
                }
                else if (!string.IsNullOrEmpty(pluginTypeID) && string.IsNullOrEmpty(subPluginTypeID))
                {
                    filter = Filter.And(filter, Filter.Where(e => e.PluginTypeID == pluginTypeID));
                }
            }

            

            var sort = Sort.Descending(e => e.Rank);
            var count = await base.CountAsync(filter);
            var list = await base.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<Plugin>>(count,list);
        }

        /// <summary>
        /// 更新权重
        /// </summary>
        /// <param name="id"></param>
        /// <param name="rank"></param>
        /// <returns></returns>
        public async Task UpdatePlugInRank(long id, int rank)
        {
            await base.UpdateOneAsync(Filter.Where(e => e.ID == id), Builders<Plugin>.Update.Set(e => e.Rank, rank));
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdatePlugInStatus(long id, PlugInStatus status, string remark)
        {
            if(status == PlugInStatus.Delete)
            {
                await base.UpdateOneAsync(Filter.Where(e => e.ID == id), Builders<Plugin>.Update.Set(e => e.Status, status).Set(e => e.Remark, remark));
            }
            else
            {
                await base.UpdateOneAsync(Filter.Where(e => e.ID == id), Builders<Plugin>.Update.Set(e => e.Status, status));
            }
        }

        /// <summary>
        /// 基础信息编辑批量修改购买提示语
        /// </summary>
        /// <param name="buyDesc"></param>
        /// <returns></returns>
        public async Task UpdateAllBuyDesc(string buyDesc)
        {
            await base.UpdateManyAsync(Filter.Where(e => true), Builders<Plugin>.Update.Set(e => e.BuyDesc, buyDesc));
        }

        /// <summary>
        /// 查询类型是否被占用
        /// </summary>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public async Task<bool> IsUsedPluginType(string typeId)
        {
            var filter = Filter.Where(e=>e.PluginTypeID == typeId.Trim() && e.Status != PlugInStatus.Delete);
            return await base.ExistsAsync(filter);
        }

        public async Task<bool> IsUsedTwoPluginType(string typeId)
        {
            var filter = Filter.Where(e => e.SubPluginTypeID == typeId.Trim() && e.Status != PlugInStatus.Delete);
            return await base.ExistsAsync(filter);
        }

        

        /// <summary>
        /// 查询插件信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="serialNo"></param>
        /// <returns></returns>
        public async Task<Plugin> GetPluginInfo(long? id,string  serialNo)
        {
            var filter = Filter.Where(e => e.Status != PlugInStatus.Delete || e.Status != PlugInStatus.Freezed);
            if (id.HasValue)
            {
                filter = Filter.Where(e => e.ID == id);
            }
            if (!string.IsNullOrEmpty(serialNo))
            {
                filter = Filter.And(filter, Filter.Where(e => e.SerialNo == serialNo));
            }
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 查询插件名称
        /// </summary>
        /// <param name="pidList"></param>
        /// <returns></returns>
        public async Task<List<Plugin>> GetListByIDList(List<long> pidList)
        {
            var filter = Filter.In(x => x.ID, pidList);
            var projection = Projection.Include(x => x.Name);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
    }
}
