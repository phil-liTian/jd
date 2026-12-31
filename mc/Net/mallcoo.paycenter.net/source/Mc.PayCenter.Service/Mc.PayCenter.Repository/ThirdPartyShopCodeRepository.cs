using System.Threading.Tasks;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.OpenPlatformExt;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository
{
    [DependencyIoc(typeof(IThirdPartyShopCodeRepository))]
    public class ThirdPartyShopCodeRepository:OpenPlatFormExtRepository<ThirdPartyShopCode,long>,IThirdPartyShopCodeRepository
    {
        public  async Task<long> GetByThirdPartyCode(long mallId,string thirdId, string shopcode, bool isinline)
        {
            var filter = Filter.And(Filter.Eq(nameof(ThirdPartyShopCode.MallID),mallId),Filter.Eq(nameof(ThirdPartyShopCode.TPSTID), thirdId),
                Filter.Eq(nameof(ThirdPartyShopCode.ThirdPartyCode),shopcode),Filter.Eq(nameof(ThirdPartyShopCode.IsInline),isinline), Filter.Eq(nameof(ThirdPartyShopCode.IsDel), false));
            var projection = Projection.Include(nameof(ThirdPartyShopCode.ShopID));
            var shop= await GetAsync(filter,projection);
            return shop?.ShopID ?? 0;
        }
    }
}
