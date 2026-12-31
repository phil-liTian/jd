using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.PayCenter.Entity.ContactConfig;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IContactRepository:IMongoRepository<Contact,long>
    {
        Task<List<Contact>> GetContactsById(IEnumerable<long> ids);
    }
}
