using EntityFramework.Repository;
using Mall.Entity;
using Mallcoo.Lib.Enum;
using MongoDB.Driver.Builders;
using MongoDB.Repository;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository
{
    /// <summary>
    /// 商品
    /// </summary>
    public class ProductRepository : EFRepository<Product, long>
    {
        public readonly Expression<Func<Product, ProductSerchRepModel>> fieldPredicate = t => new ProductSerchRepModel
        {
            ID = t.ID,
            Code = t.Code,
            MallID = t.MallID,
            MarketPrice = t.MarketPrice,
            Name = t.Name,
            Price = t.Price,
            Bonus = t.Bonus,
            ShopID = t.ShopID,
        };

        public ProductRepository(DbContext context, IReadOnlyList<DbContext> readOnlyContextList)
            : base(context, readOnlyContextList)
        {

        }

        #region Init
        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();
        #endregion

        #region 商品列表
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="typeId">排序ID（1：新品，101：上架时间降序，102：上架时间升序，201：价格降序，202：价格升序，301：积分降序，302：积分升序）</param>
        /// <param name="productIds"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="pNameLike">商品名称模糊匹配</param>
        /// <param name="customerCategoryId">商品分类ID</param>
        /// <param name="page">总页数</param>
        /// <param name="iCan">我能兑换</param>
        /// <param name="myBonus">我当前的总积分</param>
        /// <param name="banShopIds">禁用商户id集合</param>
        /// <param name="moneyOffProductIds">满减活动选择的商品id集合</param>
        /// <param name="ps3tpList">支持的第三方渠道商品</param>
        /// <returns></returns>
        public IEnumerable<Product> GetList(long mid, out int page, long? customerCategoryId, List<long> productIds = null, int typeId = 1, int pi = 1, int ps = 10
            , string pNameLike = null, bool iCan = false, decimal myBonus = 0, long? sid = null, bool miniIndex = false, List<long> shopIds = null
            , bool includeCommon = true, IEnumerable<long> banShopIds = null, List<long> moneyOffProductIds = null, List<long> hideMapProductIds = null, List<ProductSource3TP> ps3tpList = null, long productID = 0, int sourceType = 0)
        {
            DateTime nowTime = DateTime.Now;
            IQueryable<Product> productListCursor = null;
            shopIds = shopIds ?? new List<long>();
            moneyOffProductIds = moneyOffProductIds ?? new List<long>();
            var isHaveShopIds = shopIds.Count > 0;
            var isHaveMoneyOffProductIds = moneyOffProductIds.Count > 0;
            bool isUsePcl = mallConfigRep.IsUsePCLByMallID(mid);
            if (isUsePcl && includeCommon)
            {
                productListCursor = base.GetList(x => (x.MallID == mid || (x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct && ps3tpList.Contains(x.ProductSource3TP))), readPreference: ReadPreference.Secondary);
            }
            else
            {
                productListCursor = GetQueryByMoneyOff(mid, isUsePcl, shopIds, moneyOffProductIds);
                if (productListCursor == null)
                {
                    productListCursor = base.GetList(x => x.MallID == mid, readPreference: ReadPreference.Secondary);
                }
            }
            productListCursor = productListCursor.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.OnSaleStatus == Enum.OnSaleStatus.OnSale
            && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
            && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide)));
            if (sid.HasValue && sid.Value > 0 && productID <= 0)
            {
                productListCursor = productListCursor.Where(x => x.ShopID == sid);
            }
            if (sourceType == 1)
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut);
            }
            else
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType != ProductPrepaidType.TakeOut);
            }
            if (!string.IsNullOrWhiteSpace(pNameLike))
            {
                // 注：ef驱动不能将此写法转换为sql语句
                //productListCursor = productListCursor.Where(x => x.Name.IndexOf(pNameLike, StringComparison.CurrentCultureIgnoreCase) != -1);
                productListCursor = productListCursor.Where(x => x.Name.Contains(pNameLike));
            }

            //过滤禁用的商户商品
            if (banShopIds != null && banShopIds.Count() > 0)
            {
                productListCursor = productListCursor.Where(x => !banShopIds.Contains(x.ShopID));
            }

            #region 商品分组
            if ((customerCategoryId.HasValue && customerCategoryId.Value > 0) || miniIndex)//小程序首页瀑布流时，必须校验productIds
            {
                if (productIds != null)
                {
                    productListCursor = productListCursor.Where(x => productIds.Contains(x.ID));
                }
                else
                {
                    productListCursor = new List<Product>().AsQueryable();
                }
            }
            #endregion
            ///先临时处理一下，主要是为了过滤公共商品库隐藏功能
            if (productIds != null && productIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => productIds.Contains(x.ID));
            }

            // 如果是获取全部商品的时候需要处理一下隐藏的id,这种处理方式有问题,后期需要处理
            if (hideMapProductIds != null && hideMapProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !hideMapProductIds.Contains(x.ID));
            }


            #region 我能兑换
            if (iCan)
            {
                productListCursor = productListCursor.Where(x => x.Bonus <= myBonus || !x.Bonus.HasValue);
            }
            #endregion

            #region 排序
            if (productID > 0 && sid.HasValue && sid.Value > 0)
            {
                productListCursor = GetListSort(productListCursor, sid.Value);
            }
            else if (sid.HasValue && sid.Value > 0)
            {
                productListCursor = GetListSort(productListCursor, mid, typeId);
            }
            else
            {
                productListCursor = GetListSortByMall(productListCursor, mid, typeId);
            }


            #endregion

            page = productListCursor.Count() / ps + 1;
            if (pi <= 0) { pi = 1; }
            return productListCursor.Skip(ps * (pi - 1)).Take(ps).ToList();
        }

        /// <summary>
        /// /
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="customerCategoryId"></param>
        /// <param name="productIds"></param>
        /// <param name="typeId"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="pNameLike"></param>
        /// <param name="iCan"></param>
        /// <param name="myBonus"></param>
        /// <param name="sid"></param>
        /// <param name="miniIndex"></param>
        /// <param name="shopIds"></param>
        /// <param name="includeCommon"></param>
        /// <param name="banShopIds"></param>
        /// <param name="moneyOffProductIds"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="ps3tpList"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public IQueryable<Product> GetQuery(long mid, long? customerCategoryId, List<long> productIds = null, int typeId = 1, int pi = 1, int ps = 10
          , string pNameLike = null, bool iCan = false, decimal myBonus = 0, long? sid = null, bool miniIndex = false, List<long> shopIds = null
          , bool includeCommon = true, IEnumerable<long> banShopIds = null, List<long> moneyOffProductIds = null, List<long> hideMapProductIds = null, List<ProductSource3TP> ps3tpList = null, long productID = 0, int sourceType = 0)
        {
            DateTime nowTime = DateTime.Now;
            IQueryable<Product> productListCursor = null;
            shopIds = shopIds ?? new List<long>();
            moneyOffProductIds = moneyOffProductIds ?? new List<long>();
            var isHaveShopIds = shopIds.Count > 0;
            var isHaveMoneyOffProductIds = moneyOffProductIds.Count > 0;
            bool isUsePcl = mallConfigRep.IsUsePCLByMallID(mid);
            if (isUsePcl && includeCommon)
            {
                productListCursor = base.GetList(x => (x.MallID == mid || (x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct && ps3tpList.Contains(x.ProductSource3TP))), readPreference: ReadPreference.Secondary);
            }
            else
            {
                productListCursor = GetQueryByMoneyOff(mid, isUsePcl, shopIds, moneyOffProductIds);
                if (productListCursor == null)
                {
                    productListCursor = base.GetList(x => x.MallID == mid, readPreference: ReadPreference.Secondary);
                }
            }
            if (sourceType == 1)
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut);
            }
            else
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType != ProductPrepaidType.TakeOut);
            }
            productListCursor = productListCursor.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.OnSaleStatus == Enum.OnSaleStatus.OnSale
            && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
            && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide)));
            if (sid.HasValue && sid.Value > 0 && productID <= 0)
            {
                productListCursor = productListCursor.Where(x => x.ShopID == sid);
            }
            if (!string.IsNullOrWhiteSpace(pNameLike))
            {
                // 注：ef驱动不能将此写法转换为sql语句
                //productListCursor = productListCursor.Where(x => x.Name.IndexOf(pNameLike, StringComparison.CurrentCultureIgnoreCase) != -1);
                productListCursor = productListCursor.Where(x => x.Name.Contains(pNameLike));
            }

            //过滤禁用的商户商品
            if (banShopIds != null && banShopIds.Count() > 0)
            {
                productListCursor = productListCursor.Where(x => !banShopIds.Contains(x.ShopID));
            }

            //商品分组
            if ((customerCategoryId.HasValue && customerCategoryId.Value > 0) || miniIndex)//小程序首页瀑布流时，必须校验productIds
            {
                if (productIds != null)
                {
                    productListCursor = productListCursor.Where(x => productIds.Contains(x.ID));
                }
                else
                {
                    productListCursor = new List<Product>().AsQueryable();
                }
            }

            ///先临时处理一下，主要是为了过滤公共商品库隐藏功能
            if (productIds != null && productIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => productIds.Contains(x.ID));
            }

            // 如果是获取全部商品的时候需要处理一下隐藏的id,这种处理方式有问题,后期需要处理
            if (hideMapProductIds != null && hideMapProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !hideMapProductIds.Contains(x.ID));
            }


            // 我能兑换
            if (iCan)
            {
                productListCursor = productListCursor.Where(x => x.Bonus <= myBonus || !x.Bonus.HasValue);
            }
            return productListCursor;
        }



        /// <summary>
        /// 满减活动条件过滤
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isUsePcl"></param>
        /// <param name="shopIds"></param>
        /// <param name="moneyOffProductIds"></param>
        /// <returns></returns>
        private IQueryable<Product> GetQueryByMoneyOff(long mid, bool isUsePcl, List<long> shopIds, List<long> moneyOffProductIds)
        {
            IQueryable<Product> productListCursor = null;
            var isHaveShopIds = shopIds.Count > 0;
            var isHaveMoneyOffProductIds = moneyOffProductIds.Count > 0;
            if (isHaveShopIds && !isHaveMoneyOffProductIds)
            {
                productListCursor = base.GetList(x => x.MallID == mid && shopIds.Contains(x.ShopID), readPreference: ReadPreference.Secondary);
            }
            else if (!isHaveShopIds && isHaveMoneyOffProductIds)
            {
                //满减仅选择商品时支持 公共商品库
                productListCursor = base.GetList(x => (x.MallID == mid || (x.MallID == 0 && x.ProductSource == ProductSource.PublicProduct && isUsePcl)) && moneyOffProductIds.Contains(x.ID), readPreference: ReadPreference.Secondary);
            }
            else if (isHaveShopIds && isHaveMoneyOffProductIds)
            {
                productListCursor = base.GetList(x => (x.MallID == mid || (x.MallID == 0 && x.ProductSource == ProductSource.PublicProduct && isUsePcl)) && (shopIds.Contains(x.ShopID) || moneyOffProductIds.Contains(x.ID)), readPreference: ReadPreference.Secondary);
            }
            return productListCursor;
        }


        #endregion

        #region 获取商品列表的排序

        /// <summary>
        /// 按照商户以及商户的rank 
        /// </summary>
        /// <param name="productListCursor"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        public IQueryable<Product> GetListSort(IQueryable<Product> productListCursor, long sid)
        {
            //按照商品配置的“Rank”排序
            return productListCursor.OrderByDescending(x => x.ShopID == sid).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank).ThenByDescending(o => o.ID);
        }
        /// <summary>
        /// 获取商品列表的排序 - 仅商户的商品列表
        /// </summary>
        /// <param name="productListCursor">商品列表查询的mysql游标</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="typeId">排序方式</param>
        /// <returns></returns>
        public IQueryable<Product> GetListSort(IQueryable<Product> productListCursor, long mallID, int typeId = 1)
        {
            switch (typeId)
            {
                case 1:
                    //按照商品配置的“Rank”排序
                    productListCursor = productListCursor.OrderByDescending(o => o.Rank).ThenByDescending(o => o.ID);
                    break;
                case 101:
                    //按照商品配置的“上架时间”降序
                    productListCursor = productListCursor.OrderByDescending(o => o.OnSaleTime).ThenByDescending(o => o.Rank);
                    break;
                case 102:
                    //按照商品配置的“上架时间”升序
                    productListCursor = productListCursor.OrderBy(o => o.OnSaleTime).ThenByDescending(o => o.Rank);
                    break;
                case 201:
                    //按价格排序（降序）时，先排价格再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderByDescending(o => o.Price).ThenByDescending(o => o.Rank);
                    break;
                case 202:
                    //按价格排序（升序）时，先排价格再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderBy(o => o.Price).ThenByDescending(o => o.Rank);
                    break;
                case 301:
                    //按积分降序排列，再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderByDescending(o => o.Bonus).ThenByDescending(o => o.Rank);
                    break;
                case 302:
                    //按积分升序排列，再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderBy(o => o.Bonus).ThenByDescending(o => o.Rank);
                    break;
                case 401:
                    //按照商品的销量 降序
                    productListCursor = productListCursor.OrderByDescending(o => o.SaleCount).ThenByDescending(o => o.Rank);
                    break;
                case 402:
                    //按照商品的销量 升序
                    productListCursor = productListCursor.OrderBy(o => o.SaleCount).ThenByDescending(o => o.Rank);
                    break;
            }

            return productListCursor;
        }

        /// <summary>
        /// 获取商品列表的排序 - 其它的商品列表、瀑布流
        /// </summary>
        /// <param name="productListCursor"></param>
        /// <param name="mallID"></param>
        /// <param name="typeId"></param>
        /// <returns></returns>
        public IQueryable<Product> GetListSortByMall(IQueryable<Product> productListCursor, long mallID, int typeId = 1)
        {
            switch (typeId)
            {
                case 1:
                    //按照商品配置的“RankByMall”,“Rank”排序
                    productListCursor = productListCursor.OrderByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank).ThenByDescending(o => o.ID);
                    break;
                case 101:
                    //按照商品配置的“上架时间”降序
                    productListCursor = productListCursor.OrderByDescending(o => o.OnSaleTime).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 102:
                    //按照商品配置的“上架时间”升序
                    productListCursor = productListCursor.OrderBy(o => o.OnSaleTime).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 201:
                    //按价格排序（降序）时，先排价格再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderByDescending(o => o.Price).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 202:
                    //按价格排序（升序）时，先排价格再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderBy(o => o.Price).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 301:
                    //按积分降序排列，再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderByDescending(o => o.Bonus).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 302:
                    //按积分升序排列，再排权重
                    productListCursor = SetValidSalePrice(productListCursor, mallID);
                    productListCursor = productListCursor.OrderBy(o => o.Bonus).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 401:
                    //按照商品的销量 降序
                    productListCursor = productListCursor.OrderByDescending(o => o.SaleCount).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
                case 402:
                    //按照商品的销量 升序
                    productListCursor = productListCursor.OrderBy(o => o.SaleCount).ThenByDescending(o => o.RankByMall).ThenByDescending(o => o.Rank);
                    break;
            }

            return productListCursor;
        }
        #endregion

        #region 重置售卖价格，从productSpecExpenses获取实际售卖价格
        /// <summary>
        /// 重置售卖价格，从productSpecExpenses获取实际售卖价格
        /// </summary>
        /// <param name="productList"></param>
        /// <param name="mid"></param>
        private IQueryable<Product> SetValidSalePrice(IQueryable<Product> _productList, long mid)
        {
            //TODO：Take(999) 肯定会导致排序有问题，但暂时没有好方法，也为了防止给mysql的压力过大
            List<Product> productToSet = _productList.Take(999).ToList();

            IEnumerable<long> productToResetIDs = productToSet.Select(x => x.ID).Distinct();

            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;

            using (UnitOfWork work = new UnitOfWork())
            {
                //获取商品对应的规格
                specList = work.ProductSpecRep.GetListByProductIDs(productToResetIDs).ToList();

                //获取商品对应的售价体系
                specExpensesList = work.ProductSpecExpensesRep.GetListByProductIDs(mid, productToResetIDs).ToList();
            }


            #region 默认售价
            foreach (var product in productToSet)
            {
                var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                if (specExpensesDefault != null)
                {
                    product.MarketPrice = specExpensesDefault.MarketPrice;
                    product.Price = specExpensesDefault.Price;
                    product.Bonus = specExpensesDefault.Points;
                }
            }
            #endregion

            return productToSet.AsQueryable();
        }
        #endregion

        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Product Get(long id)
        {
            return base.Get(x => x.ID == id);
        }

        /// <summary>
        /// 根据商品Id集合获取对应的商品列表（正常的、处于售卖状态的、若有上下架时间则在区间中的商品）
        /// </summary>
        /// <param name="ids">商品Id集合</param>
        /// <returns></returns>
        public IQueryable<Product> GetListByIds(IEnumerable<long> ids)
        {
            DateTime nowTime = DateTime.Now;
            //var pList = base.GetList(x => ids.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OnSaleStatus == Enum.OnSaleStatus.OnSale);
            //return pList;
            var productList = base.GetList(x => ids.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OnSaleStatus == Enum.OnSaleStatus.OnSale && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime) && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime));
            return productList;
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
        /// 获取享库存商品
        /// </summary>
        /// <param name="productIds"></param>
        /// <param name="mallId"></param>
        /// <param name="sortType"></param>
        /// <returns></returns>
        public IEnumerable<Product> GetXKCUNProducts(List<long> productIds, long mallId, int sortType = 1)
        {
            var query = base.GetList(x => x.ProductSource3TP == Enum.ProductSource3TP.XKCUN && productIds.Contains(x.ID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OnSaleStatus == Enum.OnSaleStatus.OnSale);
            query = GetListSort(query, mallId, sortType);
            return query;
        }


        /// <summary>
        /// 新商品搜索
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isPcl"></param>
        /// <param name="source3TPs"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="sortType"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="keyword"></param>
        /// <param name="banShopIds"></param>
        /// <param name="shopIds"></param>
        /// <returns></returns>
        public Tuple<List<ProductSerchRepModel>, int> Search(UnitOfWork work,long mid, bool isPcl, List<ProductSource3TP> source3TPs, List<long> hideMapProductIds = null, int sortType = 1, int pi = 1, int ps = 10
            , string keyword = null, List<long> banShopIds = null, List<long> shopIds = null, int sourceType = 0)
        {
            IQueryable<Product> productListCursor = GetSearchFilter(work,mid, isPcl, source3TPs, hideMapProductIds, sortType, keyword, banShopIds, shopIds, sourceType: sourceType);

            int total = productListCursor.Count();
            var list = productListCursor.Select(fieldPredicate).Skip(ps * (pi - 1)).Take(ps).ToList();
            return new Tuple<List<ProductSerchRepModel>, int>(list, total);
        }

        /// <summary>
        /// 通过搜索商品查询商户ID
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isPcl"></param>
        /// <param name="source3TPs"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="sortType"></param>
        /// <param name="count"></param>
        /// <param name="keyword"></param>
        /// <param name="banShopIds"></param>
        /// <returns></returns>
        public List<long> SearchShopID(UnitOfWork work, long mid, bool isPcl, List<ProductSource3TP> source3TPs, List<long> hideMapProductIds, int sortType, int count, string keyword, List<long> banShopIds, DeliveryChannelType platform = 0)
        {
            IQueryable<Product> productListCursor = GetSearchFilter(work,mid, isPcl, source3TPs, hideMapProductIds, sortType, keyword, banShopIds,platform: platform);
            return productListCursor.Select(x => x.ShopID).Distinct().Take(count).ToList();
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isPcl"></param>
        /// <param name="source3TPs"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="sortType"></param>
        /// <param name="keyword"></param>
        /// <param name="banShopIds"></param>
        /// <returns></returns>
        public IQueryable<Product> GetSearchFilter(UnitOfWork work,long mid, bool isPcl, List<ProductSource3TP> source3TPs, List<long> hideMapProductIds, int sortType, string keyword, List<long> banShopIds, List<long> shopIds = null, int sourceType = 0, DeliveryChannelType platform=0)
        {
            DateTime nowTime = DateTime.Now;
            IQueryable<Product> productListCursor = null;
            if (isPcl)
            {
                productListCursor = base.GetList(x => (x.MallID == mid || (x.MallID == 0 && x.ProductSource == Enum.ProductSource.PublicProduct && source3TPs.Contains(x.ProductSource3TP))), readPreference: ReadPreference.Secondary);
            }
            else
            {
                productListCursor = base.GetList(x => x.MallID == mid, readPreference: ReadPreference.Secondary);
            }


            if (shopIds != null && shopIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => shopIds.Contains(x.ShopID));
            }

            productListCursor = productListCursor.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.OnSaleStatus == Enum.OnSaleStatus.OnSale
            && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
            && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide)));

            if (sourceType == 1)
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType == ProductPrepaidType.TakeOut);
            }
            else
            {
                productListCursor = productListCursor.Where(x => x.ProductPrepaidType != ProductPrepaidType.TakeOut);
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                productListCursor = productListCursor.Where(x => x.Name.Contains(keyword));
            }

            //过滤禁用的商户商品
            if (banShopIds != null && banShopIds.Count() > 0)
            {
                productListCursor = productListCursor.Where(x => !banShopIds.Contains(x.ShopID));
            }

            // 如果是获取全部商品的时候需要处理一下隐藏的id,这种处理方式有问题,后期需要处理
            if (hideMapProductIds != null && hideMapProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !hideMapProductIds.Contains(x.ID));
            }
            if (platform == DeliveryChannelType.TiktokApplet)
            {
                productListCursor = from a in productListCursor
                        join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsEnumerable()
                        on a.ID equals b.ProductID
                        where b.ChannelType == DeliveryChannelType.TiktokApplet && b.Status == Status.Normal && !b.IsDeleted
                        select a;
            }
            else
            {
                productListCursor = from a in productListCursor
                                    join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsEnumerable()
                        on a.ID equals b.ProductID into g
                        from d in g.DefaultIfEmpty()
                        where d == null
                        select a;
            }
            return GetListSortByMall(productListCursor, mid, sortType);
        }


        /// <summary>
        ///  颐堤港定制
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="sortType">1 销量，2 上架时间</param>
        /// <param name="defultProductIds"></param>
        /// <param name="banShopIds"></param>
        /// <param name="filterProductIds"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public IEnumerable<Product> GetList(long mid, long shopId, int sortType, List<long> defultProductIds = null,
        List<long> filterProductIds = null, List<long> banShopIds = null, List<long> hideMapProductIds = null, int skip = 1, int take = 10)
        {
            DateTime nowTime = DateTime.Now;
            IQueryable<Product> productListCursor = base.GetList(x => x.MallID == mid, readPreference: ReadPreference.Secondary);

            //过滤禁用的商户商品
            if (banShopIds != null && banShopIds.Count() > 0)
            {
                productListCursor = productListCursor.Where(x => !banShopIds.Contains(x.ShopID));
            }

            ///若是默认的商品 不过滤商品的状态
            if (defultProductIds != null && defultProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => defultProductIds.Contains(x.ID));
            }
            else
            {
                productListCursor = productListCursor.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductPrepaidType != ProductPrepaidType.TakeOut
             && x.OnSaleStatus == Enum.OnSaleStatus.OnSale
             && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
             && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide)));

            }
            if (filterProductIds != null && filterProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !filterProductIds.Contains(x.ID));
            }
            //若是默认的商品 不过滤
            if ((defultProductIds == null || defultProductIds.Count == 0) && hideMapProductIds != null && hideMapProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !hideMapProductIds.Contains(x.ID));
            }
            if (shopId > 0)
            {
                productListCursor = productListCursor.Where(x => x.ShopID == shopId);
            }

            //上新截止昨日（特殊逻辑）
            if (sortType == 101)
            {
                var _nowTime = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day);
                _nowTime = _nowTime.AddSeconds(-1);
                productListCursor = productListCursor.Where(x => x.OnSaleTime <= _nowTime);
            }

            productListCursor = GetListSortByMall(productListCursor, mid, sortType);
            return productListCursor.Skip(skip).Take(take).ToList();
        }

        /// <summary>
        /// 返回搜索结果 IQueryable
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="shopId"></param>
        /// <param name="defultProductIds"></param>
        /// <param name="filterProductIds"></param>
        /// <param name="banShopIds"></param>
        /// <param name="hideMapProductIds"></param>
        /// <returns></returns>
        public IQueryable<Product> GetList(long mid, long shopId, List<long> defultProductIds = null,
      List<long> filterProductIds = null, List<long> banShopIds = null, List<long> hideMapProductIds = null)
        {
            DateTime nowTime = DateTime.Now;
            IQueryable<Product> productListCursor = base.GetList(x => x.MallID == mid, readPreference: ReadPreference.Secondary); ;

            //过滤禁用的商户商品
            if (banShopIds != null && banShopIds.Count() > 0)
            {
                productListCursor = productListCursor.Where(x => !banShopIds.Contains(x.ShopID));
            }

            ///若是默认的商品 不过滤商品的状态
            if (defultProductIds != null && defultProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => defultProductIds.Contains(x.ID));
            }
            else
            {
                productListCursor = productListCursor.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ProductPrepaidType != ProductPrepaidType.TakeOut
             && x.OnSaleStatus == Enum.OnSaleStatus.OnSale
             && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime || (x.PutawayStartTime > nowTime && !x.BeforeStartTimeHide))
             && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime || (x.PutawayEndTime < nowTime && !x.OverEndTimeHide)));

            }
            if (filterProductIds != null && filterProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !filterProductIds.Contains(x.ID));
            }
            //若是默认的商品 不过滤
            if ((defultProductIds == null || defultProductIds.Count == 0) && hideMapProductIds != null && hideMapProductIds.Count > 0)
            {
                productListCursor = productListCursor.Where(x => !hideMapProductIds.Contains(x.ID));
            }
            if (shopId > 0)
            {
                productListCursor = productListCursor.Where(x => x.ShopID == shopId);
            }
            return productListCursor;
        }

    }
}
