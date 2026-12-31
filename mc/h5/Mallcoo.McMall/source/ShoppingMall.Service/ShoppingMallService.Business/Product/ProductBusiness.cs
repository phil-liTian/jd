using Mallcoo.Lib.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using MongoDB.Driver;
using Newtonsoft.Json;
using ShoppingMall.Code;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.ContractModel.Custom.YOD.Request;
using ShoppingMall.ContractModel.Product;
using ShoppingMall.ContractModel.Request;
using ShoppingMall.ContractModel.Response;
using ShoppingMall.ContractModel.XinHe.Request;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.ProductV2;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Model;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using static ShoppingMall.General.SkuSyncBusiness;

namespace ShoppingMallService.Business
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

        #region 仓储
        private ProductCategoryMapNewRepository productCategoryMapRep => RepositoryContainer.Resolve<ProductCategoryMapNewRepository>();

        private ShoppingMall.Service.Repository.Mongo.MallConfigRepository mallConfigRep => RepositoryContainer.Resolve<ShoppingMall.Service.Repository.Mongo.MallConfigRepository>();

        private ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private PhotoRepository photoRep => RepositoryContainer.Resolve<PhotoRepository>();

        private SeckillRepository seckillRep => RepositoryContainer.Resolve<SeckillRepository>();
        private GroupActivityRepository groupActivityRep => RepositoryContainer.Resolve<GroupActivityRepository>();
        private GroupLadderRepository groupLadderRep => RepositoryContainer.Resolve<GroupLadderRepository>();
        private GroupItemsRepository groupItemsRep => RepositoryContainer.Resolve<GroupItemsRepository>();
        private GroupLadderItemsRepository groupLadderItemsRep => RepositoryContainer.Resolve<GroupLadderItemsRepository>();
        private MoneyOffRepository moneyOffRep => RepositoryContainer.Resolve<MoneyOffRepository>();
        private DiscountCouponRepository discountCouponRep => RepositoryContainer.Resolve<DiscountCouponRepository>();
        private DiscountCouponReceiveRepository discountCouponReceiveRep => RepositoryContainer.Resolve<DiscountCouponReceiveRepository>();
        private MemberActivityRepository memberActivityRep => RepositoryContainer.Resolve<MemberActivityRepository>();

        /// <summary>
        /// redis仓储
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 订货单扣库存记录
        /// </summary>
        PurchaseOrderRecordRepository purchaseOrderRecordRep => RepositoryContainer.Resolve<PurchaseOrderRecordRepository>();
        ProductExpandRepository productExpandRep => RepositoryContainer.Resolve<ProductExpandRepository>();

        private XinHeProdutcSyncTaskRepository xinHeProdutcSyncTaskRep => RepositoryContainer.Resolve<XinHeProdutcSyncTaskRepository>();
        #endregion

        #region 修改商品规格的销售数 SaleCount 以及 商品表上的销售数 SaleCount
        public bool UpdateProductSpecSaleCount(long orderId)
        {
            bool res = false;

            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    #region 销量数值汇总

                    List<OrderDetail> orderDetailList = OrderBusiness.GetInstance.GetDetailListByOrderId(orderId);
                    //获取其所有需要归还库存的对应规格
                    var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).ToList();
                    var productIds = orderDetailList.Select(x => x.ProductID).ToList();
                    var productSpecList = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();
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

        #region 获取商品列表 返回sku 销售价最低的价格
        /// <summary>
        /// 获取商品列表 返回销售价最低的sku 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductListDTO>> GetListForSumPriceLowest(GetProductListRequest request)
        {
            ResponseModel<List<GetProductListDTO>> response = new ResponseModel<List<GetProductListDTO>>();
            response.Data = new List<GetProductListDTO>();
            ResponseModel checkResult = CheckData(request);
            if (checkResult.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkResult.Code;
                response.Message = checkResult.Message;
                return response;
            }

            List<long> productIds = new List<long>();
            if (request.CategoryId > 0)
            {
                productIds = productCategoryMapRep.GetListByCategoryId(request.MallId, request.CategoryId).Select(x => x.ProductID).ToList();
                if (productIds.Count == 0)
                {
                    return response;
                }
            }
            List<ProductRepModel> products = new List<ProductRepModel>();
            List<ProductSpecRepModel> productSpecs = new List<ProductSpecRepModel>();
            List<ProductSpecExpensesRepModel> productSpecExpenses = new List<ProductSpecExpensesRepModel>();
            //检查是否开启公共商品库
            bool includeCommon = mallConfigRep.IsUsePCLByMallID(request.MallId);
            //获取商场被禁用商户
            List<long> banShopIds = shopShowConfigRep.GetMallBanShopIds(request.MallId).Select(x => x.ShopID).ToList();
            using (UnitOfWork work = new UnitOfWork())
            {
                products = work.ProductRep.GetProducts(request.MallId, includeCommon, productIds, banShopIds, request.PageIndex, request.PageSize);
                productIds = products.Select(x => x.ID).ToList();
                productSpecs = work.ProductSpecRep.GetListByProductIds(request.MallId, productIds);
                List<long> specIds = productSpecs.Select(x => x.ID).ToList();
                productSpecExpenses = work.ProductSpecExpensesRep.GetSpecExpensesList(request.MallId, productIds, specIds);
            }
            var photos = photoRep.GetPhotos(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            var mallConfig = mallConfigRep.GetByMallID(request.MallId) ?? new MallConfig();
            List<GetProductListDTO> data = ConvertData(products, productSpecs, productSpecExpenses, photos, mallConfig.HideMarkPrice);

            response.Data = data;

            return response;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="products"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="photos"></param>
        /// <param name="hideMarkPrice">是否隐藏划线价</param>
        /// <returns></returns>
        private List<GetProductListDTO> ConvertData(List<ProductRepModel> products, List<ProductSpecRepModel> productSpecs, List<ProductSpecExpensesRepModel> productSpecExpenses, List<Photo> photos, bool hideMarkPrice)
        {
            List<GetProductListDTO> list = new List<GetProductListDTO>();
            foreach (var product in products)
            {
                var specExpense = productSpecExpenses.Where(x => x.ProductID == product.ID).OrderBy(x => x.SumPrice).FirstOrDefault();
                if (specExpense == null) continue;
                var spec = productSpecs.FirstOrDefault(x => x.ID == specExpense.ProductSpecID);
                if (spec == null) continue;
                var imgUrl = photos.FirstOrDefault(x => x.RID == product.ID)?.Url ?? "";
                if (!string.IsNullOrEmpty(imgUrl))
                {
                    imgUrl = ImageUtility.GetPhotoByUrl(imgUrl);
                }
                list.Add(new GetProductListDTO
                {
                    ID = product.ID,
                    Name = product.Name,
                    Code = product.Code,
                    Photo = imgUrl,
                    PropertyValueIds = spec.PropertyValueIds,
                    PropertyValueNames = spec.PropertyValueNames,
                    SkuCode = spec.Code,
                    MarketPrice = hideMarkPrice ? 0 : specExpense.MarketPrice,
                    SumPrice = specExpense.SumPrice,
                    Price = specExpense.Price,
                    Bonus = specExpense.Points,
                    HaveStock = productSpecs.Where(x => x.ProductID == product.ID).Sum(x => x.StoreCount) > 0
                });
            }
            return list;
        }

        /// <summary>
        /// 数据验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckData(GetProductListRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "MallId参数错误";
                return result;
            }

            if (request.CategoryId < 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "CategoryId参数错误";
                return result;
            }

            if (request.PageIndex <= 0) request.PageIndex = 1;

            if (request.PageSize > 100) request.PageSize = 100;

            return result;
        }

        #endregion

        #region 获取商品详情 仅返回商品sku价格最低的价格

        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetProductDTO> GetDetailForSumPriceLowest(GetDetailRequest request)
        {
            ResponseModel<GetProductDTO> response = new ResponseModel<GetProductDTO>();
            ResponseModel checkResult = CheckData(request);
            if (checkResult.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkResult.Code;
                response.Message = checkResult.Message;
                return response;
            }
            response.Data = new GetProductDTO();
            ProductRepModel product = null;
            List<ProductSpecRepModel> productSpecs = new List<ProductSpecRepModel>();
            List<ProductSpecExpensesRepModel> productSpecExpenses = new List<ProductSpecExpensesRepModel>();
            string desc = "";
            using (UnitOfWork work = new UnitOfWork())
            {
                product = work.ProductRep.GetProduct(request.MallId, request.ProductId);
                if (product == null)
                {
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "未查到数据，请检查数据是否上架";
                    return response;
                }
                productSpecs = work.ProductSpecRep.GetListByProductIds(request.MallId, new List<long> { product.ID });
                List<long> specIds = productSpecs.Select(x => x.ID).ToList();
                productSpecExpenses = work.ProductSpecExpensesRep.GetSpecExpensesList(request.MallId, new List<long> { product.ID }, specIds);
                desc = work.ProductDescRep.Get(filterPredicate: x => x.ProductID == product.ID, fieldPredicate: t => t.Desc);
            }
            var photos = photoRep.GetPhotos(new List<long> { product.ID }, ShoppingMall.Enum.PhotoType.ProductPhoto);
            var mallConfig = mallConfigRep.GetByMallID(request.MallId) ?? new MallConfig();
            return ConvertData(product, productSpecs, productSpecExpenses, photos, desc, mallConfig.HideMarkPrice);
        }


        /// <summary>
        /// 接口入参校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckData(GetDetailRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "MallId参数错误";
                return result;
            }

            if (request.ProductId < 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "ProductId参数错误";
                return result;
            }

            return result;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="product"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="photos"></param>
        /// <param name="hideMarkPrice">是否隐藏划线价</param>
        /// <returns></returns>
        private ResponseModel<GetProductDTO> ConvertData(ProductRepModel product, List<ProductSpecRepModel> productSpecs, List<ProductSpecExpensesRepModel> productSpecExpenses, List<Photo> photos, string desc, bool hideMarkPrice)
        {
            var result = new ResponseModel<GetProductDTO>();
            ProductSpecExpensesRepModel specExpense = productSpecExpenses.Where(x => x.ProductID == product.ID).OrderBy(x => x.SumPrice).FirstOrDefault();
            if (specExpense == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "商品价格数据异常，请检查";
                return result;
            }
            var spec = productSpecs.FirstOrDefault(x => x.ID == specExpense.ProductSpecID);
            if (spec == null)
            {
                result.Code = CodeEnum.DataIsNull.GetValue();
                result.Message = "商品规格数据异常，请检查";
                return result;
            };
            var imgUrl = photos.FirstOrDefault(x => x.RID == product.ID)?.Url ?? "";
            if (!string.IsNullOrEmpty(imgUrl))
            {
                imgUrl = ImageUtility.GetPhotoByUrl(imgUrl);
            }
            GetProductDTO dto = new GetProductDTO
            {
                ID = product.ID,
                Name = product.Name,
                Code = product.Code,
                Photo = imgUrl,
                PropertyValueIds = spec.PropertyValueIds,
                PropertyValueNames = spec.PropertyValueNames,
                SkuCode = spec.Code,
                MarketPrice = hideMarkPrice ? 0 : specExpense.MarketPrice,
                SumPrice = specExpense.SumPrice,
                Price = specExpense.Price,
                Bonus = specExpense.Points,
                HaveStock = productSpecs.Where(x => x.ProductID == product.ID).Sum(x => x.StoreCount) > 0,
                Desc = desc
            };
            result.Data = dto;
            return result;
        }


        /// <summary>
        /// 获取商品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetProductDetailDTO>> GetDetailList(GetProductDetailRequest request)
        {
            ResponseModel<List<GetProductDetailDTO>> response = new ResponseModel<List<GetProductDetailDTO>>();
            ResponseModel checkResult = CheckData(request);
            if (checkResult.Code != CodeEnum.Success.GetValue())
            {
                response.Code = checkResult.Code;
                response.Message = checkResult.Message;
                return response;
            }
            response.Data = new List<GetProductDetailDTO>();
            List<ProductRepModel> products = null;
            List<ProductSpecRepModel> productSpecs = new List<ProductSpecRepModel>();
            List<ProductSpecExpensesRepModel> productSpecExpenses = new List<ProductSpecExpensesRepModel>();
            List<long> productIds = new List<long>();
            using (UnitOfWork work = new UnitOfWork())
            {
                products = work.ProductRep.GetProduct(request.MallId, request.ProductIdList, false);
                if (products.Count == 0)
                {
                    response.Code = CodeEnum.DataIsNull.GetValue();
                    response.Message = "未查到数据，请检查数据是否上架";
                    return response;
                }
                productIds = products.Select(x => x.ID).ToList();
                productSpecs = work.ProductSpecRep.GetListByProductIds(request.MallId, productIds, false);
                List<long> specIds = productSpecs.Select(x => x.ID).ToList();
                productSpecExpenses = work.ProductSpecExpensesRep.GetSpecExpensesList(request.MallId, productIds, specIds, false);
            }
            var photos = photoRep.GetPhotos(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            var mallconfig = mallConfigRep.GetByMallID(request.MallId) ?? new MallConfig();
            return ConvertDTOData(products, productSpecs, productSpecExpenses, photos, mallconfig.HideMarkPrice);
        }

        private ResponseModel CheckData(GetProductDetailRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request.MallId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "MallId参数错误";
                return result;
            }

            if (request.ProductIdList == null || request.ProductIdList.Count == 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "ProductId参数错误";
                return result;
            }
            request.ProductIdList = request.ProductIdList.Distinct().ToList();

            return result;
        }

        /// <summary>
        /// 数据组装
        /// </summary>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="photos"></param>
        /// <param name="hideMarkPrice">是否隐藏划线价</param>
        /// <returns></returns>
        private ResponseModel<List<GetProductDetailDTO>> ConvertDTOData(List<ProductRepModel> products, List<ProductSpecRepModel> productSpecs, List<ProductSpecExpensesRepModel> productSpecExpenses, List<Photo> photos, bool hideMarkPrice)
        {
            var result = new ResponseModel<List<GetProductDetailDTO>>();
            result.Data = new List<GetProductDetailDTO>();
            foreach (var product in products)
            {
                var spec = productSpecs.OrderByDescending(x => x.IsDefault).FirstOrDefault(x => x.ProductID == product.ID);
                if (spec == null)
                {
                    result.Code = CodeEnum.DataIsNull.GetValue();
                    result.Message = "商品规格数据异常，请检查";
                    return result;
                };
                ProductSpecExpensesRepModel specExpense = productSpecExpenses.Where(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID).FirstOrDefault();
                if (specExpense == null)
                {
                    result.Code = CodeEnum.DataIsNull.GetValue();
                    result.Message = "商品价格数据异常，请检查";
                    return result;
                }
                GetProductDetailDTO dto = new GetProductDetailDTO
                {
                    ID = product.ID,
                    Name = product.Name,
                    Code = product.Code,
                    Photo = photos.FirstOrDefault(x => x.RID == product.ID)?.Url ?? "",
                    PropertyValueIds = spec.PropertyValueIds,
                    PropertyValueNames = spec.PropertyValueNames,
                    SkuCode = spec.Code,
                    MarketPrice = hideMarkPrice ? 0 : specExpense.MarketPrice,
                    SumPrice = specExpense.SumPrice,
                    Price = specExpense.Price,
                    Bonus = specExpense.Points,
                    HaveStock = productSpecs.Where(x => x.ProductID == product.ID).Sum(x => x.StoreCount) > 0,
                };
                result.Data.Add(dto);
            }

            return result;
        }

        #endregion

        /// <summary>
        /// 获取商品活动价格
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<GetActivityPriceDTO>> GetActivityPrice(GetActivityPriceRequest request)
        {
            var result = new ResponseModel<List<GetActivityPriceDTO>>();
            result.Data = new List<GetActivityPriceDTO>();
            if (request.ProductIds == null || request.ProductIds.Count == 0) return result;
            var isUsePcl = mallConfigRep.IsUsePCLByMallID(request.MallId);
            var seckillDict = GetSeckillPrice(request.MallId, request.ProductIds);
            var groupDict = GetGroupPrice(request.MallId, request.ProductIds);
            var moneyOffDict = new Dictionary<long, List<ProductPriceDTO>>();
            var medalDict = new Dictionary<long, List<ProductPriceDTO>>();
            var couponDict = new Dictionary<long, List<ProductPriceDTO>>();
            using (UnitOfWork work = new UnitOfWork())
            {
                moneyOffDict = GetMoneyOffPrice(work, request.MallId, request.ProductIds, isUsePcl);
                couponDict = GetCouponPrice(work, request.MallId, request.ProductIds, isUsePcl);
                medalDict = GetMedaPrice(work, request.MallId, request.ProductIds);
            }

            var disDict = GetDisPrice(request.MallId, request.ProductIds);
            foreach (var id in request.ProductIds)
            {
                var dto = result.Data.FirstOrDefault(x => x.ProductId == id);
                if (dto == null)
                {
                    dto = new GetActivityPriceDTO();
                    dto.ProductId = id;
                }
                if (seckillDict.ContainsKey(id))
                {
                    dto.PriceList.AddRange(seckillDict[id]);
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.Seckill.GetDesc(),
                        PromotionType = PromotionCatetory.Seckill
                    });
                }
                if (groupDict.ContainsKey(id))
                {
                    dto.PriceList.AddRange(groupDict[id]);
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.Group.GetDesc(),
                        PromotionType = PromotionCatetory.Group,
                        RefId = groupDict[id]?.FirstOrDefault()?.RefId ?? 0

                    });
                }
                if (moneyOffDict.ContainsKey(id))
                {
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.MoneyOff.GetDesc(),
                        PromotionType = PromotionCatetory.MoneyOff,
                        RefId = moneyOffDict[id]?.FirstOrDefault()?.RefId ?? 0

                    });
                }
                if (couponDict.ContainsKey(id))
                {
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.Promotion.GetDesc(),
                        PromotionType = PromotionCatetory.Promotion,
                        //RefId = couponDict[id]?.FirstOrDefault()?.RefId ?? 0
                    });
                }
                if (medalDict.ContainsKey(id))
                {
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.Medal.GetDesc(),
                        PromotionType = PromotionCatetory.Medal,
                        //RefId = medalDict[id]?.FirstOrDefault()?.RefId ?? 0
                    });

                }
                if (disDict.ContainsKey(id))
                {
                    dto.JoinTypeList.Add(new PromotionDTO
                    {
                        PromotionName = PromotionCatetory.Distribution.GetDesc(),
                        PromotionType = PromotionCatetory.Distribution,
                    });
                }
                if (dto.PriceList.Count > 0)
                {
                    dto.PriceList = dto.PriceList.Distinct().ToList();
                }
                if (dto.PriceList.Count == 0 && dto.JoinTypeList.Count == 0) continue;
                result.Data.Add(dto);
            }
            //获取商品原始销售价
            GetProductSumPrice(result.Data.SelectMany(x => x.PriceList).ToList());
            return result;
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
        /// 获取商品的原销售价
        /// </summary>
        /// <param name="productPriceDTOs"></param>
        private void GetProductSumPrice(List<ProductPriceDTO> productPriceDTOs)
        {
            if (productPriceDTOs.Count == 0)
            {
                return;
            }
            List<string> skuIds = productPriceDTOs.Select(x => x.PropertyValueIds).Distinct().ToList();
            if (skuIds.Count > 0)
            {
                var productSpecDict = new Dictionary<string, long>();
                var productSpecExpDict = new Dictionary<long, decimal>();
                try
                {
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        productSpecDict = work.ProductSpecRep.GetList(x => skuIds.Contains(x.PropertyValueIds)).ToDictionary(x => x.PropertyValueIds, t => t.ID);
                        var specIds = productSpecDict.Select(x => x.Value).ToList();
                        productSpecExpDict = work.ProductSpecExpensesRep.GetList(x => specIds.Contains(x.ProductSpecID)).ToDictionary(x => x.ProductSpecID, x => x.SumPrice);
                    }
                    foreach (var item in productPriceDTOs)
                    {
                        if (!productSpecDict.ContainsKey(item.PropertyValueIds)) continue;
                        long specId = productSpecDict[item.PropertyValueIds];
                        if (!productSpecExpDict.ContainsKey(specId)) continue;
                        item.OrlSumPrice = productSpecExpDict[specId];
                    }
                }
                catch (Exception ex)
                {
                }

            }
        }

        /// <summary>
        /// 获取商品秒杀价格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetSeckillPrice(long mallId, List<long> productIds)
        {
            Dictionary<long, List<ProductPriceDTO>> dict = new Dictionary<long, List<ProductPriceDTO>>();
            var list = seckillRep.GetListByProductIds(mallId, productIds);
            foreach (var act in list)
            {
                foreach (var item in act.Items)
                {
                    if (!dict.ContainsKey(item.ProductID))
                    {
                        dict.Add(item.ProductID, new List<ProductPriceDTO>());
                    }

                    if (item.Price == 0 && item.Points == 0)
                    {
                        item.Price = item.SeckillPrice;
                    }
                    dict[item.ProductID].Add(new ProductPriceDTO
                    {
                        Type = ShoppingMall.Enum.PromotionCatetory.Seckill,
                        PropertyValueIds = item.PropertyValueIds,
                        SumPrice = item.SeckillPrice,
                        Price = item.Price,
                        Bonus = item.Points,
                        RefId = act.ID
                    });
                }
            }

            return dict;
        }

        /// <summary>
        /// 拼团价格
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetGroupPrice(long mallId, List<long> productIds)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var Ids = groupActivityRep.GetList(mallId).Select(x => x.ID).ToList();
            var ladders = groupLadderRep.GetList(Ids);
            var items = groupItemsRep.GetList(Ids);
            var ladderItems = groupLadderItemsRep.GetList(items.Select(x => x.ID).ToList());
            foreach (var id in productIds)
            {
                var groupItems = items.Where(x => x.ItemID == id).ToList();
                foreach (var item in groupItems)
                {
                    var _ladderItems = ladderItems.Where(x => x.GItemID == item.ID && x.GLItemType == GLItemType.GroupPrice).OrderBy(x => x.GroupPrice).ToList();
                    var gLadderIds = _ladderItems.Select(x => x.GLadderID).ToList();
                    var ladder = ladders.Where(x => gLadderIds.Contains(x.ID)).OrderBy(x => x.Size).FirstOrDefault();
                    if (ladder == null) continue;
                    var ladderItem = _ladderItems.FirstOrDefault(x => x.GLadderID == ladder.ID);
                    if (ladderItem == null) continue;
                    if (!dtos.ContainsKey(id))
                    {
                        dtos.Add(id, new List<ProductPriceDTO>());
                    }
                    dtos[id].Add(new ProductPriceDTO
                    {
                        Type = ShoppingMall.Enum.PromotionCatetory.Group,
                        PropertyValueIds = item.PropertyValueIds,
                        SumPrice = ladderItem.GroupPrice,
                        Bonus = ladderItem.Points,
                        Price = ladderItem.Price,
                        RefId = item.GAID
                    });
                }
            }

            return dtos;
        }

        /// <summary>
        /// 获取商品参与满减活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetMoneyOffPrice(UnitOfWork work, long mallId, List<long> productIds, bool isUsePcl)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var moneyOffs = moneyOffRep.GetList(mallId);
            if (moneyOffs.Count == 0) return dtos;
            var products = work.ProductRep.GetList(x => (x.MallID == mallId || (isUsePcl && x.MallID == 0 && x.ProductSource == ProductSource.PublicProduct))
                && productIds.Contains(x.ID)).Select(x => new
                {
                    x.ID,
                    x.ShopID,
                    x.MallID
                }).ToList();
            foreach (var act in moneyOffs)
            {
                if (act.MoneyOffDiscountList == null) continue;
                foreach (var x in act.MoneyOffDiscountList)
                {
                    foreach (var item in products)
                    {
                        if (x.JoinMode == MoneyOffJoinMode.Shop && x.JoinType == MoneyOffJoinType.AllShop && !dtos.ContainsKey(item.ID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                        else if (x.JoinMode == MoneyOffJoinMode.Shop && x.JoinType == MoneyOffJoinType.PartShop && x.Items.Select(t => t.ShopId).Contains(item.ShopID) && !dtos.ContainsKey(item.ID))
                        {
                            if (item.ShopID == RepositoryConfig.VirtulShopID) { continue; }
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                        else if (x.JoinMode == MoneyOffJoinMode.Product && x.JoinType == MoneyOffJoinType.ApplyProduct && x.Items.Select(t => t.ProductId).Contains(item.ID) && !dtos.ContainsKey(item.ID))
                        {
                            //仅选择商品时支持公共商品库商品
                            dtos.Add(item.ID, new List<ProductPriceDTO>());
                            dtos[item.ID].Add(new ProductPriceDTO
                            {
                                Type = ShoppingMall.Enum.PromotionCatetory.MoneyOff,
                                RefId = act.ID
                            });
                        }
                    }

                }
            }
            return dtos;
        }


        /// <summary>
        /// 获取商品参与优惠券活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetCouponPrice(UnitOfWork work, long mallId, List<long> productIds, bool isUsePcl)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            List<ProductSpec> productSpecs = new List<ProductSpec>();
            var products = work.ProductRep.GetList(x => (x.MallID == mallId || (x.MallID == 0 && x.ProductSource == ProductSource.PublicProduct && isUsePcl))
               && productIds.Contains(x.ID)).Select(x => new
               {
                   x.ID,
                   x.ShopID,
                   x.MallID
               }).ToList();
            var couponListForShopIds = GetCouponByShopId(mallId);
            var couponActIds = couponListForShopIds.Select(x => x.Item2).ToList();
            var discountCouponList = discountCouponReceiveRep.GetList(x => couponActIds.Contains(x.DiscountCouponID) && x.MallID == mallId && x.ReceiveStatus == DiscountCouponReceiveStatus.Available);
            foreach (var tup in couponListForShopIds)
            {
                //无投放记录的不展示标签
                if (!discountCouponList.Exists(x => x.DiscountCouponID == tup.Item2))
                {
                    continue;
                }
                foreach (var item in products)
                {
                    if (dtos.ContainsKey(item.ID)) continue;

                    if (!ProductCommonBusiness.GetInstance.CheckCouponPromotion(tup.Item1, item.ShopID, item.ID, tup.Item3, tup.Item4))
                    {
                        continue;
                    }
                    dtos.Add(item.ID, new List<ProductPriceDTO>());
                    dtos[item.ID].Add(new ProductPriceDTO
                    {
                        Type = PromotionCatetory.Promotion,
                        RefId = tup.Item2
                    });
                }
            }
            return dtos;
        }

        /// <summary>
        /// 获取券 可使用商户
        /// item1 券类型
        /// item2 活动Id
        /// item3 适用商户
        /// item4 适用商品
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public List<Tuple<CouponVerificationType, long, List<long>, List<long>>> GetCouponByShopId(long mallID)
        {
            var list = new List<Tuple<CouponVerificationType, long, List<long>, List<long>>>();
            // 领取券的条件是：活动已经上线 并且确认投放
            var DiscountCouponList = discountCouponRep.GetList(o => o.MallID == mallID && o.DiscountCouponStatus == DiscountCouponStatus.Online);

            var cvrSearchList = DiscountCouponList.Select(o => new GetCouponRuleList_In
            {
                CVRID = o.CouponID
            }).ToList();
            if (cvrSearchList != null && cvrSearchList.Count > 0)
            {
                var couponResponse = Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponRuleList(new GetCouponRuleListParam { GetCouponRuleInList = cvrSearchList });
                if (couponResponse.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
                {
                    foreach (var item in couponResponse.Data.GetCouponRuleOutList)
                    {
                        var discountCoupon = DiscountCouponList.FirstOrDefault(x => x.CouponID == item.ID);
                        CouponVerificationType type = 0;
                        switch (item.Verification)
                        {
                            case Mc.CouponCenter.Enum.VerificationType.None:
                            case Mc.CouponCenter.Enum.VerificationType.NotVerification:
                                type = 0;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.MallVerification:
                                type = CouponVerificationType.MallVerification;
                                break;
                            case Mc.CouponCenter.Enum.VerificationType.ShopVerification:
                                type = CouponVerificationType.ShopVerification;
                                break;
                            default:
                                type = 0;
                                break;
                        }
                        if (type == 0)
                        {
                            continue;
                        }
                        list.Add(new Tuple<CouponVerificationType, long, List<long>, List<long>>(type
                            , discountCoupon.ID
                            , item.Verification == Mc.CouponCenter.Enum.VerificationType.ShopVerification ? item.JoinShopList.Select(o => o.ID).ToList() : new List<long>()
                            , discountCoupon.SupportProduct ? discountCoupon.SkuList.Select(x => x.ProductID).Distinct().ToList() : new List<long>()
                            ));
                    }
                }

            }

            return list;
        }



        /// <summary>
        /// 获取商品参与勋章优惠活动
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetMedaPrice(UnitOfWork work, long mallId, List<long> productIds)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var products = work.ProductRep.GetList(x => x.MallID == mallId && productIds.Contains(x.ID) && x.ShopID != RepositoryConfig.VirtulShopID)
                  .Select(x => new
                  {
                      x.ID,
                      x.ShopID,
                      x.MallID
                  }).ToList();
            var shopIds = products.Select(x => x.ShopID).ToList();
            var memberAvtivities = memberActivityRep.GetList((x => x.Status != Mallcoo.Lib.Enum.Status.Deleted
              && x.MallID == mallId && x.EndTime > DateTime.Now && x.IsOnline && x.BeginTime < DateTime.Now));
            foreach (var act in memberAvtivities)
            {
                foreach (var product in products)
                {
                    if (dtos.ContainsKey(product.ID)) { continue; }
                    if (act.JoinType == MedalJoinType.Shop && act.JoinItems.FirstOrDefault(x => x.ShopId == product.ShopID) != null)
                    {
                        dtos.Add(product.ID, new List<ProductPriceDTO>());
                        dtos[product.ID].Add(new ProductPriceDTO
                        {
                            Type = PromotionCatetory.Medal,
                            RefId = act.ID
                        });
                    }
                    else if (act.JoinType == MedalJoinType.Product && act.JoinItems.FirstOrDefault(x => x.ProductId == product.ID) != null)
                    {
                        dtos.Add(product.ID, new List<ProductPriceDTO>());
                        dtos[product.ID].Add(new ProductPriceDTO
                        {
                            Type = PromotionCatetory.Medal,
                            RefId = act.ID
                        });
                    }

                }
            }
            return dtos;
        }

        /// <summary>
        /// 分销推广
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Dictionary<long, List<ProductPriceDTO>> GetDisPrice(long mallId, List<long> productIds)
        {
            var dtos = new Dictionary<long, List<ProductPriceDTO>>();
            var disItems = DistributionBusiness.GetInstance.GetValidDisItemsByPIDs(productIds);
            if (disItems == null || disItems.Count == 0)
                return dtos;

            var disItemDic = disItems.GroupBy(x => x.ProductID).ToDictionary(x => x.Key);

            foreach (var item in disItemDic)
            {
                if (dtos.ContainsKey(item.Key)) continue;
                if (productIds.Contains(item.Key))
                {
                    dtos.Add(item.Key, new List<ProductPriceDTO>());
                    dtos[item.Key].Add(new ProductPriceDTO
                    {
                        Type = PromotionCatetory.Distribution,
                        RefId = item.Value.FirstOrDefault().DAID,

                    });
                }
            }

            return dtos;
        }

        /// <summary>
        /// 获取商品的sku 编号信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        public List<GetProductSkuCodeDTO> GetProductSkuCode(long mallID, long shopID, int pageIndex = 1, int pageSize = 10)
        {

            using (UnitOfWork work = new UnitOfWork())
            {
                var products = work.ProductRep.GetList(x => x.MallID == mallID && x.ShopID == shopID && x.Status == Status.Normal).OrderByDescending(x => x.Rank);
                var prodyctSpecs = work.ProductSpecRep.GetList(x => x.MallID == mallID && x.ShopID == shopID && x.Status == Status.Normal && !string.IsNullOrEmpty(x.Code)).OrderByDescending(x => x.ID);
                var query = from a in products.AsEnumerable()
                            join b in prodyctSpecs.AsEnumerable()
                            on a.ID equals b.ProductID
                            select new GetProductSkuCodeDTO
                            {
                                ProductID = a.ID,
                                ProductName = a.Name,
                                SkuCode = b.Code,
                                SkuID = b.PropertyValueIds,
                                WineBody = b.PropertyValueNames.Split(',')[0],
                                WineRelish = b.PropertyValueNames.Split(',')[1],
                                SkuStatus = a.Status == Mallcoo.Lib.Enum.Status.Deleted || b.Status == Mallcoo.Lib.Enum.Status.Deleted ? 3 : (a.OnSaleStatus != OnSaleStatus.OnSale ? 2 : (b.IsSale ? 1 : 2))

                            };
                return query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            }
        }


        /// <summary>
        /// 分销 订货 扣库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productSkus"></param>
        /// <param name="productIds"></param>
        /// <param name="propertyValueIds"></param>
        /// <returns></returns>
        public ResponseModel DeductInventory(long mallID, string purchaseOrderNo, List<ProductSkuItem> productSkus, List<long> productIds, List<string> propertyValueIds, long operatorID, string operatorName)
        {
            var result = new ResponseModel();
            //添加并发锁
            var hadLock = rep_Redis.LockeTake(purchaseOrderNo, "YOD");
            if (!hadLock)
            {
                result.Code = -1;
                result.Message = "执行中，稍后重试";
                return result;
            }
            bool isExist = purchaseOrderRecordRep.Count(x => x.PurchaseOrderNo == purchaseOrderNo && x.RecordStatus == PurchaseOrderRecordStatusEnum.Deducted) > 0;
            if (isExist)
            {
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            bool isOk = false;
            ResponseModel<Dictionary<long, Tuple<long, int, string>>> res = new ResponseModel<Dictionary<long, Tuple<long, int, string>>>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var products = work.ProductRep.GetList(x => productIds.Contains(x.ID) && x.MallID == mallID).ToList();
                    var productSpecs = work.ProductSpecRep.GetList(x => productIds.Contains(x.ProductID) && x.MallID == mallID && x.Status == Status.Normal && x.IsSale).ToList();

                    if (products.Count < productIds.Count || productSpecs.Count < propertyValueIds.Count)
                    {
                        result.Code = -1;
                        result.Message = "参数错误";
                        rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                        return result;
                    }
                    res = CheckStock(productSkus, productSpecs);
                    if (res.Code != 1)
                    {
                        result.Code = res.Code;
                        result.Message = res.Message;
                        return result;
                    }

                    isOk = work.ProductSpecRep.StockDeduct(res.Data);

                }
            }
            catch (Exception ex)
            {

                result.Code = -1;
                result.Message = $"扣库存失败-{ex.ToString()}";
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            if (!isOk)
            {
                result.Code = -1;
                result.Message = "扣库存失败";
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            AddRecord(mallID, purchaseOrderNo, res.Data, operatorID, operatorName);
            rep_Redis.LockRelease(purchaseOrderNo, "YOD");
            return result;
        }

        /// <summary>
        /// 添加 分销订货单扣库存记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="purchaseOrderNo"></param>
        /// <param name="dict"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        private void AddRecord(long mallID, string purchaseOrderNo, Dictionary<long, Tuple<long, int, string>> dict, long operatorID, string operatorName)
        {
            var entity = new PurchaseOrderRecord(mallID, purchaseOrderNo, operatorID, operatorName, PurchaseOrderRecordStatusEnum.Deducted);

            foreach (var item in dict)
            {
                entity.Items.Add(new PurchaseOrderRecordItem
                {
                    ProductID = item.Value.Item1,
                    ProductSpecID = item.Key,
                    PropertyValueIds = item.Value.Item3,
                    Stock = item.Value.Item2
                });
            }
            purchaseOrderRecordRep.Insert(entity);
        }

        /// <summary>
        /// 库存校验
        /// </summary>
        /// <param name="productSkus"></param>
        /// <param name="productSpecs"></param>
        /// <returns></returns>
        private ResponseModel<Dictionary<long, Tuple<long, int, string>>> CheckStock(List<ProductSkuItem> productSkus, List<ProductSpec> productSpecs)
        {
            var result = new ResponseModel<Dictionary<long, Tuple<long, int, string>>>();
            result.Data = new Dictionary<long, Tuple<long, int, string>>();
            foreach (var item in productSkus)
            {
                var productSpec = productSpecs.FirstOrDefault(x => x.PropertyValueIds == item.PropertyValueIds);
                if (productSpec == null)
                {
                    result.Code = -1;
                    result.Message = "sku已下架";
                    break;
                }
                if (productSpec.StoreCount < item.Stock)
                {
                    result.Code = -1;
                    result.Message = "库存不足";
                    break;
                }
                if (result.Data.ContainsKey(productSpec.ID))
                {
                    result.Code = -1;
                    result.Message = "存在重复数据";
                    break;
                }
                result.Data.Add(productSpec.ID, new Tuple<long, int, string>(item.ProductID, item.Stock, item.PropertyValueIds));
            }
            return result;
        }


        /// <summary>
        /// 退还库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="purchaseOrderNo"></param>
        /// <param name="operatorID"></param>
        /// <param name="operatorName"></param>
        /// <returns></returns>
        public ResponseModel InventoryRecovery(long mallID, string purchaseOrderNo, List<SkuDto> skuList, long operatorID, string operatorName)
        {
            var result = new ResponseModel();
            var hadLock = rep_Redis.LockeTake(purchaseOrderNo, "YOD");
            skuList = skuList ?? new List<SkuDto>();
            if (!hadLock)
            {
                result.Code = -1;
                result.Message = "执行中，稍后重试";
                return result;
            }
            var record = purchaseOrderRecordRep.Get(x => x.MallID == mallID && x.PurchaseOrderNo == purchaseOrderNo);
            if (record == null)
            {
                result.Code = -1;
                result.Message = "扣减记录不存在";
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            Dictionary<long, Tuple<long, int, string>> dict = record.Items.ToDictionary(x => x.ProductSpecID, x => new Tuple<long, int, string>(x.ProductID, x.Stock, x.PropertyValueIds));
            //已经回退则直接返回(部分退也直接返回成功结果)
            if (record.RecordStatus == PurchaseOrderRecordStatusEnum.Recovery || record.RecordStatus == PurchaseOrderRecordStatusEnum.PartRecovery)
            {
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            if (skuList.Count > 0)
            {
                dict = new Dictionary<long, Tuple<long, int, string>>();
            }
            foreach (var item in skuList)
            {
                var skuItem = record.Items.FirstOrDefault(x => x.PropertyValueIds == item.SkuID);
                if (skuItem == null)
                {
                    result.Code = -1;
                    result.Message = $"扣减记录不存在：{item.SkuID}";
                    rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                    return result;
                }
                if (skuItem.Stock < item.Stock)
                {
                    result.Code = -1;
                    result.Message = $"返还库存超过扣时库存：{item.SkuID}";
                    rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                    return result;
                }
                skuItem.Stock -= item.Stock;
                skuItem.RecoveryStock += item.Stock;
                dict.Add(skuItem.ProductSpecID, new Tuple<long, int, string>(skuItem.ProductID, item.Stock, item.SkuID));
            }

            bool isOk = false;
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    isOk = work.ProductSpecRep.StockRecovery(dict);
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = $"扣库存失败-{ex.ToString()}";
                return result;
            }

            if (!isOk)
            {
                result.Code = -1;
                result.Message = "扣库存失败";
                rep_Redis.LockRelease(purchaseOrderNo, "YOD");
                return result;
            }
            if (skuList.Count > 0)
            {
                purchaseOrderRecordRep.UpdateOne(x => x.ID == record.ID, x => x.Set(t => t.Items, record.Items)
               .Set(t => t.RecordStatus, PurchaseOrderRecordStatusEnum.PartRecovery)
               .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, operatorName).Set(t => t.UpdatorID, operatorID));
            }
            else
            {
                purchaseOrderRecordRep.UpdateOne(x => x.ID == record.ID, x => x.Set(t => t.RecordStatus, PurchaseOrderRecordStatusEnum.Recovery)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, operatorName).Set(t => t.UpdatorID, operatorID));
            }
            rep_Redis.LockRelease(purchaseOrderNo, "YOD");
            return result;
        }

        /// <summary>
        /// 获取商品集合
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        public List<Product> GetProductList(long mallID, List<long> productIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.ProductRep.GetList(x => x.MallID == mallID && productIds.Contains(x.ID)).ToList();
            }
        }


        public List<ProductExpand> GetProductExpandList(List<long> productIds)
        {
            if (productIds == null || productIds.Count == 0)
            {
                return new List<ProductExpand>();
            }
            return productExpandRep.GetList(x => productIds.Contains(x.ProductId));
        }

        /// <summary>
        /// 获取商品列表（skp）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<PageBase<GetSpuListDto>> GetSpuList(GetSpuListRequest request)
        {
            var result = new ResponseModel<PageBase<GetSpuListDto>>();
            List<ProductRepModel> products = new List<ProductRepModel>();
            List<ProductSpecRepModel> productSpecs = new List<ProductSpecRepModel>();
            List<ProductSpecExpensesRepModel> productSpecExpenses = new List<ProductSpecExpensesRepModel>();
            //检查是否开启公共商品库
            bool includeCommon = mallConfigRep.IsUsePCLByMallID(request.MallID);
            //获取商场被禁用商户
            List<long> banShopIds = shopShowConfigRep.GetMallBanShopIds(request.MallID).Select(x => x.ShopID).ToList();
            List<long> productIds = new List<long>();
            List<GetSpuListDto> data = new List<GetSpuListDto>();
            long count = 0;
            using (UnitOfWork work = new UnitOfWork())
            {
                var tup = work.ProductRep.GetProducts(request.MallID, includeCommon, request.ShopID, request.ProductName, banShopIds, request.PageIndex, request.PageSize);
                products = tup.Item2;
                count = tup.Item1;
                productIds = products.Select(x => x.ID).ToList();
                productSpecs = work.ProductSpecRep.GetListByProductIds(request.MallID, productIds);
                List<long> specIds = productSpecs.Select(x => x.ID).ToList();
                productSpecExpenses = work.ProductSpecExpensesRep.GetSpecExpensesList(request.MallID, productIds, specIds);
            }
            var photos = photoRep.GetPhotos(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            var shopIds = products.Select(x => x.ShopID).Distinct().ToList();
            var shopList = shopShowConfigRep.GetList(x => x.MallID == request.MallID && shopIds.Contains(x.ShopID));
            var mallconfig = mallConfigRep.GetByMallID(request.MallID) ?? new MallConfig();
            data = ConvertSPUData(products, productSpecs, productSpecExpenses, shopList, photos, mallconfig.HideMarkPrice);
            result.Data = new PageBase<GetSpuListDto>()
            {
                Data = data,
                TotalCount = count
            };
            return result;
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="products"></param>
        /// <param name="productSpecs"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="shopList"></param>
        /// <param name="photos"></param>
        /// <param name="hideMarkPrice">是否展示划线价</param>
        /// <returns></returns>
        private List<GetSpuListDto> ConvertSPUData(List<ProductRepModel> products, List<ProductSpecRepModel> productSpecs, List<ProductSpecExpensesRepModel> productSpecExpenses, List<ShoppingMall.Entity.Other.ShopShowConfig> shopList, List<Photo> photos, bool hideMarkPrice)
        {
            var data = new List<GetSpuListDto>();
            foreach (var product in products)
            {
                var spec = productSpecs.OrderByDescending(x => x.IsDefault).FirstOrDefault(x => x.ProductID == product.ID);
                if (spec == null)
                {
                    continue;
                };
                ProductSpecExpensesRepModel specExpense = productSpecExpenses.Where(x => x.ProductID == product.ID && x.ProductSpecID == spec.ID).FirstOrDefault();
                if (specExpense == null)
                {
                    continue;
                }
                var shop = shopList.FirstOrDefault(x => x.ShopID == product.ShopID);
                string shopName = shop?.ShopName ?? "";
                GetSpuListDto dto = new GetSpuListDto
                {
                    ID = product.ID,
                    Name = product.Name,
                    Code = product.Code,
                    Photo = photos.FirstOrDefault(x => x.RID == product.ID)?.Url ?? "",
                    MarketPrice = hideMarkPrice ? 0 : specExpense.MarketPrice,
                    SumPrice = specExpense.SumPrice,
                    Price = specExpense.Price,
                    Bonus = specExpense.Points,
                    StoreCount = product.StoreCount,
                    ShopName = shopName,
                    ShopID = product.ShopID
                };
                data.Add(dto);
            }

            return data;
        }

        /// <summary>
        /// 星河商品信息同步
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel> ProdutcSyncForXinHe(XinHeProdutcSyncRequest request)
        {
            var entity = new XinHeProdutcSyncTask();
            entity.SkuSumPrice = request.SkuSumPrice;
            entity.SkuCostPrice = request.SkuCostPrice;
            entity.ProductName = request.ProductName;
            entity.SkuStoreCount = request.SkuStoreCount;
            entity.SkuCode = request.SkuCode;
            entity.MallID = request.MallID;
            xinHeProdutcSyncTaskRep.Insert(entity);
            return ResponseModel.Success("成功");
        }
    }
}
