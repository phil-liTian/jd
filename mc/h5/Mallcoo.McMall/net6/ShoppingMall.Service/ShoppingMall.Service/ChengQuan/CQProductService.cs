using Microsoft.Extensions.Configuration.EnvironmentVariables;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum;
using ShoppingMall.General.GeneralRepository;
using ShoppingMall.Repository;
using ShoppingMall.Service.CQRing;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.ChengQuan
{
    /// <summary>
    /// 橙券商品相关
    /// </summary>
    public class CQProductService
    {
        #region GetInstance
        private static Lazy<CQProductService> _lazy = new Lazy<CQProductService>(() => { return new CQProductService(); });
        public static CQProductService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CQProductService() { }

        #endregion

        #region 仓储

        private ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        private General.GeneralRepository.ProductSyncConfigRepository productSyncConfigRep => RepositoryContainer.Resolve<General.GeneralRepository.ProductSyncConfigRepository>();

        #endregion

        /// <summary>
        /// 可用的虚拟商品
        /// </summary>
        private List<ProductSource3TP> productSource3TPs = new List<ProductSource3TP>() { ProductSource3TP.ChengQuan, ProductSource3TP.JDJingXuan };


        /// <summary>
        /// 获取商品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<Pager<ProductListForCQModel>> GetList(ProductListForCQRequest request)
        {
            if (request == null || request.MallID <= 0)
            {
                return ResponseModel<Pager<ProductListForCQModel>>.Fail((int)DownstreamApiCode.ParamError, "参数错误");
            }
            if (request.PageIndex < 1)
            {
                request.PageIndex = 1;
            }
            if (request.PageSize <= 0)
            {
                request.PageSize = 20;
            }
            else if (request.PageSize > 100)
            {
                request.PageSize = 100;
            }
            var data = new Pager<ProductListForCQModel>();

            var noSearchKey = !string.IsNullOrWhiteSpace(request.Keyword);

            var mallUseProductTypeList = productSyncConfigRep.Get3TPsByMallID(request.MallID).Where(x => productSource3TPs.Contains(x)).ToList();
            if (mallUseProductTypeList.Count == 0)
            {
                return ResponseModel<Pager<ProductListForCQModel>>.Fail((int)DownstreamApiCode.SystemError, "无获取商品权限");
            }
            var mallUseProductPlatforms = new List<ProductPlatformEnum>();
            if (mallUseProductTypeList.Contains(ProductSource3TP.ChengQuan))
            {
                mallUseProductPlatforms.Add(ProductPlatformEnum.ChengQuan_Tel);
                mallUseProductPlatforms.Add(ProductPlatformEnum.ChengQuan_Direct);
            }
            if (mallUseProductTypeList.Contains(ProductSource3TP.JDJingXuan))
            {
                mallUseProductPlatforms.Add(ProductPlatformEnum.JDPlus_Direct);
            }
            using (UnitOfWork work = new UnitOfWork())
            {

                var query = work.ProductRep.GetReadOnlyDbSet().AsNoTracking()
                                .Where(p => p.Status == Mc.Mall.Enum.Status.Normal &&
                                            p.OnSaleStatus == OnSaleStatus.OnSale &&
                                            mallUseProductTypeList.Contains(p.ProductSource3TP) &&
                                            (request.SpuID == 0 || request.SpuID == p.ID) &&
                                            (!noSearchKey || p.Name.Contains(request.Keyword)))
                                .Join(work.ProductSpecExpensesRep.GetReadOnlyDbSet().AsNoTracking(),
                                       p => p.ID,
                                       e => e.ProductID,
                                       (p, e) => new { p, e })
                                .Where(x => x.e.MallID == request.MallID
                                        && x.e.Status == Mc.Mall.Enum.Status.Normal
                                        && mallUseProductPlatforms.Contains(x.p.ProductPlatform))
                                .Join(work.ProductSpecRep.GetReadOnlyDbSet().AsNoTracking(),
                                       x => x.e.ProductSpecID,
                                       s => s.ID,
                                       (x, s) => new
                                       {
                                           SpuID = x.p.ID,
                                           SkuID = x.e.ProductSpecID,
                                           SpuName = x.p.Name,
                                           SkuName = s.PropertyValueNames,
                                           PropertyValueIds = s.PropertyValueIds,
                                           PropertyNames = s.PropertyNames,
                                           PropertyIds = s.PropertyIds,
                                           MallID = x.e.MallID,
                                           SpuStatus = x.p.Status,
                                           SkuStatus = x.e.Status,
                                           OnSaleStatus = x.p.OnSaleStatus,
                                           IsSale = s.IsSale,
                                           ProductSource3TP = x.p.ProductSource3TP,
                                           Unit = x.p.Unit,
                                           MarketPrice = x.e.MarketPrice,
                                           SumPrice = x.e.SumPrice,
                                           StoreCount = s.StoreCount,
                                           ProductPlatform = x.p.ProductPlatform,
                                           CreateTime = x.p.CreateTime
                                       });


                var count = query.Count();
                if (count == 0)
                {
                    data.TotalCount = 0;
                    data.PageIndex = request.PageIndex;
                    data.PageSize = request.PageSize;
                    data.Data = new List<ProductListForCQModel>();
                    return ResponseModel<Pager<ProductListForCQModel>>.Success(data);
                }
                var list = query.OrderByDescending(x => x.CreateTime).Skip((request.PageIndex - 1) * request.PageSize).Take(request.PageSize).ToList();
                var spuIds = list.Select(x => x.SpuID).Distinct().ToList();

                var productExpandList = productExpandRep.GetBaseList(spuIds);

                var propertyValList = work.ProductPropertyValueRep.GetReadOnlyDbSet().AsNoTracking()
                      .Where(x => spuIds.Contains(x.ProductID) && x.Status == Mc.Mall.Enum.Status.Normal && x.IsSale)
                      .Select(x => new { x.ProductID, x.ImgUrl, x.ID })
                      .ToList();
                propertyValList = propertyValList.Where(x => !string.IsNullOrWhiteSpace(x.ImgUrl)).ToList();
                var photos = photoRep.GetPhotos(spuIds, PhotoType.ProductPhoto);
                List<ProductListForCQModel> products = new List<ProductListForCQModel>();
                foreach (var item in list)
                {
                    var model = new ProductListForCQModel();
                    model.SpuID = item.SpuID;
                    model.SpuName = item.SpuName;
                    model.SkuName = item.SkuName;
                    model.SkuID = item.SkuID;
                    model.LowestBuy = productExpandList.FirstOrDefault(x => x.ProductId == item.SpuID)?.StartNum ?? 0;
                    if (model.LowestBuy == 0)
                    {
                        model.LowestBuy = 1;
                    }
                    model.MarketPrice = item.MarketPrice;
                    model.SalePrice = item.SumPrice;
                    model.StockState = item.StoreCount > 0 ? 10 : 20;
                    model.Unit = item.Unit;
                    model.Type = (int)item.ProductPlatform;
                    var propertyVal = item.PropertyValueIds.Split(",")[0];
                    var longPropertyVal = long.Parse(propertyVal);
                    var primaryImage = propertyValList.FirstOrDefault(x => x.ID == longPropertyVal)?.ImgUrl ?? "";
                    if (string.IsNullOrWhiteSpace(primaryImage))
                    {
                        primaryImage = photos.OrderByDescending(x => x.IsDefault).FirstOrDefault(x => x.RID == item.SpuID)?.Url ?? "";
                    }
                    model.PrimaryImage = string.IsNullOrWhiteSpace(primaryImage) ? "" : ImageUtility.GetPhotoByUrl(primaryImage);
                    if (!model.PrimaryImage.StartsWith("http"))
                    {
                        model.PrimaryImage = "https:" + model.PrimaryImage;
                    }
                    products.Add(model);
                }
                data.TotalCount = count;
                data.PageIndex = request.PageIndex;
                data.PageSize = request.PageSize;
                data.Data = products;
                return ResponseModel<Pager<ProductListForCQModel>>.Success(data);
            }

        }

        /// <summary>
        /// 查看商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<ProductInfoForCQModel> GetInfo(ProductInfoForCQRequest request)
        {
            if (request == null || request.MallID <= 0 || request.SkuID <= 0)
            {
                return ResponseModel<ProductInfoForCQModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误,商品sku编码必填");
            }

            ProductInfoForCQModel model = new ProductInfoForCQModel();
            using (UnitOfWork work = new UnitOfWork())
            {
                var sku = work.ProductSpecRep.Get(x => x.ID == request.SkuID);
                if (sku == null)
                {
                    return ResponseModel<ProductInfoForCQModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误,未查询到指定数据");
                }
                var product = work.ProductRep.Get(x => x.ID == sku.ProductID);
                if (product.Status == Mc.Mall.Enum.Status.Deleted)
                {
                    return ResponseModel<ProductInfoForCQModel>.Fail((int)DownstreamApiCode.ProductNotSale, "商品不可销售");
                }
                if (!productSource3TPs.Contains(product.ProductSource3TP))
                {
                    return ResponseModel<ProductInfoForCQModel>.Fail((int)DownstreamApiCode.SystemError, "商品信息有误，请联系客服");
                }
                var productSpecExp = work.ProductSpecExpensesRep.Get(x => x.ProductSpecID == sku.ID && x.MallID == request.MallID);
                if (productSpecExp == null)
                {
                    return ResponseModel<ProductInfoForCQModel>.Fail((int)DownstreamApiCode.ProductNotSale, "商品不可销售");
                }

                var productExpand = productExpandRep.GetBase(product.ID) ?? new Entity.ProductExpand();
                var photos = photoRep.GetPhotos(new List<long> { product.ID }, PhotoType.ProductPhoto);
                var propertyVal = sku.PropertyValueIds.Split(",")[0];
                var longPropertyVal = long.Parse(propertyVal);

                var ppValue = work.ProductPropertyValueRep.GetReadOnlyDbSet().AsNoTracking()
                      .Where(x => product.ID == (x.ProductID) && x.ID == longPropertyVal)
                      .Select(x => new { x.ProductID, x.ImgUrl, x.ID }).FirstOrDefault();

                var productDes = work.ProductDescRep.Get(x => x.ProductID == product.ID) ?? new Entity.ProductDesc();

                model.SpuID = product.ID;
                model.SpuName = product.Name;
                model.SkuName = sku.PropertyValueNames;
                model.SkuID = sku.ID;
                model.MarketPrice = productSpecExp.MarketPrice;
                model.SalePrice = productSpecExp.SumPrice;
                model.StockState = sku.SaleCount > 0 ? 10 : 20;
                model.Type = (int)product.ProductPlatform;
                model.Unit = product.Unit;
                model.LowestBuy = productExpand?.StartNum ?? 0;
                model.SkuState = sku.IsSale && product.Status == Mc.Mall.Enum.Status.Normal && product.OnSaleStatus == OnSaleStatus.OnSale ? 10 : 20;
                if (model.LowestBuy < 1)
                {
                    model.LowestBuy = 1;
                }
                bool havaPrimaryImg = false;
                if (!string.IsNullOrWhiteSpace(ppValue?.ImgUrl))
                {
                    var path = ppValue.ImgUrl;
                    if (!path.StartsWith("http"))
                    {
                        path = "https:" + path;
                    }
                    model.Images.Add(new ImageModel(ImageUtility.GetPhotoByUrl(path), 1));
                    havaPrimaryImg = true;
                }
                photos = photos.OrderByDescending(x => x.IsDefault).ToList();
                foreach (var item in photos)
                {
                    var path = ImageUtility.GetPhotoByUrl(item.Url);
                    if (!path.StartsWith("http"))
                    {
                        path = "https:" + path;
                    }
                    if (!havaPrimaryImg)
                    {
                        model.Images.Add(new ImageModel(path, 1));
                        havaPrimaryImg = true;
                        continue;
                    }
                    model.Images.Add(new ImageModel(path, 0));
                }

                model.ParamAttrList = sku.PropertyNames.Split(",").Select(x => new ParamAttrModel { ParamAttrName = x }).ToList();
                model.ParamAttrValList = sku.PropertyValueNames.Split(",").Select(x => new ParamAttrValModel { ParamAttrValue = x }).ToList();
                model.Desc = productDes.Desc;
            }

            return ResponseModel<ProductInfoForCQModel>.Success(model);
        }

        /// <summary>
        /// 批量查询商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<List<ProductPriceBatchForCQModel>> GetPriceBatch(ProductPriceBatchForCQRequest request)
        {
            if (request == null || request.MallID <= 0 || request.SkuIdList == null || request.SkuIdList.Count == 0)
            {
                return ResponseModel<List<ProductPriceBatchForCQModel>>.Fail((int)DownstreamApiCode.ParamError, "参数错误,商品sku编码集合必传");
            }
            if (request.SkuIdList.Count > 100)
            {
                request.SkuIdList = request.SkuIdList.Take(100).ToList();
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var list = work.context.ProductSpecExpensesDB.Where(x => x.MallID == request.MallID && request.SkuIdList.Contains(x.ProductSpecID)).Select(x => new ProductPriceBatchForCQModel
                {
                    SkuID = x.ProductSpecID,
                    MarketPrice = x.MarketPrice,
                    SalePrice = x.SumPrice
                }).ToList();

                return ResponseModel<List<ProductPriceBatchForCQModel>>.Success(list);
            }
        }

        /// <summary>
        /// 批量获取商品状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ProductStateBatchForCQModel>> GetStateBatch(ProductStateBatchForCQRequest request)
        {
            if (request == null || request.MallID <= 0 || request.SkuIdList == null || request.SkuIdList.Count == 0)
            {
                return ResponseModel<List<ProductStateBatchForCQModel>>.Fail((int)DownstreamApiCode.ParamError, "参数错误,商品sku编码集合必传");
            }
            if (request.SkuIdList.Count > 100)
            {
                request.SkuIdList = request.SkuIdList.Take(100).ToList();
            }

            using (UnitOfWork work = new UnitOfWork())
            {
                var query = work.ProductSpecRep.GetReadOnlyDbSet().AsNoTracking()
                    .Where(x => request.SkuIdList.Contains(x.ID))
                    .Join(work.ProductRep.GetReadOnlyDbSet().AsNoTracking()
                    , sp => sp.ProductID, p => p.ID
                    , (sp, p) => new
                    {
                        sp.IsSale,
                        p.Status,
                        p.OnSaleStatus,
                        SkuID = sp.ID,
                    });
                var list = query.ToList().Select(x => new ProductStateBatchForCQModel
                {
                    SkuID = x.SkuID,
                    SkuState = x.IsSale && x.Status == Mc.Mall.Enum.Status.Normal && x.OnSaleStatus == OnSaleStatus.OnSale ? 10 : 20
                }).ToList();
                return ResponseModel<List<ProductStateBatchForCQModel>>.Success(list);
            }

        }
    }
}
