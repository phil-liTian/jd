using EntityFramework.Repository;
using Mc.Mall.Enum;
using ShoppingMall.Entity;
using ShoppingMall.Service.Repository.Model;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq.Expressions;

namespace ShoppingMall.Service.Repository
{
    /// <summary>
    /// 商品
    /// </summary>
    public class ProductRepository : EFRepository<Product, long>
    {
        public ProductRepository(DbContext context)
            : base(context)
        {

        }

        /// <summary>
        /// 修改商品的销售数SaleCount
        /// </summary>
        /// <param name="inventoryList"></param>
        /// <returns></returns>
        public bool AddSaleCount(Dictionary<long, int> productInventoryDic)
        {
            int sumCount = 0;
            foreach (var t in productInventoryDic)
            {
                string sqlUpdate = string.Format(" update product set salecount = salecount + {0} where ID = {1} ", t.Value, t.Key);
                var result = context.Database.ExecuteSqlCommand(sqlUpdate, new SqlParameter[0]);
                sumCount += result;
            }
            if (sumCount == productInventoryDic.Count())
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="includeCommon"></param>
        /// <param name="productIds"></param>
        /// <param name="banShopIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductRepModel> GetProducts(long mallId, bool includeCommon, List<long> productIds, List<long> banShopIds = null, int pageIndex = 1, int pageSize = 20)
        {
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(t => t.MallID == mallId);
            if (includeCommon)
            {
                predicate = predicate.Or(t => t.MallID == 0 && t.ProductSource == Enum.ProductSource.PublicProduct);
            }
            if (productIds != null && productIds.Count > 0)
            {
                predicate = predicate.And(t => productIds.Contains(t.ID));
            }
            predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale && t.Status == Mc.Mall.Enum.Status.Normal);
            predicate = predicate.And(t => !t.PutawayStartTime.HasValue || (t.PutawayStartTime.HasValue && t.PutawayStartTime < DateTime.Now));
            predicate = predicate.And(t => !t.PutawayEndTime.HasValue || (t.PutawayEndTime.HasValue && t.PutawayEndTime > DateTime.Now));

            if (banShopIds != null && banShopIds.Count > 0)
            {
                predicate = predicate.And(t => !banShopIds.Contains(t.ShopID));
            }

            Expression<Func<Product, ProductRepModel>> fieldPredicate = x => new ProductRepModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                DeliverType = x.DeliverType,
                Unit = x.Unit,
                Bonus = x.Bonus,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                ProductPrepaidType = x.ProductPrepaidType,
                SellingPoints = x.SellingPoints,
                StoreCount = x.StoreCount,
                Rank = x.Rank
            };
            return readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(x => x.Rank).Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(fieldPredicate).ToList();
        }

        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="banShopIds"></param>
        /// <returns></returns>
        public ProductRepModel GetProduct(long mallId, long productId, bool checkStatus = true)
        {
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(t => t.MallID == mallId && t.ID == productId);
            if (checkStatus)
            {
                predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale);
                predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale && t.Status == Status.Normal);
            }
            predicate = predicate.And(t => !t.PutawayStartTime.HasValue || (t.PutawayStartTime.HasValue && t.PutawayStartTime < DateTime.Now));
            predicate = predicate.And(t => !t.PutawayEndTime.HasValue || (t.PutawayEndTime.HasValue && t.PutawayEndTime > DateTime.Now));
            Expression<Func<Product, ProductRepModel>> fieldPredicate = x => new ProductRepModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                DeliverType = x.DeliverType,
                Unit = x.Unit,
                Bonus = x.Bonus,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                ProductPrepaidType = x.ProductPrepaidType,
                SellingPoints = x.SellingPoints,
                StoreCount = x.StoreCount,
                Rank = x.Rank
            };

            return readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Select(fieldPredicate).FirstOrDefault();
        }

        public List<ProductRepModel> GetProduct(long mallId, List<long> productIdList, bool checkStatus = true)
        {
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(t => t.MallID == mallId && productIdList.Contains(t.ID));
            if (checkStatus)
            {
                predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale);
                predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale && t.Status == Status.Normal);
                predicate = predicate.And(t => !t.PutawayStartTime.HasValue || (t.PutawayStartTime.HasValue && t.PutawayStartTime < DateTime.Now));
                predicate = predicate.And(t => !t.PutawayEndTime.HasValue || (t.PutawayEndTime.HasValue && t.PutawayEndTime > DateTime.Now));
            }
            Expression<Func<Product, ProductRepModel>> fieldPredicate = x => new ProductRepModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                DeliverType = x.DeliverType,
                Unit = x.Unit,
                Bonus = x.Bonus,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                ProductPrepaidType = x.ProductPrepaidType,
                SellingPoints = x.SellingPoints,
                StoreCount = x.StoreCount,
                Rank = x.Rank
            };

            return readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Select(fieldPredicate).ToList();
        }

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="includeCommon"></param>
        /// <param name="productIds"></param>
        /// <param name="banShopIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public Tuple<long, List<ProductRepModel>> GetProducts(long mallId, bool includeCommon, long shopId, string productName, List<long> banShopIds = null, int pageIndex = 1, int pageSize = 20)
        {
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(t => t.MallID == mallId);
            if (includeCommon)
            {
                predicate = predicate.Or(t => t.MallID == 0 && t.ProductSource == Enum.ProductSource.PublicProduct);
            }

            predicate = predicate.And(t => t.OnSaleStatus == Enum.OnSaleStatus.OnSale && t.Status == Mc.Mall.Enum.Status.Normal);
            predicate = predicate.And(t => !t.PutawayStartTime.HasValue || (t.PutawayStartTime.HasValue && t.PutawayStartTime < DateTime.Now));
            predicate = predicate.And(t => !t.PutawayEndTime.HasValue || (t.PutawayEndTime.HasValue && t.PutawayEndTime > DateTime.Now));

            if (banShopIds != null && banShopIds.Count > 0)
            {
                predicate = predicate.And(t => !banShopIds.Contains(t.ShopID));
            }
            if (shopId > 0)
            {
                predicate = predicate.And(t => t.ShopID == shopId);
            }
            if (!string.IsNullOrWhiteSpace(productName))
            {
                predicate = predicate.And(t => t.Name.Contains(productName));
            }

            Expression<Func<Product, ProductRepModel>> fieldPredicate = x => new ProductRepModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                DeliverType = x.DeliverType,
                Unit = x.Unit,
                Bonus = x.Bonus,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                ProductPrepaidType = x.ProductPrepaidType,
                SellingPoints = x.SellingPoints,
                StoreCount = x.StoreCount,
                Rank = x.Rank
            };
            List<ProductRepModel> list = new List<ProductRepModel>();
            if (pageIndex <= 0)
            {
                list = readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(x => x.Rank).Select(fieldPredicate).ToList();
            }
            else
            {
                list = readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(x => x.Rank).Skip((pageIndex - 1) * pageSize).Take(pageSize).Select(fieldPredicate).ToList();
            }
            var count = readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Count(predicate);
            return new Tuple<long, List<ProductRepModel>>(count, list);
        }


        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="includeCommon"></param>
        /// <param name="productIds"></param>
        /// <param name="banShopIds"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductRepModel> GetProductByIds( List<long> productIds)
        {
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(t => productIds.Contains(t.ID));

            Expression<Func<Product, ProductRepModel>> fieldPredicate = x => new ProductRepModel
            {
                ID = x.ID,
                Name = x.Name,
                Code = x.Code,
                MallID = x.MallID,
                ShopID = x.ShopID,
                DeliverType = x.DeliverType,
                Unit = x.Unit,
                Bonus = x.Bonus,
                MarketPrice = x.MarketPrice,
                Price = x.Price,
                ProductPrepaidType = x.ProductPrepaidType,
                SellingPoints = x.SellingPoints,
                StoreCount = x.StoreCount,
                Rank = x.Rank
            };
            return readOnlyContext.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(x => x.Rank).Select(fieldPredicate).ToList();
        }
    }
}
