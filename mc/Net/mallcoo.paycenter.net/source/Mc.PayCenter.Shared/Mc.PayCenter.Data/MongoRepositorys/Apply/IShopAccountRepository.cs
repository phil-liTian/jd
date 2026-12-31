using Mc.PayCenter.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    /// <summary>
    /// 商户账号仓储
    /// </summary>
    public interface IShopAccountRepository : IMongoRepository<ShopAccount, long>
    {
        /// <summary>
        /// 获取正常状态商户支付账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ShopAccount> GetShopAccountById(long id);

        /// <summary>
        /// 通过商户名称，获取商户账号，用于查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="platAccountId"></param>
        /// <returns></returns>
        Task<ShopAccount> GetShopAccountByShopName(long mallId, string shopName, long platAccountId);

        /// <summary>
        /// 根据商户Id获取商户
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<ShopAccount> GetAccountByShopId(long mchId, long shopId);
        /// <summary>
        /// 进件成功，更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        Task<bool> SuccessDoSetShopAccount(long shopAccountId);

        /// <summary>
        /// 根据ShopId获取商户账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        Task<ShopAccount> GetAccountByShopId(long shopId);


        /// <summary>
        /// 根据shopIds获取商户账号列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        Task<List<ShopAccount>> GetShopAccountByShopIds(List<long> shopIds);

        /// <summary>
        /// 更新商户支付账号商户状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <param name="shopName"></param>
        /// <returns></returns>
        Task UpdateAccountInfo(long id, Enum.ShopPayAccount.ShopState status, string shopName);
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<bool> UpdateOneShopAccount(ShopAccount entity);

        /// <summary>
        /// 通过id查询商户账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        Task<List<ShopAccount>> GetAccountListAsyncById(List<Tuple<long, long>> MchIdAndshopId);

        /// <summary>
        /// 更新或者插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        Task<bool> UpdateOneOrInsertShopAccount(ShopAccount entity);



        /// <summary>
        /// 根据ids获取商户账号
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        Task<List<ShopAccount>> GetShopAccountByIds(List<long> ids);
    }
}
