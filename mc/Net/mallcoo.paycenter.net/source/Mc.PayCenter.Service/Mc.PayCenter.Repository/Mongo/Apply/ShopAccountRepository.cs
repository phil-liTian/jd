using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Repository.Mongo.Apply
{
    /// <summary>
    /// 商户账号仓储
    /// </summary>
    [DependencyIoc(typeof(IShopAccountRepository))]
    public class ShopAccountRepository : PayCenterBaseRepository<ShopAccount, long>, IShopAccountRepository
    {
        /// <summary>
        /// 获取商户账号
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetShopAccountById(long id)
        {
            var filter = Filter.Where(x => x.ID == id && x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 根据商户Id获取商户
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetAccountByShopId(long mchId, long shopId)
        {
            var filter = FilterDefinition<ShopAccount>.Empty;
            if (mchId > 0)
            {
                filter = filter & Filter.Where(l => l.ID == mchId);
            }

            if (shopId > 0)
            {
                filter = filter & Filter.Where(l => l.ShopID == shopId);
            }
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 通过商户名称，获取商户账号，用于查询
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="platAccountId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetShopAccountByShopName(long mallId, string shopName, long platAccountId)
        {
            //只获取正常状态的商户
            var filter = Filter.Where(x => x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal);
            filter = Filter.And(filter, Filter.Or(
                            Filter.Where(x => x.MallId == mallId),
                            Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)
                            ));

            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }

            var list = await GetListAsync(filter);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据ShopId获取商户账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetAccountByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopID == shopId);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据shopIds获取商户账号列表
        /// </summary>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetShopAccountByShopIds(List<long> shopIds)
        {
            var filter = Filter.Where(l => shopIds.Contains(l.ShopID));
            return await base.GetListAsync(filter);
        }

        /// <summary>
        /// 更新商户账号
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOneShopAccount(ShopAccount entity)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == entity.ID, entity, false)) != null;
        }

        /// <summary>
        /// 更新或者插入
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> UpdateOneOrInsertShopAccount(ShopAccount entity)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == entity.ID, entity, true)) != null;
        }

        /// <summary>
        /// 进件成功，更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <returns></returns>
        public async Task<bool> SuccessDoSetShopAccount(long shopAccountId)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.PayBusinessStatus, Enum.PayBusinessStatus.Normal)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Inc(x => x.Version, 1);
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update);
        }


        /// <summary>
        /// 更新商户支付账号商户状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task UpdateAccountInfo(long id, Enum.ShopPayAccount.ShopState status, string shopName)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.ShopStatus, status)
                               .Set(x => x.ShopName, shopName)
                               .Set(x => x.UpdateTime, DateTime.Now)
                               .Inc(x => x.Version, 1);
            await FindOneAndUpdateAsync(filterExp: x => x.ID == id, update: update);
        }


        /// <summary>
        /// 通过id查询商户账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetAccountListAsyncById(List<Tuple<long, long>> MchIdAndshopId)
        {
            var mchIdList = new List<long>();
            var shopIdList = new List<long>();
            foreach (var item in MchIdAndshopId)
            {
                if (item.Item2 > 0)
                {
                    shopIdList.Add(item.Item2);
                }
                else if (item.Item1 > 0)
                {
                    mchIdList.Add(item.Item1);
                }
                else
                {
                    return null;
                }
            }
            var filter = (Filter.In(nameof(ShopAccount.ShopID), shopIdList) | Filter.In(nameof(ShopAccount.ID), mchIdList))
                & Filter.Eq(nameof(ShopAccount.PayBusinessStatus), PayBusinessStatus.Normal);
            var data = await this.GetListAsync(filter);
            return data;
        }

        /// <summary>
        /// 根据ids获取商户账号
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetShopAccountByIds(List<long> ids)
        {
            var filter = Filter.Where(l => ids.Contains(l.ID));
            return await base.GetListAsync(filter);
        }
    }
}
