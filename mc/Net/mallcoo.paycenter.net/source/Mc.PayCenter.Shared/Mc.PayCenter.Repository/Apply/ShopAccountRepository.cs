using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户表仓储
    /// </summary>
    [DependencyIoc(typeof(ShopAccountRepository))]
    public class ShopAccountRepository : BaseRepositoryAsync<ShopAccount, long>
    {
        /// <summary>
        /// 获取商户账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetNormalShopAccountByShopId(long shopId)
        {
            var filter = Filter.Where(x => x.ShopID == shopId && x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal
                                      && x.AccountType == MerchantAccountType.Shop);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取商户账号
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> GetNormalShopAccountById(long mchId)
        {
            var filter = Filter.Where(x => x.ID == mchId && x.ShopStatus == Enum.ShopPayAccount.ShopState.Normal);
            return await GetAsync(filter);
        }
        /// <summary>
        /// 关联商户
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="realteMchId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> DoRelateShopAccount(long mchId, long realteMchId)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now);
            var result = await (UpdateManyAsync(filterExp: x => x.ID == mchId, update: update)) != null;
            return result;
        }

        /// <summary>
        /// 更改支付业务状态
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="status"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> ChangeBusinessStatus(long shopAccountId, PayBusinessStatus status, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.PayBusinessStatus, status)
                               .Set(x => x.Updator, updator)
                               .Set(x => x.UpdatorId, updatorId)
                               .Inc(x => x.Version, 1); ;
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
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
            var filter = Filter.Or(
                                Filter.Where(x => x.MallId == mallId),
                                Filter.Where(x => x.PlatformAccountID == platAccountId && x.MallId <= 0)
                                );
            if (!string.IsNullOrEmpty(shopName))
            {
                filter = Filter.And(filter, Filter.Where(x => x.ShopName.Contains(shopName)));
            }
            var list = await GetListAsync(filter);
            return await GetAsync(filter);
        }

        /// <summary>
        /// 根据ids查询商户账号
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetShopAccountByIds(List<long> mchIds)
        {
            var filter = Filter.Where(x => mchIds.Contains(x.ID));
            var sort = Sort.Descending(nameof(ShopAccount.ID));
            return await GetListAsync(filter, null, sort);
        }
        /// <summary>
        /// 分页查询商户账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="accountType"></param>
        /// <param name="shopStatus"></param>
        /// <param name="payBusinessStatus"></param>
        /// <param name="shopId"></param>
        /// <param name="shopName"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ShopAccount>, long>> GetPage(long mallId, List<long> platAccountIds, string accountType, string shopStatus, string payBusinessStatus, long shopId,string shopName, List<long> mchIds, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;

            if (mallId > 0)
            {
                if (platAccountIds.Count > 0)
                {
                    filter = Filter.And(filter, Filter.Or(
                                                Filter.Where(x => x.MallId == mallId),
                                                Filter.Where(x => platAccountIds.Contains(x.PlatformAccountID) && x.MallId <= 0)
                                                ));
                }
                else
                {
                    filter = Filter.And(filter,
                             Filter.Where(x => x.MallId == mallId));
                }
            }

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.ShopName.Contains(shopName)));


            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopID == shopId));


            if (!string.IsNullOrEmpty(shopStatus))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.ShopStatus == (Enum.ShopPayAccount.ShopState)int.Parse(shopStatus)));
            }

            if (!string.IsNullOrEmpty(accountType))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.AccountType == (MerchantAccountType)int.Parse(accountType)));
            }
            else
            {
                //允许显示类型
                var allowshowTypeList = new MerchantAccountType[] { MerchantAccountType.Mall, MerchantAccountType.MallcooPlatform, MerchantAccountType.Shop };
                filter = Filter.And(filter,
                Filter.Where(x => allowshowTypeList.Contains(x.AccountType)));
            }

            if (!string.IsNullOrEmpty(payBusinessStatus))
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.PayBusinessStatus == (PayBusinessStatus)int.Parse(payBusinessStatus)));
            }

            if (mchIds!=null && mchIds.Count>0)
            {
                filter = Filter.And(filter,
                   Filter.Where(x => mchIds.Contains(x.ID)));
            }
            var sort = Sort.Descending(nameof(ShopAccount.CreateTime));
            var list = await GetListAsync(filter, null, sort, pageSize, (pageIndex - 1) * pageSize);
            var count = await CountAsync(filter);
            return new Tuple<List<ShopAccount>, long>(list, count);
        }


        /// <summary>
        /// 重置支付账号
        /// </summary>
        /// <param name="shopAccountId"></param>
        /// <param name="isNeedEdit"></param>
        /// <param name="status"></param>
        /// <param name="updator"></param>
        /// <param name="updatorId"></param>
        /// <returns></returns>
        public async Task<bool> ResetShopAccount(long shopAccountId, bool isNeedEdit, string updator, long updatorId)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
           .Set(x => x.Updator, updator)
           .Set(x => x.UpdatorId, updatorId)
           .Set(x => x.UpdatorId, updatorId)
           .Inc(x => x.Version, 1);
            //需要改变支付业务状态
            if (isNeedEdit)
            {
                update = update.Set(x => x.PayBusinessStatus, PayBusinessStatus.WaitActive);
            }
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccountId, update: update) != null;
        }
        /// <summary>
        /// 更新手续费相关信息
        /// </summary>
        /// <param name="shopAccount"></param>
        /// <returns></returns>
        public async Task<bool> ChangeChargeInfo(ShopAccount shopAccount)
        {
            UpdateDefinitionBuilder<ShopAccount> Update = new UpdateDefinitionBuilder<ShopAccount>();
            var update = Update.Set(x => x.UpdateTime, DateTime.Now)
                               .Set(x => x.ChargeType, shopAccount.ChargeType)
                               .Set(x => x.ShopChargeRate, shopAccount.ShopChargeRate)
                               .Set(x => x.Updator, shopAccount.Updator)
                               .Set(x => x.UpdatorId, shopAccount.UpdatorId)
                               .Inc(x => x.Version, 1); ;
            return await FindOneAndUpdateAsync(filterExp: x => x.ID == shopAccount.ID, update: update) != null;
        }



        /// <summary>
        /// 根据ShopIds获取商户支付账号
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopAccount>> GetShopAccountByShopIds(List<long> shopIds)
        {
            var filter = Filter.Where(x => shopIds.Contains(x.ShopID));
            var sort = Sort.Descending(nameof(ShopAccount.ID));
            return await GetListAsync(filter, null, sort);
        }


    }
}
