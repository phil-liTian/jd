using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.API.Repository
{
    [DependencyIoc(typeof(CatMenuRespository))]
    public class CatMenuRespository : CatCouponBaseRepositoryAsync_Mongo<CatMenu, long>
    {
        public async Task<List<CatMenu>> GetMenuList(bool isNeedH5Channel, bool isNeedMiniAppChannel)
        {
            var filter = Filter.Eq(nameof(CatMenu.IsDelete), false);
            if(isNeedH5Channel)
            {
                filter = filter & Filter.Eq(nameof(CatMenu.IsH5Channel), true);
            }
            if (isNeedMiniAppChannel)
            {
                filter = filter & Filter.Eq(nameof(CatMenu.IsMiniAppChannel), true);
            }
            var result = await GetListAsync(filter);
            return result;
        }
    }
}
