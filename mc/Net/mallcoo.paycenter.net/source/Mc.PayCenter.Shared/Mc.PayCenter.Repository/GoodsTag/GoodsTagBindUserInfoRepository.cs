using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.Repository.GoodsTag
{
    [DependencyIoc(typeof(GoodsTagBindUserInfoRepository))]
    public class GoodsTagBindUserInfoRepository : BaseRepositoryAsync<GoodsTagBindUserInfo, string>
    {
        public async Task<bool> RemoveBindUserInfo(long configId)
        {
            var filter = Filter.Eq(nameof(GoodsTagBindUserInfo.GoodsTagConfigId), configId);
            return (await base.DeleteManyAsync(filter: filter)) != null;
        }
    }
}
