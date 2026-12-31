using Dop.Api.OrderOrderDetail.Data;
using Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc.TagHelpers.Cache;
using Microsoft.Extensions.Caching.Memory;
using MongoDB.Bson;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.ProductPromotion;
using ShoppingMall.ClientApp.Business.ThirdProduct;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Coupon;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.BusinessModel.Response;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Product;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Express;
using ShoppingMall.Enum.PutInProduct;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 商品
    /// </summary>
    public class ProductService
    {
        #region GetInstance

        private static Lazy<ProductService> _instance = new Lazy<ProductService>(() => new ProductService());
        public static ProductService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        LabelRepository labelRep => RepositoryContainer.Resolve<LabelRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        UserAddressRepository userAddressRep => RepositoryContainer.Resolve<UserAddressRepository>();



        private Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new Microsoft.Extensions.Caching.Memory.MemoryCache(new MemoryCacheOptions()));
        #endregion

        #region 商品列表
        /// <summary>
        /// 商品列表
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="typeId">排序ID（1：新品，201：价格降序，202：价格升序，301：积分降序，302：积分升序,401：销量降序 402 ：销量升序）</param>
        /// <param name="categoryID"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="pNameLike">商品名称模糊匹配</param>
        /// <param name="categoryId">商品分类ID</param>
        /// <param name="page">总页数</param>
        /// <param name="iCan">我能兑换开启</param>
        /// <param name="myBonus">我当前的积分</param>
        /// <param name="productID">查找该商品同店铺同类商品+其他店铺同类的商品。支持瀑布流展示</param>
        /// <returns></returns>
        public ProductResponse GetList(long mid, out int page, long? categoryId, int typeId, int pi = 1, int ps = 10, string pNameLike = null, bool iCan = false
            , decimal myBonus = 0, long? sid = null, bool miniIndex = false, int categoryType = 1, long parentCategoryID = 0
            , List<long> refIds = null, RefType refType = RefType.MoneyOff, long productID = 0, DeliveryChannelType platform = 0, bool includePromotion = false,int bonusFilterType=0)
        {
            ProductResponse data = new ProductResponse();

            List<Product> list = null;
            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;
            List<ProductAuth> authList = null;
            //商品ID集合
            IEnumerable<long> productIDs = null;
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mid);
            if (mallConfig == null)
            {
                page = 1;
                return data;
            }
            var cacheKey = $"{mid}_{pi}_{ps}_{pNameLike}_{iCan}_{myBonus}_{typeId}_{(sid?.ToString() ?? "")}_{miniIndex}_{categoryType}_{parentCategoryID}_{(refIds == null ? "" : JsonConvert.SerializeObject(refIds))}_{refType}_{productID}_{platform}_{bonusFilterType}";
            cacheKey = Common.MD5_32(cacheKey, true);
            memoryCache.Value.TryGetValue(cacheKey, out data);
            if (data != null)
            {
                page = data.page;
                productIDs = data.ProducList.Select(x => x.ID).ToList();
                using (UnitOfWork work = new UnitOfWork())
                {
                    //获取商品对应的规格
                    specList = ProductBusiness.GetInstance.GetSpecListByProductIDs(work, productIDs).ToList();
                    specExpensesList = ProductBusiness.GetInstance.GetListByProductIDs(work, mid, productIDs).ToList();
                    foreach (var product in data.ProducList)
                    {

                        var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                        if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                        var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                        if (specExpensesDefault != null)
                        {
                            product.MarketPrice = mallConfig.HideMarkPrice ? 0 : specExpensesDefault.MarketPrice;
                            product.Price = specExpensesDefault.Price;
                            product.Bonus = specExpensesDefault.Points;
                        }
                        if (mallConfig.HideMarkPrice)
                        {
                            product.MarketPrice = 0;
                        }
                    }
                }
                return data;
            }
            else
            {
                data = new ProductResponse();
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                list = ProductBusiness.GetInstance.GetList(work, mid, out page, categoryId, typeId, pi, ps, pNameLike, iCan, myBonus, sid, miniIndex, categoryType, parentCategoryID, refIds, refType, productID, platform, mallConfig: mallConfig, bonusFilterType: bonusFilterType);
                if (list == null || list.Count == 0) { return data; }
                //如设置了自动开始结束时间，过了结束时间 商品为下架状态
                foreach (var item in list)
                {
                    if (mallConfig.HideMarkPrice)
                    {
                        item.MarketPrice = 0;
                    }
                    if (item.PutawayEndTime.HasValue && item.PutawayEndTime.Value < DateTime.Now)
                    {
                        item.OnSaleStatus = OnSaleStatus.Offline;
                    }
                }

                data.ProducList = list.Select(x => ModelConverter.ConvertObject<Product, ProductSModel>(x)).ToList();

                //if (data.ProducList.Exists(x => x.GroupID > 0 && x.MallID != mid))
                //{
                //    //集团公共库商品 商户信息调整
                //    var groupConfig = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallConfig.GroupID) ?? new ShopBaseConfig();
                //    foreach (var item in data.ProducList)
                //    {
                //        if (item.GroupID > 0 && item.MallID != mid)
                //        {
                //            item.ShopID = groupConfig.ShopID;
                //            item.ShopName = groupConfig.ShopName;
                //        }
                //    }
                //}
                productIDs = data.ProducList.Select(x => x.ID);

                //获取商品对应的规格
                specList = ProductBusiness.GetInstance.GetSpecListByProductIDs(work, productIDs).ToList();
                //获取商品对应的售价体系
                specExpensesList = ProductBusiness.GetInstance.GetListByProductIDs(work, mid, productIDs).ToList();
                //获取商品对应的会员权限
                authList = ProductAuthBusiness.GetInstance.GetVipRights(work, productIDs, mid);
            }

            //仅老版本获取
            if (includePromotion)
            {
                #region 获取商品优惠种类
                //优惠券
                var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(mid);
                GetProductPromotionCategory(couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), data.ProducList ?? new List<ProductSModel>());
                //满减
                GetProductMoneyOff(mid, data.ProducList ?? new List<ProductSModel>(), true);

                //拼团
                GetProductGroupInfo(data.ProducList ?? new List<ProductSModel>());

                //分销推广
                GetProducDisInfo(data.ProducList ?? new List<ProductSModel>());


                #endregion
            }

            #region 获取商品图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto);
            if (photoList == null || photoList.Count == 0) { return data; }
            #endregion

            //获取商品起售数量
            var expandList = ProductBusiness.GetInstance.GetProductExpand(productIDs.ToList());

            #region 处理商品结果
            foreach (var product in data.ProducList)
            {
                #region 默认图片
                var photo = photoList.FirstOrDefault(x => x.RID == product.ID && x.IsDefault);
                if (photo != null)
                {
                    product.PhotoDefault = ImageUtility.GetPhotoUrl(photo.Url);
                }
                #endregion

                #region 默认售价
                var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                if (specExpensesDefault != null)
                {
                    product.MarketPrice = mallConfig.HideMarkPrice ? 0 : specExpensesDefault.MarketPrice;
                    product.Price = specExpensesDefault.Price;
                    product.Bonus = specExpensesDefault.Points;
                }
                #endregion

                #region 会员权限
                var auth = authList.FirstOrDefault(x => x.MallID == mid && x.ProductID == product.ID);
                if (auth != null)
                {
                    product.MallCardLevels = auth.MallCardLevels;
                    product.VIPCardLevels = auth.VIPCardLevels;
                }
                #endregion

                //如总库存 小于起售数量 则显示已售罄
                product.StartNum = expandList.FirstOrDefault(x => x.ProductId == product.ID)?.StartNum ?? 1;
                if (product.StartNum == 0) { product.StartNum = 1; }
                if (product.StoreCount < product.StartNum)
                {
                    product.StoreCount = 0;
                }

            }
            #endregion
            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(5, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, data, expireTime);
            return data;
        }



        /// <summary>
        ///判断商品是否有优惠券
        /// </summary>
        /// <param name="Tuples"></param>
        /// <param name="shoppingCartSModels"></param>
        public void GetProductPromotionCategory(List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> Tuples, List<ProductSModel> shoppingCartSModels)
        {
            foreach (var item in Tuples)
            {
                foreach (var sModel in shoppingCartSModels)
                {
                    if (!CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ID, item.Item2, item.Item3))
                    {
                        continue;
                    }
                    if (sModel.PromotionTypeList == null)
                    {
                        sModel.PromotionTypeList = new List<PromotionInfo>();
                    }
                    if (sModel.PromotionTypeList.Exists(x => x.PromotionType == PromotionCatetory.Promotion))
                    {
                        continue;
                    }
                    sModel.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.Promotion,
                        PromotionName = PromotionCatetory.Promotion.GetDescription()
                    });
                }
            }
        }

        /// <summary>
        /// 判断商品是否有满减优惠
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shoppingCartSModels"></param>
        public void GetProductMoneyOff(long mallID, List<ProductSModel> shoppingCartSModels, bool isCategory = false)
        {
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID);
            if (list == null || list.Count == 0)
                return;
            shoppingCartSModels.ForEach(item =>
            {
                item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                item.BudgetList = new List<BudgetSModel>();
                foreach (var m in list)
                {
                    foreach (var x in m.MoneyOffDiscountList)
                    {

                        var extent = new PromotionExtent();
                        if (x.JoinType == MoneyOffJoinType.AllShop)
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ShopID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.ProductId).Contains(item.ID))
                        {
                            extent.PropertyValueIds = x.Items.Where(t => t.ProductId == item.ID).Select(o => o.PropertyValueIds).ToList();
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                    }

                    if (!m.OpenBudget) { continue; }
                    item.BudgetList.Add(new BudgetSModel
                    {
                        Desc = m.BudgetDesc,
                        Type = (int)m.MoneyOffType
                    });
                }
                //去重
                if (isCategory)
                {
                    item.PromotionTypeList = item.PromotionTypeList.GroupBy(o => o.PromotionType).Select(x => new PromotionInfo
                    {
                        PromotionType = x.Key,
                        PromotionName = x.FirstOrDefault().PromotionName,
                        RefId = x.FirstOrDefault().RefId,
                        Extent = x.FirstOrDefault().Extent
                    }).ToList();
                }
                else
                {
                    item.PromotionTypeList = item.PromotionTypeList.Distinct().ToList();
                }

            });


        }

        /// <summary>
        /// 获取满减描述
        /// </summary>
        /// <param name="discount"></param>
        /// <returns></returns>
        public string GetMoneyOffDesc(MoneyOffType moneyOffType, MoneyOffDiscount discount)
        {
            return PromotionRuleDescHelper.MoneyOffRuleDesc(moneyOffType, discount);
        }

        /// <summary>
        /// 判断商品是否有拼团
        /// </summary>
        /// <param name="shoppingCartSModels"></param>
        public void GetProductGroupInfo(List<ProductSModel> shoppingCartSModels)
        {
            var pids = shoppingCartSModels.Select(x => x.ID).ToList();

            var gItems = GroupBusiness.GetInstance.GetValidGItemsByPIDs(pids);
            if (gItems == null || gItems.Count == 0)
                return;

            var gItemDic = gItems.GroupBy(x => x.ItemID).ToDictionary(x => x.Key);

            foreach (var item in gItemDic)
            {
                ProductSModel pSModel = shoppingCartSModels.FirstOrDefault(x => x.ID == item.Key);

                if (pSModel != null)
                {
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.Group,
                        RefId = item.Value.FirstOrDefault().GAID,
                        PromotionName = "拼团"
                    };

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }

        /// <summary>
        /// 判断商品是否有分销推广
        /// </summary>
        /// <param name="shoppingCartSModels"></param>
        public void GetProducDisInfo(List<ProductSModel> shoppingCartSModels)
        {
            var pids = shoppingCartSModels.Select(x => x.ID).ToList();

            var disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(pids);
            if (disItems == null || disItems.Count == 0)
                return;

            var disItemDic = disItems.GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in disItemDic)
            {
                ProductSModel pSModel = shoppingCartSModels.FirstOrDefault(x => x.ID == item.Key);

                if (pSModel != null)
                {
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.None,
                        RefId = item.Value.FirstOrDefault().DAID,
                        PromotionName = "推广"
                    };

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }

        /// <summary>
        /// 判断商品是否有勋章优惠
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="productSModels"></param>
        public void GetProductMedalInfo(long mid, List<ProductSModel> productSModels)
        {
            var productIds = productSModels.Select(x => x.ID).ToList();
            var shopIds = productSModels.Select(x => x.ShopID).ToList();
            var activities = PromotionBusiness.Instance.GetMedalActivites(mid, productIds, shopIds, new List<MedalRuleType> { MedalRuleType.Promotion, MedalRuleType.VipPromotion });
            if (activities.Count == 0)
            {
                return;
            }
            var rules = PromotionBusiness.Instance.GetActivityRules(mid, activities.Select(x => x.ID).ToList());
            foreach (var item in productSModels)
            {
                foreach (var act in activities)
                {
                    if ((act.JoinItems.Any(t => t.ProductId == item.ID) && act.JoinType == MedalJoinType.Product) ||
                (act.JoinItems.Any(t => t.ShopId == item.ShopID) && act.JoinType == MedalJoinType.Shop))
                    {
                        var extent = new PromotionExtent();
                        if (act.JoinType == MedalJoinType.Shop)
                        {
                            extent.IsAll = true;
                            //extent.PropertyValueIds = item.SkuList.Select(x => x.PropertyValueIds).ToList();
                        }
                        else if (item.SkuList != null)
                        {
                            extent.PropertyValueIds = act.JoinItems.Select(x => x.SkuId).ToList().Intersect(item.SkuList.Select(x => x.PropertyValueIds).ToList()).ToList();
                        }
                        var _rules = rules.Where(x => x.ActivityId == act.ID).ToList();
                        var promotionDescList = new List<string>();
                        foreach (var rule in _rules)
                        {
                            promotionDescList.Add(PromotionBusiness.Instance.GetRuleDescription(rule));
                        }
                        item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                        item.PromotionTypeList.Add(new PromotionInfo
                        {
                            PromotionType = PromotionCatetory.Medal,
                            PromotionName = string.Join(";\\n", promotionDescList),
                            RefId = act.ID,
                            Extent = extent
                        });
                    }
                }
            }
        }
        #endregion

        /// <summary>
        /// 配送方式排序 0 表示自提
        /// </summary>
        private List<TransportFormType> transportFormTypesSort = new List<TransportFormType> {
           TransportFormType.JDSend,
           TransportFormType.Express,
           TransportFormType.EMS,
           TransportFormType.General,
           TransportFormType.JDProduct,
           0
        };
        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ProductSModel GetDetail(long mid, long id, long? uid, MallConfig mallConfig, int type = 0, DeliveryChannelType platform = 0)
        {

            ProductBModel productBModel = ProductBusiness.GetInstance.GetProduct(mid, id, uid);
            if (productBModel == null || (productBModel.MallID != mid && (productBModel.GroupID > 0 && productBModel.GroupID != mallConfig.GroupID))) { return null; }
            ProductSModel data = ModelConverter.ConvertObject<ProductBModel, ProductSModel>(productBModel);
            if (data == null) { return data; }

            //商品规格 及 计费方式
            List<SkuBModel> skuList = ProductBusiness.GetInstance.GetSkuList(mid, id, data.HasQtyLimit, data.QtyLimit);
            data.SkuList = skuList.Select(x => ModelConverter.ConvertObject<SkuBModel, SkuSModel>(x)).ToList();
            if (data.SkuList == null || data.SkuList.Count == 0)
            {
                return data;
            }

            data = GetDataFromCache(mid, id, type, platform, productBModel, data, mallConfig);
            if (data == null)
            {
                return null;
            }
            #region 开售信息
            data.OnSaleTime = productBModel.PutawayStartTime;
            if (uid > 0 && productBModel.PutawayStartTime.HasValue && productBModel.PutawayStartTime.Value > DateTime.Now)
            {
                data.IsUserSaleRemind = UserInfoBusiness.GetInstance.GetProductSaleRemindForUser(uid.Value, data.ID).Data;
            }
            if (data.OnSaleTime.HasValue && data.OnSaleTime.Value > DateTime.Now)
            {
                data.IsOpenSaleRemind = true;
            }
            #endregion

            return data;

        }

        /// <summary>
        /// 从缓存取值
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="platform"></param>
        /// <param name="productBModel"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private ProductSModel GetDataFromCache(long mid, long id, int type, DeliveryChannelType platform, ProductBModel productBModel, ProductSModel data, MallConfig mallConfig)
        {
            string cacheKey = $"{mid}_{id}_other_base";
            memoryCache.Value.TryGetValue(cacheKey, out ProductSModel cacheData);
            bool havaCache = false;
            if (cacheData != null)
            {
                havaCache = true;
                SetCacheToData(data, cacheData);
            }
            else
            {
                cacheData = new ProductSModel();
            }

            if (!havaCache)
            {
                data = GetShopInfo(mid, data, mallConfig, cacheData);
                if (data == null)
                {
                    return null;
                }

                //获取商品的视频
                cacheData.VideoUrl = VideoBusiness.GetInstance.GetVideoByRefId(id, VideoType.Product)?.Url ?? "";

                //获取商品图片集合
                cacheData.PhotoList = PhotoBusiness.GetInstance.GetPhotoList(id, ShoppingMall.Enum.PhotoType.ProductPhoto).Select(x => ModelConverter.ConvertObject<ShoppingMall.Entity.Photo, PhotoSModel>(x)).ToList();
                //获取商品分享图片
                cacheData.SharePhoto = PhotoBusiness.GetInstance.GetPhotoList(id, ShoppingMall.Enum.PhotoType.ProductSharePhoto).Select(x => ModelConverter.ConvertObject<ShoppingMall.Entity.Photo, PhotoSModel>(x)).FirstOrDefault()?.Url ?? "";
                //获取商品默认图片
                PhotoSModel photoSModel = cacheData.PhotoList.Where(x => x.IsDefault).FirstOrDefault() ?? new PhotoSModel();
                if (photoSModel != null) { cacheData.PhotoDefault = photoSModel.Url; }

                //获取商场相关信息
                cacheData.MallName = MallBusiness.GetInstance.GetMallName(mid);

                #region 商品物流相关配置
                if ((data.DeliverType & DeliverType.Logistics) == DeliverType.Logistics)
                {
                    DeliverTemplate deliverTemplate = DeliverTemplateBusiness.GetInstance.GetByID(data.DeliverTemplateID);
                    if (deliverTemplate != null)
                    {
                        cacheData.SendDesc = DeliverTemplateHelper.GetSendDesc(deliverTemplate.SendTime);
                        var query = from a in transportFormTypesSort
                                    join b in deliverTemplate.TransportFormTypeList on a equals b
                                    select a;

                        cacheData.TransportFormTypeList = query.ToList();

                    }
                }
                #endregion

                //评论平均分 前端确认没有使用，暂时去掉
                //var commentStatics = CommentStaticsBusiness.GetInstance.GetCommentStaticsByPID(id, Enum.CommitType.ItemCommit);// CommentStaticsRep.Get(t => t.Type == Mc.Mall.Enum.MMall.CommitType.ItemCommit && t.RID == item.ID);
                //cacheData.AVGScore = commentStatics != null ? commentStatics.AVGScore : 0;

                //商品属性
                List<PropertyValueBModel> properyList = ProductBusiness.GetInstance.GetPropertyAndValueList(id);
                cacheData.PropertyValueList = properyList.Select(x => ModelConverter.ConvertObject<PropertyValueBModel, PropertyValueSModel>(x)).ToList();


                try
                {
                    #region 获取商品折扣信息
                    //获取商户配置的商品折扣信息
                    ShopMarketingConfig smConfig = ShopMarketingConfigBusiness.GetInstance.GetByShopID(data.MallID, data.ShopID);
                    cacheData.ProductDiscountRateModel = new ProductDiscountRateModel()
                    {
                        //只有商品自己和对应商户的会员折扣开关都打开了，才算开启了折扣
                        IsOpenCLDiscount = smConfig.IsOpenCLDiscount && productBModel.IsOpenCLDiscount,
                        CardLevelDRConfigModelList = ModelConverter.ConvertObject<List<CardLevelDRConfig>, List<CardLevelDRConfigModel>>(smConfig.CardLevelDRConfigList)
                    };
                    //按照折扣率顺序排列
                    if (cacheData.ProductDiscountRateModel.CardLevelDRConfigModelList != null)
                    {
                        cacheData.ProductDiscountRateModel.CardLevelDRConfigModelList = cacheData.ProductDiscountRateModel.CardLevelDRConfigModelList.OrderBy(x => x.DiscountRate).ToList();
                    }
                    #endregion
                }
                catch (Exception ex)
                {

                }


                #region 商品支持的会员权限信息

                ProductAuthResponse productAuth = ProductBusiness.GetInstance.GetSupportedCards(mid, id);
                cacheData.HasAuthLimit = productAuth.HasAuthLimit;
                cacheData.LimitDesc = productAuth.LimitDesc;
                #endregion
                cacheData.PromotionTypeList = new List<PromotionInfo>();
                if (type < 2)
                {
                    //获取优惠信息
                    ProductPormotionFactory.GetInstance.GetProductPromotion(mid, new List<ProductSModel> { data }, type);
                    cacheData.PromotionTypeList = data.PromotionTypeList;
                }

                cacheData.ProductPrepaidType = productBModel.ProductPrepaidType;
                cacheData.ServiceLabelList = GetProductServiceLabel(productBModel);
                productBModel.MallID = mid;
                productBModel.ShopID = data.ShopID;
            }


            //商品电子券数据
            var specCouponList = new List<SpecCoupon>();

            if (!havaCache && data.ProductPrepaidType == ProductPrepaidType.Coupon)
            {
                specCouponList = OrderCouponBusiness.GetInstance.GetSpecCouponByPID(data.ID);
            }

            #region 从第三方接口中获取商品实际库存（接入第三方商品时使用）
            //Get3TPStore(mid, data);
            #endregion

            //计算此商品剩余的总库存-库存需要取当前售卖中sku的总库存
            data.StoreCount = data.SkuList.Sum(x => x.StoreCount);
            //计算此商品总的销售数量 -销量需要取所有sku的总销量

            for (int i = 0; i < data.SkuList.Count; i++)
            {
                if (i == 0 && data.SkuList[i].PropertyValueIds == "-1")
                {
                    data.MarketPrice = data.SkuList[i].MarketPrice;
                    data.Price = data.SkuList[i].SkuPrice;
                    data.Bonus = data.SkuList[i].Bonus;
                }

                //电子券商品的规格券信息
                if (!havaCache && data.ProductPrepaidType == ProductPrepaidType.Coupon && specCouponList.Count > 0)
                {
                    var specCoupons = specCouponList.Where(x => x.PropertyValueIds == data.SkuList[i].PropertyValueIds);

                    data.SkuList[i].PutInIDList = specCoupons.Select(x => x.PutInID).Distinct().ToList();
                }

            }
            cacheData.SkuList = data.SkuList;

            //西瓜券每次仅购买单个数量
            if (data.StoreCount > 1 && productBModel.DeliverType == DeliverType.Coupon && productBModel.ProductPlatform == ProductPlatformEnum.XGCoupon)
            {
                data.StoreCount = 1;
            }

            #region 兼容默认规格
            var defaultSku = data.SkuList.FirstOrDefault(x => x.isDefault);
            if (defaultSku == null)
            {
                defaultSku = data.SkuList[0];
                defaultSku.isDefault = true;
            }
            data.MarketPrice = defaultSku.MarketPrice;
            data.Price = defaultSku.SkuPrice;
            data.Bonus = defaultSku.Bonus;
            cacheData.ProductPlatform = data.ProductPlatform;
            cacheData.ID = data.ID;
            #endregion
            if (!havaCache && platform == DeliveryChannelType.TiktokApplet)
            {
                cacheData.ThirdProductID = GetThirdProductID(productBModel.ID);
                cacheData.TiktokShopList = productBModel.TiktokShopList?.Select(x => new TiktokShopModel(x.ShopID, x.ShopName)).ToList() ?? new List<TiktokShopModel>();
                TiktokProductHandle(cacheData, specCouponList, mid);
            }

            SetCacheToData(data, cacheData);

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(10, IntervalType.Second).AddSeconds(60);
            memoryCache.Value.Set(cacheKey, cacheData, expireTime);
            return data;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="data"></param>
        /// <param name="mallConfig"></param>
        /// <param name="cacheData"></param>
        /// <returns></returns>
        private ProductSModel GetShopInfo(long mid, ProductSModel data, MallConfig mallConfig, ProductSModel cacheData)
        {

            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(data.MallID, data.ShopID);
            var tup = ShopService.GetInstance.GetCloseTimeDes(shopBaseConfig);
            cacheData.CloseType = tup.Item1;


            Shop shop = null;

            if (data.GroupID > 0 && data.MallID != mid)
            {
                //集团公共库 从别的商户导入的 店铺如果打烊则提示已下架
                if (cacheData.CloseType != 0)
                {
                    return null;
                }
                var groupConfig = ShopBaseConfigBusiness.GetInstance.GetByGroupID(mallConfig.GroupID) ?? new ShopBaseConfig();
                data.SourceMallID = data.MallID;
                data.ShopID = groupConfig.ShopID;
                data.MallID = mid;
                shop = new Shop()
                {
                    ID = groupConfig.ShopID,
                    Name = groupConfig.ShopName
                };
            }
            else
            {
                // 获取商户相关信息
                shop = ShopBusiness.GetInstance.Get(data.ShopID);
            }
            //商户不存在，需提示用户
            if (shop == null)
            {
                return null;
            }

            //查看本地商户是否禁用
            if (data.ShopID != RepositoryConfig.VirtulShopID)
            {
                var ShopIsShow = ShopBusiness.GetInstance.ShopIsShow(mid, data.ShopID);
                if (!ShopIsShow)
                {
                    return null;
                }
            }

            cacheData.ShopName = shop.Name;
            cacheData.ShopPhone = shop.Telphone;
            cacheData.ShopAddress = shop.Address;
            if (shop.ShopFloorList != null && shop.ShopFloorList.Count > 0)
            {
                cacheData.FloorName = shop.ShopFloorList[0].FloorName;
                cacheData.DoorNo = shop.ShopFloorList[0].DoorNo;
                cacheData.FloorID = shop.ShopFloorList[0].FloorID;
            }
            return data;
        }

        private static void SetCacheToData(ProductSModel data, ProductSModel cacheData)
        {
            data.ShopName = cacheData.ShopName;
            data.ShopPhone = cacheData.ShopPhone;
            data.ShopAddress = cacheData.ShopAddress;
            data.FloorName = data.FloorName;
            data.DoorNo = cacheData.DoorNo;
            data.FloorID = cacheData.FloorID;
            //获取商品的视频
            data.VideoUrl = cacheData.VideoUrl;

            //获取商品图片集合
            data.PhotoList = cacheData.PhotoList;
            //获取商品分享图片
            data.SharePhoto = cacheData.SharePhoto;
            data.PhotoDefault = cacheData.PhotoDefault;
            data.MallName = cacheData.MallName;
            data.SendDesc = cacheData.SendDesc;
            data.TransportFormTypeList = cacheData.TransportFormTypeList;
            data.AVGScore = cacheData.AVGScore;
            data.PropertyValueList = cacheData.PropertyValueList;
            data.ProductDiscountRateModel = cacheData.ProductDiscountRateModel;
            data.HasAuthLimit = cacheData.HasAuthLimit;
            data.LimitDesc = cacheData.LimitDesc;
            data.CloseType = cacheData.CloseType;
            data.PromotionTypeList = cacheData.PromotionTypeList;
            data.ProductPlatform = cacheData.ProductPlatform;
            data.ServiceLabelList = cacheData.ServiceLabelList;
            data.ThirdProductID = cacheData.ThirdProductID;
            data.SafeguardDesc = cacheData.SafeguardDesc;
            data.ProductNotice = cacheData.ProductNotice;
            data.TiktokShopList = cacheData.TiktokShopList;
        }

        /// <summary>
        /// 抖音商品相关
        /// </summary>
        /// <param name="detail"></param>
        /// <param name="specCouponList"></param>
        /// <param name="mid"></param>
        private void TiktokProductHandle(ProductSModel detail, List<SpecCoupon> specCouponList, long mid)
        {
            if (detail.ProductPrepaidType != ProductPrepaidType.Coupon)
            {
                return;
            }

            if (detail.ProductPlatform == ProductPlatformEnum.TiktokCode)
            {
                detail.SafeguardDesc = "随时退·过期退";
                var expand = productExpandRep.Get(x => x.ProductId == detail.ID);
                if (expand.TiktokCodeTimeType == 2)
                {
                    detail.ProductNotice = $"购买后{(expand.TiktokCodeValidDay == 1 ? "当天有效" : $"{expand.TiktokCodeValidDay}天内有效")}";
                }
                else
                {
                    detail.ProductNotice = $"{expand.TiktokCodeSTime?.ToString("yyyy-MM-dd")} 至 {expand.TiktokCodeETime?.ToString("yyyy-MM-dd")} 可用";
                }
                return;
            }

            if (specCouponList.Exists(x => x.AnyRefund))
            {
                detail.SafeguardDesc += "随时退";
            }

            if (specCouponList.Exists(x => x.ExpireAutoRefund))
            {
                detail.SafeguardDesc += "·过期退";
            }
            try
            {
                var res = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetRuleByPutIDs(new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsParam
                {

                    MallID = mid,
                    PICMIDList = new List<long> { specCouponList.FirstOrDefault()?.PutInID ?? 0 }
                });
                var coupon = res.Data?.FirstOrDefault() ?? new Mc.Coupon.API.ContractModel.DTO.V1.Rule.GetRuleByPutIDsModel();
                detail.ProductNotice = res.Data?.FirstOrDefault()?.ValidityPeriod ?? "";
                if (!string.IsNullOrWhiteSpace(detail.ProductNotice) && coupon.IndateType == Mc.CouponCenter.Enum.IndateType.Fixed)
                {
                    detail.ProductNotice += "可用";
                }
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 第三方商品编码
        /// </summary>
        /// <param name="productId"></param>
        /// <returns></returns>
        private string GetThirdProductID(long productId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductDeliveryChannels.Get(x => x.ProductID == productId && !x.IsDeleted && x.Status == Status.Normal)?.ThirdProductID ?? "";
            }
        }

        /// <summary>
        /// 获取商品服务标签
        /// </summary>
        /// <param name="productBModel"></param>
        /// <returns></returns>
        public List<ServiceLabel> GetProductServiceLabel(ProductBModel productBModel)
        {
            //公共库商品不处理
            if (productBModel.ShopID <= 0 || productBModel.ShopID == RepositoryConfig.VirtulShopID)
            {
                return new List<ServiceLabel>();
            }


            List<Label> allLabelList = productBModel.SourceMallID == 0 ? labelRep.GetListByGroup(productBModel.GroupID, LabelType.Service_Product)
                : labelRep.GetListByMall(productBModel.SourceMallID, LabelType.Service_Product);
            if (allLabelList.Count == 0)
            {
                return new List<ServiceLabel>();
            }
            //全场通用标签集合
            List<Label> universalList = allLabelList.Where(x => x.LabelScope == LabelScope.Universal).ToList();
            //商场自营商户通用标签集合
            List<Label> mallSelfShopGeneralList = new List<Label>();

            ShopShowConfig shopConfig = shopShowConfigRep.GetSettingByShopID(productBModel.SourceMallID, productBModel.SourceShopID);
            if (shopConfig?.IsMallShop ?? false)
            {
                mallSelfShopGeneralList = allLabelList.Where(x => x.LabelScope == LabelScope.MallSelfShopGeneral).ToList();
            }

            //商品自己选的标签
            //注：因为可能会有选择标签后又关闭了标签开关的情况，但是加了全场通用标签后会导致后台跟前端效果不一致导致问题
            //List<Label> selectList = new List<Label>();
            //if (productBModel.OpenServiceLabel)
            //{
            //    selectList = labelRep.GetListByIds(productBModel.MallID, productBModel.ServiceLabelIdList ?? new List<long>(), LabelType.Service_Product);
            //}
            List<Label> selectList = labelRep.GetListByIds(productBModel.MallID, productBModel.ServiceLabelIdList ?? new List<long>(), LabelType.Service_Product);

            List<Label> mergeList = new List<Label>();
            mergeList.AddRange(universalList);
            mergeList.AddRange(mallSelfShopGeneralList);
            mergeList.AddRange(selectList);
            mergeList = mergeList.Distinct(x => x.ID).OrderByDescending(x => x.Sort).OrderByDescending(x => x.ID).ToList();
            if (universalList.Count > 0 || mallSelfShopGeneralList.Count > 0)
            {
                productBModel.OpenServiceLabel = true;
            }
            return mergeList.Select(x => new ServiceLabel
            {
                Name = x.Name,
                Desc = x.Desc
            }).ToList();
        }

        /// <summary>
        /// 从第三方接口中获取商品实际库存（接入第三方商品时使用）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="data"></param>
        private void Get3TPStore(long mallID, ProductSModel data)
        {
            switch (data.ProductSource3TP)
            {
                case ProductSource3TP.RMIS: //昂捷
                    GetRMISStore(mallID, data);
                    break;
            }
        }

        /// <summary>
        /// 获取昂捷商品库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="data"></param>
        private void GetRMISStore(long mallID, ProductSModel data)
        {
            IEnumerable<string> skuCodes = data.SkuList.Select(x => x.Code);
            Dictionary<string, int> skuDic = RMISBusiness.GetInstance.GetGdsStores(mallID, skuCodes);

            foreach (var sku in data.SkuList)
            {
                if (skuDic.ContainsKey(sku.Code))
                {
                    sku.StoreCount = skuDic[sku.Code];
                    //TODO：小程序不认识小于0的库存，所以在此处处理
                    if (sku.StoreCount < 0)
                    {
                        sku.StoreCount = 0;
                    }
                }
                else
                {
                    sku.StoreCount = 0;
                }
            }
        }

        #region 获取当前商品支持的会员权限列表

        /// <summary>
        /// 获取当前商品支持的会员权限列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productID"></param>
        /// <returns></returns>
        public ProductAuthResponse GetSupportedCards(long mallID, long productID)
        {
            return ProductBusiness.GetInstance.GetSupportedCards(mallID, productID);
        }

        #endregion


        /// <summary>
        /// 商品详情
        /// </summary>
        /// <param name="supportSeckill">true|支持秒杀功能，false|不支持秒杀功能（兼容旧版本小程序及h5）</param>
        /// <param name="supportGA">true|支持拼团功能，false|不支持拼团功能（兼容旧版本小程序及h5）</param>
        public ResponseModel<ProductSModel> GetDetailExt(long mid, long id, long seckillID = 0, string propertyValueIds = null, bool supportSeckill = false, long uid = 0, int type = 0, bool supportGA = false, long gaID = 0, long gOrderID = 0, DeliveryChannelType platform = 0, ServiceModel.Product.GetProductDetailRequest request = null)
        {
            ResponseModel<ProductSModel> response = new ResponseModel<ProductSModel>();
            var mallConfig = MallConfigBusiness.GetInstance.GetByCache(mid) ?? new ShoppingMall.Entity.MallConfig();
            // 获取商品详情
            var detail = GetDetail(mid, id, uid, mallConfig, type, platform);

            if (detail == null || detail.SkuList == null)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "该商品还未上架或已下架，请浏览其它商品";
                return response;
            }

            detail.NotReFund = mallConfig.NotReFund;
            detail.NotReFundTips = mallConfig.NotReFundTips;
            detail.OnSaleProductCount = GetShopOnSaleProductCount(detail.MallID, detail.ShopID);

            //如果支持秒杀，则需要重新计算秒杀价格,兼容旧版本小程序及h5处理
            if (supportSeckill)
            {
                SetSeckillProduct(mid, detail, propertyValueIds);
            }

            //如果支持拼团，则需要重新计算拼团价格,兼容旧版本小程序及h5处理
            if (supportGA)
            {
                var res = ResetSkusByGA(mid, id, detail, propertyValueIds, gaID, gOrderID, uid);
                if (res.Code != Code.CodeEnum.Success)
                {
                    response.Code = res.Code;
                    response.Message = res.Message;
                }

            }
            if (!detail.IsOpenSaleRemind && detail.StartNum > 1 && detail.SkuList.FirstOrDefault(x => x.OnGroupingType == 1) == null)
            {
                //所有sku数量总和不能低于起售数量，拼团单独计算，拼团不走购物车
                var allStore = detail.SkuList.Select(x => x.StoreCount).Sum();

                if (allStore < detail.StartNum)
                {
                    detail.SkuList.ForEach(x =>
                    {
                        x.StoreCount = 0;
                    });
                }
            }

            //获取商品推广信息
            ResetSkusByDA(id, detail, propertyValueIds);
            //商品正在参与活动时不隐藏划线价
            if (mallConfig.HideMarkPrice)
            {
                if (!detail.SkuList.Exists(x => x.IsInSeckill) && !detail.SkuList.Exists(x => x.OnGroupingType == 1))
                {
                    detail.MarketPrice = 0;
                    detail.SkuList.ForEach(x => { x.MarketPrice = 0; });
                }
            }
            //享库存与 虚拟商品 -昂捷储值卡充值 都不可以加入购物车
            detail.HideShoppingCart = IsHideCart(detail, platform);
            //vop商品根据当前用户地址获取库存
            GetProductStockByThird(uid, detail, request);

            if (platform == DeliveryChannelType.TiktokApplet && string.IsNullOrWhiteSpace(detail.QtyLimitDesc))
            {
                detail.QtyLimitDesc = "不限购";
            }

            response.Data = detail;
            return response;
        }

        /// <summary>
        /// 获取商户上架商品数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        public long GetShopOnSaleProductCount(long mallID, long shopID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductRep.Count(x => x.MallID == mallID && x.ShopID == shopID && x.OnSaleStatus == OnSaleStatus.OnSale && x.Status == Status.Normal);
            }
        }


        /// <summary>
        /// 判断是否需要隐藏购物车
        /// </summary>
        /// <param name="detail"></param>
        /// <returns></returns>
        private bool IsHideCart(ProductSModel detail, DeliveryChannelType platform)
        {
            return detail.ProductSource3TP == ProductSource3TP.XKCUN || detail.ProductSource3TP == ProductSource3TP.ChengQuan || detail.ProductSource3TP == ProductSource3TP.JDJingXuan
                || platform == DeliveryChannelType.TiktokApplet
                  || (detail.ProductPrepaidType == ProductPrepaidType.Virtual && detail.ProductPlatform == ProductPlatformEnum.AllinPay)
                  || (detail.ProductPrepaidType == ProductPrepaidType.Virtual && detail.ProductPlatform == ProductPlatformEnum.Fulu)
                  || (detail.ProductPrepaidType == ProductPrepaidType.Coupon && detail.ProductPlatform == ProductPlatformEnum.XGCoupon)
                  || (detail.ProductPrepaidType == ProductPrepaidType.TakeOut);
        }

        /// <summary>
        /// 根据地址获取商品库存
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="detail"></param>
        /// <param name="request"></param>
        private void GetProductStockByThird(long uid, ProductSModel detail, GetProductDetailRequest request)
        {
            if (request == null || uid == 0)
            {
                return;
            }
            if (request.UserAddressID <= 0 && string.IsNullOrWhiteSpace(request.Province))
            {
                return;
            }
            if (!ThirdProductFactory.GetInstance.HandleDict.ContainsKey(detail.ProductSource3TP))
            {
                return;
            }
            var service = ThirdProductFactory.GetInstance.HandleDict[detail.ProductSource3TP];
            UserAddress userAddress = new UserAddress
            {
                Province = request.Province,
                City = request.City,
                District = request.District,
                Town = request.Town
            };
            if (request.UserAddressID > 0)
            {
                userAddress = userAddressRep.GetByUidAndId(uid, request.UserAddressID);
            }
            var res = service.CheckSkuStock(detail.SkuList.Where(x => x.StoreCount > 0).Select(x => new Business.ThirdProduct.Model.CheckProductStockModel
            {
                SkuCode = x.Code,
                SkuNum = 1
            }).ToList(), userAddress);
            //报错不处理
            if (res.Code != Code.CodeEnum.Success)
            {
                return;
            }
            foreach (var item in res.Data)
            {
                var sku = detail.SkuList.FirstOrDefault(x => x.Code == item.SkuCode);
                sku.StoreCount = (long)item.SkuNum;
            }
            detail.StoreCount = detail.SkuList.FirstOrDefault(x => x.PropertyValueIds == detail.PropertyValueIds).StoreCount;
        }



        #region 根据当前拼团活动重置商品价格

        /// <summary>
        /// 根据当前拼团活动重置商品价格
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="detail"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="seckillID"></param>
        private ResponseModel ResetSkusByGA(long mid, long id, ProductSModel detail, string propertyValueIds, long gaID, long gOrderID, long? uid = 0)
        {
            ResponseModel result = new ResponseModel();

            //商品详情页面，如果有拼团订单号传入，则表示是受邀请进来，需要判断当前活动状态
            if (gOrderID > 0)
            {
                var gOrder = GroupBusiness.GetInstance.GetGOrderByID(gOrderID);
                if (gOrder.GroupOrderStatus != GroupOrderStatus.OnGrouping || gOrder.RemainCount <= 0)
                {
                    result.Code = Code.CodeEnum.GroupOrderIsEnd;
                    result.Message = "该拼团已结束";
                }
                var gA = GroupBusiness.GetInstance.GetGAData(gOrder.GAID);
                if (gA == null || gA.ETime < DateTime.Now || gA.IsOnLine == false || gA.Status != Mc.Mall.Enum.Status.Normal)
                {
                    result.Code = Code.CodeEnum.GroupOrderIsEnd;
                    result.Message = "该拼团已结束";
                }
                else
                {
                    gaID = gA.ID;//根据gOrderID重置gaID
                }

                if (uid.HasValue && uid.Value > 0)
                {
                    var gJoins = GroupBusiness.GetInstance.GetGJoinByGOrderNos(new List<string>() { gOrder.GroupOrderNo });
                    if (gJoins != null && gJoins.Count > 0)
                    {
                        var _currentJoin = gJoins.FirstOrDefault(x => x.UID == uid.Value);
                        if (_currentJoin != null)
                        {
                            detail.CurrentJoinType = _currentJoin.JoinType;
                            detail.OrderTradeID = _currentJoin.OrderTradeID;
                        }
                    }
                }
            }

            //根据mid+pid集合，查询当前所有生效中、待生效的拼团活动
            List<GroupInProductBModel> groupInfos = GroupBusiness.GetInstance.GetGroupItemsBySkus(mid, id);
            if (groupInfos == null || groupInfos.Count == 0)
            {
                return result;
            }

            #region 设置拼团价格

            foreach (var sku in detail.SkuList)
            {
                #region 获取拼团活动价格信息

                GroupInProductBModel skuGroupInfo = null;

                if (gaID > 0)
                {
                    skuGroupInfo = groupInfos.FirstOrDefault(x => x.PropertyValueIds == sku.PropertyValueIds && x.GAID == gaID);
                }
                if (skuGroupInfo == null)
                {
                    skuGroupInfo = groupInfos.FirstOrDefault(x => x.PropertyValueIds == sku.PropertyValueIds);
                    if (skuGroupInfo == null)
                    {
                        continue;
                    }
                }

                #endregion

                //当前拼团状态（0| 当前无拼团(默认) 1|当前正在拼团 2| 当前正在预告 ）
                int onGroupingType = skuGroupInfo.STime < DateTime.Now && skuGroupInfo.ETime > DateTime.Now ? 1 : 2;
                sku.OnGroupingType = onGroupingType;
                sku.GAID = skuGroupInfo.GAID;
                sku.GroupSTime = skuGroupInfo.STime;
                sku.GroupETime = skuGroupInfo.ETime;
                sku.GroupSalePrice = skuGroupInfo.Price;
                sku.GroupPoint = skuGroupInfo.Points;
                sku.CanCreateGroup = skuGroupInfo.CanCreateGroup;
                if (onGroupingType == 1) //有划线价展示划线价
                {
                    sku.MarketPrice = sku.MarketPrice > 0 ? sku.MarketPrice : sku.SumPrice;
                }
            }

            #endregion

            #region 重置新的默认sku，优先为指定sku，其次任意当前拼团，再其次任意预告拼团

            var skuInDetail = detail.SkuList.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);
            if (skuInDetail == null)
            {
                skuInDetail = detail.SkuList.FirstOrDefault(t => t.OnGroupingType == 1);
            }
            if (skuInDetail == null)
            {
                skuInDetail = detail.SkuList.FirstOrDefault(t => t.OnGroupingType == 2);
            }
            if (skuInDetail != null)
            {
                // 取消原默认
                foreach (var sku in detail.SkuList.Where(t => t.isDefault))
                {
                    sku.isDefault = false;
                }

                // 设置新默认
                skuInDetail.isDefault = true;
            }

            #endregion

            return result;
        }
        #endregion

        #region 商品详情 - 推广信息

        /// <summary>
        /// 获取商品详情的分销推广信息
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <param name="detail"></param>
        /// <param name="propertyValueIds"></param>
        /// <param name="daID"></param>
        /// <returns></returns>
        private ResponseModel ResetSkusByDA(long id, ProductSModel detail, string propertyValueIds)
        {
            ResponseModel result = new ResponseModel();

            //根据mid+pid集合，查询当前所有生效中分销活动信息
            List<DistributionItem> disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(new List<long>() { id });
            if (disItems == null || disItems.Count == 0)
            {
                return result;
            }

            #region 设置拼团价格

            foreach (var sku in detail.SkuList)
            {
                DistributionItem skuDisInfo = disItems.FirstOrDefault(x => x.PropertyValueIds == sku.PropertyValueIds);
                if (skuDisInfo == null)
                {
                    continue;
                }

                int onDisType = skuDisInfo.STime < DateTime.Now && skuDisInfo.ETime > DateTime.Now ? 1 : 2;
                sku.OnDisType = onDisType;
                sku.DAID = skuDisInfo.DAID;
                sku.DItemAmount = skuDisInfo.DItemAmount;
            }

            #endregion

            #region 重置新的默认sku，优先为指定sku，其次任意当前分销
            var skuInDetail = detail.SkuList.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);
            if (skuInDetail == null)
            {
                skuInDetail = detail.SkuList.FirstOrDefault(t => t.OnDisType == 1);
            }
            if (skuInDetail != null)
            {
                // 取消原默认
                foreach (var sku in detail.SkuList.Where(t => t.isDefault))
                {
                    sku.isDefault = false;
                }

                // 设置新默认
                skuInDetail.isDefault = true;
            }

            #endregion

            return result;
        }

        #endregion


        #region 定制

        /// <summary>
        /// 根据商品ID 集合获取商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<ProductListByMallIdResponse> GetProductListByIds(ProductByIdsRequest request)
        {
            if (request.ProductIDs.Count <= 0)
            {
                throw new Exception("缺少必要商品id集合参数");
            }
            if (request.ProductIDs.Count > 20)
            {
                throw new Exception("最多只支持20条数据");
            }
            return ProductBusiness.GetInstance.GetProductListByIds(request);
        }
        #endregion

        /// <summary>
        /// 获取完整视频连接地址
        /// </summary>
        /// <param name="baseUrl"></param>
        /// <param name="url"></param>
        /// <returns></returns>
        public string GetVideoFullSrc(string baseUrl, string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return "";
            }

            return baseUrl + url.Replace("/", "");
        }

        #region 设置秒杀商品的价格与库存

        public void SetSeckillProduct(long mid, ProductSModel detail, string propertyValueIds)
        {
            // 获取sku参与的秒杀活动 当前的与未来的                
            var seckill = SeckillBusiness.GetInstance.GetSeckillByMallId(mid, detail.SkuList.Select(o => o.PropertyValueIds).ToList());
            if (seckill.Count == 0)
            {
                return;
            }
            //获取秒杀商品库存
            IEnumerable<PutInProduct> putInProducts = null;
            if (seckill.Count > 0)
            {
                var putInIds = seckill.Where(o => o.PutInId != 0).Select(o => o.PutInId).ToList();
                if (putInIds.Count != 0)
                    putInProducts = PutInProductBusiness.GetInstance.GetPutInProducts(mid, putInIds, PutTypeEnum.Seckill);
            }

            foreach (var item in detail.SkuList)
            {
                SetOneSeckillProduct(item, seckill.FirstOrDefault(o => o.PropertyValueIds == item.PropertyValueIds), putInProducts);
            }

            var skuInDetail = detail.SkuList.FirstOrDefault(t => t.PropertyValueIds == propertyValueIds);
            if (skuInDetail == null)
            {
                skuInDetail = detail.SkuList.FirstOrDefault(t => t.IsInSeckill);
            }
            if (skuInDetail == null)
            {
                skuInDetail = detail.SkuList.FirstOrDefault(t => t.HasSeckillPreview);
            }
            if (skuInDetail != null)
            {
                // 取消原默认
                foreach (var sku in detail.SkuList.Where(t => t.isDefault))
                {
                    sku.isDefault = false;
                }

                // 设置新默认
                skuInDetail.isDefault = true;
            }

            //重新汇总总库存数量
            detail.StoreCount = detail.SkuList.Sum(x => x.StoreCount);

        }

        /// <summary>
        /// 获取商品详情 商品suk 秒杀情况
        /// </summary>
        /// <param name="skuInDetail"></param>
        /// <param name="seckill"></param>
        /// <param name="putInProducts"></param>
        private void SetOneSeckillProduct(SkuSModel skuInDetail, SeckillItemBModel seckillSku, IEnumerable<PutInProduct> putInProducts)
        {
            if (seckillSku == null)
            {
                return;
            }
            var now = DateTime.Now;
            var propertyValueIds = skuInDetail.PropertyValueIds;

            // 是否当前秒杀、是否秒杀预告
            var isPresentSeckill = (now >= seckillSku.SeckillBeginTime && now < seckillSku.SeckillEndTime);

            var isFutureSeckill = (now < seckillSku.SeckillBeginTime);

            if (isPresentSeckill && seckillSku.Seckill != null && seckillSku.Seckill.ActivityType == SeckillType.ValidityPeriod && seckillSku.Seckill.PartTimeList != null && seckillSku.Seckill.PartTimeList.Count > 0)
            {
                //周期性秒杀 需要确认是否在那个时间段 
                var result = SeckillBusiness.GetInstance.GetSeckillTime(seckillSku.Seckill);
                if (result.Item1 == SeckillTimeType.ToEnd)
                {
                    seckillSku.SeckillEndTime = result.Item2;
                    skuInDetail.TimeType = SeckillTimeType.ToEnd;
                }
                else if (result.Item1 == SeckillTimeType.ToBegin || result.Item1 == SeckillTimeType.NextBegin)
                {
                    seckillSku.SeckillBeginTime = result.Item2;
                    skuInDetail.TimeType = result.Item1;
                    isPresentSeckill = false;
                    isFutureSeckill = true;
                }
                else
                {
                    isPresentSeckill = false;
                }
            }

            // 给商品详情sku 添加当前秒杀信息
            if (isPresentSeckill)
            {

                // 标记为当前秒杀
                SeckillBusiness.GetInstance.SetCurSeckillInfo(skuInDetail, seckillSku);

                // 设置秒杀价格为sku支付价 TODO需要兼容C端
                skuInDetail.SkuPrice = seckillSku.SeckillPrice;




                // 设置秒杀时划线价
                skuInDetail.MarketPrice = seckillSku.MarketPrice;

                // 可节省金额
                skuInDetail.DiscountPrice = seckillSku.DiscountPrice;

                // 设置支付积分为0
                skuInDetail.Bonus = 0;

                // TODO 设置秒杀需支付价格(待确认)
                skuInDetail.SkuPrice = seckillSku.SKPrice;
                skuInDetail.Bonus = seckillSku.SKPoints;

                //设置秒杀库存 
                if (putInProducts != null && putInProducts.Count() > 0)
                {
                    skuInDetail.StoreCount = putInProducts.FirstOrDefault(o => o.ProductID == seckillSku.ProductID && o.SkuID == seckillSku.SpecID && o.ChildItemId == seckillSku.SeckillItemId + "")?.StoreOverCount ?? 0;
                }
                else
                {
                    skuInDetail.StoreCount = 0;
                }
                skuInDetail.QtyLimit = skuInDetail.StoreCount;
                skuInDetail.TimeType = SeckillTimeType.ToEnd;
            }
            // 给商品详情sku 添加秒杀预告信息
            else if (isFutureSeckill)
            {
                // 标记为秒杀预告
                skuInDetail.HasSeckillPreview = true;
                skuInDetail.SeckillPreviewBeginTime = seckillSku.SeckillBeginTime;
                skuInDetail.SeckillPreviewEndTime = seckillSku.SeckillEndTime;

                // 设置秒杀预告价
                skuInDetail.SeckillPreviewPrice = seckillSku.SeckillPrice;

                // 设置秒杀需支付价格 (待确认)
                skuInDetail.SeckillPreviewPrice = seckillSku.SKPrice;
                skuInDetail.SeckillPreviewPoints = seckillSku.SKPoints;

                if (seckillSku.Seckill != null && seckillSku.Seckill.ActivityType == SeckillType.ValidityPeriod && seckillSku.Seckill.PartTimeList != null && seckillSku.Seckill.PartTimeList.Count > 0)
                {
                    var result = SeckillBusiness.GetInstance.GetSeckillTime(seckillSku.Seckill);
                    skuInDetail.SeckillBeginTime = result.Item2;
                    skuInDetail.TimeType = result.Item1;
                }
                else
                {
                    skuInDetail.TimeType = SeckillTimeType.ToBegin;
                }
            }
        }
        #endregion


        //#region 优惠券二期

        ///// <summary>
        ///// 获取优惠券模板明细
        ///// </summary>
        ///// <param name="Tuples"></param>
        ///// <param name="shoppingCartSModels"></param>
        //private void GetProductPromotionCategory(List<Tuple<CouponVerificationType, CouponTemplateBModel>> Tuples, List<ProductSModel> shoppingCartSModels)
        //{
        //    var couponIds = new List<long>();
        //    foreach (var item in Tuples)
        //    {
        //        foreach (var sModel in shoppingCartSModels)
        //        {
        //            if (couponIds.Contains(item.Item2.CouponId))
        //            {
        //                continue;
        //            }
        //            if (!CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ID, item.Item2.ShopIds, item.Item2.ProductIds))
        //            {
        //                continue;
        //            }
        //            if (sModel.PromotionTypeList == null)
        //            {
        //                sModel.PromotionTypeList = new List<PromotionInfo>();
        //            }
        //            couponIds.Add(item.Item2.CouponId);
        //            sModel.PromotionTypeList.Add(new PromotionInfo
        //            {
        //                PromotionType = PromotionCatetory.Promotion,
        //                PromotionName = item.Item2.DeductibleDesc
        //            });
        //        }
        //    }
        //}

        //#endregion


        #region 获取商品拓展信息
        /// <summary>
        /// 获取商品拓展信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetExpandForListModel> GetExpandData(GetProductLabelRequest request)
        {
            var result = new GetExpandForListModel();
            if (request.ProductIds == null || request.ProductIds.Count == 0) { return result; }

            //从缓存中获取数据
            string cacheKey = $"ProductService_GetExpandData_{request.MallId}_{request.IncludeStore}_{string.Join(',', request.ProductIds)}";
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out GetExpandForListModel cacheResponse);
            if (getCache)
            {
                return cacheResponse;
            }

            request.ProductIds = request.ProductIds.Distinct().ToList();
            result.ProductLabelList = GetLabelProduct(request);
            result.ProductPreSaleList = GetPreSaleProduct(request);
            result.ProductPriceList = await GetActivityPrice(request);
            if (request.IncludeStore) { result.ProductStoreList = GetProductStore(request); }

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(10, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, result, expireTime);

            return result;
        }



        /// <summary>
        /// 获取商品活动价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<List<ActivityPriceDto>> GetActivityPrice(GetProductLabelRequest request)
        {
            var result = new List<ActivityPriceDto>();
            try
            {
                var res = await ShoppingMall.Service.Client.APIClient.GetInstance.GetProductActivityPrice(new ContractModel.Product.GetActivityPriceRequest
                {
                    MallId = request.MallId,
                    ProductIds = request.ProductIds
                });
                if (res.Code != 1 || res.Data == null || res.Data.Count == 0)
                {
                    return new List<ActivityPriceDto>();
                }
                foreach (var id in request.ProductIds)
                {
                    var info = res.Data.FirstOrDefault(x => x.ProductId == id);
                    if (info == null) continue;

                    var dto = info.PriceList.Where(x => x.Type == PromotionCatetory.Seckill).OrderBy(x => x.Price).FirstOrDefault();
                    if (dto == null)
                    {
                        dto = info.PriceList.Where(x => x.Type == PromotionCatetory.Group).OrderBy(x => x.Price).FirstOrDefault();
                    }
                    var m = new ActivityPriceDto
                    {
                        ProductId = id,
                    };
                    if (dto != null)
                    {
                        var priceDto = new ProductPriceDto();
                        priceDto.Points = dto.Bonus;
                        priceDto.Price = dto.Price;
                        priceDto.SumPrice = dto.SumPrice;
                        priceDto.PropertyValueIds = dto.PropertyValueIds;
                        priceDto.MarketPrice = dto.MarketPrice;
                        m.ActivityPrice = priceDto;
                    };
                    if (info.JoinTypeList?.Count > 0)
                    {
                        var joinList = new List<PromotionInfo>();
                        foreach (var item in info.JoinTypeList)
                        {
                            joinList.Add(new PromotionInfo
                            {
                                PromotionName = item.PromotionName,
                                PromotionType = item.PromotionType,
                                RefId = item.RefId
                            });
                        }
                        m.PromotionTypeList.AddRange(joinList);
                    }

                    if (m.PromotionTypeList?.Count > 0 || m.ActivityPrice != null)
                    {
                        result.Add(m);
                    }

                }
            }
            catch (Exception ex)//出错暂时不管
            {
            }

            return result;
        }

        /// <summary>
        /// 获取有标签的商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<LabelProduct> GetLabelProduct(GetProductLabelRequest request)
        {
            var result = new List<LabelProduct>();

            var activities = ProductLabelActivityBusiness.GetInstance.GetCurrentActivties(request.MallId, request.ProductIds);
            if (activities.Count == 0)
            {
                return result;
            }
            var photoIds = activities.Select(x => x.LabelPhotoId).ToList();
            var photos = PhotoBusiness.GetInstance.GetListById(photoIds, Enum.PhotoType.ProductLabel);
            foreach (var item in request.ProductIds)
            {
                var activity = activities.FirstOrDefault(x => x.ItemIds.Contains(item));
                if (activity == null)
                {
                    continue;
                }
                var photo = photos.FirstOrDefault(x => x.ID == activity.LabelPhotoId);
                if (photo != null)
                {
                    result.Add(new LabelProduct
                    {
                        ProductId = item,
                        LabelUrl = photo.Url
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 获取预售商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<PreSaleProduct> GetPreSaleProduct(GetProductLabelRequest request)
        {
            var result = new List<PreSaleProduct>();
            using (UnitOfWork work = new UnitOfWork())
            {
                result = work.ProductRep.GetList(x => request.ProductIds.Contains(x.ID) && x.PutawayStartTime.HasValue && x.PutawayStartTime.Value > DateTime.Now).Select(x => new PreSaleProduct
                {
                    ProductId = x.ID,
                }).ToList();

            }

            return result;
        }

        /// <summary>
        /// 获取商品是否含有库存
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<ProductStoreDto> GetProductStore(GetProductLabelRequest request)
        {
            var data = new List<ProductStoreDto>();
            List<long> productIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                //1、获取拼团库存
                var gProductIds = GroupBusiness.GetInstance.GetHaveStoreProductId(work, request.MallId, request.ProductIds);
                if (gProductIds.Count > 0) { data.AddRange(gProductIds.Select(x => new ProductStoreDto { ProductId = x, HaveStore = true }).ToList()); }

                //2、获取剩余商品的秒杀库存（拼团与秒杀可以共存，所以只要有一个有库存就可以了）
                var expectIds = request.ProductIds.Except(gProductIds).ToList();
                var _sProductTuple = SeckillBusiness.GetInstance.GetStoreProductTup(work, request.MallId, expectIds);
                if (_sProductTuple.Count > 0)
                {
                    //2.1 获取有秒杀库存的商品
                    var sProductTuple = _sProductTuple.GroupBy(x => x.Item1).Select(t => new Tuple<long, bool>(t.Key, t.Sum(x => x.Item2) > 0)).ToList();
                    data.AddRange(sProductTuple.Where(x => x.Item2).Select(x => new ProductStoreDto { ProductId = x.Item1, HaveStore = true }).ToList());

                    //2.2 获取没有秒杀库存的商品Id与参与活动的specId
                    var sProductIds = sProductTuple.Where(x => !x.Item2).Select(t => t.Item1).ToList();
                    var productSpecIds = _sProductTuple.Where(x => sProductIds.Contains(x.Item1)).Select(x => x.Item3).ToList();

                    //2.3 获取没有秒杀活动的商品是否存在其他sku有库存
                    var ssProductIds = work.ProductSpecRep.GetList(x => sProductIds.Contains(x.ProductID) && x.StoreCount > 0 && !productSpecIds.Contains(x.ID) && x.IsSale).Select(x => x.ProductID).ToList();
                    data.AddRange(ssProductIds.Select(x => new ProductStoreDto { ProductId = x, HaveStore = true }).ToList());
                    sProductIds = sProductIds.Except(ssProductIds).ToList();
                    data.AddRange(sProductIds.Select(x => new ProductStoreDto { ProductId = x, HaveStore = false }).ToList());
                }

                //3、普通商品没有参与任何活动的商品
                var dataProductIds = data.Select(x => x.ProductId).ToList();
                expectIds = request.ProductIds.Except(dataProductIds).ToList();
                //无库存的Id
                productIds = work.ProductRep.GetList(x => expectIds.Contains(x.ID) && x.StoreCount == 0).Select(x => x.ID).ToList();
                data.AddRange(productIds.Select(x => new ProductStoreDto { ProductId = x, HaveStore = false }).ToList());
                expectIds = expectIds.Except(productIds).ToList();
                data.AddRange(expectIds.Select(x => new ProductStoreDto { ProductId = x, HaveStore = true }).ToList());
            }
            return data;

        }
        #endregion


        /// <summary>
        /// 获取商品 适用商户
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetSuitShopDto> GetSuitShops(GetProductSuitShopRequset requset)
        {
            var res = new ResponseModel<GetSuitShopDto>();
            if (requset.productId == 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            return ProductBusiness.GetInstance.GetSuitShops(requset);
        }


        /// <summary>
        /// 新商品搜索接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<ProductSearchDTO> Search(ProductSearchRequest request)
        {
            var result = new ResponseModel<ProductSearchDTO>();
            result.Data = new ProductSearchDTO();
            if (request.MallID < 1000)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (request.PageIndex < 1) { request.PageIndex = 1; }
            if (request.PageSize < 1) { request.PageSize = 10; }
            List<ProductSerchRepModel> list = null;
            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;
            List<ProductAuth> authList = null;
            //商品ID集合
            List<long> productIDs = null;
            var searchShops = ShopShowConfigBusiness.GetInstance.Search(request.MallID, request.KeyWord, 10);
            GetSearchCondition(request, out bool isPcl, out List<long> hideMapProductIds, out List<long> bannedShopIds, out List<ProductSource3TP> source3TPs);
            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(request.MallID) ?? new ShoppingMall.Entity.MallConfig();
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data.Shops = GetShopList(work, request.MallID, searchShops, isPcl, source3TPs, hideMapProductIds, bannedShopIds, mallConfig.HideMarkPrice, mallConfig, request.Platform);
                list = ProductBusiness.GetInstance.Search(work, request.MallID, request.KeyWord, request.SortType, null, isPcl, hideMapProductIds, bannedShopIds, source3TPs, mallConfig, request.PageIndex, request.PageSize, request.Platform, sourceType: request.SourceType);
                // 若商品未查到，商户有数据，则展示该商户的商品
                if (list.Count == 0 && result.Data.Shops.Count > 0)
                {
                    var shopIds = result.Data.Shops.Select(x => x.ID).ToList();
                    list = ProductBusiness.GetInstance.Search(work, request.MallID, "", request.SortType, shopIds, isPcl, hideMapProductIds, bannedShopIds, source3TPs, mallConfig, request.PageIndex, request.PageSize, request.Platform, sourceType: request.SourceType);
                }
                if (list.Count > 0)
                {
                    result.Data.Products = new List<ProductSearchM>();
                    foreach (var item in list)
                    {
                        if (mallConfig.HideMarkPrice)
                        {
                            item.MarketPrice = 0;
                        }
                        result.Data.Products.Add(ModelConverter.ConvertObject<ProductSerchRepModel, ProductSearchM>(item));
                    }
                    //result.Data.Products = list.Select(x => ModelConverter.ConvertObject<ProductSerchRepModel, ProductSearchM>(x)).ToList();
                }

                productIDs = list.Select(x => x.ID).ToList();

                //获取商品对应的规格
                specList = ProductBusiness.GetInstance.GetSpecListByProductIDs(work, productIDs).ToList();
                //获取商品对应的售价体系
                specExpensesList = ProductBusiness.GetInstance.GetListByProductIDs(work, request.MallID, productIDs).ToList();
                //获取商品对应的会员权限
                authList = ProductAuthBusiness.GetInstance.GetVipRights(work, productIDs, request.MallID);

                if (result.Data.Shops.Count < 10 && list.Count > 0)
                {
                    bannedShopIds.AddRange(result.Data.Shops.Select(x => x.ID).ToList());
                    result.Data.Shops.AddRange(GetShopListByProduct(work, request, isPcl, hideMapProductIds, bannedShopIds, source3TPs, 10 - result.Data.Shops.Count, mallConfig.HideMarkPrice, mallConfig, request.Platform, sourceType: request.SourceType));
                }

                if (result.Data.Shops.Count > 0)
                {
                    productIDs.AddRange(result.Data.Shops.SelectMany(x => x.Products).Select(x => x.ID).ToList());
                }
            }

            #region 获取商品优惠种类

            //优惠券
            var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(request.MallID);
            GetProductPromotionCategory(couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), result.Data.Products ?? new List<ProductSearchM>());
            //满减
            GetProductMoneyOff(request.MallID, result.Data.Products ?? new List<ProductSearchM>(), true);

            //拼团
            GetProductGroupInfo(result.Data.Products ?? new List<ProductSearchM>());

            //分销推广
            GetProducDisInfo(result.Data.Products ?? new List<ProductSearchM>());

            #endregion

            #region 获取商品图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDs, ShoppingMall.Enum.PhotoType.ProductPhoto);
            if (photoList == null || photoList.Count == 0) { return result; }
            #endregion

            //获取商品起售数量
            var expandList = ProductBusiness.GetInstance.GetProductExpand(productIDs.ToList());

            #region 处理商品结果
            SetProductModel(result.Data.Products, request.MallID, photoList, specList, specExpensesList, authList, expandList);
            SetShopProductModel(result.Data.Shops.SelectMany(x => x.Products).ToList(), request.MallID, photoList, specList, specExpensesList, authList, expandList);
            SetShopDiscount(result.Data.Shops, request.MallID, couponListForShopIds);
            #endregion



            return result;
        }

        /// <summary>
        /// 获取查询条件
        /// </summary>
        /// <param name="request"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="bannedShopIds"></param>
        /// <param name="source3TPs"></param>
        public void GetSearchCondition(ProductSearchRequest request, out bool isPcl, out List<long> hideMapProductIds, out List<long> bannedShopIds, out List<ProductSource3TP> source3TPs)
        {
            //获取隐藏商品ID集合
            hideMapProductIds = ProductBusiness.GetInstance.GetHideMapProductIds(request.MallID);
            //获取禁用商户列表
            bannedShopIds = ShopBusiness.GetInstance.GetForbiddenShopIdByMallId(request.MallID).ToList();
            isPcl = mallConfigRep.IsUsePCLByMallID(request.MallID);
            source3TPs = new List<ProductSource3TP>();
            if (isPcl)
            {
                source3TPs = ProductSyncConfigBusiness.GetInstance.Get3TPsByMallID(request.MallID);
            }
        }

        /// <summary>
        /// 根据搜索的商品 查找商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private List<ShopSearchM> GetShopListByProduct(UnitOfWork work, ProductSearchRequest request, bool isPcl, List<long> hideMapProductIds, List<long> bannedShopIds, List<ProductSource3TP> source3TPs, int count, bool hideMarkPrice, MallConfig mallConfig, DeliveryChannelType platform = 0, int sourceType = 0)
        {
            List<long> shopIds = ProductBusiness.GetInstance.SearchShopIdByProduct(work, request.MallID, request.KeyWord, request.SortType, isPcl, hideMapProductIds, bannedShopIds, source3TPs, count);
            var searchShops = ShopShowConfigBusiness.GetInstance.Search(request.MallID, shopIds);
            return GetShopList(work, request.MallID, searchShops, isPcl, source3TPs, hideMapProductIds, bannedShopIds, hideMarkPrice, mallConfig, platform: platform, sourceType: sourceType);
        }

        public void SetShopDiscount(List<ShopSearchM> shops, long mallID, List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> couponListForShopIds)
        {
            //优惠券
            GetProductPromotionCategory(couponListForShopIds ?? new List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>>(), shops);
            //满减
            GetProductMoneyOff(mallID, shops.Where(x => !x.HaveDiscount).ToList());
            //拼团
            GetProductGroupInfo(mallID, shops.Where(x => !x.HaveDiscount).ToList());
            //秒杀
            GetShopSeckillInfo(mallID, shops.Where(x => !x.HaveDiscount).ToList());
            //勋章
            GetShopMedalInfo(mallID, shops.Where(x => !x.HaveDiscount).ToList());
            //分销推广
            GetDist(mallID, shops.Where(x => !x.HaveDiscount).ToList());
        }

        private void GetDist(long mallID, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            var shopIds = shops.Select(x => x.ID).ToList();
            shopIds = DistributionBusiness.GetInstance.GetByShopIds(mallID, shopIds);
            foreach (var shopid in shopIds)
            {
                var shop = shops.FirstOrDefault(x => x.ID == shopid);
                if (shop == null) { continue; }
                shop.HaveDiscount = true;
            }
        }

        private void GetShopMedalInfo(long mallID, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            var shopIds = shops.Select(x => x.ID).ToList();
            List<MemberActivity> list = memberActivityRep.GetList(mallID, shopIds);
            foreach (var shop in shops)
            {
                if (shop.HaveDiscount) { continue; }
                shop.HaveDiscount = list.SelectMany(x => x.JoinItems).Count(x => x.ShopId == shop.ID) > 0;
            }
        }

        private void GetShopSeckillInfo(long mallID, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            var shopIds = shops.Select(x => x.ID).ToList();
            shopIds = SeckillBusiness.GetInstance.GetListByShopIds(mallID, shopIds);
            foreach (var shopid in shopIds)
            {
                var shop = shops.FirstOrDefault(x => x.ID == shopid);
                if (shop == null) { continue; }
                shop.HaveDiscount = true;
            }
        }

        private void GetProductGroupInfo(long mallId, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            var pids = shops.Select(x => x.ID).ToList();

            var actList = GroupBusiness.GetInstance.GetActivities(mallId);
            if (actList == null || actList.Count == 0)
            {
                return;
            }
            var gItems = GroupBusiness.GetInstance.GetItemsByActIds(actList.Select(x => x.ID).ToList());
            var skuIds = gItems.Where(x => x.ItemType == GroupItemType.Goods).Select(x => x.PropertyValueIds).ToList();
            List<long> shopIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                shopIds = work.ProductSpecRep.GetList(x => skuIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal).Select(x => x.ShopID).ToList();
            }
            foreach (var item in shops)
            {
                if (item.HaveDiscount) { continue; }
                if (shopIds.Contains(item.ID)) { item.HaveDiscount = true; }
            }
        }

        private void GetProductMoneyOff(long mallID, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID);
            if (list == null || list.Count == 0)
            { return; }
            shops.ForEach(item =>
            {
                foreach (var m in list)
                {
                    if (item.HaveDiscount) { break; }
                    foreach (var x in m.MoneyOffDiscountList)
                    {
                        if (item.HaveDiscount) { break; }
                        var extent = new PromotionExtent();
                        if (x.JoinType == MoneyOffJoinType.AllShop)
                        {
                            item.HaveDiscount = true;

                        }
                        else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ID))
                        {
                            item.HaveDiscount = true;
                        }
                        else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.ShopId).Contains(item.ID))
                        {
                            item.HaveDiscount = true;
                        }
                    }
                }
            });
        }

        private void GetProductPromotionCategory(List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> Tuples, List<ShopSearchM> shops)
        {
            if (shops.Count == 0) { return; }
            foreach (var item in Tuples)
            {
                if (item.Item1 == CouponVerificationType.MallVerification)
                {
                    shops.ForEach(x =>
                    {
                        x.HaveDiscount = true;

                    });
                }
                else if (item.Item1 == CouponVerificationType.ShopVerification)
                {
                    shops.ForEach(x =>
                    {
                        //去除虚拟商户的限制
                        if (item.Item2.Contains(x.ID))
                        {
                            x.HaveDiscount = true;
                        }

                    });
                }
            }
        }

        private void SetShopProductModel(List<ProductSearchM> productSearchMs, long mallID, List<ShoppingMall.Entity.Photo> photoList, List<ProductSpec> specList, List<ProductSpecExpenses> specExpensesList, List<ProductAuth> authList, List<ProductExpand> expandList)
        {
            foreach (var product in productSearchMs)
            {
                #region 默认图片
                var photo = photoList.FirstOrDefault(x => x.RID == product.ID && x.IsDefault);
                if (photo != null)
                {
                    product.PhotoDefault = ImageUtility.GetPhotoUrl(photo.Url);
                }
                #endregion

                #region 默认售价
                var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                if (specExpensesDefault != null)
                {
                    product.MarketPrice = specExpensesDefault.MarketPrice;
                    product.Price = specExpensesDefault.Price;
                    product.Bonus = specExpensesDefault.Points;
                }
                #endregion

                #region 会员权限
                var auth = authList.FirstOrDefault(x => x.MallID == mallID && x.ProductID == product.ID);
                if (auth != null)
                {
                    product.MallCardLevels = auth.MallCardLevels;
                    product.VIPCardLevels = auth.VIPCardLevels;
                }
                #endregion

                //如总库存 小于起售数量 则显示已售罄
                product.StartNum = expandList.FirstOrDefault(x => x.ProductId == product.ID)?.StartNum ?? 0;
                if (product.StoreCount < product.StartNum)
                {
                    product.StoreCount = 0;
                }

            }
        }

        private void SetProductModel(List<ProductSearchM> products, long mallId, List<ShoppingMall.Entity.Photo> photoList, List<ProductSpec> specList, List<ProductSpecExpenses> specExpensesList, List<ProductAuth> authList, List<ProductExpand> expandList)
        {
            foreach (var product in products)
            {
                #region 默认图片
                var photo = photoList.FirstOrDefault(x => x.RID == product.ID && x.IsDefault);
                if (photo != null)
                {
                    product.PhotoDefault = ImageUtility.GetPhotoUrl(photo.Url);
                }
                #endregion

                #region 默认售价
                var specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID && x.IsDefault);
                if (specDefault == null) { specDefault = specList.FirstOrDefault(x => x.ProductID == product.ID); }
                var specExpensesDefault = specExpensesList.FirstOrDefault(x => x.ProductID == product.ID && x.ProductSpecID == specDefault.ID);
                if (specExpensesDefault != null)
                {
                    product.MarketPrice = specExpensesDefault.MarketPrice;
                    product.Price = specExpensesDefault.Price;
                    product.Bonus = specExpensesDefault.Points;
                }
                #endregion

                #region 会员权限
                var auth = authList.FirstOrDefault(x => x.MallID == mallId && x.ProductID == product.ID);
                if (auth != null)
                {
                    product.MallCardLevels = auth.MallCardLevels;
                    product.VIPCardLevels = auth.VIPCardLevels;
                }
                #endregion

                //如总库存 小于起售数量 则显示已售罄
                product.StartNum = expandList.FirstOrDefault(x => x.ProductId == product.ID)?.StartNum ?? 0;
                if (product.StoreCount < product.StartNum)
                {
                    product.StoreCount = 0;
                }

            }
        }

        private List<ShopSearchM> GetShopList(UnitOfWork work, long mallId, List<ShopShowConfig> searchShops, bool isPcl, List<ProductSource3TP> source3TPs, List<long> hideMapProductIds, List<long> bannedShopIds, bool hideMarkPrice, MallConfig mallConfig, DeliveryChannelType platform = 0, int sourceType = 0)
        {
            var list = new List<ShopSearchM>();
            if (searchShops.Count == 0 || sourceType == 1) { return list; }
            foreach (var item in searchShops)
            {
                var shop = new ShopSearchM();
                Tuple<List<ProductSerchRepModel>, int> tuple = GetProductList(work, mallId, isPcl, source3TPs, hideMapProductIds, 1, 1, 3, null, bannedShopIds, new List<long> { item.ShopID }, platform);
                shop.ID = item.ShopID;
                shop.Logo = item.ShopLogo;
                shop.Name = item.ShopName;
                shop.DoorNo = item.DoorNo;
                shop.FloorName = item.FloorName;
                shop.ProductCount = tuple.Item2;
                if (tuple.Item2 > 0)
                {
                    shop.Products = new List<ProductSearchM>();
                    foreach (var x in tuple.Item1)
                    {
                        if (hideMarkPrice)
                        {
                            x.MarketPrice = 0;
                        }
                        shop.Products.Add(ModelConverter.ConvertObject<ProductSerchRepModel, ProductSearchM>(x));
                    }
                    //shop.Products = tuple.Item1.Select(x => ModelConverter.ConvertObject<ProductSerchRepModel, ProductSearchM>(x)).ToList();
                }
                list.Add(shop);
            }
            return list;
        }

        /// <summary>
        /// 获取商品信息
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="isPcl"></param>
        /// <param name="source3TPs"></param>
        /// <param name="hideMapProductIds"></param>
        /// <param name="sortType"></param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <param name="keyword"></param>
        /// <param name="banShopIds"></param>
        /// <param name="shopIds"></param>
        /// <param name="platform"></param>
        /// <returns></returns>
        private Tuple<List<ProductSerchRepModel>, int> GetProductList(UnitOfWork work, long mallId, bool isPcl, List<ProductSource3TP> source3TPs, List<long> hideMapProductIds, int sortType = 1, int pi = 1, int ps = 10, string keyword = null, List<long> banShopIds = null, List<long> shopIds = null, DeliveryChannelType platform = 0)
        {
            var query = work.ProductRep.GetSearchFilter(work, mallId, isPcl, source3TPs, hideMapProductIds, sortType, keyword, banShopIds, shopIds, platform: platform);
            int total = query.Count();
            var list = query.Select(work.ProductRep.fieldPredicate).Skip(ps * (pi - 1)).Take(ps).ToList();
            return new Tuple<List<ProductSerchRepModel>, int>(list, total);
        }

        /// <summary>
        /// 获取商品分销信息
        /// </summary>
        /// <param name="productSearchMs"></param>
        private void GetProducDisInfo(List<ProductSearchM> productSearchMs)
        {
            if (productSearchMs.Count == 0) { return; }
            var pids = productSearchMs.Select(x => x.ID).ToList();

            var disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(pids);
            if (disItems == null || disItems.Count == 0)
                return;

            var disItemDic = disItems.GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in disItemDic)
            {
                ProductSearchM pSModel = productSearchMs.FirstOrDefault(x => x.ID == item.Key);

                if (pSModel != null)
                {
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.None,
                        RefId = item.Value.FirstOrDefault().DAID,
                        PromotionName = "推广"
                    };

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }

        /// <summary>
        /// 获取商品拼团信息
        /// </summary>
        /// <param name="productSearchMs"></param>
        private void GetProductGroupInfo(List<ProductSearchM> productSearchMs)
        {
            if (productSearchMs.Count == 0) { return; }
            var pids = productSearchMs.Select(x => x.ID).ToList();

            var gItems = GroupBusiness.GetInstance.GetValidGItemsByPIDs(pids);
            if (gItems == null || gItems.Count == 0)
                return;

            var gItemDic = gItems.GroupBy(x => x.ItemID).ToDictionary(x => x.Key);

            foreach (var item in gItemDic)
            {
                ProductSearchM pSModel = productSearchMs.FirstOrDefault(x => x.ID == item.Key);

                if (pSModel != null)
                {
                    pSModel.PromotionTypeList = pSModel.PromotionTypeList ?? new List<PromotionInfo>();

                    PromotionInfo promotionInfo = new PromotionInfo()
                    {
                        PromotionType = PromotionCatetory.Group,
                        RefId = item.Value.FirstOrDefault().GAID,
                        PromotionName = "拼团"
                    };

                    pSModel.PromotionTypeList.Add(promotionInfo);
                }
            }
        }

        /// <summary>
        /// 获取商品满减信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productSearchMs"></param>
        /// <param name="isCategory"></param>
        private void GetProductMoneyOff(long mallID, List<ProductSearchM> productSearchMs, bool isCategory)
        {
            if (productSearchMs.Count == 0) { return; }
            var list = MoneyOffBusiness.GetInstance.GetCurrent(mallID);
            if (list == null || list.Count == 0)
                return;
            productSearchMs.ForEach(item =>
            {
                item.PromotionTypeList = item.PromotionTypeList ?? new List<PromotionInfo>();
                foreach (var m in list)
                {
                    foreach (var x in m.MoneyOffDiscountList)
                    {
                        if (item.ShopID == RepositoryConfig.VirtulShopID)
                        {
                            continue;
                        }
                        var extent = new PromotionExtent();
                        if (x.JoinType == MoneyOffJoinType.AllShop)
                        {
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(o => o.ShopId).Contains(item.ShopID))
                        {
                            extent.IsAll = true;
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                        else if (x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(o => o.ProductId).Contains(item.ID))
                        {
                            extent.PropertyValueIds = x.Items.Where(t => t.ProductId == item.ID).Select(o => o.PropertyValueIds).ToList();
                            item.PromotionTypeList.Add(new PromotionInfo
                            {
                                PromotionType = PromotionCatetory.MoneyOff,
                                PromotionName = isCategory ? PromotionCatetory.MoneyOff.GetDescription() : GetMoneyOffDesc(m.MoneyOffType, x),
                                RefId = m.ID,
                                Extent = extent
                            });
                        }
                    }
                }
                //去重
                if (isCategory)
                {
                    item.PromotionTypeList = item.PromotionTypeList.GroupBy(o => o.PromotionType).Select(x => new PromotionInfo
                    {
                        PromotionType = x.Key,
                        PromotionName = x.FirstOrDefault().PromotionName,
                        RefId = x.FirstOrDefault().RefId,
                        Extent = x.FirstOrDefault().Extent
                    }).ToList();
                }
                else
                {
                    item.PromotionTypeList = item.PromotionTypeList.Distinct().ToList();
                }

            });
        }

        /// <summary>
        /// 获取商品优惠券信息
        /// </summary>
        /// <param name="Tuples"></param>
        /// <param name="productSearchModels"></param>
        private void GetProductPromotionCategory(List<Tuple<CouponVerificationType, List<long>, List<long>, List<string>>> Tuples, List<ProductSearchM> productSearchModels)
        {
            if (productSearchModels.Count == 0) { return; }
            foreach (var item in Tuples)
            {
                foreach (var sModel in productSearchModels)
                {
                    if (sModel.PromotionTypeList == null)
                    {
                        sModel.PromotionTypeList = new List<PromotionInfo>();
                    }
                    if (sModel.PromotionTypeList.Exists(o => o.PromotionType == PromotionCatetory.Promotion))
                    {
                        continue;
                    }
                    if (!CheckCouponPromotion(item.Item1, sModel.ShopID, sModel.ID, item.Item2, item.Item3))
                    {
                        continue;
                    }
                    sModel.PromotionTypeList.Add(new PromotionInfo
                    {
                        PromotionType = PromotionCatetory.Promotion,
                        PromotionName = PromotionCatetory.Promotion.GetDescription()
                    });
                }
            }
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
            return ProductBusiness.GetInstance.CheckCouponPromotion(couponVerifyType, shopId, productId, couponShoppIds, couponProductIds);
        }

        /// <summary>
        /// 获取商品自提预约时段
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListRequest request)
        {
            return ProductBusiness.GetInstance.GetPickUpTimeList(request);
        }

        #region 外卖项目

        /// <summary>
        /// 获取商品，支持根据分类id获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductListForTakeOutDto>> GetProductListForTakeOut(GetProductListForTakeOutRequest request, long uid)
        {

            var now = DateTime.Now;
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = (from a in work.ProductRep.GetReadOnlyDbSet()
                             .Where(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Status.Normal
                             && x.OnSaleStatus == OnSaleStatus.OnSale && x.ProductPrepaidType == ProductPrepaidType.TakeOut
                             && (!x.PutawayStartTime.HasValue || (x.PutawayStartTime.HasValue && x.PutawayStartTime.Value < now))
                             && (!x.PutawayEndTime.HasValue || (x.PutawayEndTime.HasValue && x.PutawayEndTime.Value > now))).AsNoTracking()
                             join b in work.ProductCategoryRep.GetReadOnlyDbSet().AsNoTracking()
                             on a.ID equals b.ProductID
                             join c in work.CategoryRep.GetReadOnlyDbSet().AsNoTracking()
                             on b.CategoryID equals c.ID
                             where c.Status == Status.Normal && !c.IsDeleted && !b.IsDeleted
                             && (request.CategoryID == 0 || request.CategoryID == b.CategoryID)
                             select new
                             {
                                 a.ID,
                                 a.Name,
                                 a.SellingPoints,
                                 a.Price,
                                 a.Bonus,
                                 categoryId = c.ID,
                                 a.StoreCount,
                                 a.QtyLimit,
                                 a.QtyLimitType,
                                 a.HasQtyLimit,
                                 a.PeriodLimitType,
                                 a.Rank
                             }).ToList();

                if (query.Count == 0) { return ResponseModel<List<GetProductListForTakeOutDto>>.Success(new List<GetProductListForTakeOutDto>()); }
                var productList = (from a in query
                                   group a by a.ID into gp
                                   select new
                                   {
                                       ID = gp.Key,
                                       gp.FirstOrDefault().Name,
                                       gp.FirstOrDefault().SellingPoints,
                                       gp.FirstOrDefault().Price,
                                       gp.FirstOrDefault().Bonus,
                                       gp.FirstOrDefault().Rank,
                                       categoryIds = gp.Select(x => x.categoryId).ToList(),
                                       QtyLimit = gp.FirstOrDefault().QtyLimit,
                                       QtyLimitType = gp.FirstOrDefault().QtyLimitType,
                                       HasQtyLimit = gp.FirstOrDefault().HasQtyLimit,
                                       PeriodLimitType = gp.FirstOrDefault().PeriodLimitType,
                                       StoreCount = gp.FirstOrDefault().StoreCount
                                   }).OrderByDescending(x => x.Rank).ThenByDescending(x => x.ID).ToList();
                var productIds = query.Select(x => x.ID).Distinct().ToList();
                var productSpecs = work.ProductSpecRep.GetList(t => productIds.Contains(t.ProductID) && t.Status == Status.Normal && t.IsSale, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                  .Select(t => new { t.ID, t.ProductID, t.PropertyValueIds, t.PropertyValueNames, t.StoreCount }).ToList();
                var specIds = productSpecs.Select(x => x.ID).ToList();
                var productSpecExpensess = work.ProductSpecExpensesRep.GetList(x => specIds.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();
                var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
                var data = new List<GetProductListForTakeOutDto>();
                var commontStatics = CommentStaticsBusiness.GetInstance.GetCommentStatics(productIds);
                var dateStr = now.AddDays(-1).ToString("yyyyMMdd");
                var productSaleList = (from a in work.ProductSaleDailyRep.GetReadOnlyDbSet().AsNoTracking()
                                       where productIds.Contains(a.ProductID) && a.DateStr == dateStr
                                       select new
                                       {
                                           a.ProductID,
                                           a.SaleQty
                                       }).ToList();
                var productRank = productSaleList.Where(x => x.SaleQty > 0).OrderByDescending(x => x.SaleQty).Select(x => x.ProductID).Take(3).ToList();

                var productExpands = productExpandRep.GetList(x => x.MallId == request.MallID && productIds.Contains(x.ProductId));
                foreach (var product in productList)
                {
                    var model = new GetProductListForTakeOutDto();
                    model.Bonus = product.Bonus ?? 0;
                    model.Price = product.Price;
                    model.SellingPoints = product.SellingPoints;
                    model.Name = product.Name;
                    model.ID = product.ID;
                    model.SkuIDList = productSpecs.Where(x => x.ProductID == product.ID).Select(x => x.PropertyValueIds).ToList();
                    model.CategoryIDList = product.categoryIds;
                    model.OneSku = model.SkuIDList.Count == 1;
                    model.ShowStoreOver = productSpecs.Where(x => x.ProductID == product.ID).Sum(x => x.StoreCount) == 0;
                    model.PhotoUrl = photos.FirstOrDefault(x => x.RID == product.ID)?.Url ?? "";
                    model.ShopRank = productRank.IndexOf(product.ID) + 1;
                    model.CommentRate = commontStatics.FirstOrDefault(x => x.RefID == product.ID)?.FavorRate ?? 0;
                    model.MaxQuantity = product.StoreCount;
                    model.StartNum = productExpands.FirstOrDefault(x => x.ProductId == product.ID)?.StartNum ?? 1;
                    if (model.StartNum == 0) { model.StartNum = 1; }
                    if (product.HasQtyLimit && uid > 0)
                    {
                        //限购数量,如果有限购，需要剔除掉用户已经购买的数量+已经加入购物车的数量
                        //限购数量，如果有限购，需要剔除用户已经购买的数量（不包括已经加入购物车的数量） 2020/07/06
                        int qtyLimit = ProductBusiness.GetInstance.GetQtyLimit(product.HasQtyLimit, product.QtyLimit, product.QtyLimitType, product.PeriodLimitType, product.StoreCount, request.MallID, product.ID, uid, false);

                        if (qtyLimit < model.MaxQuantity)
                        {
                            model.MaxQuantity = qtyLimit;
                        }

                    }
                    if (model.CommentRate < 80)
                    {
                        model.CommentRate = 0;
                    }
                    model.MonthlySales = productSaleList.FirstOrDefault(x => x.ProductID == product.ID)?.SaleQty ?? 0;
                    if (model.MonthlySales < 0) { model.MonthlySales = 0; }

                    data.Add(model);
                }
                return ResponseModel<List<GetProductListForTakeOutDto>>.Success(data);
            }
        }

        /// <summary>
        /// 获取提货预约时间
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetPickUpTimeListDto>> GetPickUpTimeList(GetPickUpTimeListForTakeOutRequest request)
        {
            return ProductBusiness.GetInstance.GetPickUpTimeList(request);
        }

        /// <summary>
        /// 获取商品优惠信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<ProductPromotionModel> GetPromotion(GetProductPromotionRequest request, long uid)
        {
            var result = new ResponseModel<ProductPromotionModel>();
            result.Data = new ProductPromotionModel();
            string cacheKey = $"{request.MallID}_{request.ProductID}_{request.Version}_productPromotion";
            memoryCache.Value.TryGetValue(cacheKey, out ProductPromotionModel cacheData);
            if (cacheData != null)
            {
                result.Data = cacheData;
                return result;
            }

            ProductSModel data = new ProductSModel();
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.Get(x => x.ID == request.ProductID && x.Status == Status.Normal);
                if (product == null)
                {
                    return result;
                }
                data.ShopID = product.ShopID;
                data.ID = product.ID;
            }
            ProductPormotionFactory.GetInstance.GetProductPromotion(request.MallID, new List<ProductSModel> { data }, request.Version);
            result.Data.PromotionTypeList = data.PromotionTypeList;
            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(5, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, result.Data, expireTime);
            return result;
        }


        #endregion
    }
}
