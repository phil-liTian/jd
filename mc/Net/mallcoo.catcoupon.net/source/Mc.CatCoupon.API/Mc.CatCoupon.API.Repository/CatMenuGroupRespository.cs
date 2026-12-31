using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.API.Repository
{
    /// <summary>
    /// 猫管家菜单分组
    /// </summary>
    [DependencyIoc(typeof(CatMenuGroupRespository))]
    public class CatMenuGroupRespository : CatCouponBaseRepositoryAsync_Mongo<CatMenuGroup, long>
    {
        #region 查询所有数据

        /// <summary>
        /// 获取所有
        /// </summary>
        /// <returns></returns>
        public async Task<List<CatMenuGroup>> GetList()
        {
            return await base.GetListAsync(x => x.IsDelete == false);
        }

        #endregion 
    }
}
