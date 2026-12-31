using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.ContactConfig;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IContactRepository))]
    public class ContactRepository: PayCenterBaseRepository<Contact,long>,IContactRepository
    {
        public async Task<List<Contact>> GetContactsById(IEnumerable<long> ids)
        {
            return await GetListAsync(a => ids.Contains(a.ID));
        }
    }
}
