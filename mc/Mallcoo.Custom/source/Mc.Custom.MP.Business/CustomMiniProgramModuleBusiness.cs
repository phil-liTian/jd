using Mc.Custom.Entity.CustomMiniProgramModule;
using Mc.Custom.Enum.CustomMiniProgramModule;
using Mc.Custom.MP.Repository.MiniProgramModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class CustomMiniProgramModuleBusiness<T> : BaseBusiness
        where T : CustomMiniProgramModuleItemModel
    {
        private static CustomMiniProgramModuleSettingRepository<T> repo => MongoDB.Repository.RepositoryContainer.Resolve<CustomMiniProgramModuleSettingRepository<T>>();
        public static async Task<CustomMiniProgramModuleSetting<T>> GetAsync(long mallId, long id, string page, long itemId)
        {
            return await repo.GetAsync(mallId, id, page, itemId);
        }

        public static async Task<List<CustomMiniProgramModuleSetting<T>>> GetListAsync(long mallId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "")
        {
            return await repo.GetListAsync(mallId, name, page);
        }
        public static async Task<Tuple<List<CustomMiniProgramModuleSetting<T>>, long>> GetPageListAsync(long mallId = 0, CustomMiniProgramModuleNameEnum name = CustomMiniProgramModuleNameEnum.CustomMiniProgramModuleItemModel, string page = "", int pageIndex = 1, int pageSize = 10)
        {
            return await repo.GetPageListAsync(mallId, name, page, pageIndex, pageSize);
        }

        public static async Task Save(CustomMiniProgramModuleSetting<T> entity)
        {
            await repo.UpdateOneAsync(entity);
        }
        public static async Task SaveWithSet(CustomMiniProgramModuleSetting<T> entity, params System.Linq.Expressions.Expression<Func<T, object>>[] expressions)
        {
            await repo.UpdateOneAsync(entity, expressions);
        }

        public static async Task ChangeEnable(CustomMiniProgramModuleSetting<T> entity)
        {
            await repo.ChangeEnableState(entity);
        }
    }
}
