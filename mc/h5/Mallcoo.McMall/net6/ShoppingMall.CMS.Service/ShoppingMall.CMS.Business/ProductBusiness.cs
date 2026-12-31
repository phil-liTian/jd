using Mall.Entity;
using Mc.Mall.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Service.ContractModel;
using Mc.MemberPro.ContractModel.Service.V1.MemberPlus;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Bson;
using MongoDB.Driver;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Config;
using ShoppingMall.CMS.BusinessModel.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.DouYin;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.ProductDelivery;
using ShoppingMall.General.GeneralService;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT;
using ShoppingMall.ThirdParty.Service.Impl.JDCPT.Service;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service;
using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using ShoppingMall.Web.Util;
using System.Linq.Expressions;
using System.Text;
using System.Web;
using System.Data.Entity;
using NLog.LayoutRenderers.Wrappers;
using ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Model;
using Newtonsoft.Json;
using ShoppingMall.Enum.other;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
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

        #endregion

        private ProductBusiness()
        { }

        #region

        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        ProductHistoryRepository productHistoryRep
        {
            get { return RepositoryContainer.Resolve<ProductHistoryRepository>(); }
        }

        ProductCategoryMapRepository mapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        /// <summary>
        /// 精选商品 仓储
        /// </summary>
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();

        /// <summary>
        /// 操作日志
        /// </summary>
        private OperationLogRepo OperationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();


        ProductCategoryMapRepository proCateMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync downLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();

        /// <summary>
        /// 商品标签活动
        /// </summary>
        private static ProductLabelActivityRepository productLabelActivityRep => RepositoryContainer.Resolve<ProductLabelActivityRepository>();

        /// <summary>
        /// 标签管理
        /// </summary>
        private static LabelRepository labelRep => RepositoryContainer.Resolve<LabelRepository>();

        /// <summary>
        /// 商品自提点配置
        /// </summary>
        private static ProductPickUpConfigRepository productPickUpConfigRep => RepositoryContainer.Resolve<ProductPickUpConfigRepository>();

        /// <summary>
        /// 商品分类
        /// </summary>
        private static ProductCategoryMapRepository ProductCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();


        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();
        private static ProductSkuHistoryRepository productSkuHistoryRep => RepositoryContainer.Resolve<ProductSkuHistoryRepository>();


        /// <summary>
        /// 公共商品库同步配置
        /// </summary>
        private static ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository>();

        /// <summary>
        /// 抖音商品同步任务
        /// </summary>
        private DYProductTaskRepository dYProductOnSaleTaskRep => RepositoryContainer.Resolve<DYProductTaskRepository>();

        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();
        #endregion

        #region 查询

        /// <summary>
        /// 获取商品
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public Result<Product> GetEntity(long id, long mallId, long groupId = 0)
        {
            var result = new Result<Product>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    if (groupId > 0)
                    {
                        result.Data = work.ProductRep.Get(x => x.ID == id && x.GroupID == groupId);
                    }
                    else
                    {
                        result.Data = work.ProductRep.Get(x => x.ID == id && x.MallID == mallId);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        //图片
        public List<Photo> GetPhotoByPIDList(List<long> ids, bool isDefault = true, ShoppingMall.Enum.PhotoType? pt = null)
        {
            return photoRep.GetPhotoList(ids, isDefault, pt);
        }

        public Result<ProductDomain> GetProductList(long mallID, long shopID, string keyword, ShoppingMall.Enum.PhotoType pt = ShoppingMall.Enum.PhotoType.ProductPhoto, int pageIndex = 1, int pageSize = 10, long channelID = 0, ProductSource productsoure = ProductSource.None, int channelType = 0)
        {
            var result = new Result<ProductDomain>() { Data = new ProductDomain() };
            var mallconfig = mallConfigRep.GetByMallID(mallID) ?? new Entity.MallConfig();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    IOrderedQueryable<Product> query = GetQuery(mallID, shopID, keyword, channelID, channelType, work, mallconfig);

                    var skip = (pageIndex - 1) * pageSize;
                    result.Data.Products = query.Skip(skip).Take(pageSize).ToList();

                    if (result.Data.Products == null || result.Data.Products.Count == 0)
                    {
                        return result;
                    }

                    var idlist = result.Data.Products.Select(o => o.ID).ToList();



                    #region 商品对应的规格、以及规格对应的计费
                    Entity.Other.ShopBaseConfig groupBaseConfig = null;
                    if (result.Data.Products.Exists(x => x.GroupID > 0))
                    {
                        groupBaseConfig = ShopBaseConfigBusiness.GetInstance.Get(0, 0, mallconfig.GroupID) ?? new Entity.Other.ShopBaseConfig();
                    }
                    #region 公共商品库渠道与商品对应表

                    //添加渠道信息
                    foreach (var product in result.Data.Products)
                    {
                        var predicate_cha = PredicateBuilder.True<ProductChannel>();
                        predicate_cha = predicate_cha.And(r => r.ID == product.ChannelID);
                        var productChannel = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(predicate_cha).FirstOrDefault();

                        result.Data.ProductChannelMapList.Add(new ProductChannelMapDomain()
                        {
                            ProductID = product.ID,
                            ProductChannel = productChannel
                        });
                        if (product.GroupID > 0 && product.MallID != mallID)
                        {
                            product.ShopID = groupBaseConfig?.ShopID ?? 0;
                        }
                    }

                    #endregion

                    //商品规格
                    var productSpecList = work.ProductSpec.GetList(x => idlist.Contains(x.ProductID) && x.Status == Status.Normal);
                    result.Data.ProductSaleDescs = new List<ProductSaleDesc>();
                    foreach (var productSpec in productSpecList)
                    {
                        result.Data.ProductSaleDescs.Add(new ProductSaleDesc()
                        {
                            ID = productSpec.ID,
                            ProductID = productSpec.ProductID,
                            PropertyValueNames = productSpec.PropertyValueNames,
                            Status = productSpec.Status,
                            IsDefault = productSpec.IsDefault
                        });
                    }
                    //商品规格计费
                    result.Data.ProductSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == mallID && idlist.Contains(x.ProductID) && x.Status == Status.Normal).ToList();
                    result.Data.ProductDeliveryChannels = work.ProductDeliveryChannels.GetList(x => x.MallID == mallID && idlist.Contains(x.ProductID) && x.Status == Status.Normal).ToList();
                    //商户信息
                    var orderGroupByMalls = result.Data.Products.Where(A => A.MallID != 0).ToList().GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                    {
                        MallID = A.Key,
                        shopIds = A.Where(s => s.ShopID != BusinessConfig.VirtulShopID).Select(s => s.ShopID).Distinct().ToList()
                    }).Distinct().ToList();

                    result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByIDs(orderGroupByMalls).Data);

                    #endregion

                    result.Data.ProductCount = query.Count();

                    result.Data.PhotoUrls = GetPhotoByPIDList(idlist, true, pt);
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        private IOrderedQueryable<Product> GetQuery(long mallID, long shopID, string keyword, long channelID, int channelType, UnitOfWork work, Entity.MallConfig mallconfig)
        {
            var predicate = GetBaseExpression(mallconfig, mallID, shopID, includeGroup: false);


            #region 公共商品库逻辑

            //1. 查询非公共商品库的所有商品
            if (channelID > 0)
            {
                predicate = predicate.And(r => r.ChannelID == channelID);
            }
            else if (channelID == -1)//自建
            {

                predicate = predicate.And(r => r.ProductSource != ProductSource.PublicProduct && r.MallID == mallID);
            }

            #endregion

            if (!string.IsNullOrEmpty(keyword))
            {
                predicate = predicate.And(r => r.Name.Contains(keyword) || r.Code.Contains(keyword));
            }
            predicate = predicate.And(r => r.Status == Mc.Mall.Enum.Status.Normal);
            predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);

            IQueryable<Product> queryList = null;
            //通用类型
            if (channelType == 1)
            {
                queryList = (from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                             join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(x => x.Status == Status.Normal)
                             on a.ID equals b.ProductID into c
                             from d in c.DefaultIfEmpty()
                             where d == null
                             select a);
            }
            //抖音小程序
            else if (channelType == 2)
            {
                queryList = (from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                             join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsExpandable() on a.ID equals b.ProductID
                             where b.Status == Status.Normal
                             select a);
            }
            else
            {
                queryList = work.ProductRep.GetList(predicate).AsNoTracking().AsExpandable();
            }

            var query = queryList.OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime);
            return query;
        }

        public Result<List<Product>> GetProductList(long? mallID, long? shopID, OnSaleStatus? onSaleStatus, bool? needBooking = null, Status? status = null, string name = "", string code = "", bool ifPaging = true, int pageIndex = 1, int pageSize = 10)
        {
            var result = new Result<List<Product>>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var predicate = PredicateBuilder.True<Product>();
                    if (mallID.HasValue && mallID.Value > 0)
                    {
                        predicate = predicate.And(r => r.MallID == mallID.Value);
                    }
                    if (shopID.HasValue && shopID.Value > 0)
                    {
                        predicate = predicate.And(r => r.ShopID == shopID.Value);
                    }
                    if (onSaleStatus.HasValue)
                    {
                        predicate = predicate.And(r => r.OnSaleStatus == onSaleStatus.Value);
                    }
                    if (needBooking.HasValue && needBooking != null)
                    {
                        predicate = predicate.And(r => r.IsNeedBooking == needBooking.Value);
                    }
                    if (status.HasValue)
                    {
                        predicate = predicate.And(r => r.Status == status.Value);
                    }
                    if (!string.IsNullOrEmpty(name))
                    {
                        predicate = predicate.And(r => r.Name.Contains(name));
                    }
                    if (!string.IsNullOrEmpty(code))
                    {
                        predicate = predicate.And(r => r.Code.Contains(code));
                    }
                    var query = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate);
                    query = SortBuilder.OrderBy<Product>(query, "Rank", "desc");
                    if (ifPaging)
                    {
                        var skip = (pageIndex - 1) * pageSize;
                        var entitys = query.Skip(skip).Take(pageSize).ToList();
                        result.Data = entitys;
                        result.Message = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Count().ToString();
                    }
                    else
                    {
                        var entitys = query.ToList();
                        result.Data = entitys;
                        result.Message = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Count().ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }


        /// <summary>
        /// 获取商品、规格、规格库存、规格价格等信息
        /// ignoreOnStatus 是否忽略商品上下架状态 默认不忽略
        /// </summary>
        public Result<ProductAndSpecDomain> GetProductAndSpecList(long mallID, long shopID, List<long> productIDs, string keyword, int pageIndex = 1, int pageSize = 10, bool isSupportCoupon = true, bool IsFilterBannedShop = true, bool includePcl = false, bool includeTakeOut = true, bool ignoreOnStatus = false, bool includeGroup = false)
        {
            var result = new Result<ProductAndSpecDomain>() { Data = new ProductAndSpecDomain() };
            var mallconfig = mallConfigRep.GetByMallID(mallID) ?? new Entity.MallConfig();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    // 图片类型，用于查找商品的图片
                    var photoType = ShoppingMall.Enum.PhotoType.ProductPhoto;

                    var predicate = GetBaseExpression(mallconfig, mallID, shopID, includeGroup: includeGroup);

                    if (!includePcl)
                    {
                        // 自建渠道
                        predicate = predicate.And(r => r.ProductSource != ProductSource.PublicProduct);
                    }
                    if (!includeTakeOut)
                    {
                        predicate = predicate.And(r => r.ProductPrepaidType != ProductPrepaidType.TakeOut);
                    }

                    if (productIDs != null && productIDs.Count > 0)
                    {
                        predicate = predicate.And(r => productIDs.Contains(r.ID));
                    }

                    if (isSupportCoupon == false)
                    {
                        predicate = predicate.And(r => r.ProductPrepaidType != ProductPrepaidType.Coupon);
                    }

                    //获取商场下被禁用的商户Id,过滤被禁用商户的商品
                    var bannedShopIds = ShopShowConfigBusiness.GetInstance.GetBannedShopIdsByMallId(mallID, null);
                    //是否过滤禁用的商户商品
                    if (IsFilterBannedShop)
                    {
                        if (bannedShopIds.Count > 0)
                        {
                            predicate = predicate.And(r => !bannedShopIds.Contains(r.ShopID));
                        }
                    }

                    predicate = predicate.And(r => r.Status == Mc.Mall.Enum.Status.Normal);
                    if (!ignoreOnStatus)
                    {
                        predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);
                    }

                    // 获取商品列表
                    IQueryable<Product> query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                    if (!string.IsNullOrEmpty(keyword))
                    {
                        query = from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                                join b in work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                                on a.ID equals b.ProductID
                                where a.Name.Contains(keyword) || a.Code == keyword || b.Code == keyword
                                select a;
                    }
                    var skip = (pageIndex - 1) * pageSize;
                    result.Data.Products = query.OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime).Skip(skip).Take(pageSize).ToList();

                    // 获取商品总数
                    result.Data.ProductCount = query.Count();

                    // 取出所有商品id
                    var idlist = result.Data.Products.Select(o => o.ID).ToList();
                    if (idlist.Count == 0)
                    {
                        return result;
                    }

                    // 商品规格
                    result.Data.ProductSpecs = work.ProductSpec.GetList(x => idlist.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale).ToList();

                    // 商品规格计费
                    result.Data.ProductSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == mallID && idlist.Contains(x.ProductID) && x.Status == Status.Normal).ToList();

                    // 商户信息
                    var orderGroupByMalls = result.Data.Products.Where(A => A.MallID != 0).ToList().GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                    {
                        MallID = A.Key,
                        shopIds = A.Select(s => s.ShopID).Distinct().ToList()
                    }).Distinct().ToList();
                    result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByIDs(orderGroupByMalls).Data);

                    // 获取商品片
                    result.Data.PhotoUrls = GetPhotoByPIDList(idlist, true, photoType);
                    // 考虑数据在前端过滤的情况，目前有mp营销活动 
                    result.Data.ForbiddenShopIds = bannedShopIds;
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }


        /// <summary>
        /// 获取商品、规格、规格库存、规格价格等信息
        /// </summary>
        public Result<ProductAndSpecDomain> GetProductAndSpecListByProductIds(long mallID, List<long> productIDs)
        {
            var result = new Result<ProductAndSpecDomain>() { Data = new ProductAndSpecDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {

                    // 获取商品列表
                    var query = work.ProductRep.GetList(filterPredicate: o => (o.MallID == mallID || (o.MallID == 0 && o.ProductSource == ProductSource.PublicProduct))
                    && productIDs.Contains(o.ID) && o.Status == Status.Normal, orderby: o => o.OrderByDescending(x => x.Rank), includeProperties: "", readPreference: EntityFramework.Repository.ReadPreference.Primary);
                    result.Data.Products = query.ToList();

                    // 获取商品总数
                    result.Data.ProductCount = result.Data.Products.Count;

                    // 取出所有商品id
                    var idlist = result.Data.Products.Select(o => o.ID).ToList();
                    if (idlist.Count() == 0)
                    {
                        return result;
                    }

                    // 商品规格
                    var productSpecs = work.ProductSpec.GetList(x => (x.MallID == mallID || x.MallID == 0) && idlist.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale);
                    result.Data.ProductSpecs = productSpecs.ToList();

                    // 商品规格计费
                    var productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == mallID && idlist.Contains(x.ProductID) && x.Status == Status.Normal);
                    result.Data.ProductSpecExpenses = productSpecExpenses.ToList();

                    // 商户信息
                    var orderGroupByMalls = result.Data.Products.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                    {
                        MallID = A.Key,
                        shopIds = A.Select(s => s.ShopID).Distinct().ToList()
                    }).Distinct().ToList();
                    result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByIDs(orderGroupByMalls).Data);

                    // 获取商品片
                    result.Data.PhotoUrls = GetPhotoByPIDList(idlist.ToList(), true, ShoppingMall.Enum.PhotoType.ProductPhoto);
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 商品基础查询条件
        /// </summary>
        /// <param name="mallconfig"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <returns></returns>
        private Expression<Func<Product, bool>> GetBaseExpression(Entity.MallConfig mallconfig, long mallID, long shopID, bool includeGroup = false)
        {
            mallconfig = mallconfig ?? new Entity.MallConfig();
            IEnumerable<long> groupChannelIds = new List<long>();
            bool includePcl = mallconfig.IsUsePCL;
            if (includeGroup)
            {
                groupChannelIds = mallconfig.IsUseGroup ? platformBrokerageConfigRep.GetListByMallID(mallconfig.GroupID, mallID).Select(x => x.ProductChannelID) : new List<long>();
                includeGroup = mallconfig.IsUseGroup;
            }
            var predicate = PredicateBuilder.True<Product>();
            if (mallID > 0)
            {
                predicate = predicate.And(r => r.MallID == mallID || (includePcl && r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct)
                     || (includeGroup && r.GroupID == mallconfig.GroupID && groupChannelIds.Contains(r.ChannelID)));
            }
            else
            {
                predicate = predicate.And(r => r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct);
            }
            if (shopID > 0)
            {
                //if (shopID > BusinessConfig.VirtulShopID)
                //{
                //    predicate = predicate.And(x => x.GroupID == mallconfig.GroupID && groupChannelIds.Contains(x.ChannelID));
                //}
                //else
                //{
                //}
                predicate = predicate.And(r => r.ShopID == shopID);
            }

            return predicate;
        }
        #endregion

        #region 增加、修改

        ///// <summary>
        ///// 实体
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public Result<bool> AddEntity(Product entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            Product pro = work.ProductRep.Insert(entity);
        //            if (pro != null)
        //            {
        //                work.Save();
        //                result.Data = true;
        //                result.Message = pro.ID.ToString();
        //            }

        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        //public Result<Product> UpdateEntity(Product entity)
        //{
        //    var result = new Result<Product>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var model = work.ProductRep.Get(x => x.ID == entity.ID);
        //            result.Data = model;
        //            if (model != null)
        //            {
        //                model.BrandID = entity.BrandID;
        //                model.Code = entity.Code;
        //                model.CouponValidityDays = entity.CouponValidityDays;
        //                model.HasQtyLimit = entity.HasQtyLimit;
        //                model.IsAllowRefund = entity.IsAllowRefund;
        //                model.IsNeedBooking = entity.IsNeedBooking;
        //                model.OnSaleStatus = entity.OnSaleStatus;
        //                model.OnSaleTime = entity.OnSaleTime;
        //                model.MarketPrice = entity.MarketPrice;
        //                model.Name = entity.Name;
        //                model.Price = entity.Price;
        //                model.ProductTypeID = entity.ProductTypeID;
        //                model.DeliverType = entity.DeliverType;
        //                model.DeliverTemplateID = entity.DeliverTemplateID;
        //                model.QtyLimit = entity.QtyLimit;
        //                model.RefundDays = entity.RefundDays;
        //                model.StoreCount = entity.StoreCount;
        //                model.Unit = entity.Unit;
        //                model.SellingPoints = entity.SellingPoints;
        //                model.UpdateTime = entity.UpdateTime;
        //                model.Updator = entity.Updator;
        //                model.UpdatorID = entity.UpdatorID;
        //                model.Status = entity.Status;
        //                model.Remark1 = entity.Remark1;
        //                model.Remark2 = entity.Remark2;
        //                model.Rank = entity.Rank;
        //                model.ProductPrepaidType = entity.ProductPrepaidType;
        //                model.PutawayStartTime = entity.PutawayStartTime;
        //                model.PutawayEndTime = entity.PutawayEndTime;
        //                work.ProductRep.Update(model);

        //                work.Save();
        //            }
        //            else
        //            {
        //                result.Message = "参数错误";
        //                result.Code = CodeEnum.Error;
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Exception = ex;
        //        result.Code = CodeEnum.Error;
        //    }
        //    return result;
        //}

        /// <summary>
        /// 修改上架、下架状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Result<Product>> UpdateOnSaleStatus(Product entity, CMSUserSModel currentUser)
        {
            var result = new Result<Product>();
            try
            {
                var onSaleStatus = entity.OnSaleStatus;
                var updOnSaleStatus = entity.OnSaleStatus;
                using (UnitOfWork work = new UnitOfWork())
                {
                    var model = work.ProductRep.Get(x => x.ID == entity.ID);
                    onSaleStatus = model.OnSaleStatus;
                    if (model.Status == Status.Deleted)
                    {
                        result.Exception = new Exception("已删除的商品不支持操作");
                        result.Message = "已删除的商品不支持操作";
                        result.Code = CodeEnum.Error;
                        return result;
                    }
                    //仅上架校验
                    if (entity.OnSaleStatus == OnSaleStatus.OnSale && model != null)
                    {
                        model.OnSaleStatus = entity.OnSaleStatus;
                        Result checkResult = await CheckProductData(work, model);
                        if (checkResult.Code != CodeEnum.Success)
                        {
                            result.Code = checkResult.Code;
                            result.Message = checkResult.Message;
                            return result;
                        }
                    }

                    #region 电子券商品上架、申请上架，需要校验数据完整性

                    if (model.ProductPrepaidType == ProductPrepaidType.Coupon && (entity.OnSaleStatus == OnSaleStatus.OnSale || entity.OnSaleStatus == OnSaleStatus.ApplyOnSale))
                    {
                        var checkRes = ProductCouponBusiness.GetInstance.CheckCouponProduct(entity, work);
                        if (checkRes.Code != CodeEnum.Success)
                        {
                            result.Exception = new Exception(checkRes.Message);
                            result.Message = checkRes.Message;
                            result.Code = CodeEnum.Error;
                            return result;
                        }
                    }

                    #endregion
                    //抖音商品上下架
                    bool isOnSale = entity.OnSaleStatus == OnSaleStatus.OnSale && entity.Status == Status.Normal;
                    var res = await TiktokProductOperate(work, entity.MallID, entity.ID, isOnSale ? 1 : 2, currentUser.ID, currentUser.Name);
                    if (res.Code != CodeEnum.Success)
                    {
                        result.Message = res.Message;
                        result.Code = CodeEnum.Error;
                        return result;
                    }

                    //抖音商品需要等待抖音审核成功后上架
                    if (res.Data && isOnSale)
                    {
                        return result;
                    }


                    result.Data = model;
                    BsonDocument oldBsonDocument = null;
                    if (model != null)
                    {
                        oldBsonDocument = model.ToBsonDocument();

                        //保存上下架以及删除历史
                        var productHistoryList = SaveProductHistory(work, model, updOnSaleStatus, onSaleStatus, entity.Status, currentUser);

                        model.OnSaleStatus = entity.OnSaleStatus;
                        model.OnSaleTime = DateTime.Now;
                        model.UpdateTime = DateTime.Now;
                        model.Updator = currentUser.Name;
                        model.UpdatorID = currentUser.ID;
                        model.Status = entity.Status;
                        work.ProductRep.Update(model);
                        work.Save();

                        #region 操作精选商品的“是否在首页显示”
                        bool isDisplayOnIndex = true;
                        if (entity.OnSaleStatus == OnSaleStatus.Offline || entity.Status != Status.Normal) { isDisplayOnIndex = false; }
                        ProductChosenRep.UpdateIsDisplayByProductID(entity.ID, isDisplayOnIndex);
                        #endregion

                        #region 商品删除时，同步删除掉商品规格
                        if (entity.Status == Status.Deleted)
                        {
                            var specs = work.ProductSpec.GetListByProductID(entity.ID);

                            foreach (var spec in specs)
                            {
                                spec.Status = Status.Deleted;
                                spec.UpdateTime = DateTime.Now;
                                spec.Updator = currentUser.Name;
                                spec.UpdatorID = currentUser.ID;
                                work.ProductSpec.Update(spec);
                            }
                            work.Save();
                            //商品删除，删除对应的商品自提配置
                            ProductPickUpConfigBussiness.GetInstance.DelProductConfig(model.MallID, model.ID, currentUser.ID, currentUser.NickName);
                        }
                        #endregion

                        AddMsgPool(work, model, isOnSale);
                        //加入操作日志
                        OperationLogRepo.AddLog(2, model, oldBsonDocument);

                        #region 删除电子券商品时，需要同步删除规格对应的券投放

                        if (model.ProductPrepaidType == ProductPrepaidType.Coupon && entity.Status == Status.Deleted)
                        {
                            //删除时，需要同步删除对应的券投放
                            ProductCouponBusiness.GetInstance.RollBackAllPutInByPID(model.ID, model.MallID, currentUser.ID, currentUser.Name);
                        }

                        #endregion

                        //保存商品上下架历史
                        productSkuHistoryRep.SaveHistoryList(productHistoryList);

                    }
                    else
                    {
                        result.Message = "参数错误";
                        result.Code = CodeEnum.Error;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        /// <summary>
        /// 添加到消息池
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="isOnSale"></param>
        private void AddMsgPool(UnitOfWork work, Product product, bool isOnSale)
        {
            if (product.ProductSource3TP != ProductSource3TP.ChengQuan && product.ProductSource3TP != ProductSource3TP.JDJingXuan) { return; }
            var productSpecList = work.ProductSpec.GetList(x => x.ProductID == product.ID).ToList();
            foreach (var sku in productSpecList)
            {
                string content = "";
                SubMessageType msgType = SubMessageType.STATE_CHANGE;
                if (product.Status == Status.Deleted)
                {
                    msgType = SubMessageType.PRODUCT_OFF;
                    content = JsonConvert.SerializeObject(new CQProductBaseMsgModel(sku.ID, (int)product.ProductPlatform));
                }
                else
                {
                    int skuState = isOnSale ? 10 : 20;
                    if (!sku.IsSale)
                    {
                        skuState = 20;
                    }
                    content = JsonConvert.SerializeObject(new CQProductStateMsgModel(sku.ID, (int)product.ProductPlatform, skuState));
                }
                MsgPoolService.GetInstance.AddProductMsg(msgType, sku.ID.ToString(), content, product.ProductSource3TP);
            }
        }

        /// <summary>
        /// 抖音商品上下架
        /// </summary>
        /// <param name="work"></param>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="type">1 上架 2 下架</param>
        /// <returns> true 表示位投放到抖音商品 false表示不是</returns>
        private async Task<Result<bool>> TiktokProductOperate(UnitOfWork work, long mallId, long productId, int type, long userId, string userName)
        {
            var deliveryChannel = work.ProductDeliveryChannels.Get(x => x.ProductID == productId && x.ChannelType == DeliveryChannelType.TiktokApplet);
            if (deliveryChannel == null) { return Result<bool>.Success(false); }
            if (type == 2)
            {
                TiktokAppletConfig config = TiktokAppletGeneralService.GetInstance.GetClientToken(mallId);
                if (config == null)
                {
                    return Result<bool>.Error(CodeEnum.ParamError, "请检查抖音相关配置");
                }
                var res = await ProductOperateService.GetInstance.Execute(new ThirdParty.Service.Impl.TiktokApplet.Request.ProductOperateRequest
                {
                    AccountId = config.AccountID,
                    OpType = 2,
                    OutId = productId.ToString()
                }, mallId, config.ClientToken, productId.ToString());

                if (!res.Data.IsSuccess())
                {
                    return Result<bool>.Error(CodeEnum.ParamError, $"抖音侧下架失败:{res.Data.ErrorCode}-{res.Data.Description}");
                }

                work.ProductDeliveryChannels.UpdateOnSaleStatus(deliveryChannel.ID, DeliveryChannelStatus.OffSale, userId, userName);
                Result<bool>.Success(true);
            }
            else if (type == 1)
            {
                //添加商品同步任务
                work.ProductDeliveryChannels.UpdateOnSaleStatus(deliveryChannel.ID, DeliveryChannelStatus.Delivering, userId, userName);
                dYProductOnSaleTaskRep.Insert(new Entity.Tiktok.TiktokProductTask(mallId, productId, userId, userName));
                return Result<bool>.Success(true);
            }
            return Result<bool>.Success(true);
        }


        /// <summary>
        /// 商品信息验证
        /// </summary>
        /// <param name="work"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<Result> CheckProductData(UnitOfWork work, Product model)
        {
            var result = new Result();
            if (model.ProductPrepaidType == ProductPrepaidType.TakeOut)
            {
                model.DeliverType = 0;
            }
            if (string.IsNullOrWhiteSpace(model.Name))
            {
                result.SetError("商品信息需完善：商品名称不能为空");
                return result;
            }

            if (string.IsNullOrWhiteSpace(model.Code))
            {
                result.SetError("商品信息需完善：商品编号不能为空");
                return result;
            }

            if (string.IsNullOrWhiteSpace(model.Unit))
            {
                result.SetError("商品信息需完善：商品单位不能为空");
                return result;
            }
            if (model.DeliverType == 0 && model.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                result.SetError("商品信息需完善：请选择运送方式");
                return result;
            }
            if (model.DeliverType == DeliverType.Logistics && model.DeliverTemplateID == 0)
            {
                result.SetError("商品信息需完善：请选择运费模板");
                return result;
            }

            if (model.DeliverType == DeliverType.StorePickup && model.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                var pickUp = productPickUpConfigRep.Get(x => x.ProductID == model.ID);
                if (pickUp == null)
                {
                    result.SetError("商品信息需完善：请配置自提相关信息");
                    return result;
                }
            }
            var photo = photoRep.Get(x => x.IsDefault && x.RID == model.ID && x.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && x.Status == Status.Normal);
            if (photo == null || string.IsNullOrWhiteSpace(photo.Url))
            {
                result.SetError("商品信息需完善：请配置商品图片");
                return result;
            }
            var category = ProductCategoryMapRep.Get(x => x.ProductID == model.ID);

            if (category == null && model.ProductPrepaidType != ProductPrepaidType.TakeOut)
            {
                result.SetError("商品信息需完善：请选择商品分类");
                return result;
            }

            var desc = work.ProductDesc.Get(x => x.ProductID == model.ID && x.Status == Status.Normal);
            if (desc == null)
            {
                result.SetError("商品信息需完善：商品描述不能为空");
                return result;
            }

            var propertys = work.PropertyRep.Count(x => x.ProductID == model.ID);
            if (propertys == 0)
            {
                result.SetError("商品信息需完善：商品规格不能为空");
                return result;
            }
            var propertyValues = work.PropertyValueRep.Count(x => x.ProductID == model.ID);
            if (propertyValues == 0)
            {
                result.SetError("商品信息需完善：商品规格值不能为空");
                return result;
            }
            var sepcs = work.ProductSpec.GetList(x => x.ProductID == model.ID && x.Status == Status.Normal).ToList();
            if (sepcs.Count() == 0)
            {
                result.SetError("商品信息需完善：商品SKu信息不完整");
                return result;
            }
            var sepcExpenses = work.ProductSpecExpenses.Count(x => x.ProductID == model.ID && x.Status == Status.Normal);
            if (sepcExpenses == 0)
            {
                result.SetError("商品信息需完善：商品SKu价格信息不完整");
                return result;
            }
            //上架校验 京东开普勒/京东全球购  商品是否下架
            if (model.ProductSource3TP == ProductSource3TP.JDCPT || model.ProductSource3TP == ProductSource3TP.JDWorldwide)
            {
                var jdCheckRes = await CheckJDProduct(sepcs.Select(x => x.Code).ToList(), model);
                if (jdCheckRes.Code != CodeEnum.Success)
                {
                    result.SetError(jdCheckRes.Message);
                    return result;
                }
            }

            if (model.ProductSource3TP == ProductSource3TP.XKCUN)
            {
                Result xkcunCheckRes = await CheckXKCUNProduct(sepcs.Select(x => x.Code).FirstOrDefault(), model);
                if (xkcunCheckRes.Code != CodeEnum.Success)
                {
                    result.SetError(xkcunCheckRes.Message);
                    return result;
                }
            }

            if (model.ProductSource3TP == ProductSource3TP.JDVOP)
            {
                //仅销售的商品校验
                var jdVOPCheckRes = CheckJDVOPProduct(model, sepcs.Where(x => x.IsSale).Select(x => x.Code).ToList());
                if (jdVOPCheckRes.Code != CodeEnum.Success)
                {
                    result.SetError(jdVOPCheckRes.Message);
                    return result;
                }
            }
            if (model.ProductSource3TP == ProductSource3TP.Fulu)
            {
                Result checkRes = await CheckFuluProduct(model, sepcs.Select(x => x.Code).ToList());
                if (checkRes.Code != CodeEnum.Success)
                {
                    result.SetError(checkRes.Message);
                    return result;
                }
            }

            return result;
        }

        /// <summary>
        /// 福禄商品库存校验
        /// </summary>
        /// <param name="model"></param>
        /// <param name="codes"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task<Result> CheckFuluProduct(Product model, List<string> codes)
        {
            var config = FuluAccountConfigBusiness.GetInstance.GetByMallId(model.MallID) ?? new Entity.Fulu.FuluAccountConfig();
            foreach (var code in codes)
            {
                long.TryParse(code, out long productId);
                var res = await FuluGetProductDetailService.GetInstance.Execute(new ThirdParty.Service.Impl.Fulu.Request.FuluGetProductDetailRequest
                {
                    productId = productId
                }, config, model.MallID, code);
                if (!res.IsSuccess())
                {
                    return Result.Error(CodeEnum.Error, res.msg);
                }

            }
            return Result.Success();
        }

        /// <summary>
        /// 享库存商品 上架校验
        /// </summary>
        /// <param name="v"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<Result> CheckXKCUNProduct(string code, Product model)
        {
            var result = new Result();
            if (model.ProductSource3TP != ProductSource3TP.XKCUN || model.OnSaleStatus != OnSaleStatus.OnSale)
            {
                return result;
            }
            var res = await GetProductDetailService.GetInstance.Execute(new ThirdParty.Service.Impl.XKCUN.Request.GetProductDetailRequest
            {
                goods_id = code
            }, model.MallID, code);
            if (res.code != 1 || res.data?.distribution?.is_distribution_under != 1)
            {
                result.SetError("商品已下架");
                return result;
            }

            return result;
        }

        /// <summary>
        /// JDVOP商品 上架校验
        /// </summary>
        /// <param name="v"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private Result CheckJDVOPProduct(Product model, IEnumerable<string> codeList)
        {
            var result = new Result();
            if (model.ProductSource3TP != ProductSource3TP.JDVOP || model.OnSaleStatus != OnSaleStatus.OnSale)
            {
                return result;
            }

            JDVOPRpcResult<List<CheckSkuSaleGoodsModel>> checkResult = JDVOPService.GetInstance.CheckSkuSaleList(model.MallID, codeList);
            if (!checkResult.Success)
            {
                result.SetError($"{checkResult.ResultMessage}【resultcode：{checkResult.ResultCode}】");
                return result;
            }

            List<string> offlineList = checkResult.Result.Where(x => x.SaleState == 0).Select(x => x.SkuName).ToList();
            GetOfflineResult(result, offlineList);

            return result;
        }

        /// <summary>
        /// jd开普勒 / 京东全球购 商品 上架校验
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task<Result> CheckJDProduct(List<string> codeList, Product model)
        {
            var result = new Result();
            if ((model.ProductSource3TP != ProductSource3TP.JDCPT && model.ProductSource3TP != ProductSource3TP.JDWorldwide) || model.OnSaleStatus != OnSaleStatus.OnSale)
            {
                return result;
            }

            //校验商品上下架
            Result checkJDCPTSaleRes = await JDCPTProductSaleStatus(codeList, model.MallID, model.ProductSource3TP);
            if (checkJDCPTSaleRes.Code != CodeEnum.Success)
            {
                result.Code = checkJDCPTSaleRes.Code;
                result.Message = checkJDCPTSaleRes.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取京东开普勒商品的上下架状态
        /// </summary>
        /// <param name="codeList"></param>
        /// <returns></returns>
        private async Task<Result> JDCPTProductSaleStatus(List<string> codeList, long mallID, ProductSource3TP productSource3TP)
        {
            var result = new Result();

            CPT_GetSkuDetailRequest skuDetalRequest = GetSkuDetailService.GetInstance.GetRequest(codeList, JDCPTUtil.GetByProductSource3tp(productSource3TP));
            var res = await GetSkuDetailService.GetInstance.Invoke(skuDetalRequest, mallID, codeList.FirstOrDefault(), JDCPTUtil.GetByProductSource3tp(productSource3TP));
            if (res.code != "0" || res.result == null || res.result.success == false || res.result.data == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "商品信息异常，请联系相关工作人员";
                return result;
            }
            var offlineList = res.result.data.Where(x => x.skuBaseInfo.skuStatus == 0).Select(x => x.skuBaseInfo.skuName).ToList();
            GetOfflineResult(result, offlineList);

            return result;

        }

        private void GetOfflineResult(Result result, List<string> offlineList)
        {
            if (offlineList.Count > 0)
            {
                result.Code = CodeEnum.Error;
                foreach (var item in offlineList)
                {
                    int index = offlineList.IndexOf(item);
                    result.Message += (item.Length <= 10 ? item : item.Substring(0, 10) + "...");
                    if (index != offlineList.Count - 1)
                    {
                        result.Message += ";";
                    }
                }
                result.Message += " 已下架，请重新选择";
            }
        }

        #endregion

        //#region 图片新增

        //public Result<bool> PhotoAdd(List<Photo> photoList)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        var model = photoList.Count > 0 ? photoList.FirstOrDefault<Photo>() : null;
        //        if (model != null)
        //        {
        //            photoRep.DeleteMany(x => x.RID == model.RID);
        //        }
        //        photoRep.InsertBatch(photoList);

        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}


        //public Result<bool> PhotoUpdate(List<Photo> photoList)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        foreach (var item in photoList)
        //        {
        //            photoRep.UpdateEntity(item);
        //        }
        //        result.Data = true;
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        //public Result<List<Photo>> GetPhotoList(string ids, bool isDefault = true, ShoppingMall.Enum.PhotoType? pt = null)
        //{
        //    var result = new Result<List<Photo>>();
        //    try
        //    {
        //        List<long> strArr = new List<long>();
        //        var arr = ids.Split(',');
        //        foreach (var i in arr)
        //        {
        //            strArr.Add(Convert.ToInt64(i));
        //        }
        //        result.Data = photoRep.GetPhotoList(strArr, isDefault, pt);
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        //public Result<List<Photo>> GetPhotoByProductID(long productID)
        //{
        //    var result = new Result<List<Photo>>();
        //    try
        //    {
        //        result.Data = photoRep.GetList(x => x.RID == productID && x.Status == Status.Normal).ToList();
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        //#endregion

        #region 商品介绍

        //public Result<bool> PhotoDescAdd(ProductDesc entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            work.ProductDesc.Insert(entity);
        //            work.Save();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}//}

        //public Result<ProductDesc> GetDesc(long productID)
        //{
        //    var result = new Result<ProductDesc>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var list = work.ProductDesc.GetList(x => x.ProductID == productID).ToList();
        //            result.Data = list.Count > 0 ? list.FirstOrDefault<ProductDesc>() : null;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }

        //    return result;
        //}

        //public Result<bool> PhotoDescUpdate(ProductDesc entity)
        //{
        //    var result = new Result<bool>();
        //    try
        //    {
        //        using (UnitOfWork work = new UnitOfWork())
        //        {
        //            var modelList = work.ProductDesc.GetList(x => x.ProductID == entity.ProductID).ToList();

        //            if (modelList != null && modelList.Count > 0)
        //            {
        //                var model = modelList.Find(x => x.ProductID == entity.ProductID);
        //                model.RefundDesc = entity.RefundDesc;
        //                model.UpdateTime = entity.UpdateTime;
        //                model.Updator = entity.Updator;
        //                model.UpdatorID = entity.UpdatorID;
        //                model.Desc = entity.Desc;
        //                work.ProductDesc.Update(model);
        //            }
        //            else
        //            {
        //                work.ProductDesc.Insert(entity);
        //            }

        //            work.Save();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        result.Code = CodeEnum.Error;
        //        result.Exception = ex;
        //    }
        //    return result;
        //}

        #endregion

        #region 商品相关变更
        /// <summary>
        /// 商品相关变更
        /// </summary>
        /// <param name="model"></param>
        public void ProductHistoryAdd(ProductHistory model)
        {
            productHistoryRep.Insert(model);
        }
        #endregion

        #region 批量上下架，申请上架

        /// <summary>
        /// 修改上架、下架状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<Result> UpdateOnSaleStatusBatch(UpdateOnSaleStatusBatchRequest request, CMSUserSModel currentUser, bool isPcl = false)
        {
            var result = new Result();
            try
            {
                #region 上下架OnSaleStatus状态控制
                bool isNeedApprove = false;
                if (request.GroupID == 0)
                {
                    var mallConfig = mallConfigRep.GetByMallID(request.MallID);
                    isNeedApprove = mallConfig != null && mallConfig.IsProductChangeOnSale.HasValue && mallConfig.IsProductChangeOnSale.Value ? true : false; //是否需要上架审核
                }
                if (isPcl)
                {
                    isNeedApprove = false;
                }
                var onSaleStatus = OnSaleStatus.OnSale;

                switch (request.BatchOnSaleStatus)
                {
                    case BatchOnSaleStatus.OfflineBatch:
                        onSaleStatus = OnSaleStatus.Offline;
                        break;
                    case BatchOnSaleStatus.OnSaleBatch:
                        onSaleStatus = isNeedApprove ? OnSaleStatus.ApplyOnSale : OnSaleStatus.OnSale;
                        break;
                }

                #endregion
                var oldOnSaleStatus = onSaleStatus;

                List<ProductSkuHistory> productHistoryList = new List<ProductSkuHistory>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var products = work.ProductRep.GetList(x => request.ProductIDs.Contains(x.ID) && x.OnSaleStatus != OnSaleStatus.ApplyOnSale).ToList();//申请上架审核中的商品不支持批量操作

                    foreach (var model in products)
                    {
                        if (model.OnSaleStatus == onSaleStatus || (model.OnSaleStatus == OnSaleStatus.OnSale && onSaleStatus == OnSaleStatus.ApplyOnSale))
                        {
                            continue;
                        }
                        oldOnSaleStatus = model.OnSaleStatus;
                        model.OnSaleStatus = onSaleStatus;
                        //仅上架时校验
                        if (onSaleStatus == OnSaleStatus.OnSale || onSaleStatus == OnSaleStatus.ApplyOnSale)
                        {

                            Result checkResult = await CheckProductData(work, model);
                            if (checkResult.Code != CodeEnum.Success)
                            {
                                result.Code = checkResult.Code;
                                result.Message = $"【{(model.Name.Length > 20 ? model.Name.Substring(0, 20) : model.Name)}】{checkResult.Message}";
                                return result;
                            }
                        }

                        #region 电子券商品上架、申请上架，需要校验数据完整性

                        if (model.ProductPrepaidType == ProductPrepaidType.Coupon && (model.OnSaleStatus == OnSaleStatus.OnSale || model.OnSaleStatus == OnSaleStatus.ApplyOnSale))
                        {
                            var checkRes = ProductCouponBusiness.GetInstance.CheckCouponProduct(model, work);
                            if (checkRes.Code != CodeEnum.Success)
                            {
                                continue;//
                                //result.Exception = new Exception(checkRes.Message);
                                //result.Message = checkRes.Message;
                                //result.Code = CodeEnum.Error;
                                //return result;
                            }
                        }
                        #endregion

                        if (model.Status != Status.Deleted)
                        {
                            //保存上下架以及删除历史
                            productHistoryList.AddRange(SaveProductHistory(work, model, onSaleStatus, oldOnSaleStatus, model.Status, currentUser));
                        }
                        //抖音商品上下架
                        bool isOnSale = model.OnSaleStatus == OnSaleStatus.OnSale;
                        var res = await TiktokProductOperate(work, model.MallID, model.ID, isOnSale ? 1 : 2, currentUser.ID, currentUser.Name);
                        if (res.Code != CodeEnum.Success)
                        {
                            result.Message = res.Message;
                            result.Code = CodeEnum.Error;
                            return result;
                        }

                        model.OnSaleTime = DateTime.Now;
                        model.UpdateTime = DateTime.Now;
                        model.Updator = currentUser.Name;
                        model.UpdatorID = currentUser.ID;
                        work.ProductRep.Update(model);
                        work.Save();

                        #region 操作精选商品的“是否在首页显示”

                        bool isDisplayOnIndex = onSaleStatus == OnSaleStatus.Offline ? true : false;
                        ProductChosenRep.UpdateIsDisplayByProductID(model.ID, isDisplayOnIndex);
                        #endregion

                        AddMsgPool(work, model, isOnSale);
                    }
                }
                productSkuHistoryRep.SaveHistoryList(productHistoryList);

                //加入操作日志，记录修改动态
                OperationLogRepo.AddLog(request.MallID, currentUser.ID, currentUser.Name, "UpdateOnSaleStatusBatch", 2, null, request);
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        #endregion

        #region 申请上架
        public async Task<Result> ApplyOnSale(long id, long mallId, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    BsonDocument oldBsonDocument = null;
                    var product = work.ProductRep.Get(x => x.ID == id && x.MallID == mallId, EntityFramework.Repository.ReadPreference.Primary);
                    if (product == null)
                    {
                        result.Code = CodeEnum.ParamError;
                        result.Message = "参数错误，未获取到数据";
                        return result;
                    }
                    oldBsonDocument = product.ToBsonDocument();

                    #region 电子券商品上架、申请上架，需要校验数据完整性

                    if (product.ProductPrepaidType == ProductPrepaidType.Coupon)
                    {
                        var checkRes = ProductCouponBusiness.GetInstance.CheckCouponProduct(product, work);
                        if (checkRes.Code != CodeEnum.Success)
                        {
                            result.Exception = new Exception(checkRes.Message);
                            result.Message = checkRes.Message;
                            result.Code = CodeEnum.Error;
                            return result;
                        }
                    }

                    #endregion
                    product.OnSaleStatus = OnSaleStatus.ApplyOnSale;
                    Result checkResult = await CheckProductData(work, product);
                    if (checkResult.Code != CodeEnum.Success)
                    {
                        result.Code = checkResult.Code;
                        result.Message = $"【{(product.Name.Length > 20 ? product.Name.Substring(0, 20) : product.Name)}】{checkResult.Message}";
                        return result;
                    }
                    product.UpdateTime = DateTime.Now;
                    product.Updator = user.Name;
                    product.UpdatorID = user.ID;
                    work.ProductRep.Update(product);
                    work.Save();

                    //加入操作日志
                    OperationLogRepo.AddLog(2, product, oldBsonDocument);
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        #endregion

        #region 根据商品ID查询商品基本信息
        /// <summary>
        /// 根据商品ID查询商品基本信息
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public Result<ProductInfoByIDDomain> GetInfoByID(long productID, long mallId)
        {
            Result<ProductInfoByIDDomain> result = new Result<ProductInfoByIDDomain>();

            #region 基础参数校验
            if (productID <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "请传入商品ID";
                return result;
            }
            #endregion

            #region 获取基本数据并校验
            //获取商品实体
            Product product = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == productID && x.MallID == mallId);
            }
            if (product == null || product.ID <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "数据异常，未找到对应商品";
                return result;
            }
            //获取此商品对应的默认图片
            var defaultPhoto = photoRep.Get(x => x.IsDefault && x.RID == productID && x.Type == ShoppingMall.Enum.PhotoType.ProductPhoto);
            #endregion

            #region 结果集拼接
            result.Data = new ProductInfoByIDDomain()
            {
                MarketPrice = product.MarketPrice,
                Price = product.Price,
                Bonus = product.Bonus.HasValue ? product.Bonus.Value : 0,
                Code = product.Code,
                Name = product.Name,
                DefaultPhoto = defaultPhoto?.Url
            };
            #endregion

            return result;
        }
        #endregion

        #region 商品 与 商品分类 对应关系

        #region 商品对应关系新增
        /// <summary>
        /// 商品对应关系新增
        /// </summary>
        /// <param name="entity"></param>
        public void CategoryMapAddEntity(ProductCategoryMap entity)
        {
            mapRep.DeleteMany(x => x.ProductID == entity.ProductID);
            mapRep.Insert(entity);
        }
        #endregion

        #region 根据指定商品ID集合获取其对应的商品分类对应关系
        /// <summary>
        /// 根据指定商品ID集合获取其对应的商品分类对应关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<ProductCategoryMap>> GetCategoryMapListByProductIDs(GetCategoryMapListByProductIDsRequest request)
        {
            Result<List<ProductCategoryMap>> result = new Result<List<ProductCategoryMap>>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ProductIDList == null || request.ProductIDList.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = result.Code.GetDescription();
                return result;
            }
            #endregion

            result.Code = CodeEnum.Success;
            result.Data = mapRep.GetListByProductIDs(request.MallID, request.ProductIDList);

            return result;
        }
        #endregion

        #region 商品 此商场 的 展示/隐藏 操作
        /// <summary>
        ///  商品 在此商场 的 展示/隐藏 操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result ProductDisplay(ProductDisplayRequest request)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ProductIDs.Count <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = result.Code.GetDescription();
                return result;
            }
            #endregion


            mapRep.ProductDisplayBatch(request.MallID, request.ProductIDs, request.IsDisplayOn);

            result.Code = CodeEnum.Success;
            result.Message = "操作成功！";
            return result;
        }
        #endregion

        #endregion


        /// <summary>
        ///回滚电子券商品
        ///一般用于新增电子券商品投放失败后的回滚
        ///1. 删除Product
        ///2. 删除ProductProperty
        ///3. 删除ProductPropertyValue
        ///4. 删除ProductSpec
        ///5. 删除ProductSpecExpenses
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<bool> RollBackCouponProduct(Product product)
        {
            var result = new Result<bool>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    if (product.ID == 0)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "未找到商品";
                        return result;
                    }
                    if (product.ProductPrepaidType != ProductPrepaidType.Coupon)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "非电子券商品暂不支持回滚";
                        return result;
                    }
                    long pid = product.ID;
                    //work.PropertyRep.Delete(x => x.ProductID == pid);
                    //work.PropertyValueRep.Delete(x => x.ProductID == pid);
                    //work.ProductSpec.Delete(x => x.ProductID == pid);
                    //work.ProductSpecExpenses.Delete(x => x.ProductID == pid);

                    string productDeleteSql = string.Format("delete from `product` where ID = {0}", pid);
                    int productDeleteResult = work.ExecuteSqlCommand(productDeleteSql);

                    string propertyDeleteSql = string.Format("delete from `product_property` where ProductID = {0}", pid);
                    int propertyDeleteResult = work.ExecuteSqlCommand(propertyDeleteSql);

                    string propertyValueDeleteSql = string.Format("delete from `product_property_value` where ProductID = {0}", pid);
                    int propertyValueDeleteResult = work.ExecuteSqlCommand(propertyValueDeleteSql);

                    string productSpecDeleteSql = string.Format("delete from `product_spec` where ProductID = {0}", pid);
                    int productSpecDeleteResult = work.ExecuteSqlCommand(productSpecDeleteSql);

                    string productSpecExpensesDeleteSql = string.Format("delete from `product_spec_expenses` where ProductID = {0}", pid);
                    int productSpecExpnsesDeleteResult = work.ExecuteSqlCommand(productSpecExpensesDeleteSql);

                    work.Save();

                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }


        #region 商品导出
        /// <summary>
        /// 添加一条商品导出任务
        /// </summary>
        /// <param name="search"></param>
        /// <param name="user"></param>
        /// <param name="search_Minute"></param>
        /// <returns></returns>
        public async Task<Result> ProductExportTask(ProductSearch search, CMSUserSModel user, int search_Minute)
        {
            Result result = new Result();

            var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(user, search.MallID, Enum.Config.BusinessModule.ProductModule);

            //无权限
            if (authRes.Code != CodeEnum.Success)
            {
                return Result.Error(CodeEnum.Error, "无权限");
            }
            //无授权
            if (authRes.Data != null && authRes.Data.Count == 0)
            {
                return Result.Error(CodeEnum.Error, "无权限");
            }
            if (authRes.Data != null)
            {
                search.ShopIDList = authRes.Data;
            }

            //创建一条导出任务
            var downloadType = DownLoadType.ProductList;

            #region 刚刚是否已经导出过
            bool exportFlag = await DownLoadBusiness.GetInstance.GetByTimeSlot(user.ID, DownLoadBusiness.GetInstance.GetDownLoadTaskFilterExp(search), search_Minute, downloadType);
            if (exportFlag)
            {
                result.SetError(search_Minute + "分钟内已导出过");
                return result;
            }
            #endregion

            //添加一条排队中的导出任务
            await DownLoadBusiness.GetInstance.CreateDownLoadTask(search.MallID, search.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.Queue, search, search.GroupID);

            return new Result() { Code = CodeEnum.Success, Message = "请等待一段时间后去下载页面下载" };

        }


        /// <summary>
        /// 商品导出到excel
        /// </summary>
        /// <param name="exportExcel"></param>
        /// <param name="siteDoaminShopping"></param>
        /// <returns></returns>
        public async Task<Result> ProductExportExcel(DownLoadTask exportExcel, string siteDoaminShopping)
        {
            Result result = new Result();

            DateTime nowTime = DateTime.Now;

            ProductSearch search = Newtonsoft.Json.JsonConvert.DeserializeObject<ProductSearch>(exportExcel.FilterExp);

            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/order/" + exportExcel.UID + "/" + Guid.NewGuid().ToString("N") + "/";
            List<Shop> shops = new List<Shop>();
            if (search.IsMall)
            {
                shops = MallProductBusiness.GetInstance.GetShops(search.MallID, true, floor: search.Floor).Data;
            }

            bool isShowTax = false;
            if (search.IsPCL)
            {
                isShowTax = true;
            }
            else if (!search.IsMall)
            {
                isShowTax = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(search.MallID, search.ShopID)?.Data?.IsMallShop ?? false;
            }
            using (UnitOfWork work = new UnitOfWork())
            {

                var query = MallProductBusiness.GetInstance.GetSearchQuery(work, search, shops);

                int totalCount = query.Select(x => x.ID).Count();
                if (totalCount <= 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "暂无数据，无法导出Excel";
                    await downLoadTaskRep.ExportFail(exportExcel.ID, result.Message, exportExcel.DownLoadType);
                    return result;
                }
                try
                {
                    //临时目录，导出完成后会删除
                    string fileName = string.Empty;
                    int batchCount = (int)totalCount / BusinessConfig.Export_MaxCount + 1;
                    var memberCardTup = GetCardLevelByMallID(search.MallID);
                    for (int i = 0; i < batchCount; i++)
                    {
                        fileName = string.Format("{0}-[{1}].xlsx", nowTime.ToString("yyyyMMddHHmmss"), i);
                        search.PageIndex = i + 1;
                        search.PageSize = BusinessConfig.Export_MaxCount;
                        var searchResult = ExportSearch(search, shops);
                        if (searchResult.Code != CodeEnum.Success)
                        {
                            throw new Exception("获取商品数据异常：" + searchResult.Message);
                        }
                        if (searchResult == null || searchResult.Data.ProductCount == 0)
                        {
                            continue;
                        }
                        var channelIDs = searchResult.Data.Products.Select(A => A.ChannelID).Distinct().ToList();
                        var productChannelList = ProductChannelBusiness.GetInstance.GetListByIds(channelIDs);

                        //获取京东国际对应商户配置
                        List<PlatformBrokerageConfigListModel> pbConfigList = GetPbConfigList(search, searchResult.Data.Products);

                        ProductToExcel(memberCardTup, search, searchResult.Data, productChannelList, shops, tempFilePath, fileName, isShowTax, pbConfigList, siteDoaminShopping);
                    }
                    //将生成的多个文件打包成一个压缩包并上传到文件服务器上
                    var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(BusinessConfig.UploadUrl, exportExcel.UID, tempFilePath, BusinessConfig.UploadBaseKey, nowTime, "order");
                    //var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUpload(user.ID, tempFilePath, uploadUrl, uploadBaseKey, nowTime, "productList");

                    //将导出任务置为成功
                    await downLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, exportExcel.DownLoadType);
                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                }
                catch (Exception ex)
                {
                    //将导出任务置为失败
                    await downLoadTaskRep.ExportFail(exportExcel.ID, ex.Message.ToString(), exportExcel.DownLoadType);
                    result.SetException(ex);
                    //删除临时目录
                    Core.FileUtil.Delete(tempFilePath);
                }


            }

            return result;
        }

        /// <summary>
        /// 获取商品对应的平台配置
        /// </summary>
        /// <param name="search"></param>
        /// <param name="products"></param>
        /// <returns></returns>
        private List<PlatformBrokerageConfigListModel> GetPbConfigList(ProductSearch search, List<Product> products)
        {
            List<long> channelIDs = products.Where(x => x.ProductSource3TP == ProductSource3TP.JDInternational).Select(x => x.ChannelID).ToList();
            if (channelIDs.Count == 0) { return new List<PlatformBrokerageConfigListModel>(); }

            var request = new BusinessModel.Config.GetShopIDsByMallAndChannelRequest()
            {
                MallID = search.MallID,
                ChannelIDs = channelIDs
            };
            var response = PlatformShareConfigBusiness.GetInstance.GetShopIDsByMallAndChannel(request);
            if (response.Data == null)
            {
                return new List<PlatformBrokerageConfigListModel>();
            }

            return response.Data;
        }


        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="search"></param>
        /// <param name="predicate"></param>
        /// <returns></returns>
        public Result<ProductDomain> ExportSearch(ProductSearch search, List<Shop> shops)
        {

            var result = new Result<ProductDomain>() { Data = new ProductDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var query = MallProductBusiness.GetInstance.GetSearchQuery(work, search, shops);

                    var skip = (search.PageIndex - 1) * search.PageSize;

                    var entitys = new List<Product>();

                    if (skip < 0)
                    {
                        entitys = query.ToList();//当skip小于0时，默认拉取全部数据,用于商品导出
                    }
                    else
                    {
                        entitys = query.Skip(skip).Take(search.PageSize).ToList();
                    }
                    result.Data.Products = entitys;
                    result.Data.ProductCount = query.Select(x => x.ID).Count();

                    var productIds = entitys.Select(r => r.ID).Distinct().ToList();
                    var predicate1 = PredicateBuilder.True<ProductSpec>();
                    predicate1 = predicate1.And(r => productIds.Contains(r.ProductID));
                    var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1).ToList();
                    foreach (var productSpec in productSpecs)
                    {
                        if (productSpec.Status == Status.Normal)
                        {
                            result.Data.ProductSaleDescs.Add(new ProductSaleDesc()
                            {
                                ID = productSpec.ID,
                                ProductID = productSpec.ProductID,
                                PropertyNames = productSpec.PropertyNames,
                                PropertyValueNames = productSpec.PropertyValueNames,
                                SaleCount = productSpecs.Where(r => r.PropertyValueIds == productSpec.PropertyValueIds && r.ProductID == productSpec.ProductID).Sum(r => r.SaleCount),//productSpec.SaleCount,
                                StoreCount = productSpec.StoreCount,
                                SkuCode = productSpec.Code,
                                Status = productSpec.Status,
                                IsDefault = productSpec.IsDefault
                            });
                        }
                    }
                    #region sku
                    var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                    pse_Predicate = pse_Predicate.And(x => x.MallID == search.MallID && productIds.Contains(x.ProductID));
                    result.Data.ProductSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate).ToList();
                    #endregion

                    if (result.Data.Products.Count > 0)
                    {
                        var auths = work.ProductAuthRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal).Select(x => new { x.ProductID, x.MallCardLevels, x.VIPCardLevels }).ToList();
                        result.Data.ProductAuthDict = auths.ToDictionary(x => x.ProductID, x => new Tuple<string, string>(x.MallCardLevels, x.VIPCardLevels));
                        if (search.DeliveryChannelType == DeliveryChannelType.TiktokApplet)
                        {
                            result.Data.ProductDeliveryChannels = work.ProductDeliveryChannels.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.ChannelType == DeliveryChannelType.TiktokApplet).ToList();
                        }
                    }
                }
                if (result.Data.Products.Count > 0)
                {
                    var ids = result.Data.Products.Select(r => r.ID).ToList();
                    result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                    result.Data.ProductExpands = productExpandRep.GetList(x => ids.Contains(x.ProductId));

                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 将数据导入文件中
        /// </summary>
        /// <param name="productDomain"></param>
        /// <param name="path"></param>
        /// <param name="fileName"></param>
        /// <param name="tableName"></param>
        private void ProductToExcel(Tuple<List<MemberCardConfigModel>, List<CardLevel>, string> memberCardTup, ProductSearch search, ProductDomain productDomain, List<ProductChannelModel> productChannelModels, List<Shop> shops, string path, string fileName, bool isShowTax
            , List<PlatformBrokerageConfigListModel> pbConfigList, string siteDomain, string tableName = "Sheet1")
        {
            var workbook = new XSSFWorkbook();
            ISheet worksheet = workbook.CreateSheet();
            #region 设置表头
            int headrow = 0;
            IRow headerRow = worksheet.CreateRow(0);
            //修改表头时，注意考虑合并情况
            headerRow.CreateCell(headrow).SetCellValue("序号");
            headerRow.CreateCell(++headrow).SetCellValue("商品标题");
            headerRow.CreateCell(++headrow).SetCellValue("商品编码");
            if (!search.IsPCL)
            {
                headerRow.CreateCell(++headrow).SetCellValue("商品库");
            }
            if (search.IsMall)
            {
                headerRow.CreateCell(++headrow).SetCellValue("商户");
            }
            headerRow.CreateCell(++headrow).SetCellValue("市场价");
            headerRow.CreateCell(++headrow).SetCellValue("售价");
            headerRow.CreateCell(++headrow).SetCellValue("库存");
            headerRow.CreateCell(++headrow).SetCellValue("规格名称");
            headerRow.CreateCell(++headrow).SetCellValue("商品sku编码");
            headerRow.CreateCell(++headrow).SetCellValue("销售数量");
            if (search.IsPCL)
            {
                headerRow.CreateCell(++headrow).SetCellValue("所属渠道");
            }
            headerRow.CreateCell(++headrow).SetCellValue("备用字段1");
            if (!search.IsPCL)
            {
                headerRow.CreateCell(++headrow).SetCellValue("排序");
            }
            headerRow.CreateCell(++headrow).SetCellValue("创建时间");
            headerRow.CreateCell(++headrow).SetCellValue("状态");
            headerRow.CreateCell(++headrow).SetCellValue("上架状态");
            headerRow.CreateCell(++headrow).SetCellValue("上下架时间");
            headerRow.CreateCell(++headrow).SetCellValue("自动开售时间");
            headerRow.CreateCell(++headrow).SetCellValue("销售结束时间");
            if (isShowTax)
            {
                headerRow.CreateCell(++headrow).SetCellValue("商品ID");
                headerRow.CreateCell(++headrow).SetCellValue("商品分类编码(税)");
                headerRow.CreateCell(++headrow).SetCellValue("税率(%)");
                headerRow.CreateCell(++headrow).SetCellValue("增值税税率(%)");
                headerRow.CreateCell(++headrow).SetCellValue("是否不支持开票");
            }
            headerRow.CreateCell(++headrow).SetCellValue("会员权益");
            headerRow.CreateCell(++headrow).SetCellValue("上架驳回原因");
            headerRow.CreateCell(++headrow).SetCellValue("商品链接");
            headerRow.CreateCell(++headrow).SetCellValue("小程序路径");
            if (search.DeliveryChannelType == DeliveryChannelType.TiktokApplet)
            {
                headerRow.CreateCell(++headrow).SetCellValue("仅直播间");
            }
            #endregion

            var index = 1;
            var rowIndex = 1;
            foreach (var data in productDomain.Products)
            {
                IRow dataRow = worksheet.CreateRow(index);
                var mergeStart = index;
                try
                {
                    var cellIndex = 0;
                    var specs = productDomain.ProductSaleDescs.Where(r => r.ProductID == data.ID).ToList();
                    dataRow.CreateCell(0).SetCellValue(rowIndex);
                    var tempCellIndex = cellIndex;
                    for (int i = 0; i < specs.Count; i++)
                    {
                        if (i > 0)
                        {
                            index = index + 1;
                            dataRow = worksheet.CreateRow(index);
                        }

                        cellIndex = tempCellIndex;
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.Name);
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.Code);
                        if (!search.IsPCL)
                        {
                            dataRow.CreateCell(++cellIndex).SetCellValue(productChannelModels.Where(A => A.ID == data.ChannelID).Count() > 0 ? "公共商品库-" + productChannelModels.Where(A => A.ID == data.ChannelID).FirstOrDefault()?.Name ?? "" : "自建");
                        }
                        if (search.IsMall)
                        {
                            string shopName = GetShopName(shops, pbConfigList, data);
                            dataRow.CreateCell(++cellIndex).SetCellValue(shopName);
                        }
                        var specExpenses = productDomain.ProductSpecExpenses.FirstOrDefault(x => x.ProductID == data.ID && x.ProductSpecID == specs[i].ID);

                        dataRow.CreateCell(++cellIndex).SetCellValue(specExpenses?.MarketPrice.ToString() ?? "");
                        dataRow.CreateCell(++cellIndex).SetCellValue(ProductHelper.GetPriceDesc(specExpenses?.Price ?? 0, specExpenses?.Points ?? 0));
                        dataRow.CreateCell(++cellIndex).SetCellValue(specs[i].StoreCount.ToString());

                        SetCellPropertyValueNames(dataRow, ++cellIndex, specs[i]);
                        dataRow.CreateCell(++cellIndex).SetCellValue(specs[i].SkuCode);
                        dataRow.CreateCell(++cellIndex).SetCellValue(specs[i].SaleCount);

                        if (search.IsPCL)
                        {
                            dataRow.CreateCell(++cellIndex).SetCellValue(productChannelModels.Where(A => A.ID == data.ChannelID).FirstOrDefault().Name);
                        }
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.Remark1);
                        if (!search.IsPCL)
                        {
                            dataRow.CreateCell(++cellIndex).SetCellValue(data.Rank.ToString());
                        }
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"));
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.Status.GetDescription());
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.OnSaleStatus.GetDescription());
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.OnSaleTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.PutawayStartTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                        dataRow.CreateCell(++cellIndex).SetCellValue(data.PutawayEndTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "");
                        var productExpand = productDomain.ProductExpands?.FirstOrDefault(x => x.ProductId == data.ID);
                        if (isShowTax)
                        {
                            dataRow.CreateCell(++cellIndex).SetCellValue(data.ID.ToString());
                            dataRow.GetCell(cellIndex - 1).CellStyle = GetTextStyle(workbook);

                            dataRow.CreateCell(++cellIndex).SetCellValue(productExpand?.TaxCategoryCode ?? "");
                            dataRow.GetCell(cellIndex - 1).CellStyle = GetTextStyle(workbook);
                            dataRow.CreateCell(++cellIndex).SetCellValue(productExpand == null ? "" : productExpand.Tax == 0 ? "" : productExpand.Tax.ToString());
                            dataRow.CreateCell(++cellIndex).SetCellValue(productExpand == null ? "" : productExpand.VATTax == 0 ? "" : productExpand.VATTax.ToString());
                            dataRow.CreateCell(++cellIndex).SetCellValue((productExpand?.BanTax ?? false) ? "是" : "否");
                        }
                        List<string> memberCardList = new List<string>();
                        if (productDomain.ProductAuthDict.ContainsKey(data.ID))
                        {
                            var tup = productDomain.ProductAuthDict[data.ID];
                            var memberCards = string.IsNullOrWhiteSpace(tup.Item1) ? new List<string>() : (tup.Item1.Split(',')).ToList();
                            var vipCards = string.IsNullOrWhiteSpace(tup.Item2) ? new List<string>() : (tup.Item2.Split(',')).ToList();
                            memberCardList = memberCardTup.Item1?.Where(x => memberCards.Contains(x.ID + ""))?.Select(x => x.Title).ToList() ?? new List<string>();
                            memberCardList.AddRange(memberCardTup.Item2?.Where(x => vipCards.Contains(x.ID + ""))?.Select(x => x.CardLevelName).ToList() ?? new List<string>());
                        }
                        dataRow.CreateCell(++cellIndex).SetCellValue(string.Join(",", memberCardList));
                        string rejectReson = "";
                        if (data.OnSaleStatus == OnSaleStatus.RejectOnSale && productExpand != null)
                        {
                            rejectReson = productExpand.RejectReson;
                        }
                        dataRow.CreateCell(++cellIndex).SetCellValue(rejectReson);
                        if (data.MallID > 0)
                        {
                            string url = $"{siteDomain}{data.MallID}/Product/Detail?id={data.ID}";
                            dataRow.CreateCell(++cellIndex).SetCellValue(url);
                            dataRow.CreateCell(++cellIndex).SetCellValue($"pages/index/index?url={HttpUtility.UrlEncode(url, Encoding.UTF8)}");
                        }
                        if (search.DeliveryChannelType == DeliveryChannelType.TiktokApplet)
                        {
                            var onlyLiveBroadcast = productDomain.ProductDeliveryChannels.FirstOrDefault(x => x.ProductID == data.ID)?.OnlyLiveBroadcast ?? false;
                            dataRow.CreateCell(++cellIndex).SetCellValue(onlyLiveBroadcast ? "是" : "否");
                        }

                    }
                    //合并单元格
                    if (specs.Count > 1)
                    {
                        worksheet.AddMergedRegion(new NPOI.SS.Util.CellRangeAddress(mergeStart, index, 0, 0));
                    }
                    index = index + 1;
                    rowIndex += 1;
                }
                catch (Exception ex)
                {
                    dataRow.CreateCell(1).SetCellValue(ex.Message);
                    break;
                }
            }


            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            using (FileStream fileStream = new FileStream(path + fileName, FileMode.Create, FileAccess.Write))
            {
                workbook.Write(fileStream);
            }
            //FileStream fileStream = new FileStream(path + fileName, FileMode.OpenOrCreate);
            //workbook.Write(fileStream);
            //fileStream.Flush();
            //fileStream.Close();
        }

        /// <summary>
        /// 获取商品对应的商户名称
        /// </summary>
        /// <param name="shops"></param>
        /// <param name="pbConfigList"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private static string GetShopName(List<Shop> shops, List<PlatformBrokerageConfigListModel> pbConfigList, Product data)
        {
            string shopName = shops.FirstOrDefault(r => r.ID == data.ShopID)?.Name ?? "";
            if (data.ProductSource3TP == ShoppingMall.Enum.ProductSource3TP.JDInternational && pbConfigList != null)
            {
                PlatformBrokerageConfigListModel pbConfig = pbConfigList.FirstOrDefault(x => x.ProductChannelID == data.ChannelID);
                if (pbConfig != null && pbConfig.ShopIDList != null && pbConfig.ShopIDList.Count > 0)
                {
                    var shopForpbConfig = shops.FirstOrDefault(r => r.ID == pbConfig.ShopIDList.First());
                    if (shopForpbConfig != null)
                    {
                        shopName = shopForpbConfig.Name;
                    }
                }
            }

            return shopName;
        }

        private ICellStyle GetTextStyle(XSSFWorkbook workbook)
        {
            ICellStyle textStyle = workbook.CreateCellStyle();
            IDataFormat dataFormat = workbook.CreateDataFormat();
            textStyle.DataFormat = dataFormat.GetFormat("@");
            return textStyle;
        }

        /// <summary>
        /// 设置导出Excel中的规格值
        /// </summary>
        /// <param name="dataRow">当前行</param>
        /// <param name="cellIndex">规格所在列索引</param>
        /// <param name="spec">规格描述实体</param>
        private void SetCellPropertyValueNames(IRow dataRow, int cellIndex, ProductSaleDesc spec)
        {
            if (!string.IsNullOrWhiteSpace(spec.PropertyValueNames))
            {
                if (spec.Status == Mc.Mall.Enum.Status.Deleted || spec.Status == Mc.Mall.Enum.Status.Freezed)
                {
                    dataRow.CreateCell(cellIndex).SetCellValue(spec.PropertyValueNames + "(" + spec.Status.GetDescription() + ")");
                }
                else
                {
                    dataRow.CreateCell(cellIndex).SetCellValue(spec.PropertyValueNames);
                }
            }
            else
            {
                dataRow.CreateCell(cellIndex).SetCellValue("");
            }
        }
        #endregion

        #region 商品标签相关
        /// <summary>
        /// 商品SPU 选择弹框数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<ProductForSelectViewModel>> GetProductForSelectView(ProductForSelectViewRequest request, List<long> selectedProductIds)
        {
            var result = new PageResult<List<ProductForSelectViewModel>>();
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(x => x.MallID == request.MallId && x.ShopID == request.ShopId && x.Status == Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale);
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                predicate = predicate.And(x => x.Name.Contains(request.Keyword) || x.Code.Contains(request.Keyword));
            }
            List<ProductForSelectViewModel> list = new List<ProductForSelectViewModel>();
            List<ProductSpecExpenses> spec_expenses = new List<ProductSpecExpenses>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate);
                result.Count = products.Select(x => x.ID).Count();
                //products = products.OrderBy<Product>("Rank", "desc");
                list = products.OrderByDescending(x => x.Rank).ThenByDescending(x => x.ID).Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).Select(t => new ProductForSelectViewModel
                {
                    Id = t.ID,
                    Name = t.Name,
                    Code = t.Code,
                    StoreCount = t.StoreCount,
                    SumPrice = t.Price
                }).ToList();
                var productIds = products.Select(x => x.ID).ToList();
                var specIds = work.Set<ProductSpec>().AsNoTracking().AsExpandable()
                    .Where(x => productIds.Contains(x.ProductID) && x.IsDefault).Select(x => x.ID).ToList();
                spec_expenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(x => productIds.Contains(x.ProductID) && specIds.Contains(x.ProductSpecID)).ToList();

            }

            if (list.Count > 0)
            {
                var ids = list.Select(r => r.Id).ToList();
                var photoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                foreach (var item in list)
                {
                    var photo = photoUrls.FirstOrDefault(x => x.RID == item.Id);
                    if (photo != null)
                    {
                        item.Photo = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                    var spec = spec_expenses.FirstOrDefault(x => x.ProductID == item.Id);
                    if (spec != null)
                    {
                        item.SumPrice = spec.SumPrice;
                    }
                    item.IsSelected = selectedProductIds.Contains(item.Id);
                }
            }
            result.Data = list;
            return result;
        }


        /// <summary>
        /// 获取展示期间内的已选择的商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<long> GetSelectProductIds(ProductForSelectViewRequest request)
        {
            var filter = ProductLabelActivityRepository.Filter.Where(x => x.MallId == request.MallId && x.ShopId == request.ShopId && x.Status != Status.Deleted);
            filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(
                x =>
            (request.StartTime <= x.StartTime && x.StartTime <= request.EndTime) ||
            (x.EndTime >= request.StartTime && x.EndTime <= request.EndTime) ||
             (request.StartTime >= x.StartTime && request.StartTime <= x.EndTime) || (request.EndTime >= x.StartTime && request.EndTime <= x.EndTime)));

            var project = ProductLabelActivityRepository.Projection.Include(x => x.ItemIds);
            var activies = productLabelActivityRep.GetList(filter);
            return activies.SelectMany(x => x.ItemIds).ToList();
        }

        /// <summary>
        /// 商品标签活动保存
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result SaveProductLabelActivity(SaveProductLabelRequest request, CMSUserSModel user)
        {
            var result = new Result();
            //数据check
            result = CheckProductLabelData(request);
            if (result.Code != CodeEnum.Success)
            {
                return result;
            }
            if (request.ID == 0)
            {
                return AddProductLabelActivity(request, user);
            }
            else
            {
                return UpdateProductLabelActivity(request, user);
            }
        }

        /// <summary>
        /// 商品标签活动数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result CheckProductLabelData(SaveProductLabelRequest request)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(request.Name))
            {
                result.SetErrorMsg("请填写活动名称");
                return result;
            }
            if (request.StartTime >= request.EndTime)
            {
                result.SetErrorMsg("展示开始时间不能大于结束时间");
                return result;
            }

            if (request.ItemIds == null || request.ItemIds.Count == 0)
            {
                result.SetErrorMsg("请选择活动商品");
                return result;
            }

            if (request.ItemIds.Count > 200)
            {
                result.SetErrorMsg("活动商品不能超过200个");
                return result;
            }

            if (request.LabelId == 0)
            {
                result.SetErrorMsg("请选择标签");
                return result;
            }
            if (request.LabelPhotoId == 0)
            {
                result.SetErrorMsg("请选择标签对于的图标素材");
                return result;
            }

            var activty = productLabelActivityRep.GetFilter(request.ID, request.MallId, request.ShopId, request.ItemIds, request.StartTime, request.EndTime);
            if (activty != null)
            {
                result.SetErrorMsg("当前时段有商品已经参与活动");
                return result;
            }
            return result;
        }

        /// <summary>
        /// 商品标签活动新增
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private Result AddProductLabelActivity(SaveProductLabelRequest request, CMSUserSModel user)
        {
            var result = new Result();
            var entity = new ProductLabelActivity();
            entity.Creator = entity.Updator = user.Name;
            entity.CreatorID = entity.UpdatorID = user.ID;
            entity.ItemIds = request.ItemIds;
            entity.LabelId = request.LabelId;
            entity.LabelPhotoId = request.LabelPhotoId;
            entity.ShopId = request.ShopId;
            entity.MallId = request.MallId;
            entity.StartTime = request.StartTime;
            entity.EndTime = request.EndTime;
            entity.Name = request.Name;
            entity.Status = Status.Freezed;
            productLabelActivityRep.Insert(entity);
            if (entity.ID == 0)
            {
                result.SetErrorMsg("保存失败");
            }
            return result;

        }

        /// <summary>
        /// 商品标签活动 更新
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private Result UpdateProductLabelActivity(SaveProductLabelRequest request, CMSUserSModel user)
        {
            var result = new Result();
            var entity = productLabelActivityRep.Get(x => x.ID == request.ID && x.MallId == request.MallId);
            if (entity == null)
            {
                result.SetErrorMsg("参数错误");
                return result;
            }
            entity.Updator = user.Name;
            entity.UpdatorID = user.ID;
            var updResult = productLabelActivityRep.UpdateOne(x => x.ID == request.ID,
                 x => x.Set(t => t.ItemIds, request.ItemIds)
                 .Set(t => t.Name, request.Name)
                 .Set(t => t.LabelId, request.LabelId)
                 .Set(t => t.LabelPhotoId, request.LabelPhotoId)
                 .Set(t => t.MallId, request.MallId)
                 .Set(t => t.ShopId, request.ShopId)
                 .Set(t => t.StartTime, request.StartTime)
                 .Set(t => t.EndTime, request.EndTime)
                 .Set(t => t.Updator, user.Name)
                 .Set(t => t.UpdatorID, user.ID)
                 .Set(t => t.UpdateTime, DateTime.Now));
            return result;
        }


        /// <summary>
        /// 获取商户 商品标签活动列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GetProductLabelModel>> GetLabelActivities(GetProductLabelRequest request)
        {
            var pageData = new PageResult<List<GetProductLabelModel>>();
            var filter = ProductLabelActivityRepository.Filter.Where(x => x.Status != Status.Deleted && x.MallId == request.MallId && x.ShopId == request.ShopId);
            if (request.LabelId != 0)
            {
                filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(x => x.LabelId == request.LabelId));
            }
            if (request.Status.HasValue)
            {
                filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(x => x.Status == request.Status.Value));
            }
            if (request.StartTime.HasValue)
            {
                filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(x => x.StartTime >= request.StartTime.Value));
            }
            if (request.EndTime.HasValue)
            {
                filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(x => x.StartTime <= request.EndTime.Value));
            }
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                filter = ProductLabelActivityRepository.Filter.And(filter, ProductLabelActivityRepository.Filter.Where(x => x.Name.Contains(request.Keyword)));
            }
            var project = ProductLabelActivityRepository.Projection.Exclude(x => x.CreateTime)
                .Exclude(x => x.Creator).Exclude(x => x.CreatorID)
                .Exclude(x => x.UpdateTime).Exclude(x => x.Updator).Exclude(x => x.UpdatorID);
            var sort = ProductLabelActivityRepository.Sort.Descending(x => x.CreateTime);
            pageData.Count = (int)productLabelActivityRep.Count(filter);
            var activities = productLabelActivityRep.GetList(filter, project, sort, skip: (request.PageIndex - 1) * request.PageSize, limit: request.PageSize);
            pageData.Data = new List<GetProductLabelModel>();
            if (activities.Count == 0)
            {
                return pageData;
            }
            var labelIds = activities.Select(x => x.LabelId).ToList();
            var labels = labelRep.GetList(filter: LabelRepository.Filter.Where(x => labelIds.Contains(x.ID) && x.LabelType == LabelType.Product), projection: LabelRepository.Projection.Include(x => x.ID).Include(x => x.Name).Include(x => x.Photos));
            var photoIds = activities.Select(x => x.LabelPhotoId).ToList();
            var photos = photoRep.GetList(x => photoIds.Contains(x.ID));
            foreach (var item in activities)
            {
                var label = labels.FirstOrDefault(x => x.ID == item.LabelId);
                var isExist = label?.Photos?.Contains(item.LabelPhotoId) ?? false;
                var photoUrl = "";
                if (isExist)
                {
                    var photo = photos.FirstOrDefault(x => x.ID == item.LabelPhotoId);
                    if (photo != null)
                    {
                        photoUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                }
                pageData.Data.Add(new GetProductLabelModel
                {
                    ID = item.ID,
                    EndTime = item.EndTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    StartTime = item.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                    Name = item.Name,
                    Status = item.Status,
                    StatusName = item.Status.GetDescription(),
                    LabelName = label?.Name ?? "",
                    LabelPhoto = photoUrl

                });
            }
            return pageData;
        }

        /// <summary>
        /// 更新标签活动状态
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public Result UpdLabelActivityStatus(UpdLabelActivityStatusRequest request, CMSUserSModel user)
        {
            var result = new Result();
            var updResult = productLabelActivityRep.UpdateOne(x => x.ID == request.Id && x.ShopId == request.ShopId, x => x.Set(t => t.Status, request.Status)
                  .Set(t => t.UpdateTime, DateTime.Now)
                  .Set(t => t.Updator, user.Name)
                  .Set(t => t.UpdatorID, user.ID));
            return result;
        }

        /// <summary>
        /// 获取单个活动信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetLabelActivityModel> GetProductLabelActivity(GetLabelActivityRequest request)
        {
            var result = new Result<GetLabelActivityModel>();
            result.Data = new GetLabelActivityModel();
            var m = productLabelActivityRep.Get(x => x.ID == request.Id && x.MallId == request.MallId && x.ShopId == request.ShopId && x.Status != Status.Deleted);
            if (m == null)
            {
                result.SetErrorMsg("参数有误");
                return result;
            }
            result.Data.Activity = new LabelActuvityModel
            {
                ID = m.ID,
                LabelId = m.LabelId,
                ItemIds = m.ItemIds,
                LabelPhotoId = m.LabelPhotoId,
                Name = m.Name,
                StartTime = m.StartTime.ToString("yyyy-MM-dd HH:mm:ss"),
                EndTime = m.EndTime.ToString("yyyy-MM-dd HH:mm:ss")
            };
            var productIds = m.ItemIds;
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(x => x.MallID == request.MallId && x.ShopID == request.ShopId && x.Status == Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale && productIds.Contains(x.ID));

            List<ProductForSelectViewModel> list = new List<ProductForSelectViewModel>();
            List<ProductSpecExpenses> spec_expenses = new List<ProductSpecExpenses>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate);
                products = products.OrderBy<Product>("Rank", "desc");
                list = products.Select(t => new ProductForSelectViewModel
                {
                    Id = t.ID,
                    Name = t.Name,
                    Code = t.Code,
                    StoreCount = t.StoreCount,
                    SumPrice = t.Price
                }).ToList();

                var specIds = work.Set<ProductSpec>().AsNoTracking().AsExpandable()
                    .Where(x => productIds.Contains(x.ProductID) && x.IsDefault).Select(x => x.ID).ToList();
                spec_expenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(x => productIds.Contains(x.ProductID) && specIds.Contains(x.ProductSpecID)).ToList();

            }

            if (list.Count > 0)
            {
                var ids = list.Select(r => r.Id).ToList();
                var photoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                foreach (var item in list)
                {
                    var photo = photoUrls.FirstOrDefault(x => x.RID == item.Id);
                    if (photo != null)
                    {
                        item.Photo = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                    var spec = spec_expenses.FirstOrDefault(x => x.ProductID == item.Id);
                    if (spec != null)
                    {
                        item.SumPrice = spec.SumPrice;
                    }

                }
            }
            result.Data.ProductList = list;
            return result;
        }
        #endregion



        #region 商品弹框选择数据

        /// <summary>
        /// 商品SKu 选择数据 不包括公共商品层商品数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public SelectProductModel GetSkuForSelect(GetSkuForSelectRequest request)
        {
            var result = new SelectProductModel();
            var products = new List<Product>();
            var productSpecs = new List<ProductSpec>();
            var productSpecExpenses = new List<ProductSpecExpenses>();
            var shops = new List<ShopInfoModel>();
            var photoUrls = new List<Photo>();

            long groupId = 0;
            Entity.MallConfig mallconfig = null;
            if (request.IncludePCL || request.IncludeGroupPCL)
            {
                mallconfig = MallConfigBusiness.GetInstance.Get(request.MallId).Data ?? new Entity.MallConfig();
                if (!mallconfig.IsUsePCL) { request.IncludePCL = false; }
                if (!mallconfig.IsUseGroup)
                {
                    request.IncludeGroupPCL = false;
                }
                groupId = mallconfig.GroupID;
            }

            var productIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = GetQuery(work, request, groupId).OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime);
                // 获取商品列表
                var skip = (request.PageIndex - 1) * request.PageSize;
                result.Total = query.Count();
                products = query.Skip(skip).Take(request.PageSize).ToList();
                if (result.Total == 0)
                {
                    return result;
                }
                // 取出所有商品id
                productIds = products.Select(o => o.ID).Distinct().ToList();
                // 商品规格
                productSpecs = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.IsSale).ToList();
                var productSpecIDs = productSpecs.Select(x => x.ID).ToList();

                // 商品规格计费
                productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == request.MallId && productIds.Contains(x.ProductID) && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();
            }
            // 商户信息
            shops = MallShopBusiness.GetInstance.GetShopByMallID(request.MallId, products.Select(s => s.ShopID).Distinct().ToList(), mallconfig);

            // 获取商品片
            photoUrls = photoRep.GetPhotoList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
            result.Products = FilterProductForSelectProduct(request.MallId, products, productSpecs, productSpecExpenses, shops, photoUrls);

            return result;
        }

        private IQueryable<Product> GetQuery(UnitOfWork work, GetSkuForSelectRequest request, long groupId)
        {
            List<long> channelIds = new List<long>();
            if (request.IncludeGroupPCL && groupId > 0)
            {
                channelIds = platformBrokerageConfigRep.GetListByMallID(groupId, request.MallId)?.Select(x => x.ProductChannelID).ToList() ?? new List<long>();
            }
            var predicate = PredicateBuilder.True<Product>();
            // 自建渠道
            if (!request.IncludePCL)
            {
                if (request.IncludeGroupPCL && groupId > 0)
                {
                    predicate = predicate.And(r => (r.GroupID == groupId && channelIds.Contains(r.ChannelID)) || (r.MallID == request.MallId && r.ProductSource != ProductSource.PublicProduct));
                }
                else
                {
                    predicate = predicate.And(r => r.MallID == request.MallId && r.ProductSource != ProductSource.PublicProduct);
                }

            }
            else
            {
                var productSource3TPs = productSyncConfigRep.Get3TPsByMallID(request.MallId);
                if (request.IncludeGroupPCL && groupId > 0)
                {
                    predicate = predicate.And(r => (r.GroupID == groupId && channelIds.Contains(r.ChannelID)) || r.MallID == request.MallId || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && productSource3TPs.Contains(r.ProductSource3TP)));
                }
                else
                {
                    predicate = predicate.And(r => r.MallID == request.MallId || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && productSource3TPs.Contains(r.ProductSource3TP)));
                }
            }


            if (request.IsSupportCoupon == false)
            {
                predicate = predicate.And(r => r.ProductPrepaidType != ProductPrepaidType.Coupon);
            }

            //获取商场下被禁用的商户Id,过滤被禁用商户的商品
            var bannedShopIds = ShopShowConfigBusiness.GetInstance.GetBannedShopIdsByMallId(request.MallId, null);
            if (bannedShopIds.Count > 0)
            {
                predicate = predicate.And(r => !bannedShopIds.Contains(r.ShopID));
            }

            if (request.ShopId > 0)
            {
                //公共库商品
                //if (request.ShopId > BusinessConfig.VirtulShopID)
                //{
                //    predicate = predicate.And(t => t.GroupID == groupId && channelIds.Contains(t.ChannelID));
                //}
                //else
                //{
                //}
                predicate = predicate.And(t => t.ShopID == request.ShopId);
            }
            predicate = predicate.And(r => r.Status == Mc.Mall.Enum.Status.Normal);
            predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);
            if (request.ShopIdList != null && request.ShopIdList.Count > 0)
            {
                var shops = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallId, request.ShopIdList);
                var shopIds = shops.Select(x => x.ShopID).ToList();
                predicate = predicate.And(t => shopIds.Contains(t.ShopID));
            }
            IQueryable<Product> query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
            if (!string.IsNullOrWhiteSpace(request.Keyword))
            {
                query = from a in work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate)
                        join b in work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                        on a.ID equals b.ProductID
                        where a.Name.Contains(request.Keyword) || a.Code == request.Keyword || b.Code == request.Keyword
                        select a;
            }
            return query;
        }


        /// <summary>
        /// 装载model
        /// </summary>
        /// <param name="products"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="shops"></param>
        /// <param name="photos"></param>
        /// <param name="SkuIds"></param>
        /// <returns></returns>
        private List<SelectProductItem> FilterProductForSelectProduct(long mallId, List<Product> products, List<ProductSpec> productSpecs, List<ProductSpecExpenses> productSpecExpenses, List<ShopInfoModel> shops, List<Photo> photos)
        {
            var data = new List<SelectProductItem>();
            foreach (var item in productSpecs)
            {
                var product = products.FirstOrDefault(x => x.ID == item.ProductID);
                var pse = productSpecExpenses.FirstOrDefault(x => x.ProductSpecID == item.ID);
                var shop = shops.FirstOrDefault(x => x.ShopID == item.ShopID);
                //if (product!.GroupID > 0 && product.MallID != mallId)
                //{
                //    shop = shops.FirstOrDefault(x => x.ShopID > BusinessConfig.VirtulShopID);
                //}
                var photo = photos.FirstOrDefault(x => x.RID == item.ProductID);
                var photoFullUrl = "";
                if (photo != null)
                {
                    photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                }
                data.Add(new SelectProductItem
                {
                    ProductID = item.ProductID,
                    ProductCode = product?.Code ?? "",
                    ProductName = product?.Name ?? "",
                    PropertyValueIds = item.PropertyValueIds,
                    PropertyValueNames = item.PropertyValueNames,
                    Rank = product?.Rank ?? 0,
                    ShopName = shop?.ShopName ?? "",
                    SpecID = item.ID,
                    SumPrice = pse?.SumPrice ?? 0,
                    StoreCount = item.StoreCount,
                    PhotoUrl = photo?.Url ?? "",
                    PhotoFullUrl = photoFullUrl,
                    ShopId = shop?.ShopID ?? 0,
                    MallID = product?.MallID ?? 0,
                    GroupID = product?.GroupID ?? 0
                });
            }

            return data;
        }

        /// <summary>
        /// 根据商品的Id 与PropertyValueIds 集合获取商品信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="ProductIds"></param>
        /// <param name="PropertyValueIds"></param>
        /// <returns></returns>
        public List<SelectProductItem> GetProductDefault(long mallId, List<long> productIds, List<string> propertyValueIds)
        {
            if (productIds == null || productIds.Count == 0)
            {
                return new List<SelectProductItem>();
            }
            var result = new List<SelectProductItem>();
            var products = new List<Product>();
            var productSpecs = new List<ProductSpec>();
            var productSpecExpenses = new List<ProductSpecExpenses>();
            var photoUrls = new List<Photo>();
            using (UnitOfWork work = new UnitOfWork())
            {
                products = work.Set<Product>().AsNoTracking().AsExpandable().Where(x => productIds.Contains(x.ID) && x.Status == Status.Normal).OrderByDescending(x => x.Rank).ThenByDescending(x => x.CreateTime).ToList();
                // 商品规格
                productSpecs = work.ProductSpec.GetList(x => productIds.Contains(x.ProductID) && propertyValueIds.Contains(x.PropertyValueIds) && x.Status == Status.Normal && x.IsSale).ToList();
                var productSpecIDs = productSpecs.Select(x => x.ID).ToList();
                // 商品规格计费
                productSpecExpenses = work.ProductSpecExpenses.GetList(x => x.MallID == mallId && productIds.Contains(x.ProductID) && productSpecIDs.Contains(x.ProductSpecID) && x.Status == Status.Normal).ToList();
            }
            // 获取商品片
            photoUrls = photoRep.GetPhotoList(productIds, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
            return FilterProductForSelectProduct(mallId, products, productSpecs, productSpecExpenses, new List<ShopInfoModel>(), photoUrls);

        }
        #endregion

        /// <summary>
        /// 根据商品IDs查询商品基本信息
        /// </summary>
        /// <param name="productID">商品ID</param>
        /// <returns></returns>
        public List<ProductInfoByIDDomain> GetInfoByIDs(long mallId, List<long> productIDs)
        {

            #region 获取基本数据并校验
            //获取商品实体
            List<Product> products = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                products = work.ProductRep.GetList(x => x.MallID == mallId && productIDs.Contains(x.ID)).ToList();
            }
            if (products == null || products.Count <= 0)
            {
                return new List<ProductInfoByIDDomain>();
            }

            #endregion

            var productDomains = new List<ProductInfoByIDDomain>();
            #region 结果集拼接
            foreach (var product in products)
            {
                productDomains.Add(new ProductInfoByIDDomain
                {
                    ProductId = product.ID,
                    MarketPrice = product.MarketPrice,
                    Price = product.Price,
                    Bonus = product.Bonus.HasValue ? product.Bonus.Value : 0,
                    Code = product.Code,
                    Name = product.Name,

                });
            }

            #endregion
            return productDomains;
        }

        /// <summary>
        /// excel 数据导入到库中
        /// </summary>
        /// <param name="inputStream"></param>
        /// <param name="currFileExtension"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public Result ImportTaxData(Stream fs, string fileExt, long UID, string userName, bool isShop = false)
        {
            var result = new Result();
            IWorkbook workbook;
            if (fileExt == ".xlsx") { workbook = new XSSFWorkbook(fs); }
            else if (fileExt == ".xls") { workbook = new HSSFWorkbook(fs); }
            else { workbook = null; }
            if (workbook == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "文件格式不正确";
                return result;
            }
            ISheet sheet = workbook.GetSheetAt(0);
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //数据
                    for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                    {
                        ImportDeliveryTask dr = new ImportDeliveryTask();
                        var row = sheet.GetRow(i);
                        string productId = string.Empty;
                        string taxCode = string.Empty;
                        string tax = string.Empty;
                        string vatTax = string.Empty;
                        bool banTax = false;
                        if (isShop)
                        {
                            productId = row.GetCell(18)?.StringCellValue ?? "";
                            taxCode = row.GetCell(19) == null ? "" : row.GetCell(19).ToString();
                            tax = row.GetCell(20) == null ? "" : row.GetCell(20).ToString();
                            vatTax = row.GetCell(21) == null ? "" : row.GetCell(21).ToString();
                            banTax = (row.GetCell(22)?.StringCellValue ?? "否").Trim() == "是";
                        }
                        else
                        {
                            productId = row.GetCell(17)?.StringCellValue ?? "";
                            taxCode = row.GetCell(18) == null ? "" : row.GetCell(18).ToString();
                            tax = row.GetCell(19) == null ? "" : row.GetCell(19).ToString();
                            vatTax = row.GetCell(20) == null ? "" : row.GetCell(20).ToString();
                            banTax = (row.GetCell(21)?.StringCellValue ?? "否").Trim() == "是";
                        }
                        if (string.IsNullOrEmpty(tax) || string.IsNullOrEmpty(taxCode) || string.IsNullOrEmpty(productId)) { continue; }
                        var PID = long.Parse(productId);
                        var product = work.ProductRep.Get(x => x.ID == PID);
                        if (product == null) { continue; }
                        decimal.TryParse(tax, out decimal _tax);
                        decimal.TryParse(vatTax, out decimal _vatTax);
                        SaveProductTax(PID, product, taxCode, _tax, _vatTax, "", userName, UID, banTax);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        /// <summary>
        /// 保存商品税率
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="taxCode"></param>
        /// <param name="tax"></param>
        /// <param name="userName"></param>
        /// <param name="uid"></param>
        private void SaveProductTax(long productId, Product product, string taxCode, decimal tax, decimal vatTax, string taxProductCode, string userName, long uid, bool banTax = false)
        {

            var expand = productExpandRep.Get(x => x.ProductId == productId);
            if (expand == null)
            {
                productExpandRep.Insert(new ProductExpand
                {
                    ProductId = productId,
                    MallId = product.MallID,
                    ShopId = product.ShopID,
                    BanTax = banTax,
                    Tax = tax,
                    VATTax = vatTax,
                    TaxCategoryCode = taxCode,
                    TaxProductCode = taxProductCode,
                    CreateTime = DateTime.Now,
                    UpdateTime = DateTime.Now,
                    Creator = userName,
                    CreatorID = uid,
                    Updator = userName,
                    UpdatorID = uid,
                });
                return;
            }
            productExpandRep.UpdateOne(x => x.ProductId == productId,
               x => x.Set(t => t.Tax, tax).Set(t => t.TaxCategoryCode, taxCode).Set(t => t.BanTax, banTax).Set(t => t.TaxProductCode, taxProductCode)
               .Set(t => t.VATTax, vatTax).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, userName).Set(t => t.UpdatorID, uid));
        }

        /// <summary>
        /// 保存商品税率
        /// </summary>
        /// <param name="request"></param>
        /// <param name="userName"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result SaveProductTax(SaveProductTaxRequest request, string userName, long uid)
        {
            var result = new Result();
            if (request.Tax <= 0 || string.IsNullOrEmpty(request.TaxCategoryCode) || request.ProductId <= 0)
            {
                result.SetError("税率与商品分类编码必填");
                return result;
            }
            Product product = null;
            if (request.MallId == 0 && request.ShopId == 0)
            {
                request.ShopId = BusinessConfig.VirtulShopID;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.Get(x => x.ID == request.ProductId && x.ShopID == request.ShopId);
            }
            if (product == null)
            {
                result.SetError("参数错误");
                return result;
            }
            SaveProductTax(request.ProductId, product, request.TaxCategoryCode, request.Tax, request.VATTax, request.TaxProductCode, userName, uid, request.BanTax);
            return result;
        }


        /// <summary>
        /// 获取所有的会员卡等级配置（包括付费会员等级）
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Tuple<List<MemberCardConfigModel>, List<CardLevel>, string> GetCardLevelByMallID(long mallID)
        {

            var memberCardConfigs = new List<MemberCardConfigModel>();
            var memberProCardConfigs = new List<CardLevel>();
            if (mallID <= 0)
            {
                return new Tuple<List<MemberCardConfigModel>, List<CardLevel>, string>(memberCardConfigs, memberProCardConfigs, "");
            }
            #region 获取商场会员卡配置
            var getMemberCardConfigRequest = new Mc.ClientUser.Service.ContractModel.MemberCardConfigRequest()
            {
                MallID = mallID
            };

            var getMemberCardConfigResponse = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfig(getMemberCardConfigRequest);
            if (getMemberCardConfigResponse.Code == (int)CodeEnum.Success || getMemberCardConfigResponse.Data != null)
            {
                memberCardConfigs = getMemberCardConfigResponse.Data;
            }
            #endregion

            #region 获取付费会员卡配置
            var getConfigByMallIDRequest = new Mc.MemberPro.ContractModel.Service.V1.MemberPlus.GetConfigByMallIDRequest()
            {
                MallID = mallID
            };
            string name = "";
            try
            {
                var getConfigByMallIDResponse = Mc.MemberPro.Service.Client.APIClient.GetInstance.GetConfigByMallID(getConfigByMallIDRequest);

                if (getConfigByMallIDResponse.Code == (int)CodeEnum.Success || getConfigByMallIDResponse.Data != null)
                {
                    memberProCardConfigs = getConfigByMallIDResponse.Data?.CardLevelList ?? new List<CardLevel>();
                }
                name = getConfigByMallIDResponse.Data?.Name;
            }
            catch (Exception e)
            {
                memberProCardConfigs = new List<CardLevel>();
            }
            #endregion

            return new Tuple<List<MemberCardConfigModel>, List<CardLevel>, string>(memberCardConfigs, memberProCardConfigs, name);
        }


        /// <summary>
        /// 保存商品上下架日志
        /// </summary>
        /// <param name="work"></param>
        /// <param name="model"></param>
        /// <param name="request"></param>
        private List<ProductSkuHistory> SaveProductHistory(UnitOfWork work, Product model, OnSaleStatus udpOnSaleStatus, OnSaleStatus onSaleStatus, Status productStatus, CMSUserSModel currentUser)
        {
            var list = new List<ProductSkuHistory>();
            var skus = work.ProductSpec.GetList(x => x.ProductID == model.ID && x.Status != Status.Deleted).Select(x => new
            {
                x.PropertyValueNames,
                x.PropertyValueIds,
                x.Status,
            }).ToList();

            if (skus.Count == 0)
            {
                return list;
            }
            //删除算下架 ，仅记录已上架的上的内容
            if (productStatus == Status.Deleted)
            {
                foreach (var sku in skus)
                {
                    var entity = new ProductSkuHistory(model.MallID, model.ShopID, model.ID, model.Name, sku.PropertyValueIds, sku.PropertyValueNames, DataOperateType.Offline, currentUser.NickName, currentUser.ID);
                    entity.IsDelete = true;
                    list.Add(entity);
                }
                return list;
            }
            if (onSaleStatus == udpOnSaleStatus || udpOnSaleStatus == OnSaleStatus.ApplyOnSale
                || udpOnSaleStatus == OnSaleStatus.RejectOnSale)
            {
                return list;
            }
            DataOperateType dataOperateType = udpOnSaleStatus == OnSaleStatus.Offline ? DataOperateType.Offline : DataOperateType.Online;
            foreach (var sku in skus)
            {
                list.Add(new ProductSkuHistory(model.MallID, model.ShopID, model.ID, model.Name
                    , sku.PropertyValueIds, sku.PropertyValueNames
                    , dataOperateType, currentUser.NickName, currentUser.ID));
            }

            return list;

        }


        /// <summary>
        /// 获取商品、规格、规格库存、规格价格等信息
        /// </summary>
        public Result<ProductAndSpecDomain> GetProductAndSpecListBySkuIds(long mallID, List<string> PropertyValueIdsList)
        {
            var result = new Result<ProductAndSpecDomain>() { Data = new ProductAndSpecDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {

                    // 商品规格
                    var productSpecs = work.ProductSpec.GetList(x => PropertyValueIdsList.Contains(x.PropertyValueIds) && x.Status == Status.Normal);
                    result.Data.ProductSpecs = productSpecs.ToList();
                    // 取出所有商品id
                    var idlist = result.Data.ProductSpecs.Select(o => o.ID);
                    if (idlist.Count() == 0)
                    {
                        return result;
                    }
                    var productIDs = productSpecs.Select(x => x.ProductID).Distinct().ToList();
                    // 获取商品列表
                    var query = work.ProductRep.GetList(filterPredicate: o => productIDs.Contains(o.ID) && o.Status == Status.Normal, orderby: o => o.OrderByDescending(x => x.Rank), includeProperties: "", readPreference: EntityFramework.Repository.ReadPreference.Primary);
                    result.Data.Products = query.ToList();

                    // 获取商品总数
                    result.Data.ProductCount = result.Data.Products.Count;

                    // 商品规格计费
                    var productSpecExpenses = work.ProductSpecExpenses.GetList(x => (x.MallID == mallID || x.MallID == 0) && productIDs.Contains(x.ProductID) && x.Status == Status.Normal);
                    result.Data.ProductSpecExpenses = productSpecExpenses.ToList();

                    // 商户信息
                    var orderGroupByMalls = result.Data.Products.GroupBy(A => A.MallID).Select(A => new GetBatchShopsReqModel
                    {
                        MallID = A.Key,
                        shopIds = A.Where(s => s.ShopID != BusinessConfig.VirtulShopID).Select(s => s.ShopID).Distinct().ToList()
                    }).Distinct().ToList();
                    result.Data.Shops.AddRange(MallShopBusiness.GetInstance.GetShopByIDs(orderGroupByMalls).Data);

                    // 获取商品片
                    result.Data.PhotoUrls = GetPhotoByPIDList(productIDs, true, ShoppingMall.Enum.PhotoType.ProductPhoto);
                }
            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
            }
            return result;
        }

        //#region 星河商品变更
        //private static XinHeProdutcSyncTaskRepository xinHeProdutcSyncTaskRep => RepositoryContainer.Resolve<XinHeProdutcSyncTaskRepository>();


        //private int limit = 5;
        //private int maxExecuteCount = 2;

        //public Result<string> Job()
        //{
        //    List<XinHeProdutcSyncTask> tasks = new List<XinHeProdutcSyncTask>();
        //    try
        //    {
        //        tasks = xinHeProdutcSyncTaskRep.GetList(limit, maxExecuteCount);
        //        if (tasks.Count == 0)
        //        {
        //            return Result<string>.Success("暂无任务数据");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Result<string>.Error(CodeEnum.ParamError, ex.ToString());
        //    }
        //    using (UnitOfWork work = new UnitOfWork())
        //    {
        //        foreach (var task in tasks)
        //        {
        //            UpdateProductInfo(work, task);
        //        }
        //    }

        //    return Result<string>.Success($"执行成功，共执行{tasks.Count}条任务");

        //}
        ///// <summary>
        ///// 更新商品信息
        ///// </summary>
        ///// <param name="work"></param>
        ///// <param name="task"></param>
        //private void UpdateProductInfo(UnitOfWork work, XinHeProdutcSyncTask task)
        //{
        //    var productSpec = work.ProductSpec.Get(x => x.MallID == task.MallID && x.Code == task.SkuCode && x.Status == Status.Normal);
        //    if (productSpec == null)
        //    {
        //        xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "未查询到指定SKU");
        //        return;
        //    }
        //    var product = work.ProductRep.Get(x => x.ID == productSpec.ProductID && x.Status == Status.Normal);
        //    if (product == null)
        //    {
        //        xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "商品信息有误，无需同步");
        //        return;
        //    }
        //    var productExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID && x.Status == Status.Normal);
        //    if (productExpenses == null)
        //    {
        //        xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, task.ExecuteTime, "价格信息有误，无需同步");
        //        return;
        //    }
        //    product.Name = task.ProductName;
        //    product.UpdateTime = DateTime.Now;
        //    product.Updator = "信息变更通知";
        //    product.UpdatorID = 0;
        //    productExpenses.CostPrice = task.SkuCostPrice;
        //    productExpenses.SumPrice = task.SkuSumPrice;
        //    productExpenses.Price = task.SkuSumPrice;
        //    productExpenses.Points = 0;
        //    productExpenses.UpdateTime = DateTime.Now;
        //    productExpenses.Updator = "信息变更通知";
        //    productExpenses.UpdatorID = 0;
        //    productSpec.StoreCount = task.SkuStoreCount;
        //    productSpec.UpdateTime = DateTime.Now;
        //    productSpec.Updator = "信息变更通知";
        //    productSpec.UpdatorID = 0;
        //    var stocklist = work.ProductSpec.GetList(x => x.MallID == task.MallID && x.ID != productSpec.ID && x.ProductID == product.ID && x.Status == Status.Normal).Select(x => x.StoreCount).ToList();
        //    product.StoreCount = task.SkuStoreCount + stocklist.Sum();
        //    try
        //    {
        //        work.ProductSpec.Update(productSpec);
        //        work.ProductRep.Update(product);
        //        work.ProductSpecExpenses.Update(productExpenses);
        //        work.Save();
        //        xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "更新成功");
        //    }
        //    catch (Exception ex)
        //    {
        //        xinHeProdutcSyncTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, task.ExecuteTime, "同步失败:" + ex.Message);
        //        return;
        //    }
        //}



        //public void testTask(long id)
        //{

        //    xinHeProdutcSyncTaskRep.UpdateTask(id, Enum.Custom.ExecuteStatusEnum.WaitExecute, DateTime.Now, "同步测试", -1);
        //}
        //#endregion


    }
}