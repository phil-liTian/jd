using Mc.Mall.Entity;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 第三方商户编号--异步仓储
    /// </summary>
    public class ThirdPartyShopCodeRepositoryAsync : Ext_OpenPlatformBaseRepositoryAsync_Mongo<ThirdPartyShopCode, long>
    {
        /// <summary>
        /// 餐饮获取第三方商户ID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public async Task<ThirdPartyShopCode> GetByShopID(long mallID, long shopID, string TPSTID)
        {
            return await GetAsync(Filter.Where(m =>!m.IsDel && m.MallID == mallID && m.ShopID == shopID && !m.IsInline && m.TPSTID == TPSTID));
        }
    }
}
