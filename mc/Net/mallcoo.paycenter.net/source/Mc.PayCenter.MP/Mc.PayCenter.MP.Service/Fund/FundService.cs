using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Repository;
using Mc.PayCenter.Repository.PayAccountConfig;
using Mc.PayCenter.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.PayCenter.Service.Fund
{

    [DependencyIoc(typeof(FundService))]
    public class FundService
    {
        static ShopPayAccountRepository _shopPayAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopPayAccountRepository>();

        static ShopAccountRepository _shopAccountRep = GlobalAppContext.ServiceProvider.GetRequiredService<ShopAccountRepository>();

        static FundBillSingleGainTaskRepository _fundBillSingleGainTaskRep= GlobalAppContext.ServiceProvider.GetRequiredService<FundBillSingleGainTaskRepository>();

        static FundService _instance;

        public static FundService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (typeof(FundService))
                        _instance = new FundService();
                }
                return _instance;
            }
        }

        /// <summary>
        ///猫管家获取商户支付账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopPayAccount> MallGetShopPayAccountByShopId(long shopId)
        {
            return await _shopPayAccountRep.GetShopPayAccountByShopId(shopId);
        }

        /// <summary>
        ///猫管家获取商户账号
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<ShopAccount> QueryMallShopAccountByShopId(long shopId)
        {
            return await _shopAccountRep.GetNormalShopAccountByShopId(shopId);
        }
        /// <summary>
        /// 新增资金账单单次获取任务Task
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        public async Task InsertFundBillSingleGainTask(FundBillSingleGainTask task)
        {
             await _fundBillSingleGainTaskRep.InsertAsync(task);
        }
    }
}
