using MallCoo.Framework.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Bson;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    /// <summary>
    /// 商品价格 相关
    /// </summary>
    public class ProductPriceBusiness
    {
        #region GetInstance
        private static Lazy<ProductPriceBusiness> _lazy = new Lazy<ProductPriceBusiness>(() => { return new ProductPriceBusiness(); });
        public static ProductPriceBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private ProductPriceBusiness() { }
        #endregion

        #region Init
        /// <summary>
        /// 精选商品 仓储
        /// </summary>
        ProductChosenRepository ProductChosenRep => RepositoryContainer.Resolve<ProductChosenRepository>();

        /// <summary>
        /// 批量设置公共商品售价比例记录
        /// </summary>
        private PriceScaleRecordRepository PriceScaleRecordRep => RepositoryContainer.Resolve<PriceScaleRecordRepository>();

        /// <summary>
        /// 第三方价格上浮比例 仓储
        /// </summary>
        private ThirdPartyProductRateRepository ThirdPartyProductRateRep => RepositoryContainer.Resolve<ThirdPartyProductRateRepository>();

        /// <summary>
        /// 操作日志
        /// </summary>
        private OperationLogRepo OperationLogRepo => RepositoryContainer.Resolve<OperationLogRepo>();

        private PCLProductPriceChangeTaskRepository pCLProductPriceChangeTaskRep => RepositoryContainer.Resolve<PCLProductPriceChangeTaskRepository>();

        #endregion

        #region 根据商品ID，查询价格体系
        /// <summary>
        /// 根据公共商品ID，查询指定商场的价格体系
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="productID">公共商品ID</param>
        /// <returns></returns>
        public Result<List<BusinessModel.GetPubSpecInfoByProductIDModel>> GetPubSpecInfoByProductID(long mallID, long productID)
        {
            Result<List<GetPubSpecInfoByProductIDModel>> result = new Result<List<GetPubSpecInfoByProductIDModel>>();

            #region 基础参数校验
            if (mallID < 0 || productID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = CodeEnum.ParamError.GetDescription();
                return result;
            }
            #endregion

            #region 获取基本数据并校验
            Product product = null;
            List<ProductSpec> specList = null;
            List<ProductSpecExpenses> specExpensesList = null;
            using (UnitOfWork context = new UnitOfWork())
            {
                product = context.ProductRep.Get(productID);
                //if (product == null || product.ProductSource != ProductSource.PublicProduct)
                if (product == null)
                {
                    result.Code = CodeEnum.Error;
                    //result.Message = "未找到对应商品或该不属于猫酷商品库中的商品";
                    result.Message = "未找到对应商品";
                    return result;
                }

                specList = context.ProductSpec.GetListByProductID(productID).ToList();
                if (specList == null || specList.Count == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到对应的规格信息";
                    return result;
                }
                specExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(mallID, productID, specList.Select(x => x.ID)).ToList();
            }
            #endregion

            #region 结果集拼接
            result.Data = new List<GetPubSpecInfoByProductIDModel>();
            foreach (var spec in specList)
            {
                ProductSpecExpenses specExpenses = specExpensesList.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                result.Data.Add(new GetPubSpecInfoByProductIDModel()
                {
                    ProductSpecExpensesID = specExpenses.ID,
                    MarketPrice = specExpenses.MarketPrice,
                    SumPrice = specExpenses.SumPrice,
                    Price = specExpenses.Price,
                    Points = specExpenses.Points,
                    SkuName = spec.PropertyValueNames,
                    CostPrice = specExpenses.CostPrice

                });
            }
            #endregion

            return result;
        }
        #endregion

        #region 调整某个商场下对应公共商品配置的价格体系
        /// <summary>
        /// 调整某个商场下对应公共商品配置的价格体系
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="currentCMSUser">当前操作用户</param>
        /// <returns></returns>
        public Result AdjustPrice(AdjustPriceRequest request, CMSUserSModel currentCMSUser)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.ProductID <= 0 || request.AdjustPriceInfoList == null || request.AdjustPriceInfoList.Count == 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            Product product = null;
            using (UnitOfWork context = new UnitOfWork())
            {
                product = context.ProductRep.Get(request.ProductID);
            }
            if (product == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未找到商品数据，无法调整售价";
                return result;
            }
            foreach (var priceInfo in request.AdjustPriceInfoList)
            {
                if (priceInfo.Price < 0 || priceInfo.Points < 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = string.Format("“{0}”的售价不能小于 0", priceInfo.SkuName);
                    return result;
                }
                if (priceInfo.SumPrice < 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = string.Format("“{0}”的销售价不能小于 0", priceInfo.SkuName);
                    return result;
                }
               
                if (priceInfo.MarketPrice > 0 && priceInfo.MarketPrice <= priceInfo.SumPrice && product.ProductPlatform != ProductPlatformEnum.ChengQuan_Tel)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = string.Format("“{0}”售价不能高于划线价", priceInfo.SkuName);
                    return result;
                }
                if (priceInfo.MarketPrice < 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = string.Format("“{0}”的划线价不能小于 0", priceInfo.SkuName);
                    return result;
                }
                if (product.ProductSource3TP == ProductSource3TP.ChengQuan && priceInfo.MarketPrice <= 0)
                {
                    result.Code = CodeEnum.ParamError;
                    result.Message = string.Format("“{0}”的划线价不能小于 0或者为空", priceInfo.SkuName);
                    return result;
                }
            }
            #endregion

            #region 基本数据获取及校验

            #region 获取配置的商品金额与积分的转换比例
            var mallConfigResult = MallConfigBusiness.GetInstance.Get(request.MallID);
            if (mallConfigResult.Data == null)
            {
                mallConfigResult.Data = new Entity.MallConfig();
            }
            #endregion

            List<ProductSpecExpenses> specExpensesList = null;
            using (UnitOfWork context = new UnitOfWork())
            {
                List<ProductSpec> specList = context.ProductSpec.GetListByProductID(request.ProductID).ToList();
                if (product == null || (product.ProductSource != ProductSource.PublicProduct && request.SourceForm != AdjustSourceForm.shop) || specList == null || specList.Count == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到商品数据或该商品不属于猫酷商品库的商品，无法调整售价";
                    return result;
                }
                specExpensesList = context.ProductSpecExpenses.GetListBySpecIDs(request.MallID, request.ProductID, specList.Select(x => x.ID)).ToList();
                if (specExpensesList == null || specExpensesList.Count == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "未找到商品数据或该商品不属于猫酷商品库的商品，无法调整售价";
                    return result;
                }

                //用户输入“需支付”校验及修改
                result = SpecCheck(request, mallConfigResult.Data, product, specList, specExpensesList, currentCMSUser, context);
            }

            #endregion

            //加入操作日志，记录修改动态
            OperationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "AdjustPrice_" + request.ProductID, 2, null, request.AdjustPriceInfoList);

            return result;
        }

        #region 用户输入“需支付”校验及修改
        /// <summary>
        /// 用户输入“需支付”校验
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="mallConfig">商场基础配置</param>
        /// <param name="specExpensesList"></param>
        /// <param name="currentCMSUser">当前操作用户</param>
        /// <param name="context">mysql数据库上下文</param>
        /// <returns></returns>
        private Result SpecCheck(AdjustPriceRequest request, MallConfig mallConfig, Product product, List<ProductSpec> specList
            , List<ProductSpecExpenses> specExpensesList, CMSUserSModel currentCMSUser, UnitOfWork context)
        {
            Result result = new Result();

            if (specExpensesList == null || specExpensesList.Count == 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "未找到商品数据或该商品不属于猫酷商品库的商品，无法调整售价";
                return result;
            }
            List<long> updatePriceSkuIds = new List<long>();
            foreach (var spec in specList)
            {
                var specExpenses = specExpensesList.FirstOrDefault(x => x.ProductSpecID == spec.ID);
                var specPriceInfo = request.AdjustPriceInfoList.FirstOrDefault(x => x.ProductSpecExpensesID == specExpenses.ID);

                #region 价格及积分检查
                Tuple<bool, string> checkResult = Web.Util.ProductHelper.CheckPoint(mallConfig.ProductMoney, mallConfig.ProductBonus, (request.SourceForm == AdjustSourceForm.mall ? specPriceInfo.SumPrice : specExpenses.SumPrice), specPriceInfo.Price, specPriceInfo.SkuName, specPriceInfo.Points);
                if (!checkResult.Item1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = checkResult.Item2;
                    return result;
                }
                #endregion
                if (specExpenses.MarketPrice != specPriceInfo.MarketPrice || specExpenses.SumPrice != specPriceInfo.SumPrice)
                {
                    updatePriceSkuIds.Add(spec.ID);
                }
                #region 修改对应规格的“需支付价格”和“需支付积分”
                specExpenses.Price = specPriceInfo.Price;
                specExpenses.Points = specPriceInfo.Points;
                if (request.SourceForm == AdjustSourceForm.mall)
                {
                    specExpenses.SumPrice = specPriceInfo.SumPrice;
                    if (product.ProductPlatform != ProductPlatformEnum.ChengQuan_Tel)
                    {
                        specExpenses.MarketPrice = specPriceInfo.MarketPrice;
                    }
                }
                specExpenses.UpdateTime = DateTime.Now;
                specExpenses.Updator = currentCMSUser.Name;
                specExpenses.UpdatorID = currentCMSUser.ID;
                context.ProductSpecExpenses.Update(specExpenses);
                context.ProductSpecExpenses.Save();
                #endregion

                #region 修改对应的商品默认价格和精选商品价格

                if (spec.IsDefault)
                {
                    product.Price = specExpenses.Price;
                    product.Bonus = specExpenses.Points;
                    //会影响公共层的商品主表上的划线加
                    if (request.SourceForm == AdjustSourceForm.mall && product.ProductSource != ProductSource.PublicProduct && product.ProductSource != ProductSource.GroupPublicProduct)
                    {
                        product.MarketPrice = specPriceInfo.MarketPrice;
                    }
                    //如实公共库的商品 商场层操作不做调整
                    if (product.MallID == request.MallID)
                    {
                        context.ProductRep.Update(product);
                        context.ProductRep.Save();
                    }
                    //修改对应的精选商品价格--如公共库精选已经同步到每个商场
                    ProductChosenRep.UpdateByProduct(request.MallID, product);
                }
                #endregion
            }

            ShopProductBusiness.GetInstance.AddMsgPool(product, new List<ProductSpec>(), updatePriceSkuIds);

            result.Message = "操作成功";
            return result;
        }
        #endregion

        #endregion

        #region 批量修改公共商品价格
        /// <summary>
        /// 批量修改公共商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result<int, int> BatchChangePrice(BatchChangePriceRequest request, CMSUserSModel currentCMSUser)
        {
            Result<int, int> result = new Result<int, int>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || (request.Scale < 0 && request.ScaleType == ScaleType.Point) || request.Scale > 1000 || request.Scale <= -100)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数有误";
                return result;
            }
            #endregion

            #region 商场基础配置获取
            Result<MallConfig> mallConfigResult = MallConfigBusiness.GetInstance.Get(request.MallID);
            if (mallConfigResult.Data == null) { mallConfigResult.Data = new MallConfig(); }
            #endregion

            if (!mallConfigResult.Data.IsUsePCL)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前没有开启同步公共商品库商品";
                return result;
            }
            //记录 批量修改比例设置
            AddPriceScaleRecord(request, currentCMSUser);
            using (UnitOfWork context = new UnitOfWork())
            {
                //获取所有的 公共商品
                IEnumerable<Product> _productList = context.ProductRep.GetList(x => x.ProductSource == ProductSource.PublicProduct
                                                               && x.OnSaleStatus == OnSaleStatus.OnSale
                                                               && x.Status == Mc.Mall.Enum.Status.Normal);
                if (request.ChannelID > 0)
                {
                    _productList = _productList.Where(A => A.ChannelID == request.ChannelID);
                }
                //不支持享库存调整价格 仅支持调整积分
                List<Product> productList = request.ScaleType == ScaleType.SumPrice ? _productList.Where(x => x.ProductSource3TP != ProductSource3TP.XKCUN).ToList() : _productList.ToList();

                if (productList == null || productList.Count == 0) { return result; }
                var channelIds = productList.Select(x => x.ChannelID).Distinct().ToList();
                //获取所有渠道销售价调整比例
                var sumPriceScaleList = new List<PriceScaleRecord>();
                if (request.ScaleType == ScaleType.SumPrice)
                    sumPriceScaleList = PriceScaleRecordRep.GetListByChannelID(request.MallID, channelIds, ScaleType.Point);
                #region 所有公共商品的价格体系处理
                //公共商品数据可能较多，分页处理
                int pageSize = 100, pageIndex = 1;
                while (true)
                {
                    //获取属于此商场下，针对所有公共商品配置的价格体系
                    List<Product> pageProductList = productList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                    pageIndex++;
                    if (pageProductList == null || pageProductList.Count == 0) { break; }
                    result.Data += pageProductList.Count;

                    var productIDs = pageProductList.Select(x => x.ID);
                    List<ProductSpec> specList = context.ProductSpec.GetList(x => productIDs.Contains(x.ProductID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                    if (specList == null || specList.Count == 0) { continue; }
                    var specIDs = specList.Select(x => x.ID);
                    var rawsSpecExpensesList = context.ProductSpecExpenses.GetList(x => x.MallID == 0 && productIDs.Contains(x.ProductID) && specIDs.Contains(x.ProductSpecID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                    List<ProductSpecExpenses> specExpensesList = context.ProductSpecExpenses.GetList(x => x.MallID == request.MallID && productIDs.Contains(x.ProductID) && specIDs.Contains(x.ProductSpecID) && x.Status == Mc.Mall.Enum.Status.Normal).ToList();
                    if (specList == null || specList.Count == 0 || specExpensesList == null || specExpensesList.Count == 0) { continue; }
                    Dictionary<long, ProductSpec> spec_Dic = specList.ToDictionary(x => x.ID);
                    result.Data2 += specList.Count;

                    #region 根据设置的比例，重新计算价格
                    foreach (var specExpenses in specExpensesList)
                    {
                        Tuple<decimal, decimal> getPointTup = null;
                        //调整售价上浮比例
                        if (request.ScaleType == ScaleType.SumPrice)
                        {
                            decimal changePrice = (specExpenses.CostPrice ?? 0) + Math.Floor((specExpenses.CostPrice ?? 0) * Convert.ToDecimal(request.Scale)) / 100;
                            specExpenses.SumPrice = changePrice < (decimal)0.01 ? (decimal)0.01 : changePrice;
                            var rawsSpecExpense = rawsSpecExpensesList.FirstOrDefault(x => x.ProductSpecID == specExpenses.ProductSpecID) ?? new ProductSpecExpenses();

                            var product = pageProductList.FirstOrDefault(x => x.ID == specExpenses.ProductID);
                            if (product.ProductSource3TP == ProductSource3TP.ChengQuan && product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel)
                            {
                                specExpenses.MarketPrice = rawsSpecExpense.MarketPrice;
                            }
                            else
                            {
                                specExpenses.MarketPrice = rawsSpecExpense.MarketPrice + Math.Floor(rawsSpecExpense.MarketPrice * Convert.ToDecimal(request.Scale)) / 100;
                            }

                            var scale = Convert.ToDecimal(sumPriceScaleList.OrderByDescending(x => x.CreateTime).FirstOrDefault(x => x.ChannelID == product.ChannelID && x.ScaleType == ScaleType.Point)?.Scale ?? 0);
                            getPointTup = ProductHelper.GetPointByScale(mallConfigResult.Data.ProductMoney, mallConfigResult.Data.ProductBonus, specExpenses.SumPrice, Convert.ToDouble(scale));
                        }
                        else
                        {
                            getPointTup = ProductHelper.GetPointByScale(mallConfigResult.Data.ProductMoney, mallConfigResult.Data.ProductBonus, specExpenses.SumPrice, request.Scale);
                        }
                        specExpenses.Price = getPointTup.Item1;
                        specExpenses.Points = getPointTup.Item2;
                        specExpenses.UpdateTime = DateTime.Now;
                        specExpenses.Updator = currentCMSUser.Name;
                        specExpenses.UpdatorID = currentCMSUser.ID;
                        context.ProductSpecExpenses.Update(specExpenses);

                        #region 修改对应的精选商品价格
                        ProductSpec spec = spec_Dic[specExpenses.ProductSpecID];
                        if (spec.IsDefault)
                        {
                            ProductChosenRep.UpdatePriceByProductID(request.MallID, spec.ProductID, specExpenses.Points, specExpenses.MarketPrice, specExpenses.Price);
                        }
                        #endregion
                    }
                    #endregion

                    context.ProductSpecExpenses.Save();

                    if (request.ScaleType == ScaleType.SumPrice)
                    {
                        foreach (var product in pageProductList)
                        {
                            var productSpecList = specList.Where(x => x.ProductID == product.ID).ToList();
                            ShopProductBusiness.GetInstance.AddMsgPool(product, new List<ProductSpec>(), productSpecList.Select(x => x.ID).ToList());
                        }

                    }
                }
                #endregion
            }

            return result;
        }

        #region 记录批量修改比例设置
        /// <summary>
        /// 记录批量修改比例设置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private void AddPriceScaleRecord(BatchChangePriceRequest request, CMSUserSModel currentCMSUser)
        {
            var list = PriceScaleRecordRep.GetList(x => x.MallID == request.MallID && x.ChannelID == request.ChannelID && x.ScaleType == request.ScaleType);
            //保存当前渠道 数据
            PriceScaleRecord priceScaleRecord = SavePriceScaleRecord(list, request, currentCMSUser);

            //如果是全部渠道修改批量改价，则需要将其他所有渠道的最新一条记录的值更新为修改值
            if (request.ChannelID == -2)
            {
                SavePriceScaleRecordBatch(request, currentCMSUser);
            }
        }

        /// <summary>
        /// 修改单个渠道调价比例
        /// </summary>
        /// <param name="list"></param>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private PriceScaleRecord SavePriceScaleRecord(List<PriceScaleRecord> list, BatchChangePriceRequest request, CMSUserSModel currentCMSUser)
        {
            if (list.Count == 0)
            {
                PriceScaleRecord priceScaleRecord = new PriceScaleRecord()
                {
                    MallID = request.MallID,
                    ChannelID = request.ChannelID,
                    Scale = request.Scale,
                    CreateTime = DateTime.Now,
                    Creator = currentCMSUser.Name,
                    CreatorID = currentCMSUser.ID,
                    ScaleType = request.ScaleType,
                    UpdateTime = DateTime.Now,
                    Updator = currentCMSUser.Name,
                    UpdatorID = currentCMSUser.ID
                };
                PriceScaleRecordRep.Insert(priceScaleRecord);
                //加入操作日志，记录修改动态
                OperationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "PriceScaleRecord", 1, null, priceScaleRecord);

                return priceScaleRecord;
            }
            else
            {
                var info = list.OrderByDescending(x => x.CreateTime).FirstOrDefault();
                var m = info.ToBsonDocument();
                info.Scale = request.Scale;
                info.UpdateTime = DateTime.Now;
                info.Updator = currentCMSUser.Name;
                info.UpdatorID = currentCMSUser.ID;
                PriceScaleRecordRep.UpdateOne(x => x.ID == info.ID, x => x.Set(t => t.Scale, request.Scale)
                         .Set(t => t.UpdateTime, DateTime.Now)
                         .Set(t => t.Updator, currentCMSUser.Name)
                         .Set(t => t.UpdatorID, currentCMSUser.ID));

                //加入操作日志，记录修改动态
                OperationLogRepo.AddLog(request.MallID, currentCMSUser.ID, currentCMSUser.Name, "PriceScaleRecord", 2, m, info);


                //删除多余数据
                var ids = list.Where(x => x.ID != info.ID).Select(x => x.ID).ToList();
                if (ids.Count > 0)
                {
                    PriceScaleRecordRep.DeleteMany(x => ids.Contains(x.ID));
                }
                return info;
            }

        }

        /// <summary>
        /// 修改全部渠道调价比例
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        private void SavePriceScaleRecordBatch(BatchChangePriceRequest request, CMSUserSModel currentCMSUser)
        {
            var list = PriceScaleRecordRep.GetList(x => x.MallID == request.MallID && x.ChannelID != -2 && x.ScaleType == request.ScaleType);
            var allChannels = ProductChannelBusiness.GetInstance.GetList(new ProductChannelSearch() { PageSize = 999 }).Data.ProductChannels;
            foreach (var channel in allChannels)
            {
                BatchChangePriceRequest request1 = new BatchChangePriceRequest
                {
                    ChannelID = channel.ID,
                    MallID = request.MallID,
                    Scale = request.Scale,
                    ScaleType = request.ScaleType
                };
                SavePriceScaleRecord(list.Where(x => x.ChannelID == channel.ID).ToList(), request1, currentCMSUser);
            }
        }
        #endregion

        #endregion

        #region 对接JD商品  BatchChange3TPPrice

        /// <summary>
        /// 获取PCL层按渠道上浮调价第三方商品的比例
        /// </summary>
        /// <param name="channelID"></param>
        /// <returns></returns>
        public Result<ThirdPartyProductRate> GetChannelScale(long channelID)
        {
            Result<ThirdPartyProductRate> result = new Result<ThirdPartyProductRate>() { };
            result.Data = ThirdPartyProductRateRep.GetByChannelID(channelID);
            if (result.Data == null)
            {
                ///默认10%
                result.Data = new ThirdPartyProductRate() { ChannelID = channelID, Scale = 10 };
            }

            return result;
        }

        /// <summary>
        /// 批量第三方渠道商品价格
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result BatchChange3TPPrice(BatchChange3TPPriceRequest request, CMSUserSModel currentCMSUser)
        {
            Result result = new Result();

            #region 基础参数校验
            if (request == null || request.ChannelID <= 0 || request.Scale < 0 || request.Scale > 100)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = result.Code.GetDescription();
                return result;
            }
            #endregion

            //记录 批量修改比例设置
            bool isUpd = AddThirdPartyProductRate(request, currentCMSUser);
            result.Message = isUpd ? "正在调整中，预计30分钟内调整完成，请稍后查看" : "无调整变化，无需更新";
            return result;
        }


        #region 记录第三方渠道价格上浮调整

        /// <summary>
        /// 添加价格变更任务
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        private void SaveChangePriceTask(BatchChange3TPPriceRequest request, CMSUserSModel currentCMSUser)
        {
            var entity = new PCLProductPriceChangeTask();
            entity.ChannelID = request.ChannelID;
            entity.Scale = request.Scale;
            entity.CreateTime = DateTime.Now;
            entity.Creator = currentCMSUser.Name;
            entity.CreatorID = currentCMSUser.ID;
            pCLProductPriceChangeTaskRep.Insert(entity);
        }


        /// <summary>
        /// 记录第三方渠道价格上浮调整
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private bool AddThirdPartyProductRate(BatchChange3TPPriceRequest request, CMSUserSModel currentCMSUser)
        {
            var _thirdPartyProductRate = ThirdPartyProductRateRep.Get(x => x.ChannelID == request.ChannelID, sortExp: x => x.CreateTime, sortType: SortType.Descending);
            ThirdPartyProductRate thirdPartyProductRate = new ThirdPartyProductRate()
            {
                ChannelID = request.ChannelID,
                Scale = request.Scale,
                CreateTime = DateTime.Now,
                Creator = currentCMSUser.Name,
                CreatorID = currentCMSUser.ID
            };
            ThirdPartyProductRateRep.Insert(thirdPartyProductRate);
            SaveChangePriceTask(request, currentCMSUser);
            return true;
        }
        #endregion

        #endregion

        public void DelteTask(long id)
        {
            pCLProductPriceChangeTaskRep.UpdateOne(x => x.ID == id, t => t.Set(x => x.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.ExecuteFail));
        }
    }
}
