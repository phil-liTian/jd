using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.App;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IAppAccountRepository))]
    public class AppAccountRepository : PayCenterBaseRepository<AppAccount, int>, IAppAccountRepository
    {
        public new async Task<AppAccount> GetAsync(int id)
        {
            var filter = Filter.Eq(nameof(AppAccount.ID), id);
            return await base.GetAsync(filter);
        }

        public async Task<List<AppAccount>> GetAll()
        {
            var projection = Projection.Include(nameof(AppAccount.ID)).Include(nameof(AppAccount.Name));
            return await GetListAsync(null, projection);
        }

        public async Task<string> GetAppAccountName(int id)
        {
            var appAccount = await GetAsync(id);
            return appAccount?.Name;
        }

        /// <summary>
        /// 应用抬头
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<string> GetAccountIdPre(int id)
        {
            var filter = Filter.Eq(nameof(AppAccount.ID), id);
            var projection = Projection.Include(nameof(AppAccount.IdPre));
            var appAccount = await GetAsync(filter, projection);
            return appAccount?.IdPre ?? "";
        }

        /// <summary>
        /// 根据应用名称获取应用信息
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<AppAccount> GetAppAccountByNameAsync(string name)
        {
            var filter = Filter.Eq(nameof(AppAccount.Name), name);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 根据Id获取应用信息
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public async Task<List<AppAccount>> GetListByIDListAsync(List<int> idlist)
        {
            var filter = Filter.In(nameof(AppAccount.ID), idlist);
            var projection = Projection.Include(x => x.ID).Include(x => x.Name);
            return await base.GetListAsync(filter: filter, projection: projection);
        }
    }
}
