using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PafModel;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IMallPaAcccountRepository))]
    public class MallPaAcccountRepository: PayCenterBaseRepository<MallPaAccount,long>,IMallPaAcccountRepository
    {
        public Task<MallPaAccount> GetByMerId(string merId)
        {
            var filter = Filter.Eq(nameof(MallPaAccount.MerchantId), merId);
            return GetAsync(filter);
        }
    }
}
