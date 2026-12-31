using Mc.Custom.Entity;
using Mc.Custom.MP.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 定制模块
    /// </summary>
    public class CustomModuleBusiness
    {
        private static CustomModuleRepository customModuleRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CustomModuleRepository>(); }
        }

        private static MallCustomModuleRepository mallCustomModuleRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallCustomModuleRepository>(); }
        }


        public static async Task<CustomModule> GetModuleById(long id)
        {
            return await customModuleRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(CustomModule model)
        {
            await customModuleRepository.UpdateOneAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(CustomModule model)
        {
            await customModuleRepository.InsertAsync(model);
        }

        public static async Task<List<CustomModule>> GetModuleList()
        {
            var filter = CustomModuleRepository.Filter.Where(e => !e.IsDel && e.Status == Status.Normal);
            return await customModuleRepository.GetListAsync(filter, sort: CustomModuleRepository.Sort.Descending(e => e.Order));
        }

        public static async Task<Tuple<long, List<CustomModule>>> GetMopduleList(string keyword, string description, int pageIndex, int pageSize)
        {
            List<FilterDefinition<CustomModule>> filters = new List<FilterDefinition<CustomModule>>();
            filters.Add(CustomModuleRepository.Filter.Where(e => !e.IsDel));
            if (!string.IsNullOrEmpty(keyword))
            {
                filters.Add(CustomModuleRepository.Filter.Where(x => x.Name.Contains(keyword)));
            }
            if (!string.IsNullOrEmpty(description))
            {
                filters.Add(CustomModuleRepository.Filter.Where(x => x.Description.Contains(description.ToUpperInvariant())));
            }
            var filter = CustomModuleRepository.Filter.And(filters);
            var count = await customModuleRepository.CountAsync(filter);
            var list = await customModuleRepository.GetListAsync(filter, sort: CustomModuleRepository.Sort.Descending(u => u.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CustomModule>>(count, list);
        }


        public static async Task<bool> UpdateModuleStatus(CustomModule module)
        {
            var filter = CustomModuleRepository.Filter.Where(e => e.ID == module.ID);
            var updator = Builders<CustomModule>.Update.Set(e => e.Status, module.Status)
                  .Set(e => e.IsDel, module.IsDel).Set(e => e.UpdateTime, module.UpdateTime)
                .Set(e => e.UpdatorID, module.UpdatorID).Set(e => e.Updator, module.Updator);
            return await customModuleRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }

        public static async Task<List<MallCustomModule>> GetMallModuleList()
        {
            return await mallCustomModuleRepository.GetListAsync(x=>x.MallModuleList!=null&&x.MallModuleList.Count>0);
        }

        public static async Task<Tuple<long, List<MallCustomModule>>> GetMallModuleList(long MallID, string Name, int pageIndex = 1, int pageSize = 10)
        {
            var sort = MallCustomModuleRepository.Sort.Descending(e => e.UpdateTime);
            List<FilterDefinition<MallCustomModule>> filters = new List<FilterDefinition<MallCustomModule>>();
            filters.Add(MallCustomModuleRepository.Filter.Where(e => e.MallModuleList != null && e.MallModuleList.Count > 0));
            if (MallID > 0)
            {
                filters.Add(MallCustomModuleRepository.Filter.Where(e => e.MallID == MallID));
            }
            if (!string.IsNullOrEmpty(Name))
            {
                filters.Add(MallCustomModuleRepository.Filter.Where(e => e.MallModuleList.Any(x=>x.Name.Contains(Name))));
            }
            var filter = MallCustomModuleRepository.Filter.And(filters);
            var list = await mallCustomModuleRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await mallCustomModuleRepository.CountAsync(filter);
            return new Tuple<long, List<MallCustomModule>>(count, list);
        }

        public static async Task<MallCustomModule> GetMallModuleByMallID(long mallID)
        {
            return await mallCustomModuleRepository.GetAsync(e => e.MallID == mallID);
        }

        public static async Task<List<CustomModule>> GetModulesByIds(long[] mids)
        {
            return await customModuleRepository.GetListAsync(e => mids.Contains(e.ID));
        }

        public static async Task UpdateMallModule(MallCustomModule mallModule)
        {
            await mallCustomModuleRepository.UpdateOneAsync(mallModule.ID, mallModule);
        }

        public static async Task InsertMallModule(MallCustomModule mallModule)
        {
            await mallCustomModuleRepository.InsertAsync(mallModule);
        }
    }
}
