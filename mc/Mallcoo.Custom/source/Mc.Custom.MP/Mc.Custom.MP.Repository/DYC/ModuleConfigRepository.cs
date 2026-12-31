using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.DYC;
using Mc.Custom.Enum.DYC;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.DYC
{
    public class ModuleConfigRepository : CustomBaseRepository_Mongo<ModuleConfig, long>
    {
        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task UpdateModuleConfig(ModuleConfig model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<ModuleConfig>.Update
                .Set(x => x.TitleDesc, model.TitleDesc)
                .Set(x => x.MoreUrl, model.MoreUrl)
                .Set(x=>x.DisplayMode,model.DisplayMode)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task InsertModuleConfig(ModuleConfig model)
        {
            await base.InsertAsync(model);
        }

        public async Task<ModuleConfig> GetModuleConfigByID(long ID)
        {
            var filter = Filter.Where(x => x.ID == ID);
            return await base.GetAsync(filter);
        }
        public async Task<Tuple<List<ModuleConfig>, long>> GetModuleConfigList(long mallID, int pageIndex, int pageSize)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status != Status.Delete);
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<ModuleConfig>, long>(list, count);
        }
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task updateStatus(ModuleConfig model)
        {
            var filter = Filter.Where(x => x.ID == model.ID);
            var update = Builders<ModuleConfig>.Update
                .Set(x => x.Status, model.Status)
                .Set(x => x.Updator, model.Updator)
                .Set(x => x.UpdatorID, model.UpdatorID)
                .Set(x => x.UpdateTime, model.UpdateTime);
            await base.UpdateOneAsync(filter, update);
        }
        /// <summary>
        /// 获取所有的模式传入ID的时候则不包含该ID的参数
        /// </summary>
        /// <returns></returns>
        public async Task<List<DisplayMode>> GetDisplayModeList(long mallID, long ID)
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.Status != Status.Delete);
            if (ID>0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID!= ID));
            }
            var list = await base.GetListAsync(filter);
            return list.Select(x => x.DisplayMode).ToList();
        }
        /// <summary>
        /// 根据模式获取数据
        /// </summary>
        /// <returns></returns>
        public async Task<ModuleConfig> GetModuleConfigByDisplayMode(DisplayMode mode,long mallID)
        {
            var filter = Filter.Where(x => x.DisplayMode == mode&& x.MallID== mallID&&x.Status== Status.Normal);
            return await base.GetAsync(filter);
        }
        /// <summary>
        /// 查询已经加了多个模板了
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>

        public async Task<long> GetModuleConfigCount(long mallID) {
            return await base.CountAsync(Filter.Where(x=>x.MallID == mallID && x.Status == Status.Normal));
        }
    }
}
