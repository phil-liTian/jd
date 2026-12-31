using Mc.Mall.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.DTO;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Config;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ClientApp.ServiceModel.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 商户
    /// </summary>
    public class ShopService
    {

        #region GetInstance
        private static Lazy<ShopService> _instance = new Lazy<ShopService>(() => new ShopService());

        public static ShopService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private static Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        /// <summary>
        /// 获取该商场下所有可用的商户列表
        /// </summary>
        /// <param name="mid">MallID</param>
        /// <param name="lon">用户当前所处位置的经度</param>
        /// <param name="lat">用户当前所处位置的纬度</param>
        /// <returns></returns>
        public ResponseModel<ShopResponse> GetShopListByMid(long mid, double lon = 0, double lat = 0)
        {
            ResponseModel<ShopResponse> response = new ResponseModel<ShopResponse>() { Data = new ShopResponse() };
            var shopList = ShopBusiness.GetInstance.GetShopListByMid(mid);

            response.Data.SohpSModelList = new List<ShopSModel>();
            foreach (var shop in shopList)
            {
                var sShop = BusinessModelHelper.ConvertToShopSModel(shop);
                //如果有用户当前所处位置的经纬度，则按照填写的商户经纬度算距离
                if (lon > 0 && lat > 0 && shop.Location != null && shop.Location.latitude > 0 && shop.Location.longitude > 0)
                {
                    sShop.DistanceForUser = DistanceHelper.GetDistance(lat, lon, shop.Location.latitude, shop.Location.longitude);
                }
                response.Data.SohpSModelList.Add(sShop);
            }

            //取离用户最近的一个商户排在第一个
            if (lon > 0 && lat > 0)
            {
                if (response.Data.SohpSModelList.FirstOrDefault(x => x.DistanceForUser > 0) != null)
                {
                    var list = response.Data.SohpSModelList.Where(x => x.DistanceForUser > 0).OrderBy(x => x.DistanceForUser).ToList();
                    list.AddRange(response.Data.SohpSModelList.Where(x => x.DistanceForUser == 0));
                    response.Data.SohpSModelList = list;
                }
            }

            return response;
        }

        ///// <summary>
        ///// 获取该商场下默认的一个商户（ShopID升序排列，取第一个）
        ///// </summary>
        ///// <param name="mid">MallID</param>
        ///// <returns></returns>
        //public ResponseModel<ShopSModel> GetShopDefaultByMid(long mid)
        //{
        //    var shopList = ShopBusiness.GetInstance.GetShopListByMid(mid);
        //    ResponseModel<ShopSModel> response = new ResponseModel<ShopSModel>();
        //    if (shopList != null && shopList.Count > 0)
        //    {
        //        response.Data = BusinessModelHelper.ConvertToShopSModel(shopList.OrderBy(x => x.ID).FirstOrDefault());
        //    }
        //    return response;
        //}

        /// <summary>
        /// 企微客服跳转地址
        /// </summary>
        public static string QyWxKfUrl = System.Configuration.ConfigurationManager.AppSettings["QyWxKfUrl"];

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public ResponseModel<ShopSModel> GetShop(long sid, long mallId)
        {
            //从缓存中获取数据
            string cacheKey = $"ShopService_GetShop_{sid}";
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out ResponseModel<ShopSModel> cacheResponse);
            if (getCache)
            {
                return cacheResponse;
            }

            var shop = ShopBusiness.GetInstance.Get(sid);
            if (shop == null)
            {
                return ResponseModel<ShopSModel>.Error(Code.CodeEnum.Error, "已闭店");
            }

            ResponseModel<ShopSModel> response = new ResponseModel<ShopSModel>();

            response.Data = BusinessModelHelper.ConvertToShopSModel(shop);
            QualifyConfig qualifyConfig = QualifyConfigBusiness.GetInstance.GetInfo(mallId, sid, Enum.QualifyType.Shop_Licence);
            response.Data.ShowQualify = qualifyConfig?.IsOpen ?? false;

            var shopBaseConfig = ShopBaseConfigBusiness.GetInstance.GetByShopId(mallId, sid);
            if (shopBaseConfig != null)
            {
                if (string.IsNullOrWhiteSpace(shop.Name))
                {
                    response.Data.Name = shopBaseConfig.ShopName;
                    response.Data.MallID = mallId;
                }
                response.Data.OpenShopService = shopBaseConfig.OpenShopService;
                response.Data.ServiceTel = shopBaseConfig.ServiceTel;
                response.Data.ServicePhoto = shopBaseConfig.ServicePhoto;
                response.Data.ServiceTitle = shopBaseConfig.ServiceTitle;

            }
            var tup = GetCloseTimeDes(shopBaseConfig);
            response.Data.OpenTime = tup.Item2;
            response.Data.CloseType = tup.Item1;

            var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallId) ?? new MallConfig();
            if (mallConfig.CustServiceStatus == Enum.CustomerServiceStatus.QyWx)
            {
                var shopShowConfig = ShopShowConfigBusiness.GetInstance.GetInfo(mallId, sid) ?? new ShopShowConfig();
                if (shopShowConfig.OpenQwKf && !string.IsNullOrWhiteSpace(shopShowConfig.QwKfID))
                {
                    response.Data.QyWxKfUrl = string.Format(QyWxKfUrl, mallId, shopShowConfig.QwKfID);
                }
            }
            response.Data.OnSaleProductCount = ProductService.GetInstance.GetShopOnSaleProductCount(mallId, sid);

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(20, IntervalType.Second).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, response, expireTime);

            return response;
        }

        /// <summary>
        /// 获取商户名
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public ResponseModel<string> GetShopName(long sid)
        {
            var shopName = ShopBusiness.GetInstance.GetShopName(sid);
            ResponseModel<string> response = new ResponseModel<string>() { Data = shopName };
            return response;
        }

        /// <summary>
        /// 获取商户别名
        /// </summary>
        /// <param name="sid">ShopID</param>
        /// <returns></returns>
        public ResponseModel<string> GetSecondaryName(long sid)
        {
            var shopName = ShopBusiness.GetInstance.GetSecondaryName(sid);
            ResponseModel<string> response = new ResponseModel<string>() { Data = shopName };
            return response;
        }

        //#region 获取展示在首页的商户模块接口
        ///// <summary>
        ///// 获取展示在首页的商户模块接口
        ///// </summary>
        ///// <param name="mallID">商场ID</param>
        ///// <returns></returns>
        //public ResponseModel<GetShowShopCareModel> GetShowShopCare(long mallID)
        //{
        //    ResponseModel<GetShowShopCareModel> response = new ResponseModel<GetShowShopCareModel>();

        //    #region 基础参数校验
        //    if (mallID <= 0)
        //    {
        //        response.Code = Code.CodeEnum.ParameterError;
        //        response.Message = "参数错误";
        //        return response;
        //    }
        //    #endregion

        //    response.Data = new GetShowShopCareModel();

        //    #region 获取商场关于首页展示商户组件的配置
        //    MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
        //    if (mallConfig != null)
        //    {
        //        response.Data.IsShowShopList = mallConfig.IsShowShopList.HasValue ? mallConfig.IsShowShopList.Value : true;
        //        response.Data.ShowShopTitle = mallConfig.ShowShopTitle;
        //    }
        //    if (!response.Data.IsShowShopList) { return response; }
        //    #endregion

        //    var getShowShopListResponse = GetShowShopList(mallID, "", 1, 8);
        //    response.Data.ShowShopConfigModelList = getShowShopListResponse.Data;

        //    //总的展示商户的数量
        //    response.Data.ShowShopCount = ShopBusiness.GetInstance.GetCountByMallID(mallID, string.Empty);

        //    return response;
        //}
        //#endregion

        #region 获取积分商城商户列表，支持分页
        /// <summary>
        /// 获取积分商城商户列表，支持分页
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="shopName">商户名称</param>
        /// <param name="pageIndex">当前页码</param>
        /// <param name="pageSize">每页展示条数</param>
        /// <returns></returns>
        public ResponseModel<GetShowShopCareModel> GetShowShopList(long mallID, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            ResponseModel<GetShowShopCareModel> response = new ResponseModel<GetShowShopCareModel>();

            #region 基础参数校验
            if (mallID <= 0 || pageIndex <= 0 || pageSize <= 0)
            {
                response.Code = Code.CodeEnum.ParameterError;
                response.Message = "参数错误";
                return response;
            }
            #endregion

            response.Data = new GetShowShopCareModel();

            #region 获取商场关于首页展示商户组件的配置
            MallConfig mallConfig = MallConfigBusiness.GetInstance.GetByMallID(mallID);
            if (mallConfig != null)
            {
                response.Data.IsShowShopList = mallConfig.IsShowShopList.HasValue ? mallConfig.IsShowShopList.Value : false;
                response.Data.ShowShopTitle = mallConfig.ShowShopTitle;
            }
            //注：pageSize == 8 表示是首页组件(受IsShowShopList开关控制)，否则是商户列表
            if (!response.Data.IsShowShopList && pageSize == 8) { return response; }
            #endregion

            #region 获取要展示的商户配置
            List<ShopShowConfig> shopShowConfigList = ShopBusiness.GetInstance.GetShopShowConfigList(mallID, shopName, pageIndex, pageSize);
            if (shopShowConfigList == null || shopShowConfigList.Count == 0) { return response; }
            //获取其对应的商户基本信息
            List<Mall.Entity.Shop> shopList = ShopBusiness.GetInstance.GetListByIds(shopShowConfigList.Select(x => x.ShopID).ToList(), mallID);
            if (shopList == null) { shopList = new List<Mall.Entity.Shop>(); }
            #endregion

            #region 拼接结果集
            response.Data.ShowShopConfigModelList = ModelConverter.ConvertObject<List<ShopShowConfig>, List<ShowShopConfigModel>>(shopShowConfigList);
            var shopIds = shopList.Select(x => x.ID).ToList();
            var shopBaseConfigList = ShopBaseConfigBusiness.GetInstance.GetListByShopIds(mallID, shopIds);
            foreach (var showShopConfigModel in response.Data.ShowShopConfigModelList)
            {
                var shop = shopList.FirstOrDefault(x => x.ID == showShopConfigModel.ShopID);
                if (shop != null)
                {
                    showShopConfigModel.ShopName = shop.Name;
                    showShopConfigModel.ShopLogo = shop.Logo;
                }
                var shopBaseConfig = shopBaseConfigList.FirstOrDefault(x => x.ShopID == showShopConfigModel.ShopID);
                showShopConfigModel.LinkType = (shopBaseConfig?.ShowTakeOutProduct ?? false) ? 1 : 0;
            }
            #endregion

            //总的展示商户的数量
            response.Data.ShowShopCount = ShopBusiness.GetInstance.GetCountByMallID(mallID, string.Empty);

            #region 获取是否跳转餐饮页面

            #endregion
            return response;
        }
        #endregion

        #region 外卖需求

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetShopForTakeOutDto> GetShopForTakeOut(GetTakeOutRequest request)
        {
            var shopInfo = ShopBaseConfigBusiness.GetInstance.GetByShopId(request.MallID, request.ShopID);
            if (shopInfo == null)
            {
                return ResponseModel<GetShopForTakeOutDto>.Error(Code.CodeEnum.ParameterError, "参数错误未获取到商户信息");
            }
            var shop = ShopBusiness.GetInstance.GetInfo(request.ShopID);
            var shopShow = ShopShowConfigBusiness.GetInstance.GetInfo(request.MallID, request.ShopID);

            var model = new GetShopForTakeOutDto();
            model.ShopName = shop.Name;
            model.Location = shop.Address;
            model.BackgroundUrl = shop.Photo;
            model.LogoUrl = shop.Logo;
            model.MonthlySales = 0;
            model.TakeOutDesc = shopInfo.TakeOutDesc;
            var tup = GetCloseTimeDes(shopInfo);
            model.OpenTime = tup.Item2;
            model.CloseType = tup.Item1;
            model.MonthlySales = shopShow?.SaleCount ?? 0;
            if (model.MonthlySales < 0)
            {
                model.MonthlySales = 0;
            }
            if (shopInfo.TakeOutBegin.HasValue)
            {
                model.TakeOutTime = $"{shopInfo.TakeOutBegin.Value.ToString("hh':'mm")}-{shopInfo.TakeOutEnd.Value.ToString("hh':'mm")}";
            }
            var dateStr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
            using (UnitOfWork work = new UnitOfWork())
            {
                //var saleQty = work.ProductSaleDailyRep.GetList(x => x.ShopID == request.ShopID && x.DateStr == dateStr, readPreference: EntityFramework.Repository.ReadPreference.Secondary).Sum(x => (int?)x.SaleQty) ?? 0;
                //if (saleQty > 0)
                //{
                //    model.MonthlySales = saleQty;
                //}
                model.Categories = work.CategoryRep.GetList(x => x.MallID == request.MallID && x.ShopID == request.ShopID && x.Status == Mc.Mall.Enum.Status.Normal, readPreference: EntityFramework.Repository.ReadPreference.Secondary)
                    .OrderByDescending(x => x.Sort).ThenByDescending(x => x.UpdateTime).ThenByDescending(x => x.ID)
                    .Select(t => new GetCategoriesDto
                    {
                        ID = t.ID,
                        Name = t.Name,
                    }).ToList();
                var categoryIds = model.Categories.Select(x => x.ID).ToList();
                var now = DateTime.Now;
                categoryIds = (from a in work.ProductCategoryRep.GetReadOnlyDbSet().AsNoTracking()
                               join b in work.ProductRep.GetReadOnlyDbSet().AsNoTracking()
                               on a.ProductID equals b.ID
                               where b.MallID == request.MallID && b.ShopID == request.ShopID
                                  && b.Status == Status.Normal && b.OnSaleStatus == OnSaleStatus.OnSale
                                  && b.ProductPrepaidType == ProductPrepaidType.TakeOut
                                  && (!b.PutawayStartTime.HasValue || (b.PutawayStartTime.HasValue && b.PutawayStartTime.Value < now))
                                  && (!b.PutawayEndTime.HasValue || (b.PutawayEndTime.HasValue && b.PutawayEndTime.Value > now))
                                  && categoryIds.Contains(a.CategoryID) && !a.IsDeleted
                               select a.CategoryID).Distinct().ToList();
                model.Categories = model.Categories.Where(x => categoryIds.Contains(x.ID)).ToList();
            }
            return ResponseModel<GetShopForTakeOutDto>.Success(model);
        }

        /// <summary>
        /// 获取店铺打烊时间
        /// </summary>
        /// <param name="shopInfo"></param>
        /// <returns>item1  0 不打烊 不暂不营业 1 打烊 2 暂不营业</returns>
        public Tuple<int, string> GetCloseTimeDes(ShopBaseConfig shopInfo)
        {

            var openTime = "";
            var closeType = 0;
            if (shopInfo?.IsRegularOpen ?? false)
            {
                if (shopInfo.RegularType == Enum.RegularTypeEnum.Close)
                {
                    closeType = 2;
                    return new Tuple<int, string>(closeType, "暂不营业");
                }
                openTime = $"{shopInfo.RegularBegin.Value.ToString("hh':'mm")}-{shopInfo.RegularEnd.Value.ToString("hh':'mm")}";
                var now = DateTime.Now.TimeOfDay;
                if (now < shopInfo.RegularBegin.Value || now >= shopInfo.RegularEnd.Value)
                {
                    closeType = 1;
                }
            }
            return new Tuple<int, string>(closeType, openTime);
        }

        /// <summary>
        /// 获取商户优惠展示信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetShopPromotionDto> GetShopPromotion(GetTakeOutRequest request)
        {
            var discountCouponList = PromotionBusiness.Instance.GetDiscountCouponList(request.MallID);
            var ids = discountCouponList.Select(o => o.ID).ToList();
            var data = new GetShopPromotionDto();
            if (discountCouponList.Count == 0) { return ResponseModel<GetShopPromotionDto>.Success(data); }
            var discountCouponReceive = PromotionBusiness.Instance.GetDiscountCouponReceive(request.MallID, ids);
            if (discountCouponReceive == null || discountCouponReceive.Count == 0)
            {
                return ResponseModel<GetShopPromotionDto>.Success(data);
            }

            var result = PromotionBusiness.Instance.GetCouponByApi(request.MallID, discountCouponReceive.Select(x => x.BussID).ToList());
            if (result.Code != 1)
            {
                return ResponseModel<GetShopPromotionDto>.Success(data, $"获取券信息失败：{result.Message}");
            }

            foreach (var item in result.Data)
            {
                var info = discountCouponReceive.FirstOrDefault(x => item.PICMID == x.BussID);
                if (info == null) { continue; }
                var discountCoupon = discountCouponList.FirstOrDefault(x => x.CouponID == info.CouponID);
                if (discountCoupon.SupportProduct)
                {
                    var productIds = discountCoupon.SkuList.Select(x => x.ProductID).Distinct().ToList();
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        if (work.ProductRep.GetList(x => productIds.Contains(x.ID)).Count(x => x.ShopID == request.ShopID) > 0)
                        {
                            data.CouponList.Add(new CouponModel
                            {
                                CouponID = item.CouponRuleID,
                                CouponName = item.Name,
                                CouponType = (int)discountCoupon.CouponType
                            });
                        }
                    }
                }
                else if (item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification && (item?.JoinShopList.Exists(x => x.ID == request.ShopID) ?? false))
                {
                    data.CouponList.Add(new CouponModel
                    {
                        CouponID = item.CouponRuleID,
                        CouponName = item.Name,
                        CouponType = (int)discountCoupon.CouponType
                    });
                }
                else if (item.Verification == Mc.CouponCenter.Enum.VerificationType.MallVerification)
                {
                    data.CouponList.Add(new CouponModel
                    {
                        CouponID = item.CouponRuleID,
                        CouponName = item.Name,
                        CouponType = (int)discountCoupon.CouponType
                    });
                }

            }
            return ResponseModel<GetShopPromotionDto>.Success(data);
        }

        /// <summary>
        /// 获取餐饮商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetShopListForTakeOutDto>> GetShopListForTakeOut(GetTakeOutListRequest request)
        {
            var result = new ResponseModel<List<GetShopListForTakeOutDto>>();
            result.Data = new List<GetShopListForTakeOutDto>();

            var shopShowList = ShopShowConfigBusiness.GetInstance.GetList(request.MallID, request.CommercialTypeId, request.ShopName, request.BlockID, request.Floor, request.Type, request.ServiceId, request.PageIndex, request.PageSize);
            var shopIds = shopShowList.Select(x => x.ShopID).ToList();
            var shopList = ShopBaseConfigBusiness.GetInstance.GetTakeOutShop(request.MallID, shopIds);
            shopIds = shopShowList.Select(x => x.ShopID).ToList();
            List<ProductSerchRepModel> productList = new List<ProductSerchRepModel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var shopId in shopIds)
                {
                    var productTuple = work.ProductRep.Search(work, request.MallID, false, new List<ProductSource3TP>(), shopIds: new List<long> { shopId }, sortType: 1, sourceType: 1, pi: 1, ps: 4);
                    productList.AddRange(productTuple.Item1);
                }
            }
            var productIds = productList.Select(x => x.ID).ToList();

            var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            try
            {
                //优惠券
                var couponListForShopIds = PromotionBusiness.Instance.GetCouponByShopId(request.MallID);
                var shopSearchList = shopList.Select(x => new ServiceModel.Response.ShopSearchM { ID = x.ShopID }).ToList();
                ProductService.GetInstance.SetShopDiscount(shopSearchList, request.MallID, couponListForShopIds);
                //var shops = CommonServiceRepository.GetInstance.GetShopList(shopIds, request.MallID);

                foreach (var item in shopShowList)
                {
                    //var shop = shops.FirstOrDefault(x => x.ID == item.ShopID) ?? new Mall.Entity.Shop();
                    var shopBaseConfig = shopList.FirstOrDefault(x => x.ShopID == item.ShopID) ?? new ShopBaseConfig();
                    var model = new GetShopListForTakeOutDto();
                    model.ShopID = item.ShopID;
                    model.ShopName = item.ShopName;
                    model.ShopLogo = item.ShopLogo ?? "";
                    model.ShopAddr = item.ShopAddr ?? "";
                    model.SaleCount = item.SaleCount < 0 ? 0 : item.SaleCount;
                    model.HavePromotion = shopSearchList.FirstOrDefault(x => x.ID == item.ShopID)?.HaveDiscount ?? false;
                    foreach (var it in shopBaseConfig.ShopPickUpConfigs)
                    {
                        if (it.TimeType == PickUpTimeType.DineIn)
                        {
                            model.TabList.Add("堂食");
                        }
                        else if (it.TimeType == PickUpTimeType.PreBookDayToShop || it.TimeType == PickUpTimeType.PreBookHourToShop)
                        {
                            model.TabList.Add("自提");
                        }
                        else if (it.TimeType == PickUpTimeType.PreBookHour || it.TimeType == PickUpTimeType.PreBookDay)
                        {
                            model.TabList.Add("外卖");
                        }
                    }
                    model.TabList = model.TabList.Distinct().OrderBy(x => x).ToList();
                    model.DeliveryArea = new DeliveryAreaDto
                    {
                        Desc = shopBaseConfig.DeliveryArea,
                        Color = shopBaseConfig.DeliveryArea == "安检区内" ? "#09A555" : "#844515",
                        BorderColor = shopBaseConfig.DeliveryArea == "安检区内" ? "#B5EACF" : "#E6DAD0",
                    };
                    var productIdList = productList.Where(x => x.ShopID == item.ShopID).Select(x => x.ID).ToList();
                    model.PhotoList = (from a in productIdList
                                       join b in photos on a equals b.RID
                                       select b.Url).ToList();
                    result.Data.Add(model);
                }

            }
            catch (Exception ex)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "获取商户信息失败：" + ex.Message;
            }

            return result;
        }
        #endregion
    }
}
