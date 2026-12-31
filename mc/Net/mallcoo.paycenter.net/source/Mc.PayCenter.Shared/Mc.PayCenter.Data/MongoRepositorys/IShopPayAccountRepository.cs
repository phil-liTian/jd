using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Enum.ShopPayAccount;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IShopPayAccountRepository : IMongoRepository<ShopPayAccount, long>
    {
        /// <summary>
        /// 根据商户ID获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<ShopPayAccount> GetAccountByShopId(long shopId);

        /// <summary>
        /// 根据商户ID获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<ShopPayAccount> GetAccountByShopId(long mchId, long shopId);


        /// <summary>
        /// 分页查询数据
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<List<ShopPayAccount>> GetPage(int pageIndex, int pageSize = 500, long shopId = 0);

    }
}
