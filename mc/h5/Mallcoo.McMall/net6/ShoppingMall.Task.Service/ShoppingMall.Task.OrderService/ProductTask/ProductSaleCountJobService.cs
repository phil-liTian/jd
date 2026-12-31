using MallCoo.Framework.MongoDB;
using Mc.HF.ContractModels;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Enum;
using MongoDB.Driver;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.Web.Util;

namespace ShoppingMall.Task.OrderService.ProductTask
{
    /// <summary>
    /// 销量统计任务
    /// </summary>
    public class ProductSaleCountJobService
    {
        #region GetInstance
        private static Lazy<ProductSaleCountJobService> _instance = new Lazy<ProductSaleCountJobService>(() => new ProductSaleCountJobService());
        public static ProductSaleCountJobService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        ProductSaleCountHistoryRepository productSaleCountHistoryRep => RepositoryContainer.Resolve<ProductSaleCountHistoryRepository>();
        MallConfigRepository mallConfigRepository => RepositoryContainer.Resolve<MallConfigRepository>();
        IdempotentRecordRepository idempotentRecordRep => RepositoryContainer.Resolve<IdempotentRecordRepository>();

        CommentRepository commentRep => RepositoryContainer.Resolve<CommentRepository>();
        CommentStaticsRepository commentStaticsRep => RepositoryContainer.Resolve<CommentStaticsRepository>();

        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();
        Repository.Config.ShopBaseConfigRepository shopBaseConfigRep => RepositoryContainer.Resolve<Repository.Config.ShopBaseConfigRepository>();
        #endregion


        ///// <summary>
        ///// 同步商场
        ///// </summary>
        //private List<long> _MALLIDLIST = new List<long>() { 10232, 11944, 10365 };

        /// <summary>
        /// 不需要同步商场
        /// </summary>
        private List<long> _MALLIDLIST_EXCLUDE = new List<long> { 10365,12450, 12317 };

        /// <summary>
        /// 最大支持次数
        /// </summary>
        private int _COUNT = 5;

        /// <summary>
        /// 获取页面 缓存值
        /// </summary>
        string _redis_lock_str = "Shopping_ProductStatsSaleCount_daily_PageIndex";

        /// <summary>
        /// 每日销量统计
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job()
        {
            var tup = TimeHelper.GetTimeByDay(DateTime.Now.AddDays(-1));
            var page = 1;
            var pageIndexStr = RedisService.GetInstance.GetStr(_redis_lock_str);
            int.TryParse(pageIndexStr, out page);
            if (page <= 0)
            {
                page = 1;
            }
            var mallConfigs = mallConfigRepository.GetList(x => !_MALLIDLIST_EXCLUDE.Contains(x.MallID) && x.MallID > 1000, sortExp: x => x.MallID, sortType: SortType.Ascending, skip: (page - 1) * _COUNT, limit: _COUNT);
            string dateStr = tup.Item1.ToString("yyyyMMdd");
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var mall in mallConfigs)
                {
                    if (idempotentRecordRep.Exist(Enum.other.IdempotentType.ProductStats, mall.MallID.ToString(), dateStr))
                    {
                        continue;
                    }
                    var mallId = mall.MallID;
                    var order_query = (from a in work.OrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                              && x.Status == Status.Normal && x.OrderStatus != Enum.OrderStatus.Unpay && x.OrderStatus != Enum.OrderStatus.SystemClose && x.OrderStatus != Enum.OrderStatus.AuditClose)
                                       join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ID equals b.OrderID
                                       where a.PayTime >= tup.Item1 && a.PayTime <= tup.Item2 && b.OrderMode == OrderMode.Order
                                       select new
                                       {
                                           b.ProductID,
                                           b.ShopID,
                                           b.Quantity
                                       }).ToList();
                    var return_query = (from a in work.ReturnOrderRep.GetReadOnlyDbSet().AsNoTracking().Where(x => x.MallID == mallId
                                      && x.Status == Status.Normal && x.ReturnOrderStatus == Enum.ReturnOrderStatus.Returned)
                                        join b in work.OrderDetailRep.GetReadOnlyDbSet().AsNoTracking() on a.ReturnOrderDetailID equals b.ID
                                        where a.ReturnedTime >= tup.Item1 && a.ReturnedTime <= tup.Item2 && b.OrderMode == OrderMode.ReplenishOrder
                                        select new
                                        {
                                            ProductID = b.ProductID,
                                            b.ShopID,
                                            Quantity = -b.BackQuantity
                                        }).ToList();

                    var list = order_query;
                    list.AddRange(return_query);
                    var gpList = (from a in list
                                  group a by a.ProductID into g
                                  select new
                                  {
                                      ProductID = g.Key,
                                      ShopID = g.FirstOrDefault().ShopID,
                                      Quantity = g.Sum(x => x.Quantity)
                                  }).ToList();

                    foreach (var item in gpList)
                    {
                        productSaleCountHistoryRep.InsertData(mallId, item.ShopID, item.ProductID, item.Quantity);
                    }
                    idempotentRecordRep.Insert(Enum.other.IdempotentType.ProductStats, mall.MallID.ToString(), dateStr);
                }
            }
            RedisService.GetInstance.SetStr(_redis_lock_str, (++page).ToString());
            if (mallConfigs.Count < _COUNT)
            {
                RedisService.GetInstance.SetStr(_redis_lock_str, (1).ToString());
            }
            return JobResponse<string>.Ok("");
        }


        /// <summary>
        /// 最大支持次数
        /// </summary>
        private int COUNT = 50;

        /// <summary>
        /// 获取页面 缓存值
        /// </summary>
        string redis_lock_str = "Shopping_ProductStatsSaleCount_PageIndex";

        /// <summary>
        /// 更新该商场下所有的商品
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> StatsSaleCount()
        {
            var page = 1;
            var pageIndexStr = RedisService.GetInstance.GetStr(redis_lock_str);
            int.TryParse(pageIndexStr, out page);
            if (page <= 0)
            {
                page = 1;
            }
            var appID = WebConfig.TSPAppID;
            var now = DateTime.Now;
            var endDate = (new DateTime(now.Year, now.Month, now.Day)).AddSeconds(-1);
            var startDate = endDate.AddDays(-30);
            var historyList = productSaleCountHistoryRep.GetList(x => x.Time >= startDate && x.Time <= endDate, sortExp: x => x.CreateTime, sortType: SortType.Ascending, skip: (page - 1) * COUNT, limit: 50, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var list = historyList.Select(x => new
            {
                x.MallID,
                x.ProductID
            }).Distinct().ToList();
            var request = new List<StagingRequestInt64>();
            if (list.Count == 0) {
                RedisService.GetInstance.SetStr(redis_lock_str, (1).ToString());
                return JobResponse<string>.Ok("执行成功:" + page.ToString());
            }
            foreach (var product in list)
            {
                request.Add(new StagingRequestInt64()
                {
                    AppID = appID,
                    Data = product.ProductID,
                    MallID = product.MallID,
                    RouteUrl = "/Product/SaleCount/Stats",
                    Suffix = "productsalecount",
                    TraceID = Loger.GetInstance.GetTraceId(),
                });
            }
            var result = StagingServiceFactory.Instance.SendBatch(request);
            if (!result.IsSuccess)
            {
                return JobResponse<string>.Bad($"执行出错");
            }
            RedisService.GetInstance.SetStr(redis_lock_str, (++page).ToString());
            if (historyList.Count < COUNT)
            {
                RedisService.GetInstance.SetStr(redis_lock_str, (1).ToString());
            }

            return JobResponse<string>.Ok("执行成功:" + page.ToString());
        }

        /// <summary>
        /// 30天内销量统计（颐堤港）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public JobResponse<string> ProductSaleCountStats(long mallID, long productID)
        {
            var now = DateTime.Now;
            var endDate = (new DateTime(now.Year, now.Month, now.Day)).AddSeconds(-1);
            var startDate = endDate.AddDays(-30);
            var dateStr = now.AddDays(-1).ToString("yyyyMMdd");
            if (idempotentRecordRep.Exist(Enum.other.IdempotentType.ProductDays, productID.ToString(), dateStr))
            {
                return JobResponse<string>.Ok("已执行");
            }
            var list = productSaleCountHistoryRep.GetList(x => x.MallID == mallID && x.ProductID == productID && x.Time >= startDate && x.Time <= endDate, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (list.Count == 0) { return JobResponse<string>.Ok($"暂无数据:{mallID}-{productID}"); }
            long shopId = list.FirstOrDefault().ShopID;
            using (UnitOfWork work = new UnitOfWork())
            {
                var saleDaily = work.ProductSaleDailyRep.Get(x => x.ProductID == productID && x.MallID == mallID && x.DateStr == dateStr);
                if (saleDaily != null)
                {
                    saleDaily.SaleQty = list.Sum(x => x.SaleCount);
                    work.ProductSaleDailyRep.Update(saleDaily);
                }
                else
                {
                    saleDaily = new Entity.Custom.Curve.ProductSaleDaily(mallID, shopId, productID, "", "", dateStr);
                    saleDaily.SaleQty= list.Sum(x => x.SaleCount);
                    work.ProductSaleDailyRep.Insert(saleDaily);
                }
                work.Save();
            }
            idempotentRecordRep.Insert(Enum.other.IdempotentType.ProductDays, productID.ToString(), dateStr);
            return JobResponse<string>.Ok("");
        }


        #region 好评率统计

        /// <summary>
        /// 计算好评率 3星及以上为好评
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> StatsProductComment() {
            var tup = TimeHelper.GetTimeByDay(DateTime.Now.AddDays(-1));
            var list = commentRep.GetList(tup.Item1, tup.Item2);
            if (list.Count == 0) { return JobResponse<string>.Ok("暂无数据"); }
            var productIds = list.Where(x=>x.RefID.HasValue).Select(x => x.RefID).Distinct().ToList();
            foreach (var productId in productIds)
            {
                var comments = commentRep.GetListByPid(productId.Value, 100);
                if (comments.Count == 0) { continue; }
                var favorRate = Math.Round(Convert.ToDecimal(comments.Count(x => x.Score >= 7) * 100) / Convert.ToDecimal(comments.Count),2);
                commentStaticsRep.UpdateMany(x => x.Type == CommitType.ItemCommit && x.RefID == productId, x => x.Set(t => t.FavorRate, favorRate)
                .Set(t=>t.UpdateTime,DateTime.Now));
            }
            return JobResponse<string>.Ok("执行成功");
        }

        #endregion

        #region 商户级销量统计

        private string shop_redis_lock_str = "Shopping_ShopProductStatsSaleCount_PageIndex";

        /// <summary>
        /// 商户3天内销量统计任务
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> ShopProductSaleStats()
        {
            var page = 1;
            var pageIndexStr = RedisService.GetInstance.GetStr(shop_redis_lock_str);
            int.TryParse(pageIndexStr, out page);
            if (page <= 0)
            {
                page = 1;
            }
            var appID = WebConfig.TSPAppID;
            var shopList=shopBaseConfigRep.GetList(x =>  x.ShowTakeOutProduct, sortType: SortType.Ascending, sortExp: x => x.ID, limit: 10,skip:(page-1)*10);
            if (shopList.Count == 0) {
                RedisService.GetInstance.SetStr(shop_redis_lock_str, (1).ToString());
                return JobResponse<string>.Ok("执行成功:" + page.ToString());

            }
            var request = new List<StagingRequestInt64>();
            foreach (var shop in shopList)
            {
                request.Add(new StagingRequestInt64()
                {
                    AppID = appID,
                    Data = shop.ShopID,
                    MallID = shop.MallID,
                    RouteUrl = "/Product/Shop/SaleCount/Stats",
                    Suffix = "shopproductsalecount",
                    TraceID = Loger.GetInstance.GetTraceId(),
                });
            }
            var result = StagingServiceFactory.Instance.SendBatch(request);
            if (!result.IsSuccess)
            {
                return JobResponse<string>.Bad($"执行出错");
            }
            RedisService.GetInstance.SetStr(shop_redis_lock_str, (++page).ToString());
            if (shopList.Count < 10)
            {
                RedisService.GetInstance.SetStr(shop_redis_lock_str, (1).ToString());
            }

            return JobResponse<string>.Ok("执行成功:" + page.ToString());
        }

        /// <summary>
        /// 统计商户30天内销量数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public JobResponse<string> ShopProductSaleStats(JobRequestInt64 request)
        {
            var now = DateTime.Now;
            var endDate = (new DateTime(now.Year, now.Month, now.Day)).AddSeconds(-1);
            var startDate = endDate.AddDays(-30);
            var dateStr = now.AddDays(-1).ToString("yyyyMMdd");
            long shopId = request.Data;
            if (idempotentRecordRep.Exist(Enum.other.IdempotentType.ShopProductDays, shopId.ToString(), dateStr))
            {
                return JobResponse<string>.Ok("已执行");
            }
            var list = productSaleCountHistoryRep.GetList(x => x.MallID == request.MallID && x.ShopID == shopId && x.Time >= startDate && x.Time <= endDate, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (list.Count == 0) { return JobResponse<string>.Ok($"暂无数据:{request.MallID}-{shopId}"); }
            long saleCount = list.Sum(x => x.SaleCount);
            shopShowConfigRep.UpdateOne(x => x.ShopID == shopId, x => x.Set(t => t.SaleCount, saleCount));
            idempotentRecordRep.Insert(Enum.other.IdempotentType.ShopProductDays, shopId.ToString(), dateStr);
            return JobResponse<string>.Ok("");
        }

        #endregion
    }
}
