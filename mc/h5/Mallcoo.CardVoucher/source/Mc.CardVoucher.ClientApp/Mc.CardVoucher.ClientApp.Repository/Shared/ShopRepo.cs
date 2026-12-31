using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Repository.Mongo;

namespace Mc.CardVoucher.ClientApp.Repository.Shared
{
    /// <summary>
    /// 商户(MallSPBaseRepository_Mongo)
    /// </summary>
    public class ShopRepo : MallBaseRepositoryAsync_Mongo<Shop, long>
    {

        #region 批量获取指定商户对应的业态
        /// <summary>
        /// 批量获取指定商户对应的业态
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="ids">商户ID集合</param>
        /// <returns></returns>
        public async Task<List<Shop>> GetListByIds(long mallID, IEnumerable<long> ids)
        {
            var filter = Filter.Where(x => x.MallID == mallID && ids.Contains(x.ID));
            var projection = Projection.Include(x => x.ID).Include(x => x.CommercialTypeID).Include(x => x.CommercialTypeName);

            return await base.GetListAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 根据ID获取对应的商户名称
        /// <summary>
        /// 根据ID获取对应的商户名称
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopID">商户ID</param>
        /// <returns></returns>
        public async Task<string> GetNameByID(long mallID, long shopID)
        {
            Shop shop = await GetAsync(x => x.MallID == mallID && x.ID == shopID, m => new { m.ID, m.Name });
            if (shop != null) { return shop.Name; }

            return string.Empty;
        }
        #endregion
    }
}
