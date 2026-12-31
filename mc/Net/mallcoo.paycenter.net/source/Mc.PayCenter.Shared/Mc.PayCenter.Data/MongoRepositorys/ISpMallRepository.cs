using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface ISpMallRepository:IMongoRepository<Mall.GeneralEntity.Mall,long>
    {
        Task<string> GetSpMallName(long mallId);
        Task<List<Mall.GeneralEntity.Mall>> GetMallsById(IEnumerable<long> ids);
        Task<string> GetSpMallTel(long mallId);

        /// <summary>
        /// 获取所有商场
        /// </summary>
        /// <returns></returns>
        Task<List<Mall.GeneralEntity.Mall>> GetAll();
    }
}
