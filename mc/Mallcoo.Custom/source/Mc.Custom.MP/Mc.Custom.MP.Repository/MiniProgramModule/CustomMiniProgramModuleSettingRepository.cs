using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomMiniProgramModule;
using Mc.Custom.Enum.CustomMiniProgramModule;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.MiniProgramModule
{
    public class CustomMiniProgramModuleSettingRepository<T> : MLong_CustomRepostory<CustomMiniProgramModuleSetting<T>>
        where T : CustomMiniProgramModuleItemModel
    {
        public CustomMiniProgramModuleSettingRepository() : base("CustomMiniProgramModuleSetting")
        {

        }
        public async Task<CustomMiniProgramModuleSetting<T>> GetAsync(long mallId, long id, string page, long itemId, bool? isDel = null)
        {
            var filter = BuildFilter(mallId, id: id, page: page, isDel: isDel);
            return await GetAsync(filter);
        }

        private FilterDefinition<CustomMiniProgramModuleSetting<T>> BuildFilter(long? mallId = null, long? id = null, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, long? itemId = null, string page = "", bool? isDel = null, bool? isEnable = null)
        {
            if (isDel.HasValue == false)
            {
                isDel = false;
            }
            var filter = Filter.Where(o => o.IsDel == isDel.Value);
            //如果指定类型，则取出对应类型的数据
            if (name != CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel)
            {
                filter = Filter.And(filter, Filter.Where(o => o.Name == name));
            }
            if (mallId.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.MallID == mallId.Value));
            }
            if (id.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ID == id.Value));
            }
            if (!string.IsNullOrEmpty(page))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Page == page));
            }
            if (itemId.HasValue)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ItemID == itemId.Value));
            }
            if (isEnable.HasValue)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsEnable, isEnable.Value));
            }
            return filter;
        }

        public async Task<List<CustomMiniProgramModuleSetting<T>>> GetListAsync(long mallId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "", bool? isDel = null)
        {
            var filter = BuildFilter(mallId, name: name, page: page, isDel: isDel);
            return await GetListAsync(filter);
        }

        public async Task<Tuple<List<CustomMiniProgramModuleSetting<T>>, long>> GetPageListAsync(long mallId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "", int pageIndex = 1, int pageSize = 10, bool? isDel = null)
        {
            if (pageIndex < 1)
            {
                pageIndex = 1;
            }
            pageIndex--;
            var filter = BuildFilter(mallId, name: name, page: page, isDel: isDel);
            var list = await base.GetListAsync(filter, sort: Sort.Ascending(o => o.ID), skip: pageIndex * pageSize, limit: pageSize);
            long count = await base.CountAsync(filter);
            return new Tuple<List<CustomMiniProgramModuleSetting<T>>, long>(list, count);
        }
        public async Task UpdateOneAsync(CustomMiniProgramModuleSetting<T> entity)
        {
            entity.UpdateTime = DateTime.Now;
            var filter = BuildFilter(entity.MallID, id: entity.ID, name: entity.Name, page: entity.Page);
            var oldEntity = await GetAsync(filter);
            if (oldEntity == null)
            {
                entity.CreateTime = entity.UpdateTime;
                entity.CreatorID = entity.UpdatorID;
                entity.Creator = entity.Updator;
                await InsertAsync(entity);
            }
            else
            {
                var updater = Update.Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.ItemID, entity.ItemID)
                    //.Set(o => o.IsEnable, entity.IsEnable)
                    .Set(o => o.ModuleData, entity.ModuleData);
                await UpdateOneAsync(filter, updater);
            }
        }

        public async Task UpdateOneAsync(CustomMiniProgramModuleSetting<T> entity, params System.Linq.Expressions.Expression<Func<T, object>>[] expressions)
        {
            entity.UpdateTime = DateTime.Now;
            var filter = BuildFilter(entity.MallID, id: entity.ID, name: entity.Name, page: entity.Page);
            var oldEntity = await GetAsync(filter);
            if (oldEntity == null)
            {
                entity.CreateTime = entity.UpdateTime;
                entity.CreatorID = entity.UpdatorID;
                entity.Creator = entity.Updator;
                await InsertAsync(entity);
            }
            else
            {
                foreach (var item in expressions)
                {
                    var propertyInfo = (item.Body as MemberExpression).Member as PropertyInfo;
                    var _newValue = propertyInfo.GetMethod.Invoke(entity.ModuleData, null);
                    propertyInfo.SetMethod.Invoke(oldEntity.ModuleData, new[] { _newValue });
                }
                var updater = Update.Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.ItemID, entity.ItemID)
                    //.Set(o => o.IsEnable, entity.IsEnable)
                    .Set(o => o.ModuleData, oldEntity.ModuleData);
                await UpdateOneAsync(filter, updater);
            }
        }

        public async Task ChangeEnableState(CustomMiniProgramModuleSetting<T> entity)
        {
            entity.UpdateTime = DateTime.Now;
            var filter = BuildFilter(mallId: entity.MallID, id: entity.ID);
            var updater = Update.Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    .Set(o => o.IsEnable, entity.IsEnable);
            await UpdateOneAsync(filter, updater);
        }
    }
}
