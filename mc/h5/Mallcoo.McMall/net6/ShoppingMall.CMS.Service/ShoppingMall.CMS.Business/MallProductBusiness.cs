using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
//using CMS.Auth.ServiceModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Pgae;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Api.Response;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ShoppingMall.Entity.Other;
using ShoppingMall.Web.Util;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using MongoDB.Driver;
using ShoppingMall.General;
using Org.BouncyCastle.Asn1.Ocsp;

namespace ShoppingMall.CMS.Business
{
    public class MallProductBusiness
    {
        #region GetInstance

        private static Lazy<MallProductBusiness> _instance = new Lazy<MallProductBusiness>(() => new MallProductBusiness());
        public static MallProductBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        private MallProductBusiness()
        { }
        #endregion

        #region 仓储初始化

        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }

        ProductCategoryMapRepository proCateMapRep
        {
            get { return RepositoryContainer.Resolve<ProductCategoryMapRepository>(); }
        }

        ProductTypeRepository productTypeRepositoryRep
        {
            get { return RepositoryContainer.Resolve<ProductTypeRepository>(); }
        }

        CustomerCategoryRepository customerCategoryRep
        {
            get { return RepositoryContainer.Resolve<CustomerCategoryRepository>(); }
        }

        BrandRepository brandRep
        {
            get { return RepositoryContainer.Resolve<BrandRepository>(); }
        }

        ProductTypePropertyBasicRepository productTypePropertyBasicRep
        {
            get { return RepositoryContainer.Resolve<ProductTypePropertyBasicRepository>(); }
        }

        /// <summary>
        /// 商场配置仓储
        /// </summary>
        MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<MallConfigRepository>();


        /// <summary>
        /// 操作日志
        /// </summary>
        private OperationLogRepo operationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();

        /// <summary>
        /// 商户展示配置 
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 公共商品库同步配置
        /// </summary>
        ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<ShoppingMall.General.GeneralRepository.ProductSyncConfigRepository>();


        /// <summary>
        /// 商品拓展表
        /// </summary>
        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private static ProductSkuHistoryRepository productSkuHistoryRep => RepositoryContainer.Resolve<ProductSkuHistoryRepository>();

        private PlatformBrokerageConfigRepository platformBrokerageConfigRep => RepositoryContainer.Resolve<PlatformBrokerageConfigRepository>();

        #endregion

        #region 操作

        /// <summary>
        ///  申请上架通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ApproveOnSale(long id, long mallId, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                List<ProductSkuHistory> productHistoryList = new List<ProductSkuHistory>();
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(x => x.ID == id && x.MallID == mallId, EntityFramework.Repository.ReadPreference.Primary);
                    if (product == null)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "参数错误未查询到指定商品";
                        return result;
                    }
                    product.OnSaleStatus = OnSaleStatus.OnSale;
                    product.OnSaleTime = DateTime.Now;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = user.Name;
                    product.UpdatorID = user.ID;
                    work.ProductRep.Update(product);
                    work.Save();
                    productHistoryList = SaveProductHistory(work, product, OnSaleStatus.OnSale, OnSaleStatus.Offline, product.Status, user);
                }
                productSkuHistoryRep.SaveHistoryList(productHistoryList);
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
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


        private List<ProductSkuHistory> SaveProductHistory(List<ProductSpec> skus, Product model, OnSaleStatus udpOnSaleStatus, OnSaleStatus onSaleStatus, Status productStatus, CMSUserSModel currentUser)
        {
            var list = new List<ProductSkuHistory>();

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
        /// 申请上架驳回
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result RejctOnSale(long id, long mallId, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(x => x.ID == id && x.MallID == mallId);
                    if (product == null)
                    {
                        result.SetError("参数错误，未查询到指定商品");
                        return result;
                    }
                    product.OnSaleStatus = OnSaleStatus.RejectOnSale;
                    product.RejctOnSaleTime = DateTime.Now;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = user.Name;
                    product.UpdatorID = user.ID;
                    work.ProductRep.Update(product);
                    work.Save();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 新商品驳回接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result RejctOnSale(RejctOnSaleRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (string.IsNullOrWhiteSpace(request.RejectReson))
            {
                result.SetError("请填写驳回原因");
                return result;
            }
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(request.ProductID);
                    if (product == null)
                    {
                        result.SetError("参数错误，未查询到指定商品");
                        return result;
                    }
                    product.OnSaleStatus = OnSaleStatus.RejectOnSale;
                    product.RejctOnSaleTime = DateTime.Now;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = user.Name;
                    product.UpdatorID = user.ID;
                    work.ProductRep.Update(product);
                    work.Save();
                    SaveRejectReson(request.RejectReson, product, user);
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        private void SaveRejectReson(string rejectReson, Product product, CMSUserSModel user)
        {
            if (string.IsNullOrWhiteSpace(rejectReson)) { return; }
            var productExpand = productExpandRep.Get(x => x.ProductId == product.ID);
            if (productExpand != null)
            {
                productExpandRep.UpdateOne(x => x.ID == productExpand.ID, x => x.Set(t => t.RejectReson, rejectReson)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            }
            else
            {
                productExpand = new ProductExpand();
                productExpand.CreateTime = DateTime.Now;
                productExpand.Creator = user.Name;
                productExpand.CreatorID = user.ID;
                productExpand.UpdateTime = DateTime.Now;
                productExpand.Updator = user.Name;
                productExpand.UpdatorID = user.ID;
                productExpand.ProductId = product.ID;
                productExpand.MallId = product.MallID;
                productExpand.ShopId = product.ShopID;
                productExpand.RejectReson = rejectReson;
                productExpandRep.Insert(productExpand);
            }
        }

        /// <summary>
        ///  申请上架通过
        /// </summary>
        /// <param name="id"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result ChangeMallRank(ChangeMallRankRequest request, CMSUserSModel user)
        {
            var result = new Result();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var product = work.ProductRep.Get(request.ID);

                    if (product.ProductSource == ProductSource.PublicProduct)
                    {
                        result.Code = CodeEnum.Error;
                        result.Message = "公共商品库不支持修改排序";
                        return result;
                    }

                    product.RankByMall = request.RankByMall;
                    product.UpdateTime = DateTime.Now;
                    product.Updator = user.Name;
                    product.UpdatorID = user.ID;
                    work.Save();

                    //加入操作日志，记录修改动态
                    operationLogRepo.AddLog(request.MallID, user.ID, user.Name, "ChangeMallRank", 2, product, string.Format("RankByMall:{0}", request.RankByMall));
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #endregion

        #region 查询

        /// <summary>
        /// 查询商品列表数量
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<int> SearchCount(ProductSearch search)
        {
            Result<int> result = new Result<int>();
            var shops = MallProductBusiness.GetInstance.GetShops(search.MallID, true, search.Floor).Data;
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = GetSearchQuery(work, search, shops);
                result.Data = query.Select(x => x.ID).Count();
            }
            return result;
        }

        /// <summary>
        /// 查询商品列表
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<ProductDomain> Search(ProductSearch search, CMSUserSModel currentCMSUser)
        {
            var result = new Result<ProductDomain>() { Data = new ProductDomain() };

            //var authRes = MallConfigBusiness.GetInstance.GetAccountAuthShopIdList(currentCMSUser, search.MallID, Enum.Config.BusinessModule.ProductModule);

            ////无权限
            //if (authRes.Code != CodeEnum.Success)
            //{
            //    return result;
            //}
            ////无授权
            //if (authRes.Data != null && authRes.Data.Count == 0)
            //{
            //    return result;
            //}

            try
            {

                var shops = MallProductBusiness.GetInstance.GetShops(search.MallID, true, search.Floor, includeGroup: false).Data;
                //if (authRes.Data != null)
                //{
                //    shops = shops.Where(x => authRes.Data.Contains(x.ID)).ToList();
                //}
                using (UnitOfWork work = new UnitOfWork())
                {
                    var query = GetSearchQuery(work, search, shops);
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

                    #region 公共商品库渠道与商品对应表
                    var channelIDs = entitys.Select(A => A.ChannelID).Distinct().ToList();
                    #endregion
                    if (search.DeliveryChannelType > 0)
                    {
                        result.Data.ProductDeliveryChannels = work.ProductDeliveryChannels.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal && x.ChannelType == search.DeliveryChannelType && !x.IsDeleted).ToList();
                    }
                }
                if (result.Data.Products.Count > 0)
                {
                    var ids = result.Data.Products.Select(r => r.ID).ToList();

                    //Mall.Entity.Shop shop = new Mall.Entity.Shop();
                    //if (result.Data.Products.Exists(x => x.GroupID > 0 && x.MallID != search.MallID))
                    //{
                    //    shop = shops.FirstOrDefault(x => x.ID > BusinessConfig.VirtulShopID) ?? new Mall.Entity.Shop();
                    //}
                    //foreach (var item in result.Data.Products)
                    //{
                    //    if (item.GroupID > 0 && item.MallID != search.MallID)
                    //    {
                    //        item.MallID = search.MallID;
                    //        item.ShopID = shop.ID;
                    //    }
                    //}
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
        /// 获取商场绑定同步集团渠道
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        private List<long> GetGroupChannelID(ProductSearch search, MallConfig mallconfig)
        {
            List<long> channelIdList = new List<long>();
            if (!mallconfig.IsUseGroup || search.MallID == 0)
            {
                return channelIdList;
            }
            if (!search.IsMall || search.IsPCL || search.GroupID > 0 || search.DeliveryChannelType != 0 || (search.OnlyLiveBroadcast.HasValue && search.OnlyLiveBroadcast.Value))
            {
                return channelIdList;
            }
            var platformBrokerageConfigList = platformBrokerageConfigRep.GetListByMallID(mallconfig.GroupID, search.MallID);
            channelIdList = platformBrokerageConfigList.Select(x => x.ProductChannelID).ToList();
            if (channelIdList.Count == 0)
            {
                return channelIdList;

            }
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductChannelRep.GetList(x => channelIdList.Contains(x.ID) && x.Status == Status.Normal).Select(x => x.ID).ToList();
            }
        }

        #region 商品列表查询条件拼接

        //private readonly List<ProductSource3TP> syncTypeList = new List<ProductSource3TP>() { ProductSource3TP.XKCUN, ProductSource3TP.JDVOP };
        /// <summary>
        /// 商品列表查询条件拼接
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns></returns>
        public Expression<Func<Product, bool>> GetSearchWhere(ProductSearch search, List<Mall.Entity.Shop> shops = null, List<long> channelIdList = null, long groupID = 0)
        {
            var predicate = PredicateBuilder.True<Product>();


            //判断商场是否包含集团商品
            bool mallIncludeGroup = false;

            if (search.IsMall && !search.IsIncludeOffline)
            {
                predicate = predicate.And(r => r.OnSaleStatus != OnSaleStatus.Offline && r.OnSaleStatus != OnSaleStatus.RejectOnSale);

            }
            if (search.MallID > 0)
            {
                if (!search.ExcludePublic && mallConfigRep.IsUsePCLByMallID(search.MallID))
                {
                    //指定商场拥有指定渠道的商品
                    List<ProductSource3TP> ps3tpList = productSyncConfigRep.Get3TPsByMallID(search.MallID);
                    if (search.IsMall) //如果是商场查询 过滤掉公共商品库 已下架商品
                    {

                        predicate = predicate.And(r => r.MallID == search.MallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && ps3tpList.Contains(r.ProductSource3TP) && r.OnSaleStatus != OnSaleStatus.Offline));
                    }
                    else
                    {
                        predicate = predicate.And(r => r.MallID == search.MallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct && ps3tpList.Contains(r.ProductSource3TP)));
                    }

                }
                else
                {

                    predicate = predicate.And(r => r.MallID == search.MallID);
                }
            }
            else
            {
                predicate = predicate.And(r => r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct);
            }

            #region 公共商品库商品过
            if (search.ChannelID > 0)   //表示选择了公共商品层的某一个渠道
            {
                predicate = predicate.And(r => r.ChannelID == search.ChannelID);
                //if (mallIncludeGroup)
                //{
                //    predicate = predicate.And(r => r.ChannelID == search.ChannelID);
                //}
                //else
                //{
                //    predicate = predicate.And(r => r.ChannelID == search.ChannelID && (r.ProductSource == ProductSource.PublicProduct || r.ProductSource == ProductSource.GroupPublicProduct));
                //}
            }
            else if (search.ChannelID == -1)//表示选择了 自建
            {
                predicate = predicate.And(r => r.ProductSource == ProductSource.SelfCreated);
            }
            #endregion
            if (search.ShopID > 0)
            {
                predicate = predicate.And(r => r.ShopID == search.ShopID);
            }
            //商场层 商品列表过滤 禁用商户商品
            if (search.IsMall && search.MallID > 0)
            {
                shops = shops ?? new List<Mall.Entity.Shop>();
                var shopIds = shops.Select(x => x.ID).ToList();

                predicate = predicate.And(r => shopIds.Contains(r.ShopID));
            }
            #region 商品上架状态
            if (search.OnSaleStatus > 0)
            {
                //“待上架”逻辑特殊处理(待上架部分含未通过审核商品、已下架商品)
                if (search.OnSaleStatus == 97)
                {
                    predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.RejectOnSale || r.OnSaleStatus == OnSaleStatus.Offline);
                }
                //“新建商品”逻辑特殊处理（新建商品为  审核状态  提交商品内容但为提交审核的商品状态，列表无下架时间）
                else if (search.OnSaleStatus == 98)
                {
                    predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.Offline && r.OnSaleTime == null);
                }
                else //普通上架状态处理
                {
                    ///商场层 搜索下架商品不包含公共商品
                    if (search.IsMall && (OnSaleStatus)search.OnSaleStatus == OnSaleStatus.Offline)
                    {
                        predicate = predicate.And(r => r.OnSaleStatus == (OnSaleStatus)search.OnSaleStatus && r.ProductSource != ProductSource.PublicProduct);
                    }
                    else
                    {
                        predicate = predicate.And(r => r.OnSaleStatus == (OnSaleStatus)search.OnSaleStatus);
                    }
                }
            }
            #endregion

            if (search.NeedBooking.HasValue)
            {
                predicate = predicate.And(r => r.IsNeedBooking == search.NeedBooking.Value);
            }
            if (search.Status.HasValue)
            {
                var status = (Status)search.Status.Value;
                predicate = predicate.And(r => r.Status == status);
            }
            else
            {
                predicate = predicate.And(r => r.Status == Status.Normal);
            }
            if (!string.IsNullOrEmpty(search.Name))
            {
                predicate = predicate.And(r => r.Name.Contains(search.Name));
            }
            if (!string.IsNullOrEmpty(search.Code))
            {
                predicate = predicate.And(r => r.Code.Contains(search.Code));
            }
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                predicate = predicate.And(r => r.Code.Contains(search.Keyword) || r.Name.Contains(search.Keyword));
            }

            #region 商品分类ID
            if (search.CategoryID > 0)
            {
                List<ProductCategoryMap> proCateMapList = proCateMapRep.GetList(x => x.MallID == search.MallID && x.CustomerCategoryIDList.Contains(search.CategoryID)).ToList();
                IEnumerable<long> productIDs = proCateMapList.Select(x => x.ProductID);
                predicate = predicate.And(r => productIDs.Contains(r.ID));
            }
            #endregion

            if (search.ShopIDList != null && search.ShopIDList.Count > 0)
            {
                predicate = predicate.And(r => search.ShopIDList.Contains(r.ShopID));
            }

            return predicate;
        }

        /// <summary>
        /// 获取商品查询query
        /// </summary>
        /// <param name="work"></param>
        /// <param name="search"></param>
        /// <param name="shops"></param>
        /// <returns></returns>
        public IQueryable<Product> GetSearchQuery(UnitOfWork work, ProductSearch search, List<Mall.Entity.Shop> shops = null)
        {
            MallConfig mallconfig = MallConfigBusiness.GetInstance.Get(search.MallID)?.Data ?? new MallConfig();
            List<long> channelIdList = GetGroupChannelID(search, mallconfig);
            IQueryable<ProductSpec> skuQuery = null;
            if (!string.IsNullOrWhiteSpace(search.SkuCode))
            {
                search.SkuCode = search.SkuCode.Trim();
                skuQuery = work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(x => x.Code == search.SkuCode && x.MallID == search.MallID);
                if (search.ShopID > 0)
                {
                    skuQuery = skuQuery.Where(x => x.ShopID == search.ShopID);
                }
            }
            var predicate = GetSearchWhere(search, shops, channelIdList, mallconfig.GroupID);
            var query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
            if (skuQuery != null)
            {
                query = from a in query
                        join b in skuQuery
                        on a.ID equals b.ProductID
                        select a;
            }
            //if (search.DeliveryChannelType == 0)
            //{
            //    query = from a in query
            //            join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(x => x.Status != Status.Deleted && !x.IsDeleted)
            //            on a.ID equals b.ProductID into c
            //            from d in c.DefaultIfEmpty()
            //            where d == null
            //            select a;
            //}
            //else
            //{
            //    query = from a in query
            //            join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(x => x.Status != Status.Deleted && !x.IsDeleted)
            //            on a.ID equals b.ProductID
            //            where b.ChannelType == search.DeliveryChannelType && (!search.ChannelSaleStatus.HasValue || b.SaleStatus == search.ChannelSaleStatus.Value)
            //            && (!search.OnlyLiveBroadcast.HasValue || (b.OnlyLiveBroadcast == search.OnlyLiveBroadcast.Value))
            //            select a;
            //}

            //字段排序
            if (string.IsNullOrEmpty(search.sf) == false && string.IsNullOrEmpty(search.sd) == false)
            {
                if (search.sd == "asc")
                {
                    query = query.OrderBy<Product>(search.sf, "asc").OrderBy<Product>("CreateTime", "desc");
                }
                else
                {
                    query = query.OrderBy<Product>(search.sf, "desc").OrderBy<Product>("CreateTime", "desc");
                }
            }
            else
            {
                query = query.OrderBy<Product>("OnSaleStatus", "desc").OrderBy<Product>("CreateTime", "desc");

            }

            return query;
        }
        #endregion

        /// <summary>
        /// 查询商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="excludeDel">是否排除删除冻结商户</param>
        /// <returns></returns>
        public Result<List<Mall.Entity.Shop>> GetShops(long mallID, bool excludeDel = false, string floor = "", bool includeGroup = false)
        {
            var result = new Result<List<Mall.Entity.Shop>>() { Data = new List<Mall.Entity.Shop>() };
            if (mallID == 0) { return result; }

            try
            {
                List<long> shopIDs = null;
                List<ShopShowConfig> shopConfigs = null;
                if (excludeDel)
                {
                    shopConfigs = shopShowConfigRep.GetList(x => x.MallID == mallID && x.IsShowOnShopList);
                }
                else
                {
                    shopConfigs = shopShowConfigRep.GetList(x => x.MallID == mallID);
                }
                if (!string.IsNullOrWhiteSpace(floor))
                {
                    shopConfigs = shopConfigs.Where(x => x.Floors?.Contains(floor) ?? false).ToList();
                }
                shopIDs = shopConfigs.Select(x => x.ShopID).Distinct().ToList();
                if (shopIDs == null || shopIDs.Count == 0) { shopIDs = new List<long>(); }
                if (string.IsNullOrWhiteSpace(floor))
                {
                    var list = MallShopBusiness.GetInstance.GetShopByIDs(mallID, shopIDs, excludeDel, includeGroup).Data;
                    result.Data = list.OrderBy(r => r.PinYin).ToList();
                }
                else
                {
                    var list = MallShopBusiness.GetInstance.GetShopByIDsV2(mallID, shopIDs, excludeDel).Data;
                    result.Data = list.OrderBy(r => r.PinYin).ToList();
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        #endregion


        #region  接口

        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Page<MallProductResponse> GetMallProductList(MallProductRequest request)
        {
            var result = new Page<MallProductResponse>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var predicate = GetSearchWhere(request);
                var query = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.OnSaleStatus).ThenByDescending(r => r.CreateTime);

                var skip = (request.PageIndex - 1) * request.PageSize;
                var products = query.Skip(skip).Take(request.PageSize).ToList();
                result.Count = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Count();
                if (result.Count == 0)
                {
                    return result;
                }
                #region  shop
                var shopIds = products.Select(o => o.ShopID).ToList();
                var shops = MallShopBusiness.GetInstance.GetShopByIDs(request.MallID, shopIds).Data;
                #endregion

                #region productSpecs
                var productIds = products.Select(r => r.ID).Distinct().ToList();
                var predicate1 = PredicateBuilder.True<ProductSpec>();
                predicate1 = predicate1.And(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal && r.IsSale);
                var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1).ToList(); ;
                #endregion

                #region sku
                var productSpecsIds = productSpecs.Select(o => o.ID);
                var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                pse_Predicate = pse_Predicate.And(x => x.MallID == request.MallID && productIds.Contains(x.ProductID) && productSpecsIds.Contains(x.ProductSpecID) && x.Status == Status.Normal);
                var productSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate).ToList();
                #endregion

                #region 获取channel
                var channelIDs = products.Where(o => o.ChannelID != 0).Select(A => A.ChannelID).Distinct();
                var channelPredicate = PredicateBuilder.True<ProductChannel>();
                channelPredicate = channelPredicate.And(x => channelIDs.Contains(x.ID) && x.Status == Status.Normal);
                var channels = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(channelPredicate).ToList();
                #endregion
                result.Data = (from a in products
                               join s in shops on a.ShopID equals s.ID
                               join b in productSpecs on a.ID equals b.ProductID
                               join c in productSpecExpenses on b.ID equals c.ProductSpecID
                               join d in channels on a.ChannelID equals d.ID into temp
                               from t in temp.DefaultIfEmpty()
                               group new { a, s, b, c, t } by a.ID into gp
                               select new MallProductResponse
                               {
                                   ProductID = gp.Key,
                                   StatusName = gp.Select(x => x.a.OnSaleStatus.GetDescription()).FirstOrDefault(),
                                   ProductCode = gp.Select(x => x.a.Code).FirstOrDefault(),
                                   ProductName = gp.Select(x => x.a.Name).FirstOrDefault(),
                                   ShopID = gp.Select(x => x.a.ShopID).FirstOrDefault(),
                                   ChannelName = gp.Select(x => x.t == null ? (x.a.ProductSource == ProductSource.SelfCreated ? "自建" : "") : x.t.Name).FirstOrDefault(),
                                   ShopName = gp.Select(x => x.s.Name).FirstOrDefault(),
                                   productSkus = gp.Select(x => new ProductSku
                                   {
                                       Points = x.c.Points,
                                       Price = x.c.Price,
                                       PropertyValueIds = x.b.PropertyValueIds,
                                       PropertyValueNames = x.b.PropertyValueNames,
                                       StoreCount = x.b.StoreCount
                                   }).OrderBy(o => o.PropertyValueIds).ToList()
                               }).ToList();
                return result;
            }
        }

        /// <summary>
        /// 接口 商品列表查询条件拼接
        /// </summary>
        /// <param name="search">查询条件</param>
        /// <returns></returns>
        private Expression<Func<Product, bool>> GetSearchWhere(MallProductRequest search)
        {
            var predicate = PredicateBuilder.True<Product>();

            #region 公共商品库商品过
            if (search.ProductChannelId > 0)   //表示选择了公共商品层的某一个渠道
            {
                predicate = predicate.And(r => r.ChannelID == search.ProductChannelId && r.ProductSource == ProductSource.PublicProduct);
            }
            else if (search.ProductChannelId == -1)//表示选择了 自建
            {
                predicate = predicate.And(r => r.ProductSource == ProductSource.SelfCreated);
            }
            #endregion

            if (mallConfigRep.IsUsePCLByMallID(search.MallID))
            {
                predicate = predicate.And(r => r.MallID == search.MallID || (r.MallID == 0 && r.ProductSource == ProductSource.PublicProduct));
            }
            else
            {
                predicate = predicate.And(r => r.MallID == search.MallID);
            }

            if (search.ShopID > 0)
            {
                predicate = predicate.And(r => r.ShopID == search.ShopID);
            }

            if (!string.IsNullOrEmpty(search.Keyword))
            {
                predicate = predicate.And(r => r.Name.Contains(search.Keyword) || r.Code.Contains(search.Keyword));
            }

            predicate = predicate.And(r => r.OnSaleStatus == OnSaleStatus.OnSale);
            return predicate;
        }

        /// <summary>
        /// 根据商品地获取商品信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public List<ProductListByMallIdResponse> GetProductListByIds(ProductByIdsRequest request)
        {
            var result = new List<ProductListByMallIdResponse>();
            if (request.ProductIDs.Count <= 0)
            {
                throw new Exception("缺少必要商品id集合参数");
            }
            if (request.ProductIDs.Count > 20)
            {
                throw new Exception("最多只支持20条数据");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var predicate = PredicateBuilder.True<Product>();
                predicate = predicate.And(x => request.ProductIDs.Contains(x.ID) && x.Status == Status.Normal);
                var products = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.OnSaleStatus).ThenByDescending(r => r.CreateTime).ToList();
                if (products.Count() == 0)
                {
                    return result;
                }
                #region  shop
                var shopIds = products.Select(o => o.ShopID).ToList();
                var shops = MallShopBusiness.GetInstance.GetShopByIDs(request.MallID, shopIds).Data;
                #endregion
                #region productSpecs
                var productIds = products.Select(r => r.ID).Distinct().ToList();
                var predicate1 = PredicateBuilder.True<ProductSpec>();
                predicate1 = predicate1.And(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal && r.IsSale);
                var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1);
                #endregion
                #region 获取图片
                var photos = this.photoRep.GetList(r => productIds.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto);
                #endregion
                #region sku
                var productSpecsIds = productSpecs.Select(o => o.ID);
                var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                pse_Predicate = pse_Predicate.And(x => x.MallID == request.MallID && productIds.Contains(x.ProductID) && productSpecsIds.Contains(x.ProductSpecID) && x.Status == Status.Normal);
                var productSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate);
                #endregion
                #region 获取channel
                var channelIDs = products.Where(o => o.ChannelID != 0).Select(A => A.ChannelID).Distinct();
                var channelPredicate = PredicateBuilder.True<ProductChannel>();
                channelPredicate = channelPredicate.And(x => channelIDs.Contains(x.ID) && x.Status == Status.Normal);
                var channels = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(channelPredicate);
                #endregion
                result = (from a in products.AsEnumerable()
                          join s in shops on a.ShopID equals s.ID
                          join b in productSpecs on a.ID equals b.ProductID
                          join c in productSpecExpenses on b.ID equals c.ProductSpecID
                          join e in photos on a.ID equals e.RID
                          join d in channels on a.ChannelID equals d.ID into temp
                          from t in temp.DefaultIfEmpty()
                          group new { a, s, b, c, e, t } by a.ID into gp
                          select new ProductListByMallIdResponse
                          {
                              ProductID = gp.Key,
                              StatusName = gp.Select(x => x.a.OnSaleStatus.GetDescription()).FirstOrDefault(),
                              ProductCode = gp.Select(x => x.a.Code).FirstOrDefault(),
                              ProductName = gp.Select(x => x.a.Name).FirstOrDefault(),
                              ShopID = gp.Select(x => x.a.ShopID).FirstOrDefault(),
                              ChannelName = gp.Select(x => x.t == null ? (x.a.ProductSource == ProductSource.SelfCreated ? "自建" : "") : x.t.Name).FirstOrDefault(),
                              ShopName = gp.Select(x => x.s.Name).FirstOrDefault(),
                              StoreCount = gp.Select(x => x.a.StoreCount).FirstOrDefault(),
                              Photo = gp.OrderByDescending(o => o.e.IsDefault).Select(o => o.e.Url).FirstOrDefault(),
                              MarkPrice = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.MarketPrice).FirstOrDefault(),
                              Price = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Price).FirstOrDefault(),
                              Points = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Points).FirstOrDefault()
                          }).ToList();
            }
            return result;

        }

        /// <summary>
        ///商品组件获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Page<ProductListByMallIdResponse> GetMallProductListByMallID(MallProductRequest request)
        {
            var result = new Page<ProductListByMallIdResponse>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var predicate = GetSearchWhere(request);
                var query = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).OrderByDescending(r => r.OnSaleStatus).ThenByDescending(r => r.CreateTime);

                var skip = (request.PageIndex - 1) * request.PageSize;
                var products = query.Skip(skip).Take(request.PageSize).ToList();
                result.Count = work.Set<Product>().AsNoTracking().AsExpandable().Where(predicate).Count();
                if (result.Count == 0)
                {
                    return result;
                }
                #region  shop
                var shopIds = products.Select(o => o.ShopID).ToList();
                var shops = MallShopBusiness.GetInstance.GetShopByIDs(request.MallID, shopIds).Data;
                #endregion

                #region productSpecs
                var productIds = products.Select(r => r.ID).Distinct().ToList();
                var predicate1 = PredicateBuilder.True<ProductSpec>();
                predicate1 = predicate1.And(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal && r.IsSale);
                var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1);
                #endregion
                #region 获取图片
                var photos = this.photoRep.GetList(r => productIds.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto);
                #endregion
                #region sku
                var productSpecsIds = productSpecs.Select(o => o.ID);
                var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                pse_Predicate = pse_Predicate.And(x => x.MallID == request.MallID && productIds.Contains(x.ProductID) && productSpecsIds.Contains(x.ProductSpecID) && x.Status == Status.Normal);
                var productSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate);
                #endregion

                #region 获取channel
                var channelIDs = products.Where(o => o.ChannelID != 0).Select(A => A.ChannelID).Distinct();
                var channelPredicate = PredicateBuilder.True<ProductChannel>();
                channelPredicate = channelPredicate.And(x => channelIDs.Contains(x.ID) && x.Status == Status.Normal);
                var channels = work.Set<ProductChannel>().AsNoTracking().AsExpandable().Where(channelPredicate);
                #endregion
                result.Data = (from a in products
                               join s in shops on a.ShopID equals s.ID
                               join b in productSpecs on a.ID equals b.ProductID
                               join c in productSpecExpenses on b.ID equals c.ProductSpecID
                               join e in photos on a.ID equals e.RID
                               join d in channels on a.ChannelID equals d.ID into temp
                               from t in temp.DefaultIfEmpty()
                               group new { a, s, b, c, e, t } by a.ID into gp
                               select new ProductListByMallIdResponse
                               {
                                   ProductID = gp.Key,
                                   StatusName = gp.Select(x => x.a.OnSaleStatus.GetDescription()).FirstOrDefault(),
                                   ProductCode = gp.Select(x => x.a.Code).FirstOrDefault(),
                                   ProductName = gp.Select(x => x.a.Name).FirstOrDefault(),
                                   ShopID = gp.Select(x => x.a.ShopID).FirstOrDefault(),
                                   ChannelName = gp.Select(x => x.t == null ? (x.a.ProductSource == ProductSource.SelfCreated ? "自建" : "") : x.t.Name).FirstOrDefault(),
                                   ShopName = gp.Select(x => x.s.Name).FirstOrDefault(),
                                   StoreCount = gp.Select(x => x.a.StoreCount).FirstOrDefault(),
                                   Photo = gp.OrderByDescending(o => o.e.IsDefault).Select(o => o.e.Url).FirstOrDefault(),
                                   MarkPrice = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.MarketPrice).FirstOrDefault(),
                                   Price = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Price).FirstOrDefault(),
                                   Points = gp.OrderByDescending(o => o.b.IsDefault).Select(o => o.c.Points).FirstOrDefault(),
                               }).ToList();
                return result;
            }
        }
        #endregion


        #region 商品在商场的 批量审核/批量驳回

        /// <summary>
        /// 商品在商场的 批量审核/批量驳回 操作
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result ProductExamineBatch(ProductExamineBacthRequest request, CMSUserSModel user)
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

            List<ProductSkuHistory> productHistoryList = new List<ProductSkuHistory>();
            try
            {
                OnSaleStatus onSaleStatus = OnSaleStatus.OnSale;
                if (!request.IsPass)
                {
                    onSaleStatus = OnSaleStatus.RejectOnSale;
                }
                using (UnitOfWork work = new UnitOfWork())
                {
                    var products = work.ProductRep.GetList(o => request.ProductIDs.Contains(o.ID) && o.OnSaleStatus == OnSaleStatus.ApplyOnSale && o.ProductSource != ProductSource.PublicProduct);//过滤公共库商品 过滤不是待审核状态得商品
                    var skuList = work.ProductSpec.GetList(x => request.ProductIDs.Contains(x.ProductID) && x.Status != Status.Deleted).ToList();
                    foreach (var product in products)
                    {
                        product.OnSaleStatus = onSaleStatus;
                        product.UpdateTime = DateTime.Now;
                        product.Updator = user.Name;
                        product.UpdatorID = user.ID;
                        if (request.IsPass)
                        {
                            //审核通过添加上架时间
                            product.OnSaleTime = DateTime.Now;
                        }
                        else
                        {
                            //审核驳货 添加驳回时间
                            product.RejctOnSaleTime = DateTime.Now;
                        }
                        work.ProductRep.Update(product);
                        request.ProductIDs.Add(product.ID);
                        if (onSaleStatus == OnSaleStatus.OnSale)
                        {
                            var skus = skuList.Where(x => x.ProductID == product.ID && x.Status != Status.Deleted).ToList();
                            //保存上下架以及删除历史
                            productHistoryList.AddRange(SaveProductHistory(skus, product, onSaleStatus, OnSaleStatus.Offline, product.Status, user));
                        }
                        SaveRejectReson(request.RejectReson, product, user);
                    }
                    request.ProductIDs = products.Select(o => o.ID).ToList();//获取到实际更新过的数据

                    work.Save();

                }
                productSkuHistoryRep.SaveHistoryList(productHistoryList);
                //加入操作日志
                operationLogRepo.AddLog(request.MallID, user.ID, user.Name, "ProductExamineBatch", 2, null, request);
                result.Code = CodeEnum.Success;
                result.Message = "操作成功！";
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
        #endregion


        /// <summary>
        /// 获取商品列表 SPU
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<Page<ProductModel>> SearchSpu(ProductSearch search)
        {
            var result = new Result<Page<ProductModel>>();
            var data = new Page<ProductModel>();
            var shops = GetShops(search.MallID, true).Data;
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = GetSearchQuery(work, search, shops);

                data.Data = query.Skip((search.PageIndex - 1) * search.PageSize).Take(search.PageSize).Select(x => new ProductModel
                {
                    Code = x.Code,
                    Id = x.ID,
                    Name = x.Name,
                    Price = x.Price,
                    ShopID = x.ShopID,
                    StoreCount = x.StoreCount
                }).ToList();
                data.Count = query.Select(x => x.ID).Count();

            }
            if (data.Count == 0)
            {
                result.Data = data;
                return result;
            }
            var ids = data.Data.Select(x => x.Id).ToList();
            var photos = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
            foreach (var item in data.Data)
            {
                item.ShopName = shops.FirstOrDefault(x => x.ID == item.ShopID)?.Name;
                item.Photo = photos.FirstOrDefault(x => x.RID == item.Id)?.Url;
                if (!string.IsNullOrWhiteSpace(item.Photo))
                {
                    item.Photo = ImageUtility.GetPhotoByUrl(item.Photo, 200, 1, PhotoResizeTypeEnum.WidthBase);
                }
            }
            result.Data = data;
            return result;

        }


        /// <summary>
        /// 获取商品SKu 相关信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public Result<ProductSkuDto> GetProductSku(long mallId, long productId)
        {
            var result = new Result<ProductSkuDto>();
            var productDto = new ProductSkuDto();
            var skus = new List<ProductSku>();
            var photo = this.photoRep.Get(r => productId == r.RID && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true);
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.Get(x => x.ID == productId);
                productDto.ProductName = product.Name;
                productDto.ShopName = shopShowConfigRep.Get(x => x.MallID == mallId && x.ShopID == product.ShopID)?.ShopName;

                var productSpecs = work.ProductSpec.GetList(x => x.MallID == mallId && x.ProductID == productId && x.Status == Status.Normal && x.IsSale).ToList();
                var specExps = work.ProductSpecExpenses.GetList(x => x.MallID == mallId && x.ProductID == productId && x.Status == Status.Normal).ToList();
                var propertyValueList = work.PropertyValueRep.GetList(x => x.ProductID == productId && x.Status == Status.Normal).Select(x => new
                {
                    x.ID,
                    x.ProductPropertyID,
                    x.Name,
                    x.ImgUrl
                }).ToList();
                foreach (var item in productSpecs)
                {
                    var specExp = specExps.FirstOrDefault(x => x.ProductSpecID == item.ID);
                    productDto.SkuList.Add(new SkuModel
                    {
                        PropertyValueIds = item.PropertyValueIds,
                        PropertyValueNames = item.PropertyValueNames,
                        StoreCount = item.StoreCount,
                        Price = specExp.Price,
                        Points = specExp.Points,
                        SumPrice = specExp.SumPrice,
                        Code = item.Code,
                        Photo = photo?.Url
                    });
                }
                var propertyList = work.PropertyRep.GetList(x => x.ProductID == productId && x.Status == Status.Normal).Select(x => new
                {
                    x.ID,
                    x.Name
                }).ToList();

                productDto.ProductProperty1 = propertyValueList.Where(x => x.ProductPropertyID == propertyList[0].ID).Select(x => new ProductPropertyValueDto
                {
                    ID = x.ID,
                    Name = x.Name
                }).ToList();
                if (propertyList.Count > 1)
                {
                    productDto.ProductProperty2 = propertyValueList.Where(x => x.ProductPropertyID == propertyList[1].ID).Select(x => new ProductPropertyValueDto { ID = x.ID, Name = x.Name }).ToList();
                }
            }
            result.Data = productDto;
            return result;
        }

        /// <summary>
        /// 新增同步配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productSource3TP"></param>
        public void AddSyncConfig(long mallID, ProductSource3TP productSource3TP)
        {
            var entity = productSyncConfigRep.Get(x => x.MallId == mallID && x.SyncType == productSource3TP);
            if (entity != null)
            {
                return;
            }
            productSyncConfigRep.Insert(new ProductSyncConfig
            {
                MallId = mallID,
                SyncType = productSource3TP
            });
        }

        /// <summary>
        /// 新增同步配置
        /// </summary>
        /// <param name="mallID"></param>
        public void AddNormalSyncConifg(long mallID)
        {
            SkuSyncBusiness.GetInstance.AddAppointSyncConifgByMall(mallID);
        }
    }
}
