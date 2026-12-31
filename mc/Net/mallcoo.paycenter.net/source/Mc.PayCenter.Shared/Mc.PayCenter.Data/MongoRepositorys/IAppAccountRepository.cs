using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.App;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IAppAccountRepository : IMongoRepository<AppAccount, int>
    {
        Task<List<AppAccount>> GetAll();

        Task<string> GetAppAccountName(int id);
        Task<string> GetAccountIdPre(int id);
        Task<AppAccount> GetAppAccountByNameAsync(string name);
        /// <summary>
        /// 根据Id获取应用信息
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        Task<List<AppAccount>> GetListByIDListAsync(List<int> idlist);
    }
}
