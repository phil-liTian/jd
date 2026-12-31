using MallCoo.Framework.MongoDB;
using Mc.PayCenter.BaseRepository.Mongo;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户支付账号仓储
    /// </summary>
    [DependencyIoc(typeof(IShopPayAccountRepository))]
    public class ShopPayAccountRepository : PayCenterBaseRepository<ShopPayAccount, long>, IShopPayAccountRepository
    {
        /// <summary>
        /// 根据商户ID获取商户
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetAccountByShopId(long shopId)
        {
            var filter = Filter.Where(l => l.ShopID == shopId);
            return await base.GetAsync(filter);
        }

        /// <summary>
        /// 根据商户ID获取商户
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> GetAccountByShopId(long mchId, long shopId)
        {
            var filter = FilterDefinition<ShopPayAccount>.Empty;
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
        /// 通过id查询商户账号列表
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopPayAccount>> GetAccountListAsync(List<Tuple<long, long>> MchIdAndshopId)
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
            var filter = (Filter.In(nameof(ShopPayAccount.ShopID), shopIdList) | Filter.In(nameof(ShopPayAccount.ID), mchIdList))
                & Filter.Eq(nameof(ShopPayAccount.PayBusinessStatus), PayBusinessStatus.Normal);
            var data = await this.GetListAsync(filter);
            return data;
        }


        /// <summary>
        /// 通过mallid加上shopid或者mchid，判断数据
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopIdAndMchId"></param>
        /// <returns></returns>
        public async Task<List<ShopPayAccount>> GetShopAccounts(List<Tuple<long, long>> MchIdAndshopId, int payChannel)
        {
            var data = await this.GetAccountListAsync(MchIdAndshopId);
            //检查是否所有的账号都包括
            if (data != null && data.Count > 0)
            {
                var result = new List<ShopPayAccount>();
                foreach (var item in data)
                {
                    if (item.AccountGroup != null)
                    {
                        var account = item.AccountGroup.GetShopPayAccount(payChannel);
                        //子商户进件
                        if (account != null && !string.IsNullOrEmpty(account.GetMchId()) && account.GetApplyMentStatus() == ApplyMentStatus.ApplyFinished)
                        {
                            result.Add(item);
                        }

                    }
                }
                return result;
            }
            return null;
        }
       

        /// <summary>
        /// 分页查询数据（迁移数据使用）
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ShopPayAccount>> GetPage(int pageIndex, int pageSize = 500, long shopId = 0)
        {
            if (shopId > 0)
            {
                var filter = Filter.Where(x => x.ShopID == shopId);
                var list = await GetListAsync(filter);
                return list;
            }
            else
            {
                var list = await GetListAsync(null, null, a => a.ID, SortType.Ascending, pageSize, (pageIndex - 1) * pageSize);
                return list;
            }
        }
    }
}
