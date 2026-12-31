using Mc.Mall.Service.ContractModel;
using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using Quartz;

namespace Mc.PayCenter.JobService
{
    /// <summary>
    /// 定时获取商场商户任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class ShopPayAccountGetJob : DistributeJob
    {
        IShopAccountRepository _repository = null;
        ISpMallRepository _spMallRepository = null;
        readonly Log _log;
        //每次取数据限制条件
        static int QueryLimit = 500;
        public ShopPayAccountGetJob()
        {
            var _services = GlobalAppContext.ServicesCollection;
            _repository = ObjectFactory.GetInstance<IShopAccountRepository>(_services);
            _spMallRepository = ObjectFactory.GetInstance<ISpMallRepository>(_services);
            _log = new Log(nameof(ShopPayAccountGetJob));
        }

        public override async Task DistributeExecute(IJobExecutionContext context)
        {
            _log.Info("获取商户任务开启:" + DateTime.Now.ToString());
            try
            {
                //获取所有的商场
                var mallList = await _spMallRepository.GetAll();
                ShopAccount shopAccount;
                
                int pageIndex=0;
                long listCount = 0;
                //总共执行次数
                int totalQueryCount = 0;
                foreach (var mall in mallList)
                {
                    //初始化
                    pageIndex = 1;
                    do
                    {
                        var result = await Mc.Mall.Client.APIClient.GetInstance.GetShopListWithTotalAsync(new GetShopListWithTotalRequest
                        {
                            MallID = mall.ID,
                            PageSize = QueryLimit,
                            PageIndex= pageIndex
                        });
                        if (result != null && result.Data != null&& result.Data.Count>0&& result.Data.ShopList!=null)
                        {
                            listCount = result.Data.ShopList.Count;
                            if (listCount > 0)
                            {
                                foreach (var shop in result.Data.ShopList)
                                {
                                    var account = await _repository.GetAccountByShopId(shop.ID);
                                    if (account != null && account.ID > 0)
                                    {
                                        var originalStatus = account.ShopStatus;
                                        var currentShopStatus = GetShopState(shop.Status);
                                        if (originalStatus != currentShopStatus || account.ShopName!=shop.Name)
                                        {
                                            await _repository.UpdateAccountInfo(account.ID, currentShopStatus,shop.Name);
                                        }
                                    }
                                    else
                                    {
                                        shopAccount = new ShopAccount();
                                        shopAccount.MallId = shop.MallID;
                                        shopAccount.MallName = mall.Name;
                                        shopAccount.ShopID = shop.ID;
                                        shopAccount.ShopName = shop.Name;
                                        shopAccount.Version = 0;
                                        shopAccount.AccountType = MerchantAccountType.Shop;
                                        shopAccount.CreateTime = DateTime.Now;
                                        shopAccount.ShopStatus = GetShopState(shop.Status);
                                        shopAccount.PayBusinessStatus = PayBusinessStatus.WaitActive;
                                        shopAccount.UpdateTime = DateTime.Now;
                                        await _repository.InsertAsync(shopAccount);
                                    }
                                }
                            }
                        }
                        else
                        {
                            listCount = 0;
                        }
                        pageIndex++;
                        totalQueryCount++;
                    } while (listCount == QueryLimit);
                }
                _log.Info("获取商户任务结束:" + DateTime.Now.ToString()+"，总共执行"+ totalQueryCount + "次");
            }
            catch (Exception ex)
            {
                _log.Error("获取商户任务异常:" + ex.Message);
                _log.Error(ex);
            }
        }
        /// <summary>
        /// 获取商户状态
        /// </summary>
        /// <param name="shopStatus"></param>
        /// <returns></returns>
        private Enum.ShopPayAccount.ShopState GetShopState(Mall.Enum.Status shopStatus)
        {
            switch (shopStatus)
            {
                case Mall.Enum.Status.Normal:
                    return Enum.ShopPayAccount.ShopState.Normal;
                //case ShopStatus.Freezed:
                case Mall.Enum.Status.Freezed:
                    return Enum.ShopPayAccount.ShopState.Freezed;
                default:
                    return Enum.ShopPayAccount.ShopState.Deleted;
            }
        }
    }
}
