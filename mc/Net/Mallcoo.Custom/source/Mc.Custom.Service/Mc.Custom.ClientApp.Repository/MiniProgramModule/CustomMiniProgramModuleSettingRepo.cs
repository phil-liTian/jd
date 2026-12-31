using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.CustomMiniProgramModule;
using Mc.Custom.Enum.CustomMiniProgramModule;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.MiniProgramModule
{
    public class CustomMiniProgramModuleSettingRepo<T> : CustomBaseRepository_Mongo<CustomMiniProgramModuleSetting<T>, long>
    //where T : CustomMiniProgramModuleItemModel
    {
        public CustomMiniProgramModuleSettingRepo() : base(collectionName: "CustomMiniProgramModuleSetting")
        {

        }

        public async Task<CustomMiniProgramModuleSetting<T>> GetAsync(long mallId, long itemId, CustomMiniProgramModuleNameEnum name, string page, bool isEnable = true)
        {
            var filter = BuildFilter(mallId, itemId: itemId, name: name, page: page, isEnable: isEnable);
            return await GetAsync(filter);
        }

        private FilterDefinition<CustomMiniProgramModuleSetting<T>> BuildFilter(long mallId = 0, long itemId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "", bool isDel = false, bool isEnable = true)
        {
            var filter = Filter.Where(o => o.IsDel == isDel && o.IsEnable == isEnable);
            //如果指定类型，则取出对应类型的数据
            if (name != CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel)
            {
                filter = Filter.And(filter, Filter.Where(o => o.Name == name));
            }
            if (mallId != 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.MallID == mallId));
            }
            if (itemId != 0)
            {
                filter = Filter.And(filter, Filter.Where(o => o.ItemID == itemId));
            }
            if (!string.IsNullOrEmpty(page))
            {
                filter = Filter.And(filter, Filter.Where(o => o.Page == page));
            }
            return filter;
        }
    }
}
