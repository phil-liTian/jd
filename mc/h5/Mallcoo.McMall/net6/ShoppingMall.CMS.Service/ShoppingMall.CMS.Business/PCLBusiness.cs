using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Repository;
using ShoppingMall.Entity;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.Enum;
using Mc.Mall.Enum;
using ShoppingMall.CMS.Repository.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel.Group;
using System.Drawing.Printing;
using System.Data.Entity;
using ShoppingMall.Web.Util;
using ShoppingMall.CMS.Repository.MongoDB.Group;
using ShoppingMall.ThirdParty.Service.Model.GIS;
using MongoDB.Driver.Builders;
using NPOI.SS.Formula.Functions;
//using CMS.Auth.ServiceModel;

namespace ShoppingMall.CMS.Business
{
    public class PCLBusiness
    {
        #region GetInstance

        private static Lazy<PCLBusiness> _instance = new Lazy<PCLBusiness>(() => new PCLBusiness());
        public static PCLBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        private PCLBusiness()
        { }
        PhotoRepository photoRep
        {
            get { return RepositoryContainer.Resolve<PhotoRepository>(); }
        }
        ProductChosenRepository ProductChosenRep
        {
            get { return RepositoryContainer.Resolve<ProductChosenRepository>(); }
        }
        MallConfigRepository MallConfigRepositoryRep
        {
            get { return RepositoryContainer.Resolve<MallConfigRepository>(); }
        }

        private static ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private ProductCategoryMapRepository productCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapRepository>();

        private CustomerCategoryRepository customerCategoryRep => RepositoryContainer.Resolve<CustomerCategoryRepository>();

        private GroupImportMallProductRecordRepository groupImportMallProductRecordRep => RepositoryContainer.Resolve<GroupImportMallProductRecordRepository>();

        /// <summary>
        /// 查询商品
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public Result<ProductDomain> Search(ProductSearch search)
        {
            var result = new Result<ProductDomain>() { Data = new ProductDomain() };
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    search.sd = "asc"; search.sf = "OnSaleStatus";
                    var query = MallProductBusiness.GetInstance.GetSearchQuery(work, search);

                    var skip = (search.PageIndex - 1) * search.PageSize;
                    var entitys = query.Skip(skip).Take(search.PageSize).ToList();
                    if (entitys.Count == 0)
                    {
                        return result;
                    }
                    result.Data.Products = entitys;
                    result.Data.ProductCount = query.Select(x => x.ID).Count();

                    var productIds = entitys.Select(r => r.ID).Distinct().ToList();
                    var predicate1 = PredicateBuilder.True<ProductSpec>();
                    predicate1 = predicate1.And(r => productIds.Contains(r.ProductID) && r.Status == Status.Normal);
                    var productSpecs = work.Set<ProductSpec>().AsNoTracking().AsExpandable().Where(predicate1).ToList();
                    foreach (var productSpec in productSpecs)
                    {
                        if (productSpec.Status == Status.Normal)
                        {
                            result.Data.ProductSaleDescs.Add(new ProductSaleDesc()
                            {
                                ID = productSpec.ID,
                                ProductID = productSpec.ProductID,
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
                    result.Data.ProductSpecExpenses = new List<ProductSpecExpenses>();
                    //var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                    foreach (var product in entitys)
                    {
                        //var pse_Predicate = PredicateBuilder.True<ProductSpecExpenses>();
                        //pse_Predicate = pse_Predicate.And(x => x.MallID == product.MallID && x.ProductID == product.ID);
                        //result.Data.ProductSpecExpenses.AddRange(work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate));

                        result.Data.ProductSpecExpenses.AddRange(work.ProductSpecExpenses.GetList(x => x.MallID == product.MallID && x.ProductID == product.ID && x.Status == Status.Normal));
                    }
                    //result.Data.ProductSpecExpenses = work.Set<ProductSpecExpenses>().AsNoTracking().AsExpandable().Where(pse_Predicate).ToList();
                    #endregion


                    #region 公共商品库渠道与商品对应表

                    foreach (var product in entitys)
                    {
                        var productChannel = work.Set<ProductChannel>().AsNoTracking().AsExpandable()
                            .Where(r => r.ID == product.ChannelID).FirstOrDefault();
                        result.Data.ProductChannelMapList.Add(new ProductChannelMapDomain()
                        {
                            ProductID = product.ID,
                            ProductChannel = productChannel
                        });
                    }

                    #endregion

                }
                var ids = result.Data.Products.Select(r => r.ID).ToList();
                result.Data.PhotoUrls = this.photoRep.GetList(r => ids.Contains(r.RID) && r.Type == ShoppingMall.Enum.PhotoType.ProductPhoto && r.IsDefault == true).ToList();
                result.Data.ProductExpands = productExpandRep.GetList(x => ids.Contains(x.ProductId));
                if (search.GroupID > 0)
                {
                    var mallIds = result.Data.Products.Where(x => x.MallID > 0).Select(x => x.MallID).Distinct().ToList();
                    if (mallIds.Count > 0)
                    {
                        var res = Mc.MallService.Client.APIClient.GetInstance.GetMallFlxList(new Mc.MallService.ContractModel.Request.GetMallFlxListRequest { MallIDList = mallIds, PageIndex = 1, PageSize = mallIds.Count });
                        result.Data.MallDict = res.Data?.Data?.Data.ToDictionary(x => x.ID, x => x.Name) ?? new Dictionary<long, string>();
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }

        /// <summary>
        /// 修改上架、下架状态,修改商品启用，禁用，删除状态
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Result<Product> UpdateOnSaleStatus(Product entity)
        {
            var result = new Result<Product>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var model = work.ProductRep.Get(x => x.ID == entity.ID);
                    result.Data = model;
                    if (model != null)
                    {
                        model.OnSaleStatus = entity.OnSaleStatus;
                        model.Status = entity.Status;

                        model.OnSaleTime = entity.OnSaleTime;
                        model.UpdateTime = entity.UpdateTime;
                        model.Updator = entity.Updator;
                        model.UpdatorID = entity.UpdatorID;

                        work.ProductRep.Update(model);
                        work.Save();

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
        /// 获取集团下商场商品
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<PageResult<List<GetGroupMallProductModel>>> GetGroupMallProduct(GetGroupMallProductRequest request)
        {
            var result = new PageResult<List<GetGroupMallProductModel>>();
            result.Data = new List<GetGroupMallProductModel>();
            var mallConfig = MallConfigBusiness.GetInstance.Get(request.MallID)?.Data ?? new MallConfig();
            if (mallConfig.GroupID != request.GroupID)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            var predicate = PredicateBuilder.True<Product>();
            predicate = predicate.And(x => x.MallID == request.MallID && x.Status == Status.Normal
            && (x.ProductSource3TP == ProductSource3TP.None || x.ProductSource3TP == ProductSource3TP.MallCoo)
            && x.ProductPrepaidType == ProductPrepaidType.Common
            && (x.DeliverType == DeliverType.Logistics || x.DeliverType == DeliverType.StorePickup || x.DeliverType == (DeliverType.Logistics | DeliverType.StorePickup)));
            if (!string.IsNullOrWhiteSpace(request.Name))
            {
                predicate = predicate.And(x => x.Name.Contains(request.Name));
            }
            if (!string.IsNullOrWhiteSpace(request.Code))
            {
                predicate = predicate.And(x => x.Code == request.Code);
            }
            if (request.ImportRecordID > 0)
            {
                var record = groupImportMallProductRecordRep.Get(x => x.ID == request.ImportRecordID);
                var importProductIds = record?.ProductIDList ?? new List<long>();
                if (importProductIds.Count == 0)
                {
                    return result;
                }
                predicate = predicate.And(x => importProductIds.Contains(x.ID));
            }


            List<Product> list = new List<Product>();
            List<ProductSpecExpenses> productSpecExpenseList = new List<ProductSpecExpenses>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(predicate);
                query = from a in query
                        join b in work.ProductDeliveryChannels.GetReadOnlyDbSet().AsNoTracking().AsExpandable().Where(x => x.Status != Status.Deleted && !x.IsDeleted)
                        on a.ID equals b.ProductID into c
                        from d in c.DefaultIfEmpty()
                        where d == null
                        select a;
                result.Count = query.Select(x => x.ID).Count();
                if (result.Count > 0)
                {
                    query = query.OrderByDescending(x => x.CreateTime);
                    if (request.ImportRecordID > 0)
                    {
                        list = await query.ToListAsync();
                    }
                    else
                    {
                        list = await query.Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToListAsync();
                    }
                    var productIds = list.Select(x => x.ID).ToList();
                    productSpecExpenseList = (from a in work.ProductSpec.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                                              join b in work.ProductSpecExpenses.GetReadOnlyDbSet().AsNoTracking().AsExpandable()
                                              on a.ID equals b.ProductSpecID
                                              where productIds.Contains(a.ProductID) && a.IsDefault
                                              select b).ToList();
                }
            }

            if (list.Count == 0)
            {
                return result;
            }
            var productIDList = list.Select(x => x.ID).ToList();

            var productCategoryMapList = productCategoryMapRep.GetListByProductIDs(request.MallID, productIDList);

            var categoryIdList = productCategoryMapList.Where(x => x.CustomerCategoryIDList != null && x.CustomerCategoryIDList.Count() > 0).Select(x => x.CustomerCategoryIDList[0]).ToList();
            var customerCategoryList = customerCategoryRep.GetListByIDs(request.MallID, categoryIdList);
            categoryIdList = customerCategoryList.Select(x => x.ParentID).ToList();
            var customerCategoryParentList = customerCategoryRep.GetListByIDs(request.MallID, categoryIdList);
            var shopIds = list.Select(x => x.ShopID).Distinct().ToList();

            var photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIDList, Enum.PhotoType.ProductPhoto);

            var shopConfigList = ShopShowConfigBusiness.GetInstance.GetShopListByIds(request.MallID, shopIds);
            foreach (var item in list)
            {
                var photo = photoList.FirstOrDefault(x => x.RID == item.ID) ?? new Photo();

                var categoryId = productCategoryMapList.FirstOrDefault(x => x.ProductID == item.ID)?.CustomerCategoryIDList?.FirstOrDefault() ?? 0;
                var customerCategory = customerCategoryList.FirstOrDefault(x => x.ID == categoryId) ?? new CustomerCategory();
                var customerParentCategory = customerCategoryParentList.FirstOrDefault(x => x.ID == customerCategory.ParentID) ?? new CustomerCategory();
                GetGroupMallProductModel model = new GetGroupMallProductModel();
                model.ProductID = item.ID;
                model.ProductCode = item.Code;
                model.ProductName = item.Name;
                model.GroupID = item.GroupID;
                model.SalePrice = productSpecExpenseList.FirstOrDefault(x => x.ProductID == item.ID)?.SumPrice ?? 0;
                model.StoreCount = item.StoreCount;
                model.ShopName = shopConfigList.FirstOrDefault(x => x.ShopID == item.ShopID)?.ShopName ?? "";
                model.Category1Name = customerParentCategory.Name;
                model.Category2Name = customerCategory.Name;
                model.OnSaleStatusDesc = item.OnSaleStatus == OnSaleStatus.OnSale ? "已上架" : "下架";
                if (!string.IsNullOrWhiteSpace(photo.Url))
                {
                    model.Photo = ImageUtility.GetPhotoByUrl(photo.Url);
                }
                result.Data.Add(model);
            }
            return result;
        }

        /// <summary>
        /// 集团层导入项目商品
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> GroupImportMallProduct(GroupImportMallProductRequest request, CMSUserSModel currentCMSUser)
        {
            var mallConfig = MallConfigBusiness.GetInstance.Get(request.MallID)?.Data ?? new MallConfig();
            if (mallConfig.GroupID != request.GroupID)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误");
            }
            if (request.ProductIDList == null || request.ProductIDList.Where(x => x > 0).Count() == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请选择导入商品");
            }
            if (request.CategoryIdList == null || request.CategoryIdList.Where(x => x > 0).Count() == 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请选择商品分类");
            }
            if (request.ChannelID <= 0)
            {
                return Result.Error(CodeEnum.ParamError, "参数错误：请选择商品渠道");
            }
            request.ProductIDList = request.ProductIDList.Where(x => x > 0).Distinct().ToList();
            request.CategoryIdList = request.CategoryIdList.Where(x => x > 0).Distinct().ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                var channel = work.ProductChannelRep.Get(x => x.GroupID == request.GroupID && x.ID == request.ChannelID);
                if (channel == null)
                {
                    return Result.Error(CodeEnum.ParamError, "参数错误：商品渠道选择错误");
                }
                var productList = work.ProductRep.GetList(x => x.MallID == request.MallID && request.ProductIDList.Contains(x.ID) && x.Status == Status.Normal).Select(x => new { x.ID, x.ProductSource3TP, x.Name, x.GroupID, x.DeliverType, x.ProductPrepaidType }).ToList();
                if (productList.Count != request.ProductIDList.Count)
                {
                    return Result.Error(CodeEnum.ParamError, "参数错误：存在无效商品,请检查或刷新页面后重试");
                }
                if (productList.Exists(x => x.ProductSource3TP != ProductSource3TP.None && x.ProductSource3TP != ProductSource3TP.MallCoo))
                {
                    return Result.Error(CodeEnum.ParamError, "参数错误：存在无效商品,请检查或刷新页面后重试");
                }
                if (productList.Exists(x => (x.DeliverType != DeliverType.Logistics && x.DeliverType != Enum.DeliverType.StorePickup && x.DeliverType != (Enum.DeliverType.StorePickup | Enum.DeliverType.Logistics)) || x.ProductPrepaidType != ProductPrepaidType.Common))
                {
                    return Result.Error(CodeEnum.ParamError, "仅支持普通物流商品导入，请检查");
                }
            }
            var entity = new Entity.Group.GroupImportMallProductRecord(request.GroupID, request.MallID, request.ChannelID, request.CategoryIdList, request.ProductIDList);
            entity.Creator = entity.Updator = currentCMSUser.NickName;
            entity.CreatorID = entity.UpdatorID = currentCMSUser.ID;
            await groupImportMallProductRecordRep.InsertAsync(entity);
            return Result.Success("导入中,请稍后查看");
        }

        /// <summary>
        /// 获取导入记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public PageResult<List<GroupImportProductRecordModel>> GetImportRecord(GroupImportProductRecordRequest request)
        {
            var result = new PageResult<List<GroupImportProductRecordModel>>();
            result.Data = new List<GroupImportProductRecordModel>();

            var tuple = groupImportMallProductRecordRep.GetList(request.GroupID, request.MallID, request.ChannelID, request.ImportStatus, request.ImportTimeStart, request.ImportTimeEnd, request.PageIndex, request.PageSize);
            result.Count = (int)tuple.Item1;
            if (tuple.Item2.Count == 0)
            {
                return result;
            }
            var mallIds = tuple.Item2.Select(x => x.MallID).Distinct().ToList();
            var channelIds = tuple.Item2.Select(x => x.ChannelID).Distinct().ToList();

            var res = Mc.MallService.Client.APIClient.GetInstance.GetMallList(new Mc.MallService.ContractModel.Request.GetMallListRequest
            {
                MallIDList = mallIds,
                PageIndex = 1,
                PageSize = mallIds.Count
            });
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = "获取商场信息失败：" + res.Message;
                return result;
            }
            List<ProductChannel> channels = new List<ProductChannel>();
            using (UnitOfWork work = new UnitOfWork())
            {
                channels = work.ProductChannelRep.GetList(x => x.GroupID == request.GroupID && channelIds.Contains(x.ID)).ToList(); ;
            }
            foreach (var item in tuple.Item2)
            {
                var model = new GroupImportProductRecordModel();
                model.ID = item.ID;
                model.ChannelName = channels.FirstOrDefault(x => x.ID == item.ChannelID)?.Name ?? "";
                model.ExecuteStatusDesc = item.ExecuteStatus.GetDescription();
                model.Creator = item.Creator;
                model.CreatorID = item.CreatorID;
                model.CreateTime = item.CreateTime;
                model.MallID = item.MallID;
                model.Msg = item.Msg;
                model.MallName = res.Data?.Data?.Data.FirstOrDefault(x => x.ID == item.MallID)?.Name ?? "";
                model.CanDetail = item.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.ExecuteSuccess;
                result.Data.Add(model);
            }
            return result;
        }

        /// <summary>
        /// 商品从集团层移除
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public Result RemoveFromGroup(RemoveFromGroupRequest request, CMSUserSModel currentCMSUser)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.Get(x => x.GroupID == request.GroupID && x.ID == request.ProductID);
                if (product == null)
                {
                    return Result.Error(CodeEnum.Error, "参数错误，未查询到指定数据，请刷新后重试");
                }
                work.ProductRep.RemoveFromGroup(request.ProductID, currentCMSUser.ID, currentCMSUser.NickName);
            }
            return Result.Success();
        }
    }
}
