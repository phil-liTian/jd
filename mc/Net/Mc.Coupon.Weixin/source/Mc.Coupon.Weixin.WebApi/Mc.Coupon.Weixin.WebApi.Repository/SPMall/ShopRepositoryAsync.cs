using Mc.Coupon.Weixin.Entity.SPMall;
using Mc.Coupon.Weixin.Repository;
using Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Repository.SPMall
{
    public class ShopRepositoryAsync : SPMallBaseRepository_MongoAsync<Shop, long>
    {
        /// <summary>
        /// ID列表查询商户
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<Shop>> GetShopListByIds(List<long> ids)
        {
            return await GetListAsync(Filter.In(x => x.ID, ids));
        }


    }
}
