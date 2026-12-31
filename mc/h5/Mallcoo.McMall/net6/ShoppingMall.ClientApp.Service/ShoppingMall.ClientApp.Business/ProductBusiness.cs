
using Mc.Mall.Enum;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using System.Transactions;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Group;
using ShoppingMall.ClientApp.ServiceModel.Distribution;
using MongoDB.Driver;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.General;
using ShoppingMall.Entity.Store;
using System.Security.Cryptography;
using TransactionOptions = System.Transactions.TransactionOptions;
using System.Data.Entity;
using ShoppingMall.ClientApp.Business.ProductPromotion;
using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using Newtonsoft.Json;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 商品信息
    /// </summary>
    public class ProductBusiness
    {
        #region GetInstance

        private static Lazy<ProductBusiness> _instance = new Lazy<ProductBusiness>(() => new ProductBusiness());
        public static ProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        private ProductBusiness() { }
        #endregion


        #region Init
        PhotoRepository PhotoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        DeliverTemplateRepository DeliverTemplateRep
        {
            get { return RepositoryContainer.Resolve<DeliverTemplateRepository>(); }
        }

        CategoryCustomerRepository cateRep
        {
            get { return RepositoryContainer.Resolve<CategoryCustomerRepository>(); }
        }

        ProductCategoryMapRepository proCateMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        UserGetProductRecordRepository userGetProductRecordRep
        {
            get { return RepositoryContainer.Resolve<UserGetProductRecordRepository>(); }
        }
        UserGetProductRecordForPeriodRepository ugprRfpRep
        {
            get { return RepositoryContainer.Resolve<UserGetProductRecordForPeriodRepository>(); }
        }
        MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();

        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        ProductExpandRepository expandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        /// <summary>
        /// 商品自提配置
        /// </summary>
        ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        /// <summary>
        /// 适用商户
        /// </summary>
        SuitShopRepository suitShopRep => RepositoryContainer.Resolve<SuitShopRepository>();

        /// <summary>
        /// 会员权益活动
        /// </summary>
        MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 商品同步配置仓储
        /// </summary>
        private General.GeneralRepository.ProductSyncConfigRepository ProductSyncConfigRep => RepositoryContainer.Resolve<General.GeneralRepository.ProductSyncConfigRepository>();

        /// <summary>
        /// 商户自提预约时间配置
        /// </summary>
        private ShopPickUpTimeConfigRepository shopPickUpTimeConfigRep => RepositoryContainer.Resolve<ShopPickUpTimeConfigRepository>();


        /// <summary>
        /// 公共商品库同步配置
        /// </summary>
        ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository>();

        private Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        #endregion

        #region 获取该商品的限购数量
        /// <summary>
        /// 获取该商品的限购数量 - 未剔除掉购物车的数量
        /// </summary>
        /// <param name="hasQtyLimit">是否限购</param>
        /// <param name="qtyLimit">限购数量</param>
        /// <param name="storeCount">商品库存总数</param>
        /// <param name="isIncludeShoppingCart">如果true,则表示需要剔除掉已经加入购物车的数量</param>
        /// <returns></returns>
        public int GetQtyLimit(bool hasQtyLimit, int qtyLimit, QtyLimitTypeEnum QtyLimitType, PeriodLimitTypeEnum PeriodLimitType, long storeCount, long mid, long pid, long? uid, bool isIncludeShoppingCart = false, bool isjudgeStoreCount = true)
        {
            //默认限购数量
            var defaultQtyLimit = int.Parse(System.Configuration.ConfigurationManager.AppSettings["ProductQtyLimit"]);
            if (hasQtyLimit)
            {
                if (qtyLimit > 0)
                {
                    #region 获取用户已经购买的数量

                    var boughtCount = 0;
                    var joinInShoppingCart = 0;
                    if (uid.HasValue && uid.Value > 0)
                    {
                        #region  获取用户已经购买的数量

                        if (QtyLimitType == QtyLimitTypeEnum.TotalLimit)
                        {
                            boughtCount = userGetProductRecordRep.GetByProduct(mid, uid.Value, pid)?.Count ?? 0;
                        }
                        else if (QtyLimitType == QtyLimitTypeEnum.PeriodLimit)
                        {
                            boughtCount = ugprRfpRep.GetByProduct(mid, uid.Value, pid, GetProductRecordBusiness.GetInstance.GetPeriodLimitTime(DateTime.Now, PeriodLimitType), PeriodLimitType)?.Count ?? 0;
                        }

                        #endregion

                        #region 获取已经加入购物车的数量

                        if (isIncludeShoppingCart)
                        {
                            joinInShoppingCart = ShoppingCartBusiness.GetInstance.CountByUserOfProductId(uid.Value, mid, pid);
                        }

                        #endregion
                    }

                    #endregion

                    defaultQtyLimit = qtyLimit - boughtCount - joinInShoppingCart;//商品限购总数量-[已经购买的数量]-[加入购物车的数量]
                    if (isjudgeStoreCount)
                    {
                        //该商品限购开关打开，且限购数量大于0，且商品库存总数大于限购数量，则为该商品填写的限购数量
                        if (defaultQtyLimit > storeCount)
                        {
                            defaultQtyLimit = (int)storeCount;
                        }
                    }
                }
            }
            else
            {
                //不限购的商品（只要库存低于默认限购数量，则将该商品的默认限购数量改为当前库存）
                if (defaultQtyLimit < 0 || defaultQtyLimit > storeCount)
                {
                    defaultQtyLimit = (int)storeCount;
                }
            }
            return defaultQtyLimit;
        }

        #endregion

        /// <summary>
        /// 商品信息列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="typeId">排序ID（1：新品，201：价格降序，202：价格升序，301：积分降序，302：积分升序）</param>
        /// <param name="banShopIds">禁用商户列表</param>
        /// <returns></returns>
        public List<Product> GetList(UnitOfWork work, long mid, out int page, long? customerCategoryId, int typeId = 1, int pi = 1, int ps = 10, string pNameLike = null
            , bool iCan = false, decimal myBonus = 0, long? sid = null, bool miniIndex = false, int categoryType = 1, long parentCategoryID = 0
            , List<long> refIds = null, RefType refType = RefType.MoneyOff, long productID = 0, DeliveryChannelType platform = 0, int sourceType = 0, MallConfig mallConfig = null, int bonusFilterType = 0)
        {

            List<long> mapProductIds = null;
            List<ProductCategoryMap> mapList = null;
            //获取参与活动的商户Id 或者商品id集合
            Tuple<bool, List<long>, List<long>> tuple = GetJoinActItem(refIds, refType);
            bool includeCommon = tuple.Item1;
            List<long> shopIds = tuple.Item2;
            List<long> productIds = tuple.Item3;

            if (miniIndex)
            {
                #region 小程序首页瀑布流
                mapList = GetMapListByMiniIndex(mid, customerCategoryId, categoryType, parentCategoryID);
                #endregion
            }
            else if (productID > 0)
            {
                mapList = GetCommonMapListByProductId(mid, productID);
                //若该商品无同类商品，则展示该商户下商品
                if (mapList.Count == 0)
                {
                    mapList = GetMapList(mid, customerCategoryId, shopIds, pNameLike, sid);
                    productID = 0;
                }
            }
            else
            {
                #region 非 小程序首页瀑布流的其它调用
                mapList = GetMapList(mid, customerCategoryId, shopIds, pNameLike, sid);
                #endregion
            }


            List<long> hideMapProductIds = new List<long>();
            if (mapList != null)
            {
                //临时处理 限制最大获取4000条数据 后续优化调整
                mapProductIds = mapList.Select(x => x.ProductID).Distinct().OrderByDescending(x => x).Take(4000).ToList();
            }
            hideMapProductIds = GetHideMapProductIds(mid);
            //获取禁用商户列表
            var bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(mid);

            //List<ProductSource3TP> ps3tpList = ProductSyncConfigRep.Get3TPsByMallID(mid);
            List<ProductSource3TP> ps3tpList = new List<ProductSource3TP>();
            return GetProductList(work, mid, out page, customerCategoryId, mapProductIds, typeId, pi, ps, pNameLike, iCan, myBonus, sid, miniIndex, shopIds, includeCommon
                , bannedShopIds, productIds, hideMapProductIds, ps3tpList, productID, platform, sourceType: sourceType, mallConfig: mallConfig, bonusFilterType: bonusFilterType, categoryType: categoryType, parentCategoryID: parentCategoryID);
        }

        private List<Product> GetProductList(UnitOfWork work, long mid, out int page, long? customerCategoryId, List<long> mapProductIds, int typeId, int pi, int ps, string pNameLike
            , bool iCan, decimal myBonus, long? sid, bool miniIndex, List<long> shopIds, bool includeCommon, IEnumerable<long> bannedShopIds, List<long> productIds, List<long> hideMapProductIds
            , List<ProductSource3TP> ps3tpList, long productID, DeliveryChannelType platform, int sourceType = 0, MallConfig mallConfig = null, int bonusFilterType = 0, int categoryType = 1, long parentCategoryID = 0)
        {
            if (mallConfig == null)
            {
                mallConfig = mallConfigRep.Get(x => x.MallID == mid) ?? new MallConfig();
            }
            var query = work.ProductRep.GetQuery(mid, customerCategoryId, mapProductIds, typeId, pi, ps, pNameLike, iCan, myBonus, sid, miniIndex, shopIds, includeCommon, bannedShopIds, productIds, hideMapProductIds, ps3tpList, productID, sourceType: sourceType, mallConfig: mallConfig, bonusFilterType: bonusFilterType);
            if (query.Count() == 0)
            {
                page = 1;
                return new List<Product>();
            }
            if (categoryType == 2 && parentCategoryID > 0)
            {
                query = from a in query
                        join b in work.ProductCategoryRep.GetReadOnlyDbSet().AsNoTracking()
                        on a.ID equals b.ProductID
                        where b.CategoryID == parentCategoryID
                        select a;
            }
            //if (platform == DeliveryChannelType.TiktokApplet)
            //{
            //    query = from a in query
            //            join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking()
            //            on a.ID equals b.ProductID
            //            where b.ChannelType == DeliveryChannelType.TiktokApplet && b.Status == Status.Normal && !b.IsDeleted && !b.OnlyLiveBroadcast
            //            select a;
            //}
            //else
            //{
            //    query = from a in query
            //            join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking()
            //            on a.ID equals b.ProductID into g
            //            from d in g.DefaultIfEmpty()
            //            where d == null
            //            select a;
            //}

            //排序
            if (productID > 0 && sid.HasValue && sid.Value > 0)
            {
                query = work.ProductRep.GetListSort(query, sid.Value, mallConfig.GroupID);
            }
            else if (sid.HasValue && sid.Value > 0)
            {
                query = work.ProductRep.GetListSort(query, mid, typeId);
            }
            else
            {
                query = work.ProductRep.GetListSortByMall(query, mid, typeId);
            }

            page = query.Count() / ps + 1;
            if (pi <= 0) { pi = 1; }
            return query.Skip(ps * (pi - 1)).Take(ps).ToList();
        }

        /// <summary>
        /// 查找与商品相同分类的商品
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        private List<ProductCategoryMap> GetCommonMapListByProductId(long mid, long productID)
        {
            var productMap = proCateMapRep.Get(x => x.MallID == mid && x.ProductID == productID);
            var idList = productMap?.CustomerCategoryIDList ?? new List<long>();
            return proCateMapRep.GetList(x => x.MallID == mid && x.ProductID != productID && x.CustomerCategoryIDList.Any(t => idList.Contains(t)));
        }

        /// <summary>
        /// 获取隐藏展示的商品ID
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public List<long> GetHideMapProductIds(long mid)
        {
            return proCateMapRep.GetHideListByMallID(mid).Select(x => x.ProductID).Distinct().ToList();
        }



        #region 获取满减活动的Shopid
        /// <summary>
        /// 获取满减活动的Shopid
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns>item1 商户Id  item2 商品Id</returns>
        private Tuple<List<long>, List<long>> GetMoneyOffShopIDs(List<long> refIds = null, RefType refType = RefType.MoneyOff)
        {
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            if (IsMoneyOff(refIds, refType))
            {
                var _list = moneyOffRep.GetDiscountListByIDs(refIds);
                bool isAll = false;
                foreach (var item in _list)
                {
                    foreach (var it in item.MoneyOffDiscountList)
                    {
                        if (it.JoinType == MoneyOffJoinType.AllShop)
                        {
                            isAll = true;
                        }
                        else if (it.JoinType == MoneyOffJoinType.PartShop)
                        {
                            shopIds.AddRange(it.Items.Select(o => o.ShopId));
                        }
                        else if (it.JoinType == MoneyOffJoinType.ApplyProduct)
                        {
                            productIds.AddRange(it.Items.Select(o => o.ProductId));
                        }
                    }
                }
                shopIds = isAll ? null : shopIds;
            }

            return new Tuple<List<long>, List<long>>(shopIds, productIds);
        }

        private bool IsMoneyOff(List<long> refIds = null, RefType refType = RefType.MoneyOff)
        {
            if (refIds != null && refIds.Count != 0 && refType == RefType.MoneyOff)
            {
                return true;
            }
            return false;
        }
        #endregion

        #region 获取小程序首页瀑布流的商品分类集合
        /// <summary>
        /// 获取小程序首页瀑布流的商品分类集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="customerCategoryId"></param>
        /// <returns></returns>
        private List<ProductCategoryMap> GetMapListByMiniIndex(long mallID, long? customerCategoryId, int categoryType = 1, long parentCategoryID = 0)
        {
            List<ProductCategoryMap> mapList = null;

            if (categoryType == 2)
            {
                #region 首页瀑布流按一级分类展示
                if (parentCategoryID > 0)
                {
                    //获取该一级分类下有效的二级分类
                    List<CustomerCategory> categoryList = CategoryBusiness.GetInstance.GetChildrenCategoryList(mallID, parentCategoryID).ToList();

                    List<long> ccIDList = categoryList.Select(x => x.ID).ToList();

                    if (ccIDList.Count > 0)
                    {
                        mapList = proCateMapRep.GetDOLListByCIds(mallID, ccIDList);

                    }
                    else
                    {
                        mapList = new List<ProductCategoryMap>();
                    }
                }
                else
                {
                    //如果parentCategoryID=0，表示全部商品 全部不需要获取
                    //mapList = proCateMapRep.GetDOLListByCIds(mallID);
                    mapList = null;

                }

                #endregion
            }
            else
            {
                #region 首页瀑布流按精选分类展示
                if (customerCategoryId.HasValue && customerCategoryId > 0)
                {
                    mapList = proCateMapRep.GetDOLListByCIds(mallID, new List<long>() { customerCategoryId.Value });
                }
                else
                {
                    IEnumerable<long> cids = cateRep.GetChosenIDsForMall(mallID);
                    mapList = proCateMapRep.GetDOLListByCIds(mallID, cids);
                }
                #endregion
            }

            return mapList;
        }
        #endregion

        #region 获取普通的商品分类集合
        /// <summary>
        /// 获取普通的商品分类集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="customerCategoryId"></param>
        /// <param name="shopIds"></param>
        /// <param name="pNameLike"></param>
        /// <param name="sid"></param>
        /// <returns></returns>
        private List<ProductCategoryMap> GetMapList(long mallID, long? customerCategoryId, List<long> shopIds, string pNameLike = null, long? sid = null)
        {
            List<ProductCategoryMap> mapList = null;

            if (customerCategoryId.HasValue)
            {
                //IsDisplayOnList 表示可以在分类所属的商品列表中展示该商品兼容获取满减活动商品
                if (customerCategoryId.Value == -1 || (customerCategoryId.Value == 0 && (!string.IsNullOrEmpty(pNameLike)
                    || (sid.HasValue && sid.Value > 0) || (shopIds != null && shopIds.Count > 0))))  //兼容 “全部”精选分类、按名称检索、商户列表
                {
                    //mapList = proCateMapRep.GetDOLListByCIds(mallID);
                    mapList = new List<ProductCategoryMap>();
                }
                else
                {
                    if (customerCategoryId.Value == 0)
                    {
                        //mapList = proCateMapRep.GetDOLListByCIds(mallID);
                        mapList = new List<ProductCategoryMap>();
                    }
                    else
                    {
                        mapList = proCateMapRep.GetDOLListByCIds(mallID, new List<long>() { customerCategoryId.Value });
                    }
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(pNameLike) || (sid.HasValue && sid.Value > 0) || (shopIds != null && shopIds.Count > 0))
                {
                    //mapList = proCateMapRep.GetDOLListByCIds(mallID);
                    mapList = new List<ProductCategoryMap>();
                }
            }

            return mapList;
        }
        #endregion

        /// <summary>
        /// 根据商品Id集合获取对应的商品列表
        /// </summary>
        /// <param name="ids">商品Id集合</param>
        /// <returns></returns>
        public List<Product> GetListByIds(IList<long> ids, Status? status = null)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = work.ProductRep.GetList(x => ids.Contains(x.ID));
                if (status.HasValue)
                {
                    query.Where(x => x.Status == status);
                }

                return query.ToList();
            }
        }

        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public ProductBModel GetProduct(long mid, long id, long? uid, List<PutInProduct> putInProducts = null)
        {
            DateTime nowTime = DateTime.Now;
            string cacheKey = $"{mid}_{id}_product_base";
            ProductBModel productB = null;

            memoryCache.Value.TryGetValue(cacheKey, out productB);

            using (UnitOfWork work = new UnitOfWork())
            {
                if (productB == null)
                {
                    productB = new ProductBModel();
                    //商品表（正常的、已上架的、没有开始上架时间或开始上架时间在当前时间之前的、没有结束上架时间或结束上架时间在当前时间之后的）    
                    //var product = work.ProductRep.GetList(x => x.Status == Status.Normal && x.ID == id && x.OnSaleStatus == OnSaleStatus.OnSale && (x.PutawayStartTime == null || x.PutawayStartTime <= nowTime) && (x.PutawayEndTime == null || x.PutawayEndTime >= nowTime));
                    //注：C端会判断是否处于 上架 状态
                    var product = work.ProductRep.Get(x => x.Status == Status.Normal && x.ID == id);
                    if (product == null)
                    {
                        return null;
                    }
                    //商品限购描述
                    var productQtyDesc = GetProductQtyLimitDesc(product);
                    productB.ID = product.ID;
                    productB.ProductPrepaidType = product.ProductPrepaidType;
                    productB.Price = product.Price;
                    productB.Name = product.Name;
                    productB.GroupID = product.GroupID;
                    productB.MallID = product.MallID;
                    productB.MarketPrice = product.MarketPrice;
                    productB.Bonus = product.Bonus;
                    productB.ShopID = product.ShopID;
                    productB.StoreCount = product.StoreCount;
                    productB.SaleCount = product.SaleCount;
                    productB.HasQtyLimit = product.HasQtyLimit;
                    productB.QtyLimit = product.QtyLimit;
                    productB.DeliverType = product.DeliverType;
                    productB.DeliverTemplateID = product.DeliverTemplateID;
                    productB.OnSaleStatus = product.OnSaleStatus;
                    productB.PutawayStartTime = product.PutawayStartTime;
                    productB.BeforeStartTimeHide = product.BeforeStartTimeHide;
                    productB.OverEndTimeHide = product.OverEndTimeHide;
                    productB.PutawayEndTime = product.PutawayEndTime;
                    productB.ExpensesType = product.ExpensesType;
                    productB.SellingPoints = product.SellingPoints;
                    productB.IsOpenCLDiscount = product.IsOpenCLDiscount;
                    productB.QtyLimitType = product.QtyLimitType;
                    productB.PeriodLimitType = product.PeriodLimitType;
                    productB.QtyLimitDesc = productQtyDesc;
                    productB.ProductSource3TP = product.ProductSource3TP;
                    productB.ProductPlatform = product.ProductPlatform;
                    productB.SourceMallID = product.MallID;
                    productB.SourceShopID = product.ShopID;
                    //上架状态
                    productB.OnSaleStatus = ProductHelper.GetSaleStatus(productB.OnSaleStatus, productB.PutawayStartTime, productB.PutawayEndTime);
                    //预设销售量
                    var expand = expandRep.Get(x => x.ProductId == productB.ID);
                    if (expand != null)
                    {
                        //预设数量加上实际数量
                        productB.SaleCount = productB.SaleCount + (expand.OpenedPreSaleCount ? expand.PreSaleCount : 0);
                        productB.StartNum = expand.StartNum;
                        if (expand.StartNum > 0)
                        {
                            productB.QtyLimitDesc = $"{expand.StartNum}件起售" + (!string.IsNullOrWhiteSpace(productB.QtyLimitDesc) ? "," : "") + productB.QtyLimitDesc;
                        }
                        productB.IsFullScreen = expand.IsFullScreen;
                        productB.OpenServiceLabel = expand.OpenServiceLabel;
                        productB.ServiceLabelIdList = expand.ServiceLabelIdList;
                        productB.TiktokShopList = expand.TiktokShopList?.Select(x => new TiktokShopBModel(x.ShopID, x.ShopName)).ToList() ?? new List<TiktokShopBModel>();
                    }
                    if (productB.StartNum <= 0)
                    {
                        productB.StartNum = 1;
                    }
                    productB.CloseShare = expand?.CloseShare ?? false;


                    DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(5, IntervalType.Second).AddSeconds(7);
                    memoryCache.Value.Set(cacheKey, productB, expireTime);
                }

                //商品详情表
                //var productDesc = work.ProductDescRep.GetList(x => x.Status == Status.Normal && x.ProductID == id).Select(x => new { x.Desc, x.ShareTitle }).FirstOrDefault();
                //productB.Desc = productDesc?.Desc ?? "";
                //productB.ShareTitle = productDesc?.ShareTitle ?? "";
                var productDesc = work.ProductDescRep.Get(x => x.Status == Status.Normal && x.ProductID == id) ?? new ProductDesc();
                productB.Desc = productDesc.Desc;
                productB.ShareTitle = productDesc.ShareTitle;

                if (putInProducts != null && putInProducts.Count > 0)
                {
                    productB.StoreCount = putInProducts.Where(x => x.ProductID == id).Sum(x => x.StoreOverCount);
                }

                //限购数量,如果有限购，需要剔除掉用户已经购买的数量+已经加入购物车的数量
                //限购数量，如果有限购，需要剔除用户已经购买的数量（不包括已经加入购物车的数量） 2020/07/06
                productB.QtyLimit = GetQtyLimit(productB.HasQtyLimit, productB.QtyLimit, productB.QtyLimitType, productB.PeriodLimitType, productB.StoreCount, mid, id, uid, false);

                return productB;
            }
        }



        /// <summary>
        /// 商品限购描述
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        private string GetProductQtyLimitDesc(Product product)
        {
            var str = "";
            if (product.HasQtyLimit)
            {
                str = $"限购{product.QtyLimit}件";
                if (product.QtyLimitType == QtyLimitTypeEnum.PeriodLimit)
                {
                    str = product.PeriodLimitType.GetDescription() + str;
                }

            }
            return str;
        }

        /// <summary>
        /// 根据商品Id获取商品实体
        /// </summary>
        /// <param name="id">商品Id</param>
        /// <returns></returns>
        public Product GetProductById(long id)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductRep.Get(id);
            }
        }

        public List<Product> GetProductByIds(UnitOfWork work, List<long> productIDs)
        {
            return work.ProductRep.GetList(x => productIDs.Contains(x.ID)).ToList();
        }


        #region 商品类型属性
        #region 商品类型属性
        /// <summary>
        /// 商品类型属性
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<ProductProperty> GetProductPropertyList(long pid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductPropertyRep.GetList(pid).ToList();
            }
        }

        public IQueryable<ProductProperty> GetProductPropertyList(UnitOfWork work, long pid)
        {
            return work.ProductPropertyRep.GetList(pid);
        }


        public IQueryable<ProductProperty> GetProductPropertyList(UnitOfWork work, List<long> pids)
        {
            return work.ProductPropertyRep.GetList(pids);
        }

        /// <summary>
        /// 商品类型属性值
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<ProductPropertyValue> GetProductPropertyValueList(long pid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductPropertyValueRep.GetList(pid).ToList();
            }
        }

        public IQueryable<ProductPropertyValue> GetProductPropertyValueList(UnitOfWork work, long pid)
        {
            return work.ProductPropertyValueRep.GetList(pid);
        }

        public IQueryable<ProductPropertyValue> GetProductPropertyValueList(UnitOfWork work, List<long> pids)
        {
            return work.ProductPropertyValueRep.GetList(pids);
        }

        public IQueryable<ProductPropertyValue> GetProductPropertyValueList(EFContext context, List<long> pids)
        {
            return context.ProductPropertyValueDB.Where(x => pids.Contains(x.ProductID));
        }
        #endregion

        #region 商品类型属性和属性值
        /// <summary>
        /// 根据商品商品类型属性和属性值
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<PropertyValueBModel> GetPropertyAndValueList(long pid)
        {
            memoryCache.Value.TryGetValue(pid, out List<PropertyValueBModel> list);
            if (list?.Count > 0)
            {
                return list;
            }
            using (UnitOfWork work = new UnitOfWork())
            {

                var query = from a in work.context.ProductPropertyDB
                            join b in work.context.ProductPropertyValueDB
                            on a.ID equals b.ProductPropertyID
                            where a.ProductID == b.ProductID && a.ProductID == pid && b.IsSale == true
                            && a.Status == Status.Normal && b.Status == Status.Normal
                            orderby a.ID
                            select new PropertyValueBModel
                            {
                                ID = b.ID,
                                _PropertyID = a.ID,
                                PropertyName = b.ProductPropertyName,
                                PropertyValue = b.Name,
                                PropertyColorValue = b.Value,
                                PropertyImg = b.ImgUrl
                            };

                list = query.ToList();
                foreach (var item in list)
                {
                    item.PropertyID = item._PropertyID.ToString();
                }
                DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(10, IntervalType.Second).AddSeconds(7);
                memoryCache.Value.Set(pid, list, expireTime);
                return list;
            }
        }

        /// <summary>
        /// 根据商品商品类型属性和属性值
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<PropertyValueBModel> GetPropertyAndValueList(long pid, List<long> properValueIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from a in work.context.ProductPropertyDB
                            join b in work.context.ProductPropertyValueDB
                            on a.ID equals b.ProductPropertyID
                            where a.ProductID == b.ProductID && a.ProductID == pid && b.IsSale == true && properValueIds.Contains(b.ID)
                            && a.Status == Status.Normal && b.Status == Status.Normal
                            orderby a.ID
                            select new PropertyValueBModel
                            {
                                ID = b.ID,
                                PropertyID = a.ID + "",
                                PropertyName = b.ProductPropertyName,
                                PropertyValue = b.Name,
                                PropertyColorValue = b.Value,
                                PropertyImg = b.ImgUrl
                            };

                List<PropertyValueBModel> list = query.ToList();
                return list;
            }
        }
        #endregion

        #region SkuBModel
        /// <summary>
        /// 获取商品对应规格集合
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="pid">商品ID</param>
        /// <returns></returns>
        public List<SkuBModel> GetSkuList(long mid, long pid, bool hasQtyLimit = false, long QtyLimit = 0)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from a in work.context.ProductSpecDB
                            join b in work.context.ProductSpecExpensesDB
                            on a.ID equals b.ProductSpecID
                            where a.ProductID == pid && b.ProductID == pid && b.MallID == mid
                            && a.Status == Status.Normal && b.Status == Status.Normal && a.IsSale
                            select new SkuBModel
                            {
                                ID = a.ID,
                                PropertyValueIds = a.PropertyValueIds,
                                MarketPrice = b.MarketPrice,
                                SumPrice = b.SumPrice,
                                Bonus = b.Points,
                                SkuPrice = b.Price,
                                isDefault = a.IsDefault,
                                StoreCount = a.StoreCount,
                                SaleCount = a.SaleCount,
                                //QtyLimit = QtyLimit < a.StoreCount ? QtyLimit : a.StoreCount,
                                Code = a.Code
                            };

                List<SkuBModel> list = query.ToList();
                foreach (var item in list)
                {
                    item.QtyLimit = QtyLimit < item.StoreCount ? QtyLimit : item.StoreCount;
                }
                return list;
            }
        }


        public List<SeckillSkuBModel> GetSeckillSkuList(long mid, IList<long> productSpecIDs)
        {
            bool isUsePcl = MallConfigBusiness.GetInstance.GetByMallID(mid)?.IsUsePCL ?? false;
            List<ProductSource3TP> productSource3TPs = new List<ProductSource3TP>();
            if (isUsePcl)
            {
                productSource3TPs = productSyncConfigRep.Get3TPsByMallID(mid);
            }
            //获取商场下被禁用得商户id
            var forbiddenShopIds = shopShowConfigRep.GetForbiddenShopIdByMallId(mid);
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from sp in work.context.ProductSpecDB
                            join exp in work.context.ProductSpecExpensesDB
                            on sp.ID equals exp.ProductSpecID
                            join p in work.context.ProductDB
                            on sp.ProductID equals p.ID
                            where sp.ProductID == exp.ProductID && exp.MallID == mid
                            && sp.Status == Status.Normal && sp.IsSale && exp.Status == Status.Normal
                            && (p.MallID == mid || (p.MallID == 0 && p.ProductSource == ProductSource.PublicProduct && isUsePcl && productSource3TPs.Contains(p.ProductSource3TP)))
                            && p.Status == Status.Normal && p.OnSaleStatus == OnSaleStatus.OnSale
                            && productSpecIDs.Contains(sp.ID)
                             && !forbiddenShopIds.Contains(sp.ShopID)
                            select new SeckillSkuBModel
                            {
                                ProductID = sp.ProductID,
                                ProductName = p.Name,
                                SpecID = sp.ID,
                                PropertyIds = sp.PropertyIds,
                                PropertyNames = sp.PropertyNames,
                                PropertyValueIds = sp.PropertyValueIds,
                                PropertyValueNames = sp.PropertyValueNames,
                                StoreCount = sp.StoreCount,
                                //如有划线价显示划线价（划线价需大于销售价） 否则显示售价
                                MarketPrice = exp.MarketPrice <= exp.SumPrice ? exp.SumPrice : exp.MarketPrice,
                            };
                List<SeckillSkuBModel> list = query.ToList();
                return list;
            }
        }

        /// <summary>
        /// 拼团专用， 获取拼团sku的部分需补全信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<GroupItemSModel> GetGroupSkuList(long mid, IList<string> propertyValueIds)
        {
            //获取商场下被禁用得商户id
            var forbiddenShopIds = shopShowConfigRep.GetForbiddenShopIdByMallId(mid);
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from sp in work.context.ProductSpecDB
                            join exp in work.context.ProductSpecExpensesDB
                            on sp.ID equals exp.ProductSpecID
                            join p in work.context.ProductDB
                            on sp.ProductID equals p.ID
                            where sp.ProductID == exp.ProductID && exp.MallID == mid
                            && sp.Status == Status.Normal && sp.IsSale && exp.Status == Status.Normal
                            && p.MallID == mid && p.Status == Status.Normal && p.OnSaleStatus == OnSaleStatus.OnSale
                            && propertyValueIds.Contains(sp.PropertyValueIds)
                            && !forbiddenShopIds.Contains(sp.ShopID)
                            select new GroupItemSModel
                            {
                                ProductID = sp.ProductID,
                                ProductName = p.Name,
                                PropertyValueIds = sp.PropertyValueIds,
                                PropertyValueNames = sp.PropertyValueNames,
                                StoreCount = sp.StoreCount,
                                IsSaleOut = sp.StoreCount > 0 ? false : true,
                                MarketPrice = exp.MarketPrice,//拼团的划线价格直接取对应sku的划线价
                                QtyLimit = p.QtyLimit,
                                SumPrice = exp.SumPrice
                            };

                List<GroupItemSModel> list = query.ToList();

                return list;
            }
        }

        /// <summary>
        /// 分销专用， 获取分销sku的部分需补全信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public List<DisItemSModel> GetDisSkuList(long mid, IList<string> propertyValueIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from sp in work.context.ProductSpecDB
                            join exp in work.context.ProductSpecExpensesDB
                            on sp.ID equals exp.ProductSpecID
                            join p in work.context.ProductDB
                            on sp.ProductID equals p.ID
                            where sp.ProductID == exp.ProductID && exp.MallID == mid
                            && sp.Status == Status.Normal && sp.IsSale && exp.Status == Status.Normal
                            && p.MallID == mid && p.Status == Status.Normal && p.OnSaleStatus == OnSaleStatus.OnSale
                            && propertyValueIds.Contains(sp.PropertyValueIds)
                            select new DisItemSModel
                            {
                                ProductID = sp.ProductID,
                                ProductName = p.Name,
                                PropertyValueIds = sp.PropertyValueIds,
                                PropertyValueNames = sp.PropertyValueNames,
                                SaleCount = sp.SaleCount,
                                StoreCount = sp.StoreCount,
                                IsSaleOut = sp.StoreCount > 0 ? false : true,
                                MarketPrice = exp.MarketPrice,
                                SumPrice = exp.SumPrice,
                                Price = exp.Price,
                                Point = exp.Points,

                            };

                List<DisItemSModel> list = query.ToList();

                #region 商品规格属性图片

                List<long> pValueIdList = new List<long>();
                list.ForEach(x =>
                {
                    pValueIdList.AddRange(x.PropertyValueIds.Split(',').Select(o => Convert.ToInt64(o)).ToList());
                });

                var queryForImg = work.ProductPropertyValueRep.GetList(x => pValueIdList.Contains(x.ID)).ToList();
                foreach (var item in list)
                {
                    var pValueIds = item.PropertyValueIds.Split(',').Select(x => Convert.ToInt64(x)).ToList();
                    var ppValue = queryForImg.FirstOrDefault(x => pValueIds.Contains(x.ID));
                    item.PhotoUrl = ppValue != null ? ppValue.ImgUrl : "";
                }
                #endregion

                return list;
            }
        }

        /// <summary>
        /// 获取销量
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pidList"></param>
        /// <returns></returns>
        public Tuple<Dictionary<long, Tuple<long, long, long, OnSaleStatus>>, IEnumerable<long>> GetSaleAndStoreCount(IEnumerable<long> pidList, IEnumerable<long> bannedShopids)
        {
            Dictionary<long, Tuple<long, long, long, OnSaleStatus>> SaleCountDic = new Dictionary<long, Tuple<long, long, long, OnSaleStatus>>();
            IEnumerable<long> bannedProductIds = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.ProductRep.GetList(x => pidList.Contains(x.ID)).Select(x => new { x.ID, x.SaleCount, x.StoreCount, x.ShopID, x.OnSaleStatus, x.PutawayEndTime });

                foreach (var item in products)
                {
                    if (SaleCountDic.ContainsKey(item.ID) == false)
                    {
                        OnSaleStatus onSaleStatus = item.OnSaleStatus;
                        if (item.PutawayEndTime.HasValue && item.PutawayEndTime.Value < DateTime.Now)
                        {
                            onSaleStatus = OnSaleStatus.Offline;
                        }
                        SaleCountDic.Add(item.ID, new Tuple<long, long, long, OnSaleStatus>(item.SaleCount, item.StoreCount, item.ShopID, onSaleStatus));
                    }
                }
                //获取被禁用商户下得商品Id
                bannedProductIds = products.Where(o => bannedShopids.Contains(o.ShopID)).Select(o => o.ID).ToList();
            }

            return new Tuple<Dictionary<long, Tuple<long, long, long, OnSaleStatus>>, IEnumerable<long>>(SaleCountDic, bannedProductIds);
        }
        /// <summary>
        /// 获取销量 返回商品的ShopId
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="pidList"></param>
        /// <returns></returns>
        public Dictionary<long, Tuple<long, long>> GetSaleCountTuple(IEnumerable<long> pidList)
        {
            Dictionary<long, Tuple<long, long>> SaleCountDic = new Dictionary<long, Tuple<long, long>>();

            using (UnitOfWork work = new UnitOfWork())
            {
                var skuDic = work.ProductSpecRep.GetList(x => pidList.Contains(x.ProductID) && x.Status == Status.Normal).GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

                foreach (var item in skuDic)
                {
                    if (SaleCountDic.ContainsKey(item.Key) == false)
                    {
                        SaleCountDic.Add(item.Key, new Tuple<long, long>(item.Value.Sum(x => x.SaleCount), item.Value.FirstOrDefault().ShopID));
                    }
                }
            }

            return SaleCountDic;
        }


        #endregion
        #endregion

        #region 商品规格
        /// <summary>
        /// 商品规格
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public List<ProductSpec> GetProductSpecList(long pid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.GetList(pid).ToList();
            }
        }

        public IQueryable<ProductSpec> GetProductSpecList(UnitOfWork work, long pid)
        {
            return work.ProductSpecRep.GetList(pid);
        }

        public IQueryable<ProductSpec> GetProductSpecList(UnitOfWork work, List<long> pids)
        {
            return work.ProductSpecRep.GetList(pids);
        }

        /// <summary>
        /// 商品规格计费方式
        /// </summary>
        /// <param name="pid">商品ID</param>
        /// <returns></returns>
        public List<ProductSpecExpenses> GetProductSpecExpensesList(long pid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecExpensesRep.GetList(pid).ToList();
            }
        }
        public IQueryable<ProductSpecExpenses> GetProductSpecExpensesList(UnitOfWork work, long pid)
        {
            return work.ProductSpecExpensesRep.GetList(pid);
        }
        public IQueryable<ProductSpecExpenses> GetProductSpecExpensesList(UnitOfWork work, List<long> pids)
        {
            return work.ProductSpecExpensesRep.GetList(pids);
        }


        /// <summary>
        /// 根据商品ID集合获取其对应的商品规格计费集合
        /// </summary>
        /// <param name="productIDs">商品ID集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListByProductIDs(IEnumerable<long> productIDs)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecExpensesRep.GetListByProductIDs(productIDs);
            }
        }

        /// <summary>
        /// 根据商品ID获取商品规格
        /// </summary>
        /// <param name="pid"></param>
        /// <returns></returns>
        public IQueryable<ProductSpec> GetSpecListByProductIDs(UnitOfWork work, IEnumerable<long> pids)
        {
            return work.ProductSpecRep.GetListByProductIDs(pids);
        }

        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds">商品规格值ids集合</param>
        /// <param name="productIds">商品ids集合</param>
        /// <returns></returns>
        public List<ProductSpec> GetListByPropertyValueIds(IList<string> propertyValueIds, IEnumerable<long> productIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();
            }
        }


        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds">商品规格值ids集合</param>
        /// <param name="productIds">商品ids集合</param>
        /// <returns></returns>
        public List<ProductSpec> GetListByPropertyValueIds(IList<string> propertyValueIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds).ToList();
            }
        }

        /// <summary>
        /// 
        /// 获取公共商品库价格体系
        /// </summary>
        /// <param name="productSpecId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductSpecExpenses> GetListWhenPCL(IList<long> productSpecId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecExpensesRep.GetListWhenPCL(productSpecId).ToList();
            }
        }

        /// <summary>
        /// 根据商品规格Ids获取对应的商品规格列表
        /// </summary>
        /// <param name="propertyValueIds"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductSpecBModel> GetListByPVIds(IList<string> propertyValueIds, IEnumerable<long> productIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var entity = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();

                return Web.Util.ModelConverter.ConvertObject<List<ProductSpec>, List<ProductSpecBModel>>(entity);
            }
        }
        /// <summary>
        /// 根据商品规格Id集合和计费方式获取其对应的商品规格扩展对象
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="productSpecID">商品规格Id集合</param>
        /// <returns></returns>
        public List<ProductSpecExpenses> GetListByIdsAndExpensesType(long mid, IList<long> productSpecIDs)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(mid, productSpecIDs).ToList();
            }
        }

        #region 获取商场自己指定规格集合下的对应售价配置
        /// <summary>
        /// 获取商品下所要使用的售价
        /// </summary>
        /// <param name="mallID">商场ID，公共商品传0</param>
        /// <param name="productIDs">商品ID集合</param>
        /// <returns></returns>
        public IQueryable<ProductSpecExpenses> GetListByProductIDs(UnitOfWork work, long mallID, IEnumerable<long> productIDs)
        {
            return work.ProductSpecExpensesRep.GetListByProductIDs(mallID, productIDs);
        }
        #endregion

        /// <summary>
        /// 根据规格值获取其对应的商品规格对象
        /// </summary>
        /// <param name="propertyValueIds">商品规格值</param>
        /// <param name="productId">商品Id</param>
        /// <returns></returns>
        public ProductSpec GetByPropertyValueIds(string propertyValueIds, long productId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.GetByPropertyValueIds(propertyValueIds, productId);
            }
        }

        /// <summary>
        /// 根据商品Id获取其默认的商品规格对象
        /// </summary>
        /// <param name="productId">商品Id</param>
        /// <returns></returns>
        public ProductSpec GetByProductIdAndDefault(long productId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.GetByProductIdAndDefault(productId);
            }
        }

        /// <summary>
        /// 获取订单确认页面的商品信息（包括商品对象、商品规格及其计费、运费列表，封面图片）
        /// 
        /// New
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="productIDs">商品ID集合</param>
        /// <param name="propertyValueIDs">选中的规格集合</param>
        /// <returns></returns>
        public List<OrderConfirmProductBModel> GetListByProductIDs(long mid, IEnumerable<long> productIDs, IEnumerable<string> propertyValueIDs)
        {
            List<OrderConfirmProductBModel> productInfoList = new List<OrderConfirmProductBModel>();
            List<Product> productList = null;
            List<ProductSpec> productSpecList = null;
            List<ProductSpecExpenses> productSpecExpensesList = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                //拼接成完整的商品信息对象
                //获取其对应的所有商品基本对象
                productList = work.ProductRep.GetListByIds(productIDs).ToList();
                //获取其对应的所有商品规格对象
                productSpecList = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIDs, productIDs).ToList();
                //根据商品规格Id获取其对应的商品规格计费
                List<long> productSpecIDs = productSpecList.Select(x => x.ID).ToList();
                productSpecExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(mid, productSpecIDs).ToList();
            }
            //获取其对应的封面图片（每个商品一张封面图片）
            List<ShoppingMall.Entity.Photo> photoList = PhotoRep.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto).ToList();
            var productPickUpConfigDict = GetPickUpConfigForPre(mid, productIDs.ToList());
            var productExpandList = expandRep.GetList(x => productIDs.Contains(x.ProductId));
            for (var i = 0; i < productIDs.ToList().Count(); i++)
            {
                long productID = productIDs.ToList()[i];
                string propertyValueID = propertyValueIDs.ToList()[i];
                OrderConfirmProductBModel bModel = new OrderConfirmProductBModel();
                bModel.Quantity = 0;
                //获取商品对象
                var product_B = productList.Where(x => x.ID == productID).FirstOrDefault();
                if (product_B == null)
                {
                    return null;
                }
                bModel.Product = product_B;
                Tuple<ProductSpec, ProductSpecExpenses> ProductSpecInfo = null;
                //商品规格对应其计费（以免有相同商品id但是不同规格的商品混乱，此处用其对应位置）
                var productSpec_B = productSpecList.Where(x => x.ProductID == productID && x.PropertyValueIds == propertyValueID).FirstOrDefault();
                if (productSpec_B != null)
                {
                    //获取商品规格对应计费
                    var productSpecExpenses_B = productSpecExpensesList.Where(x => x.ProductSpecID == productSpec_B.ID).FirstOrDefault();
                    if (productSpecExpenses_B != null)
                    {
                        ProductSpecInfo = new Tuple<ProductSpec, ProductSpecExpenses>(productSpec_B, productSpecExpenses_B);
                    }
                }
                bModel.ProductSpec = ProductSpecInfo;
                //商品封面图片
                var photo_B = photoList.Where(x => x.RID == productID).FirstOrDefault();
                if (photo_B != null)
                {
                    bModel.ImgUrl = ImageUtility.GetPhotoUrl(photo_B.Url);
                }
                if (productPickUpConfigDict.ContainsKey(productID))
                {
                    bModel.PrePickUp = true;
                    bModel.PickUpList = productPickUpConfigDict[productID].Select(x => new PickUpConfigModel
                    {
                        ID = x.ID,
                        Address = x.PText + x.CText + x.AText + x.Address,
                        Latitude = x.Latitude,
                        Longitude = x.Longitude
                    }).OrderBy(x => x.ID).ToList();
                }
                bModel.ProductExpand = productExpandList.FirstOrDefault(x => x.ProductId == product_B.ID) ?? new ProductExpand();
                productInfoList.Add(bModel);
            }

            return productInfoList;
        }


        ///// <summary>
        ///// 获取订单确认页面的商品信息（包括商品对象、商品规格及其计费、运费列表，封面图片）
        ///// </summary>
        ///// <param name="productIDs">商品ID集合</param>
        ///// <param name="propertyValueIDs">选中的规格集合</param>
        ///// <returns></returns>
        //public List<OrderConfirmProductBModel> GetListByProductIDs(IEnumerable<long> productIDs, IEnumerable<string> propertyValueIDs)
        //{
        //    using (UnitOfWork work = new UnitOfWork())
        //    {
        //        //拼接成完整的商品信息对象
        //        List<OrderConfirmProductBModel> productInfoList = new List<OrderConfirmProductBModel>();
        //        //获取其对应的所有商品基本对象
        //        List<Product> productList = work.ProductRep.GetListByIds(productIDs).ToList();
        //        //获取其对应的封面图片（每个商品一张封面图片）
        //        List<ShoppingMall.Entity.Photo> photoList = PhotoRep.GetListByDefaultAndIDs(productIDs, PhotoType.ProductPhoto).ToList();

        //        //获取商品对应的运费模板（支持物流的商品才获取运费模板）
        //        List<long> deliverTemplateIDs = productList.Where(x => x.DeliverType != DeliverType.StorePickup).Select(x => x.DeliverTemplateID).ToList();
        //        List<DeliverTemplate> deliverTemplateList = DeliverTemplateRep.GetListByIDs(deliverTemplateIDs).ToList();

        //        //获取其对应的所有商品规格对象
        //        List<ProductSpec> productSpecList = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIDs, productIDs).ToList();
        //        //根据商品规格Id获取其对应的商品规格计费
        //        List<long> productSpecIDs = productSpecList.Select(x => x.ID).ToList();
        //        List<ProductSpecExpenses> productSpecExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(productSpecIDs).ToList();
        //        for (var i = 0; i < productIDs.ToList().Count(); i++)
        //        {
        //            long productID = productIDs.ToList()[i];
        //            string propertyValueID = propertyValueIDs.ToList()[i];
        //            OrderConfirmProductBModel bModel = new OrderConfirmProductBModel();
        //            bModel.Quantity = 0;
        //            //获取商品对象
        //            var product_B = productList.Where(x => x.ID == productID).FirstOrDefault();
        //            if (product_B != null)
        //            {
        //                bModel.Product = product_B;
        //            }
        //            Tuple<ProductSpec, ProductSpecExpenses> ProductSpecInfo = null;
        //            //商品规格对应其计费（以免有相同商品id但是不同规格的商品混乱，此处用其对应位置）
        //            var productSpec_B = productSpecList.Where(x => x.ProductID == productID && x.PropertyValueIds == propertyValueID).FirstOrDefault();
        //            if (productSpec_B != null)
        //            {
        //                //获取商品规格对应计费
        //                var productSpecExpenses_B = productSpecExpensesList.Where(x => x.ProductSpecID == productSpec_B.ID).FirstOrDefault();
        //                if (productSpecExpenses_B != null)
        //                {
        //                    ProductSpecInfo = new Tuple<ProductSpec, ProductSpecExpenses>(productSpec_B, productSpecExpenses_B);
        //                }
        //            }
        //            bModel.ProductSpec = ProductSpecInfo;
        //            //商品封面图片
        //            var photo_B = photoList.Where(x => x.RID == productID).FirstOrDefault();
        //            if (photo_B != null)
        //            {
        //                bModel.ImgUrl = ImageUtility.GetPhotoUrl(photo_B.Url);
        //            }
        //            List<DeliverTemplate> deliverTemplateList_B = null;
        //            //获取该商品对应的运费实体列表（该商品支持物流时才需要获取对应运费模板）
        //            if (product_B.DeliverType != DeliverType.StorePickup)
        //            {
        //                deliverTemplateList.Where(x => x.ID == product_B.DeliverTemplateID).ToList();
        //            }
        //            if (deliverTemplateList_B != null && deliverTemplateList_B.Count == 1)
        //            {
        //                List<OrderConfirmDeliverBModel> deliverBModelList = new List<OrderConfirmDeliverBModel>();
        //                //发货方式（1：自提，2：物流）,注：OrderBusiness已经针对自提做过处理，所以此处只管物流即可
        //                DeliverTemplate dtModel = deliverTemplateList_B[0];
        //                //循环运费默认模板配置详细
        //                foreach (DeliverTemplateDetail dtDetail in dtModel.DetailList)
        //                {
        //                    //注：运费和数量会在OrderBusiness中计算，此处无视即可
        //                    OrderConfirmDeliverBModel deliverBModel = new OrderConfirmDeliverBModel()
        //                    {
        //                        ShoulderFreightType = dtModel.ShoulderFreightType,
        //                        DeliverTemplateDetail = dtDetail,
        //                        DeliverType = DeliverType.Logistics,
        //                        TransportForm = dtDetail.TransportFormType,
        //                        Amount = 0,
        //                        Quantity = 0
        //                    };
        //                    deliverBModelList.Add(deliverBModel);
        //                }
        //                bModel.DeliverBModelList = deliverBModelList;
        //            }
        //            productInfoList.Add(bModel);
        //        }
        //        return productInfoList;
        //    }
        //}

        #endregion

        #region 修改商品规格的销售数 SaleCount 以及 商品表上的销售数 SaleCount
        public bool UpdateProductSpecSaleCount(long orderId)
        {
            bool res = false;

            List<OrderDetail> orderDetailList = OrderBusiness.GetInstance.GetDetailListByOrderId(orderId);
            #region 销量数值汇总
            //获取其所有需要归还库存的对应规格
            var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).ToList();
            var productIds = orderDetailList.Select(x => x.ProductID).ToList();
            var productSpecList = GetListByPropertyValueIds(propertyValueIds, productIds).ToList();

            //Tuple<商品规格Id，需要归还的库存数量>
            List<Tuple<long, int>> inventoryList = new List<Tuple<long, int>>();
            Dictionary<long, int> productInventoryDic = new Dictionary<long, int>();
            foreach (var orderDetail in orderDetailList)
            {
                var productSpec = productSpecList.Where(x => x.PropertyValueIds == orderDetail.PropertyValueIds).FirstOrDefault();
                if (productSpec != null)
                {
                    Tuple<long, int> tuple = new Tuple<long, int>(productSpec.ID, orderDetail.Quantity);
                    inventoryList.Add(tuple);

                    #region 汇总Product的销量

                    if (productInventoryDic.ContainsKey(productSpec.ProductID))
                    {
                        productInventoryDic[productSpec.ProductID] += orderDetail.Quantity;
                    }
                    else
                    {
                        productInventoryDic.Add(productSpec.ProductID, orderDetail.Quantity);
                    }

                    #endregion
                }
            }
            #endregion

            //TransactionScope 中不能有多个Context
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var res1 = work.ProductSpecRep.AddSaleCount(inventoryList);

                    var res2 = work.ProductRep.AddSaleCount(productInventoryDic);

                    if (res1 && res2)
                    {
                        scope.Complete();
                        res = true;
                    }
                }
            }

            return res;
        }
        #endregion

        /// <summary>
        /// 根据ProductSpecID更新对应的商品规格库存（第三方库存与本地库存同步用）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="storeCount"></param>
        /// <returns></returns>
        public bool FindAndUpdateStoreCountByID(long id, int storeCount)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductSpecRep.FindAndUpdateStoreCountByID(id, storeCount);
            }
        }

        /// <summary>
        /// 根据商品地获取商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<ProductListByMallIdResponse> GetProductListByIds(ProductByIdsRequest request)
        {
            var result = new List<ProductListByMallIdResponse>();
            //获取禁用商户列表
            var banShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(request.MallID);
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(request.MallID) ?? new ShoppingMall.Entity.MallConfig();
            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.ProductRep.GetList(x => request.ProductIDs.Contains(x.ID) && x.Status == Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale).ToList();
                if (products.Count() == 0)
                {
                    return result;
                }
                if (banShopIds != null && banShopIds.Count() > 0)
                {
                    products = products.Where(o => !banShopIds.Contains(o.ShopID)).ToList();
                }
                products = products.OrderByDescending(o => o.OnSaleStatus).ThenByDescending(o => o.CreateTime).ToList();
                #region  shop

                #endregion
                var productIds = products.Select(r => r.ID).Distinct().ToList();
                #region productSpecs
                var productSpecs = work.ProductSpecRep.GetList(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal && r.IsSale).ToList();
                #endregion
                #region 获取图片
                var photos = PhotoRep.GetList(r => productIds.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto);
                #endregion
                #region sku
                var productSpecsIds = productSpecs.Select(o => o.ID);
                var productSpecExpenses = work.ProductSpecExpensesRep.GetList(x => x.MallID == request.MallID && productIds.Contains(x.ProductID) && productSpecsIds.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();
                #endregion
                #region 获取channel

                #endregion
                result = (from a in products
                          join b in productSpecs on a.ID equals b.ProductID
                          join c in productSpecExpenses on b.ID equals c.ProductSpecID
                          join e in photos on a.ID equals e.RID
                          group new { a, b, c, e } by a.ID into gp
                          select new ProductListByMallIdResponse
                          {
                              ProductID = gp.Key,
                              StatusName = gp.Select(x => x.a.OnSaleStatus.GetDescription()).FirstOrDefault(),
                              ProductCode = gp.Select(x => x.a.Code).FirstOrDefault(),
                              ProductName = gp.Select(x => x.a.Name).FirstOrDefault(),
                              ShopID = gp.Select(x => x.a.ShopID).FirstOrDefault(),
                              StoreCount = gp.Select(x => x.a.StoreCount).FirstOrDefault(),
                              Photo = gp.OrderByDescending(o => o.e.IsDefault).Select(o => o.e.Url).FirstOrDefault(),
                              MarkPrice = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.MarketPrice).FirstOrDefault(),
                              Price = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Price).FirstOrDefault(),
                              Points = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Points).FirstOrDefault()
                          }).ToList();
                if (mallConfig.HideMarkPrice)
                {
                    result.ForEach(x =>
                    {
                        x.MarkPrice = 0;
                    });
                }
            }
            return result;

        }

        #region 获取当前商品支持的会员权限列表
        /// <summary>
        /// 获取当前商品支持的会员权限列表
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public ProductAuthResponse GetSupportedCards(long mallID, long productID)
        {
            ProductAuthResponse ProductAuthResponse = new ProductAuthResponse()
            {
                ProductID = productID,
                HasAuthLimit = false,
                LimitDesc = "",
                MallCards = new List<CardSModel>(),
                VipCards = new List<CardSModel>()
            };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //商品的会员权限表
                    var productAuthList = ProductAuthBusiness.GetInstance.GetVipRight(work, mallID, productID);

                    //未查到会员权限记录时，表示未做配置，则不作限制
                    if (productAuthList == null || (string.IsNullOrEmpty(productAuthList.MallCardLevels) && string.IsNullOrEmpty(productAuthList.VIPCardLevels)))
                    {
                        return ProductAuthResponse;
                    }

                    List<long> MallCardLevelIDList = string.IsNullOrEmpty(productAuthList.MallCardLevels) ?
                        new List<long>() : productAuthList.MallCardLevels.Split(',').ToList().ConvertAll<long>(x => Convert.ToInt64(x));

                    List<long> VipCardLevelIDList = string.IsNullOrEmpty(productAuthList.VIPCardLevels) ?
                        new List<long>() : productAuthList.VIPCardLevels.Split(',').ToList().ConvertAll<long>(x => Convert.ToInt64(x));

                    //1.支持的商场会员卡
                    List<CardSModel> mallCards = new List<CardSModel>();
                    if (MallCardLevelIDList.Count > 0)
                    {
                        var MallCardList = MemberBusiness.GetInstance.GetMemberCardConfig(mallID);
                        if (MallCardList.Data != null)
                        {
                            var selectVipCardList = MallCardList.Data.Data.Where(x => MallCardLevelIDList.Contains(x.ID)).ToList();

                            selectVipCardList.ForEach(x =>
                            {
                                mallCards.Add(new CardSModel()
                                {
                                    CardID = x.ID,
                                    CardName = x.Title
                                });
                            });

                            ProductAuthResponse.MallCards = mallCards;
                        }
                    }

                    //2. 支持的付费会员卡
                    List<CardSModel> vipCards = new List<CardSModel>();
                    if (VipCardLevelIDList.Count > 0)
                    {
                        var VipCardList = MemberBusiness.GetInstance.GetVIPConfigByMallID(mallID);
                        if (VipCardList.Data != null)
                        {
                            var selectVipCardList = VipCardList.Data.CardLevelList.Where(x => VipCardLevelIDList.Contains(x.ID)).ToList();

                            selectVipCardList.ForEach(x =>
                            {
                                vipCards.Add(new CardSModel()
                                {
                                    CardID = x.ID,
                                    CardName = x.CardLevelName
                                });
                            });

                            ProductAuthResponse.VipCards = vipCards;
                        }
                    }

                    #region 拼接结果集返回
                    var totalCards = mallCards;
                    totalCards.AddRange(vipCards);
                    string limitDesc = string.Join("、", totalCards.Select(x => x.CardName).ToArray());

                    ProductAuthResponse.HasAuthLimit = true;
                    ProductAuthResponse.LimitDesc = limitDesc;

                    return ProductAuthResponse;
                    #endregion
                }
            }
            catch (Exception)
            {
                return ProductAuthResponse;
            }
        }

        #endregion

        /// <summary>
        /// 拼团专用， 获取拼团sku的部分需补全信息 方法重载  去掉已售罄商品
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="gActivities"></param>
        /// <param name="groupItems"></param>
        /// <returns></returns>
        public List<GroupItemSModel> GetGroupSkuList(long mid, List<GroupActivity> gActivities, List<GroupItems> groupItems)
        {
            //获取商场下被禁用得商户id
            var forbiddenShopIds = shopShowConfigRep.GetForbiddenShopIdByMallId(mid);
            var propertyValueIds = groupItems.Select(x => x.PropertyValueIds).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = from sp in work.context.ProductSpecDB
                            join exp in work.context.ProductSpecExpensesDB
                            on sp.ID equals exp.ProductSpecID
                            join p in work.context.ProductDB
                            on sp.ProductID equals p.ID
                            where sp.ProductID == exp.ProductID && exp.MallID == mid
                            && sp.Status == Status.Normal && sp.IsSale && exp.Status == Status.Normal
                            && p.MallID == mid && p.Status == Status.Normal && p.OnSaleStatus == OnSaleStatus.OnSale
                            && propertyValueIds.Contains(sp.PropertyValueIds)
                            && !forbiddenShopIds.Contains(sp.ShopID)
                            select new GroupItemSModel
                            {
                                ProductID = sp.ProductID,
                                ProductName = p.Name,
                                PropertyValueIds = sp.PropertyValueIds,
                                PropertyValueNames = sp.PropertyValueNames,
                                StoreCount = sp.StoreCount,
                                IsSaleOut = sp.StoreCount > 0 ? false : true,
                                MarketPrice = exp.MarketPrice,//拼团的划线价格直接取对应sku的划线价
                                QtyLimit = p.QtyLimit,
                                SumPrice = exp.SumPrice,
                            };


                List<GroupItemSModel> list = query.ToList();
                foreach (var t in list)
                {
                    GroupItems item = groupItems.FirstOrDefault(x => x.PropertyValueIds == t.PropertyValueIds);
                    if (item == null) continue;
                    GroupActivity activity = gActivities.FirstOrDefault(x => x.ID == item.GAID);
                    if (activity == null) continue;
                    t.Rank = item.Rank;
                    t.GAID = item?.GAID ?? 0;
                    t.GARank = activity.Rank;
                }

                return list.OrderByDescending(x => x.GARank).ThenBy(x => x.IsSaleOut).OrderByDescending(x => x.Rank).ToList();
            }
        }



        /// <summary>
        /// 检查商品是否超过提货有效时间
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public Result<List<long>> CheckProductOverPickUpTime(long mallId, List<long> productIds)
        {
            var result = new Result<List<long>>();
            var filter = ProductPickUpConfigRepository.Filter.Where(x => productIds.Contains(x.ProductID) && x.TimeType == PickUpTimeType.FixedInterval && x.EndTime.HasValue && x.EndTime.Value < DateTime.Now.ToUniversalTime() && x.Status == Status.Normal);
            var project = ProductPickUpConfigRepository.Projection.Include(x => x.ID).Include(x => x.ProductID);
            var productPickUpConfigs = productPickUpConfigRep.GetList(filter, project);
            if (productPickUpConfigs.Count > 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Data = productPickUpConfigs.Select(x => x.ProductID).ToList();
                result.Message = "抱歉，检查存在商品提货有效期已过，请联系商家处理";
            }
            return result;
        }

        /// <summary>
        /// 获取适用商户
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetSuitShopDto> GetSuitShops(GetProductSuitShopRequset requset)
        {
            var result = new ResponseModel<GetSuitShopDto>();
            result.Data = new GetSuitShopDto();
            var list = suitShopRep.GetList(x => x.TargetType == SuitShopType.XKCUN && x.TargetId == requset.productId);
            if (list.Count == 0)
            {
                return result;
            }
            List<Tuple<double, SuitShopDto>> tuples = GetDistance(requset.Lat, requset.Lng, list);
            result.Data.Count = list.Count;
            result.Data.SuitShops = tuples.OrderBy(x => x.Item1).Select(x => x.Item2).ToList();
            if (list.Count > 0)
            {
                var photo = PhotoRep.Get(r => r.RID == requset.productId && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault);
                if (photo != null)
                {
                    result.Data.SuitShops.ForEach(x =>
                    {
                        x.ShopPhoto = photo.Url;
                    });
                }
            }
            return result;
        }

        /// <summary>
        /// 计算距离 并数据转换
        /// </summary>
        /// <param name="lat"></param>
        /// <param name="lng"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<Tuple<double, SuitShopDto>> GetDistance(double lat, double lng, List<SuitShop> list)
        {
            var data = new List<Tuple<double, SuitShopDto>>();
            foreach (var item in list)
            {
                double distance = 0;
                if (lat != 0 || lng != 0)
                {
                    distance = DistanceHelper.GetDistance(lat, lng, item.Lat, item.Lng);
                }
                var dto = ModelConverter.ConvertObject<SuitShop, SuitShopDto>(item);
                dto.Distance = distance;
                data.Add(new Tuple<double, SuitShopDto>(distance, dto));
            }
            return data;
        }

        /// <summary>
        /// 判断是否是勋章活动
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        private bool IsMedal(List<long> refIds, RefType refType)
        {
            if (refIds != null && refIds.Count != 0 && refType == RefType.Medal)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// 获取参与勋章活动的商户Id 与商品Id
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        private Tuple<List<long>, List<long>> GetMedal(List<long> refIds, RefType refType)
        {
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            if (IsMedal(refIds, refType))
            {
                var _list = memberActivityRep.GetMedalIds(refIds);
                if (_list.Count == 0)
                {
                    return new Tuple<List<long>, List<long>>(shopIds, productIds);
                }
                shopIds = _list.Where(x => x.JoinType == MedalJoinType.Shop).SelectMany(x => x.JoinItems.Select(t => t.ShopId)).ToList();
                productIds = _list.Where(x => x.JoinType == MedalJoinType.Product).SelectMany(x => x.JoinItems.Select(t => t.ProductId)).ToList();
            }

            return new Tuple<List<long>, List<long>>(shopIds, productIds);
        }

        /// <summary>
        /// 获取参与营销活动的商户id集合与商品id集合
        /// </summary>
        /// <param name="refIds"></param>
        /// <param name="refType"></param>
        /// <returns></returns>
        private Tuple<bool, List<long>, List<long>> GetJoinActItem(List<long> refIds, RefType refType)
        {
            bool includeCommon = true;
            List<long> shopIds = new List<long>();
            List<long> productIds = new List<long>();
            if (refIds == null || refIds.Count == 0)
            {
                return new Tuple<bool, List<long>, List<long>>(includeCommon, shopIds, productIds);
            }

            //#region 满减
            //if (refType == RefType.MoneyOff)
            //{
            //    includeCommon = !(IsMoneyOff(refIds, refType));
            //    var moneyOffTuple = GetMoneyOffShopIDs(refIds, refType);
            //    shopIds = moneyOffTuple.Item1;
            //    productIds = moneyOffTuple.Item2;
            //}
            //#endregion

            //#region 勋章
            //else if (refType == RefType.Medal)
            //{
            //    includeCommon = !(IsMedal(refIds, refType));
            //    Tuple<List<long>, List<long>> medalTuple = GetMedal(refIds, refType);
            //    shopIds = medalTuple.Item1;
            //    productIds = medalTuple.Item2;
            //}

            //#endregion
            var tup = ProductPormotionFactory.GetInstance.GetShopIdsByRefIds(refIds, refType);
            if (tup != null)
            {
                includeCommon = tup.Item1;
                shopIds = tup.Item2;
                productIds = tup.Item3;
            }
            return new Tuple<bool, List<long>, List<long>>(includeCommon, shopIds, productIds);
        }

        /// <summary>
        /// 获取商品拓展表
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductExpand> GetProductExpand(List<long> productIds)
        {
            return expandRep.GetList(x => productIds.Contains(x.ProductId));
        }

        /// <summary>
        /// 获取可开票的商品
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductExpand> ExistOpenTax(List<long> productIds)
        {
            return expandRep.GetList(x => productIds.Contains(x.ProductId) && !x.BanTax && x.Tax > 0 && !string.IsNullOrEmpty(x.TaxCategoryCode));
        }

        /// <summary>
        /// 新商品搜索
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="keyWord"></param>
        /// <param name="sortType"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<ProductSerchRepModel> Search(UnitOfWork work, long mallId, string keyWord, int sortType, List<long> shopIds
        , bool isPcl, List<long> hideMapProductIds, List<long> bannedShopIds, List<ProductSource3TP> source3TPs, MallConfig mallConfig, int pageIndex = 1, int pageSize = 10, DeliveryChannelType platform = 0, int sourceType = 0)
        {

            var query = work.ProductRep.GetSearchFilter(work, mallId, isPcl, source3TPs, hideMapProductIds, sortType, keyword: keyWord, bannedShopIds.ToList(), shopIds, sourceType: sourceType, platform: platform, mallConfig: mallConfig);
            //int total = query.Count();
            var list = query.Select(work.ProductRep.fieldPredicate).Skip(pageSize * (pageIndex - 1)).Take(pageSize).ToList();
            return list;
        }


        /// <summary>
        /// 通过搜索商品查询商户ID
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallID"></param>
        /// <param name="keyWord"></param>
        /// <param name="sortType"></param>
        /// <param name="isPcl"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="bannedShopIds"></param>
        /// <param name="source3TPs"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<long> SearchShopIdByProduct(UnitOfWork work, long mallID, string keyWord, int sortType, bool isPcl, List<long> hideMapProductIds, List<long> bannedShopIds, List<ProductSource3TP> source3TPs, int count, DeliveryChannelType platform = 0)
        {
            return work.ProductRep.SearchShopID(work, mallID, isPcl, source3TPs, hideMapProductIds, sortType, count, keyWord, bannedShopIds.ToList(), platform: platform);
        }

        /// <summary>
        /// 检查该商品是否符合优惠规则
        /// </summary>
        /// <param name="couponVerifyType">券核销类型</param>
        /// <param name="shopId">检查商品的商户Id</param>
        /// <param name="productId">检查商品ID</param>
        /// <param name="couponShoppIds">券条件 商户id集合</param>
        /// <param name="couponProductIds">券条件 商品id集合</param>
        /// <returns></returns>
        public bool CheckCouponPromotion(CouponVerificationType couponVerifyType, long shopId, long productId, List<long> couponShoppIds, List<long> couponProductIds)
        {
            return ProductCommonBusiness.GetInstance.CheckCouponPromotion(couponVerifyType, shopId, productId, couponShoppIds, couponProductIds);
        }


        /// <summary>
        /// 获取预约自提商品以及自提点
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public Dictionary<long, List<StorePickUpConfigBModel>> GetPickUpConfigForPre(long mallId, List<long> productIds)
        {
            var dict = new Dictionary<long, List<StorePickUpConfigBModel>>();
            //集团公共库，不能使用mallid 过滤
            var filter = ProductPickUpConfigRepository.Filter.Where(x => productIds.Contains(x.ProductID) && (x.TimeType == PickUpTimeType.PreBookHour || x.TimeType == PickUpTimeType.PreBookDay) && x.Status == Status.Normal);
            var project = ProductPickUpConfigRepository.Projection.Include(x => x.ID).Include(x => x.ProductID).Include(x => x.PickUpConfigIDList);
            var productPickUpConfigs = productPickUpConfigRep.GetList(filter, project);
            if (productPickUpConfigs.Count == 0)
            {
                return dict;
            }
            var pickUpConfigIds = productPickUpConfigs.Where(x => x.PickUpConfigIDList != null).SelectMany(x => x.PickUpConfigIDList).ToList();
            var storePickUpConfigs = StorePickUpConfigBusiness.GetInstance.GetListByIds(pickUpConfigIds, true);
            foreach (var item in productPickUpConfigs)
            {
                if (item.PickUpConfigIDList == null || item.PickUpConfigIDList.Count == 0)
                {
                    dict.Add(item.ProductID, new List<StorePickUpConfigBModel>());
                    continue;
                }

                dict.Add(item.ProductID, storePickUpConfigs.Where(x => item.PickUpConfigIDList.Contains(x.ID)).ToList());
            }

            return dict;
        }

        /// <summary>
        /// 获取商品自提预约时段
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListRequest request)
        {
            //参数校验以及商品数据校验
            if (request.MallID <= 0 || request.ProductID <= 0)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == request.ProductID);
            }
            if (product == null)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }

            //集团商品
            ProductPickUpConfig pickUpConfig = null;
            if (product.GroupID > 0 && product.MallID != request.MallID)
            {
                pickUpConfig = productPickUpConfigRep.Get(x => x.ProductID == request.ProductID && x.Status == Status.Normal);
            }
            else
            {
                pickUpConfig = productPickUpConfigRep.Get(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.Status == Status.Normal);
            }
            if (pickUpConfig == null)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.ParameterError, "参数错误-未查询到自提配置");
            }
            if (pickUpConfig.TimeType != PickUpTimeType.PreBookHour && pickUpConfig.TimeType != PickUpTimeType.PreBookDay)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.Error, "该商品不支持预约提货");
            }
            var pickUpTimeConfig = shopPickUpTimeConfigRep.GetOne(product.MallID, pickUpConfig.ShopID);
            if (pickUpTimeConfig == null)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.Error, "当前商户未配置预约时段");
            }
            return GetPickTimeList(pickUpTimeConfig);
        }

        /// <summary>
        /// 返回日期格式
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        private string GetDateFormate(DateTime date, int type = 0)
        {
            if (type == 1)
            {
                return $"{date.ToString("MM月dd日")}";
            }
            else if (type == 2)
            {
                return $"({TimeHelper.GetWeek(date)})";
            }
            return $"{date.ToString("MM月dd日")}({TimeHelper.GetWeek(date)})";
        }

        /// <summary>
        /// 获取当天时段
        /// </summary>
        /// <param name="pickUpTimeConfig"></param>
        /// <returns></returns>
        private List<PeriodItem> GetTodayPeriod(ShopPickUpTimeConfig pickUpTimeConfig)
        {

            var nowDate = TimeSpan.Parse(DateTime.Now.ToString("HH:mm"));
            if (nowDate >= pickUpTimeConfig.LatestTime)
            {
                return new List<PeriodItem>();
            }

            var list = new List<PeriodItem>();
            TimeSpan startTime = pickUpTimeConfig.EarliestTime;
            TimeSpan endTime = pickUpTimeConfig.EarliestTime;
            int maxCount = 1000;
            int index = 0;
            do
            {
                index++;
                endTime = GetNextTime(startTime, pickUpTimeConfig.ShortestInterval);
                if (nowDate > startTime)
                {
                    TimeSpan halfStartTime = GetNextTime(startTime, pickUpTimeConfig.ShortestInterval / 2);
                    //不好过时段的一半时间，也支持展示
                    if (nowDate > halfStartTime)
                    {
                        startTime = endTime;
                        continue;
                    }
                }
                if (startTime > endTime)
                {
                    break;
                }
                if (endTime <= pickUpTimeConfig.LatestTime)
                {
                    list.Add(new PeriodItem
                    {
                        StartTime = TimeHelper.GetTimeSpan2Str(startTime),
                        EndTime = TimeHelper.GetTimeSpan2Str(endTime),
                        Desc = $"{TimeHelper.GetTimeSpan2Str(startTime)}-{TimeHelper.GetTimeSpan2Str(endTime)}"
                    });
                }
                startTime = endTime;
            } while (endTime < pickUpTimeConfig.LatestTime && index < maxCount);
            return list;
        }


        /// <summary>
        /// 获取下一天的时段
        /// </summary>
        /// <param name="pickUpTimeConfig"></param>
        /// <returns></returns>
        private List<PeriodItem> GetNextDayPeriod(ShopPickUpTimeConfig pickUpTimeConfig)
        {
            var list = new List<PeriodItem>();
            TimeSpan startTime = pickUpTimeConfig.EarliestTime;
            TimeSpan endTime = pickUpTimeConfig.EarliestTime;
            int maxCount = 1000;
            int index = 0;
            do
            {
                index++;
                endTime = GetNextTime(startTime, pickUpTimeConfig.ShortestInterval);
                if (startTime > endTime)
                {
                    break;
                }
                if (endTime <= pickUpTimeConfig.LatestTime)
                {
                    list.Add(new PeriodItem
                    {
                        StartTime = TimeHelper.GetTimeSpan2Str(startTime),
                        EndTime = TimeHelper.GetTimeSpan2Str(endTime),
                        Desc = $"{TimeHelper.GetTimeSpan2Str(startTime)}-{TimeHelper.GetTimeSpan2Str(endTime)}"
                    });
                }
                startTime = endTime;
            } while (endTime < pickUpTimeConfig.LatestTime && index < maxCount);
            return list;
        }


        /// <summary>
        /// 获取结束时间
        /// </summary>
        /// <param name="startTime"></param>
        /// <param name="interval"></param>
        /// <returns></returns>
        private TimeSpan GetNextTime(TimeSpan startTime, int interval)
        {
            TimeSpan timeSpan = TimeSpan.FromMinutes(interval);
            DateTime dateTime = new DateTime(1, 1, 1, (int)startTime.Hours, (int)startTime.Minutes, 0).Add(timeSpan);
            return TimeSpan.Parse(dateTime.ToString("HH:mm"));
        }

        /// <summary>
        /// 获取自提预约时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListForTakeOutRequest request)
        {
            //参数校验以及商品数据校验
            if (request.MallID <= 0 || request.ShopID <= 0)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.ParameterError, "参数错误");
            }
            var pickUpTimeConfig = shopPickUpTimeConfigRep.GetOne(request.MallID, request.ShopID);
            if (pickUpTimeConfig == null && request.TransportForm == TransportFormType.JustInTime)
            {
                return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.Error, "当前商户未配置预约时段");
            }
            if (request.TransportForm == TransportFormType.JustInTime)
            {
                return GetPickTimeList(pickUpTimeConfig);
            }
            if (request.TransportForm == TransportFormType.DineIn || request.TransportForm == 0)
            {
                if (pickUpTimeConfig == null)
                {//默认20分钟
                    pickUpTimeConfig = new ShopPickUpTimeConfig();
                    pickUpTimeConfig.ShortestInterval = 20;
                }
                //pickUpTimeConfig.LongestPeriod = 0;//仅展示当天
                var shopConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(request.MallID, request.ShopID);
                if (shopConfig.IsRegularOpen && shopConfig.RegularType == RegularTypeEnum.Close)
                {
                    return new ResponseModel<List<GetPickUpTimeListDto>>();
                }
                pickUpTimeConfig.EarliestTime = new TimeSpan(0, 0, 0);
                if (shopConfig.IsRegularOpen && shopConfig.RegularBegin.HasValue)
                {
                    pickUpTimeConfig.EarliestTime = shopConfig.RegularBegin.Value;
                }

                pickUpTimeConfig.LatestTime = new TimeSpan(23, 59, 59);
                if (shopConfig.IsRegularOpen && shopConfig.RegularEnd.HasValue)
                {
                    pickUpTimeConfig.LatestTime = shopConfig.RegularEnd.Value;
                }
                return GetPickTimeList(pickUpTimeConfig);
            }

            return ResponseModel<List<GetPickUpTimeListDto>>.Error(Code.CodeEnum.Error, "参数错误");
        }

        /// <summary>
        /// 自提预约时间计算
        /// </summary>
        /// <param name="pickUpTimeConfig"></param>
        /// <returns></returns>
        private ResponseModel<List<GetPickUpTimeListDto>> GetPickTimeList(ShopPickUpTimeConfig pickUpTimeConfig)
        {
            var data = new List<GetPickUpTimeListDto>();
            List<PeriodItem> Items = GetTodayPeriod(pickUpTimeConfig);
            //当天时段无可用，则需要展示下一天
            if (Items.Count > 0)
            {
                data.Add(new GetPickUpTimeListDto
                {
                    Day = 0,
                    Items = Items,
                    DateDesc = GetDateFormate(DateTime.Now, 1),
                    WeekDesc = GetDateFormate(DateTime.Now, 2),
                });
            }
            if (pickUpTimeConfig.LongestPeriod == 0 && Items.Count == 0)
            {
                Items = GetNextDayPeriod(pickUpTimeConfig);
                data.Add(new GetPickUpTimeListDto
                {
                    Day = 1,
                    Items = Items,
                    DateDesc = GetDateFormate(DateTime.Now.AddDays(1), 1),
                    WeekDesc = GetDateFormate(DateTime.Now.AddDays(1), 2),
                });
                return ResponseModel<List<GetPickUpTimeListDto>>.Success(data);
            }
            for (int i = 1; i < pickUpTimeConfig.LongestPeriod; i++)
            {
                var _Items = GetNextDayPeriod(pickUpTimeConfig);
                data.Add(new GetPickUpTimeListDto
                {
                    Day = i,
                    Items = _Items,
                    DateDesc = GetDateFormate(DateTime.Now.AddDays(i), 1),
                    WeekDesc = GetDateFormate(DateTime.Now.AddDays(i), 2),
                });
            }

            return ResponseModel<List<GetPickUpTimeListDto>>.Success(data);
        }

        /// <summary>
        /// 获取sku图片
        /// </summary>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<ProductPropertyValue> GetSkuPhoto(List<long> productIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductPropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.ImgUrl != null && x.ImgUrl != "").ToList();
            }
        }

        /// <summary>
        /// 获取集团商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuIds"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<string> FiterGroupSku(long mallID, List<string> skuIds)
        {
            if (skuIds.Count == 0)
            {
                return new List<string>();
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var skuList = work.ProductSpecRep.GetReadOnlyDbSet().AsNoTracking().Where(x => skuIds.Contains(x.PropertyValueIds)).ToList();
                var productIds = skuList.Select(x => x.ProductID).ToList();
                var productList = work.ProductRep.GetList(x => productIds.Contains(x.ID)).ToList();
                var groupProductIdList = productList.Where(x => x.GroupID > 0 && x.MallID != mallID).ToList();
                if (groupProductIdList.Count == 0)
                {
                    return new List<string>();
                }
                productIds = groupProductIdList.Select(x => x.ID).ToList();
                return skuList.Where(x => productIds.Contains(x.ProductID)).Select(x => x.PropertyValueIds).ToList();
            }
        }
    }
}
