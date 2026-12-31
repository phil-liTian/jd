using System.Threading.Tasks;
using Mc.PayCenter.Entity.PafModel;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IMallPaAcccountRepository:IMongoRepository<MallPaAccount,long>
    {
        Task<MallPaAccount> GetByMerId(string merId);
    }
}
