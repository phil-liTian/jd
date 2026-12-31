using Mall.Entity;
using Mc.Mall.Enum;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom.YOD;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.BatchCustom;
using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.ClientApp.Repository.Mongo.BatchCustom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Request;
using ShoppingMall.ClientApp.ServiceModel.BatchCustom.Response;
using ShoppingMall.ClientApp.ServiceModel.SModel;
using ShoppingMall.ContractModel.Custom.dto;
using ShoppingMall.Entity;
using ShoppingMall.Entity.BatchCustom;
using ShoppingMall.Entity.Coupon;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using TransactionOptions = System.Transactions.TransactionOptions;

namespace ShoppingMall.ClientApp.Business.BatchCustom
{
    /// <summary>
    /// 批量定制订单
    /// </summary>
    public class BatchCustomOrderBusiness
    {
        #region GetInstance
        private static Lazy<BatchCustomOrderBusiness> _instance = new Lazy<BatchCustomOrderBusiness>(() => new BatchCustomOrderBusiness());

        public static BatchCustomOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 批量定制配置
        /// </summary>
        BatchCustomConfigRepository batchCustomConfigRep => RepositoryContainer.Resolve<BatchCustomConfigRepository>();

        /// <summary>
        /// 定制活动
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// redis 仓储
        /// </summary>
        OrderRepository_Redis orderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 优惠规则表
        /// </summary>
        DiscountCouponRepository discountCouponRep => RepositoryContainer.Resolve<DiscountCouponRepository>();


        /// <summary>
        /// 批量定制 - 订单优惠明细
        /// </summary>
        BCOrderPromotionDetailRepository bcOrderPromotionDetailRep => RepositoryContainer.Resolve<BCOrderPromotionDetailRepository>();


        /// <summary>
        /// 分账支付相关信息
        /// </summary>
        DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        /// <summary>
        /// 用户发票信息
        /// </summary>
        UserInvoiceRepository userInvoiceRep => RepositoryContainer.Resolve<UserInvoiceRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository invoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();

        OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        BatchCustomOrderCancelTaskRepository batchCustomOrderCancelTaskRep => RepositoryContainer.Resolve<BatchCustomOrderCancelTaskRepository>();


        BatchCustomDrpRepository batchCustomDrpRepository => RepositoryContainer.Resolve<BatchCustomDrpRepository>();

        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>

        CustomActivityRepository CustomActRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 定制商品配置
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 自动退还积分任务表
        /// </summary>
        BonusReturnTaskRepository BonusReturnTaskRep => RepositoryContainer.Resolve<BonusReturnTaskRepository>();

        DrpReturnStockTaskRepository drpReturnStockTaskRep => RepositoryContainer.Resolve<DrpReturnStockTaskRepository>();

        /// <summary>
        /// 订单redis仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 批量下单自动退款任务
        /// </summary>
        BCOrderRefundTaskRepository bCOrderRefundTaskRep => RepositoryContainer.Resolve<BCOrderRefundTaskRepository>();


        BCOrderInvoiceRepository bCOrderInvoiceRep => RepositoryContainer.Resolve<BCOrderInvoiceRepository>();

        BatchCustomOrderEventRepository batchCustomOrderEventRep=> RepositoryContainer.Resolve<BatchCustomOrderEventRepository>();
        #endregion

        #region 订单确认

        /// <summary>
        /// 订单确认信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Result<List<BCOrderConfirmProductSModel>, int>> OrderConfirm(BCOrderConfirmRequest request, long mid, long uid)
        {
            int customDays = 0;
            var result = new Result<List<BCOrderConfirmProductSModel>, int>();

            var busResult = GetProductWithSpec(request, uid, out customDays);
            if (busResult.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = busResult.Message;
                return result;
            }
            var itemModelSortDict = busResult.Data;

            //获取商品属性值
            var pValuesResult = GetProductPropertyValues(itemModelSortDict.Values.Select(x => x.ProductID).Distinct().ToList());
            var ProductPropertyValueDict = pValuesResult.Data;


            List<long> productIDs = itemModelSortDict.Distinct(x => x.Value.ProductID + x.Value.PropertyValueIds).Select(x => x.Value.ProductID).ToList();
            List<string> propertyValueIdss = itemModelSortDict.Select(x => x.Value.PropertyValueIds).Distinct().ToList();

            // 商品项目（在此处没有管商品运费）
            var _productList = ProductBusiness.GetInstance.GetListByProductIDs(mid, productIDs, propertyValueIdss);
            if (_productList == null)
            {
                result.Code = CodeEnum.ItemNotExist;
                result.Message = "商品已经删除或下架,获取商品信息失败";
                return result;
            }
            List<BCOrderConfirmProductSModel> sModels = new List<BCOrderConfirmProductSModel>();
            foreach (var item in _productList)
            {
                var sku = request.SkuList.FirstOrDefault(x => x.PropertyValueIds == item.ProductSpec.Item1.PropertyValueIds);
                BCOrderConfirmProductSModel sModel = new BCOrderConfirmProductSModel();
                sModel.ShopID = item.Product.ShopID;
                sModel.ProductImage = item.ImgUrl;
                sModel.ProductID = item.Product.ID;
                sModel.ProductName = item.Product.Name;
                sModel.ProductSpecID = item.ProductSpec.Item1.ID;
                sModel.PropertyValueIds = item.ProductSpec.Item1.PropertyValueIds;
                sModel.PropertyValueNames = item.ProductSpec.Item1.PropertyValueNames;
                sModel.Quantity = sku.Quantity;
                sModel.ProductSpecPrice = item.ProductSpec.Item2.Price;
                sModel.ProductSpecBonus = item.ProductSpec.Item2.Points;
                sModel.SumPrice = item.ProductSpec.Item2.SumPrice;
                sModel.MarketPrice = item.ProductSpec.Item2.MarketPrice;
                sModel.ExpensesType = item.Product.ExpensesType;
                sModel.IsOpenCLDiscount = item.Product.IsOpenCLDiscount;
                sModel.ProductSpecPrice2 = item.ProductSpec.Item2.Price;
                sModel.ProductSpecBonus2 = item.ProductSpec.Item2.Points;
                sModel.DiscountPrice = 0;
                sModel.DiscountBonus = 0;
                sModel.DiscountRate = 0;
                sModel.Stock = item.ProductSpec.Item1.StoreCount;
                sModels.Add(sModel);
            }
            if (sModels.Exists(t => t.Quantity > t.Stock))
            {
                List<SpecSModel> specList = (from a in request.SkuList
                                             join b in sModels on a.PropertyValueIds equals b.PropertyValueIds
                                             select new SpecSModel
                                             {
                                                 PropertyValueIds = a.PropertyValueIds,
                                                 CurrentStock = b.Stock,
                                             }).ToList();
                await YODBusiness.GetInstance.GetAgencyStock(specList, request.MallID, busResult.Data2.ProductID, "", uid);
                var query = (from a in sModels
                             join b in specList on a.PropertyValueIds equals b.PropertyValueIds
                             where a.Quantity < b.CurrentStock
                             select a).ToList();
                if (query.Count > 0)
                {
                    result.Code = Code.CodeEnum.ProductNoStock;
                    result.Message = $"库存不足：{string.Join(";", query.Select(t => t.PropertyValueNames).ToList())}";
                    return result;
                }
            }

            result.Data = sModels;
            result.Data2 = customDays;
            return result;
        }

        /// <summary>
        /// 获取分销比例
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        /// <param name="orderConfirmProductList"></param>
        /// <returns></returns>
        public async Task<Result<decimal>> GetDistributeRate(long mallID, long uid, BCOrderConfirmRequest request, List<BCOrderConfirmProductSModel> orderConfirmProductList)
        {

            var result = new Result<decimal>();
            var productModelList = orderConfirmProductList.GroupBy(t => t.PropertyValueIds).Select(t => new InventoryProductModel
            {
                ProductID = t.FirstOrDefault().ProductID,
                Quantity = t.Sum(c => c.Quantity),
                RefSkuID = t.FirstOrDefault().PropertyValueIds,
                UserCode = ""
            }).ToList();
            var res = await DistributeRateService.GetInstance.Execute(new DistributeRateRequest
            {
                CustomerID = uid,
                ProjectID = mallID,
                UserCode = "",
                Products = productModelList,
            }, mallID, mallID.ToString());
            result.Code = res.BizCode != 1 ? CodeEnum.Error : CodeEnum.Success;
            result.Data = res?.Data?.Products.Where(x => x.DistributorInfo != null).Sum(x => x.DistributorInfo.BkgeRate) ?? 0;
            result.Data += (res.Data?.PlatformInfo?.BkgeRate ?? 0) + (res.Data?.PlatformInfo?.PkgSvcRate ?? 0) + (res.Data?.PlatformInfo?.ReBkgeRate ?? 0);
            return result;

        }

        /// <summary>
        /// 获取属性值
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="productIds"></param>
        /// <returns></returns>
        private Result<Dictionary<long, string>> GetProductPropertyValues(List<long> productIds)
        {
            var result = new Result<Dictionary<long, string>>();
            result.Data = new Dictionary<long, string>();
            using (UnitOfWork work = new UnitOfWork())
            {
                result.Data = work.ProductPropertyValueRep.GetList(x => productIds.Contains(x.ProductID) && x.Status == Status.Normal).Select(x => new
                {
                    id = x.ID,
                    name = x.Name
                }).ToList().Distinct().ToDictionary(t => t.id, t => t.name);
            }
            return result;
        }

        /// <summary>
        /// 获取用户提交页面所对应的商品及规格信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result<SortedDictionary<string, ChooseProductBModel>, CustomActivity> GetProductWithSpec(BCOrderConfirmRequest request, long uid, out int customDays)
        {
            customDays = 0;
            var result = new Result<SortedDictionary<string, ChooseProductBModel>, CustomActivity>();
            result.Data = new SortedDictionary<string, ChooseProductBModel>();

            Result<CustomActivity> checkRes = CheckParam(request);
            if (checkRes.Code != CodeEnum.Success)
            {
                result.Code = checkRes.Code;
                result.Message = checkRes.Message;
                return result;
            }
            var productIds = request.SkuList.Select(x => x.ProductID).Distinct().ToList();
            var act = checkRes.Data;

            customDays = act.EstimateTime;

            var data = new SortedDictionary<string, ChooseProductBModel>();
            foreach (var item in request.SkuList)
            {
                string key = string.Format("{0}_{1}", item.ProductID, item.PropertyValueIds);

                if (result.Data.ContainsKey(key))
                {
                    result.Data[key].BuyQuantity += item.Quantity;
                }
                else
                {
                    result.Data.Add(key, new ChooseProductBModel
                    {
                        ProductID = item.ProductID,
                        PropertyValueIds = item.PropertyValueIds,
                        BuyQuantity = item.Quantity
                    });
                }
            }
            result.Data2 = act;
            return result;
        }

        /// <summary>
        /// 参数校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<CustomActivity> CheckParam(BCOrderConfirmRequest request)
        {
            Result<CustomActivity> result = new Result<CustomActivity>();
            if (request.MallID <= 1000 || request.SkuList == null || request.SkuList.Count == 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var act = CustomBusiness.GetInstance.getDefaultActivity(request.MallID, Enum.Custom.ActTypeEnum.Normal);
            if (act == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前私定活动下线，请稍后再试。";
                return result;
            }
            result.Data = act;
            if (request.SkuList.Exists(t => t.ProductID != act.ProductID))
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前商品不可定制，请重新选择";
                return result;
            }
            foreach (var item in request.SkuList)
            {
                if (item.ProductID <= 0)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "缺少参数";
                    return result;
                }
                if (string.IsNullOrWhiteSpace(item.PropertyValueIds))
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "缺少商品SkuId";
                    return result;
                }
                if (item.Quantity <= 0)
                {
                    item.Quantity = 1;
                }

            }

            return result;
        }

        #endregion


        #region 订单提交

        /// <summary>
        /// 订单提交接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="mallconfig"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result<OrderTrade, BatchCustomOrder>> OrderSubmit(BCOrderSubmitRequest request, long mallId, long uid, ShoppingMall.Entity.MallConfig mallconfig
            , User user, string completePay_Url, int pay_ExpireMintues, int cardLevel, string cardTitle, bool isRemit)
        {
            Result<OrderTrade, BatchCustomOrder> result = new Result<OrderTrade, BatchCustomOrder>();
            //1秒钟 同一个用户只能下一笔订单 强制锁
            bool lockedForce = orderRep_Redis.LockeTake(uid, "OS_FORCE", 1);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "下单中，请勿重复提交";
                return result;
            }
            DateTime nowTime = DateTime.Now;

            #region 1. 商品、规格、价格信息
            var productIds = request.ProductModelList.Select(x => x.ProductID).ToArray();
            var propertyValueIds = request.ProductModelList.Select(x => x.PropertyValueIds).ToArray();
            List<Product> productList = null;
            List<ProductSpecBModel> specList = null;
            Dictionary<string, ProductSpecBModel> specDict = null;
            List<ProductSpecExpenses> specExpensesList = null;

            using (UnitOfWork work = new UnitOfWork())
            {
                productList = work.ProductRep.GetListByIds(productIds).ToList();
                if (productList == null || productList.Count == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "您选择的商品中有还未上架或已下架的商品，请确认后重试";
                    return result;
                }

                var entity = work.ProductSpecRep.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();
                specList = Web.Util.ModelConverter.ConvertObject<List<ProductSpec>, List<ProductSpecBModel>>(entity);
                specDict = specList.ToDictionary(x => string.Format("{0}_{1}", x.ProductID, x.PropertyValueIds));
                var productSpecIds = specDict.Select(x => x.Value.ID).ToList();

                specExpensesList = work.ProductSpecExpensesRep.GetListByIdsAndExpensesType(mallId, productSpecIds).ToList();
            }

            #endregion


            #region 并发锁
            bool locked = orderRep_Redis.LockeTake(uid, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion

            //会员验证、用户userName
            var mallCardResult = OrderBusiness.GetInstance.GetCardNo(uid, mallId);
            string cardNo = mallCardResult.Data?.CardNo ?? "";
            string userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);


            var requestModel = ConvertToRequestModel(request, uid, mallId, userName, user.Mobile, completePay_Url, pay_ExpireMintues);

            //批量定制 - 订单交易 酉无忌 不走商场配置 一定是合单支付
            OrderTrade orderTradeModel = GetOrderTrade(mallId, uid, nowTime, true);

            //获取商品对应的所有商户
            var shopIds = productList.Select(x => x.ShopID).ToList();
            var shopList = ShopBusiness.GetInstance.GetListByIds(shopIds, mallId);
            if (shopList == null || shopList.Count != 1)
            {
                //目前仅支持一个商户，如果涉及多个商户，那么BatchCustomOrder需要进行拆单处理
                result.Code = CodeEnum.Error;
                result.Message = "您选择的商品中存在于多少商户，目前不支持";
                return result;
            }

            //批量定制 - 订单表
            var firstShop = shopList.FirstOrDefault();
            BatchCustomOrder batchCustomOrder = GetOrderEntity(requestModel, firstShop.ID, cardNo, cardLevel, cardTitle, user, isRemit, userName);

            //批量定制 - 订单详情
            List<BatchCustomOrderDetail> orderDetailList = new List<BatchCustomOrderDetail>();

            //库存校验
            Result checkStore = await CheckDrpStore(mallId, uid, specList, request, productList);
            if (checkStore.Code != CodeEnum.Success)
            {
                //解除并发锁
                orderRep_Redis.LockRelease(uid, "OS");
                result.Code = checkStore.Code;
                result.Message = checkStore.Message;
                return result;
            }

            //需要更新本地库存的商品ProductSpec列表<购买数量，ProductSpec>
            List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall = new List<Tuple<int, ProductSpecBModel>>();

            //订单关联的商品
            Dictionary<BatchCustomOrder, //订单             
                List<long>    //商品ID
                > orderWithItemDict = new Dictionary<BatchCustomOrder, List<long>>();

            //当前提交订单时需要的支付方式
            HavePay havePay = new HavePay();

            foreach (var productModel in request.ProductModelList)
            {
                var productSpec = specDict.GetValue(string.Format("{0}_{1}", productModel.ProductID, productModel.PropertyValueIds));

                #region 商品，规格数据校验

                //选购商品信息数据检查
                var product = productList.FirstOrDefault(i => i.ID == productModel.ProductID);
                Result productResult = OrderBusiness.GetInstance.ProductCheck(product, nowTime);
                if (productResult.Code != CodeEnum.Success)
                {
                    result.Code = productResult.Code;
                    result.Message = productResult.Message;
                    return result;
                }
                // 选购商品Spec数据检查
                OrderProductSModel _productModel = ModelConverter.ConvertObject<BCOrderProductSModel, OrderProductSModel>(productModel);
                _productModel.DeliverType = DeliverType.Logistics;
                Result productSpecResult = OrderBusiness.GetInstance.ProductSpecCheck(product, productSpec, _productModel);
                if (productSpecResult.Code != CodeEnum.Success)
                {
                    result.Code = productSpecResult.Code;
                    result.Message = productSpecResult.Message;
                    return result;
                }

                #endregion

                //获取对应商户
                var shop = shopList.FirstOrDefault(x => x.ID == product.ShopID);

                //获取选购商品售价
                var productSpecExpenses = specExpensesList.Where(x => x.ProductSpecID == productSpec.ID).FirstOrDefault();

                //扣库存分类
                specToUpdateQuaList_Mall.Add(new Tuple<int, ProductSpecBModel>(productModel.Quantity, productSpec));

                //获取订单详情实体
                var batchCustomOrderDetail = GetOrderDetailEntity(product, productSpec, batchCustomOrder, productSpecExpenses, _productModel);
                orderDetailList.Add(batchCustomOrderDetail);

                if (!orderWithItemDict.ContainsKey(batchCustomOrder))
                {
                    orderWithItemDict[batchCustomOrder] = new List<long>();
                }
                orderWithItemDict[batchCustomOrder].Add(product.ID);

                //汇总金额数据到order表
                OrderInit(batchCustomOrder, batchCustomOrderDetail);
            }

            //批量门槛值判断
            var sumPriceTotal = orderDetailList.Sum(x => x.SumPrice * x.Quantity);
            var bcConfig = BatchCustomBussiness.GetInstance.GetConfig(requestModel.MallID);
            if (bcConfig != null && bcConfig.MinAmount > 0 && sumPriceTotal < bcConfig.MinAmount)
            {
                result.Code = CodeEnum.Error;
                result.Message = "低于批量门槛值：" + bcConfig.MinAmount;
                return result;
            }

            // 券核销 并计算优惠详细信息
            var list = new PromotionDetailList();
            Result<List<OrderPromotionDetail>> promotionList = GetPromotions(requestModel, orderTradeModel, batchCustomOrder, mallconfig, orderDetailList, out list);
            if (promotionList.Code != CodeEnum.Success)
            {
                orderRep_Redis.LockRelease(requestModel.UserID, "OS");
                result.Code = promotionList.Code;
                result.Message = promotionList.Message;
                return result;
            }

            //重新计算订单主表的总金额
            GetOrderTotal(batchCustomOrder, orderDetailList, promotionList.Data);

            //汇总订单金额
            PriceSum(batchCustomOrder, orderTradeModel);

            //计算用户使用得积分, 按照实际扣减为主
            CalculateOrderBonus(request.UseBonus, batchCustomOrder, orderDetailList, mallconfig, orderTradeModel, promotionList.Data);

            //获取支付方式
            GetPayMethod(orderTradeModel, batchCustomOrder, havePay, isRemit);

            //有积分抵扣时 先判断用户积分是否充足
            var checkPointResult = OrderBusiness.GetInstance.CheckPoint(havePay, mallCardResult, request.PromotionData, orderTradeModel, uid, mallId, request.UseBonus,isCustom:true);
            if (checkPointResult.Code != CodeEnum.Success)
            {
                result.Code = checkPointResult.Code;
                result.Message = checkPointResult.Message;
                return result;
            }

            // 保存订单交易数据
            using (UnitOfWork work = new UnitOfWork())
            {
                if (isRemit)
                {
                    orderTradeModel.PayType = PayType.OfflineRemit;
                }
                orderTradeModel = work.OrderTradeRep.Insert(orderTradeModel);
                work.Save();

                if (orderTradeModel == null || orderTradeModel.ID == 0)
                {
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = CodeEnum.Error;
                    result.Message = "提交订单失败";
                    return result;
                }

                //扣库存
                Result<List<DeductModel>> inventoryRes = await InventoryReduct(requestModel, productList, specToUpdateQuaList_Mall
                    , orderTradeModel, orderDetailList, request);
                if (inventoryRes.Code != CodeEnum.Success)
                {
                    InventoryFail(orderTradeModel);
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = inventoryRes.Code;
                    result.Message = inventoryRes.Message;
                    return result;
                }

                //获取分销佣金比例 ，暂不考虑比例大于30%的情况(由于退款的情况，下单是可能小于30%，最终分账时大于30%)
                Result<ProductBkgRateModel> shareRateRes = await GetShareRate(request, requestModel.MallID, requestModel.UserID, orderDetailList, orderTradeModel, promotionList.Data, inventoryRes.Data);
                if (shareRateRes.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CustomOrderBusiness.GetInstance.CreateReturnStockTask(orderTradeModel, inventoryRes.Data,"");
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = CodeEnum.Error;
                    result.Message = "提交订单失败";
                    return result;
                }
                ProductBkgRateModel BkgRateModel = shareRateRes.Data;

                //扣库存成功
                InventorySuccess(orderTradeModel, batchCustomOrder, orderDetailList, orderWithItemDict);

                //保存优惠详情
                var bcOrderPromotionDetails = ModelConverter.ConvertObject<List<OrderPromotionDetail>, List<BCOrderPromotionDetail>>(promotionList.Data);
                SaveOrderPromotion(bcOrderPromotionDetails, orderDetailList, mallconfig);

                // 保存订单商品快照
                OrderBusiness.GetInstance.SaveOrderSnpshoot(orderTradeModel.OrderTradeNo, productList, null, null, null);

                // 创建支付单
                Result<BatchCustomDrp> cashPayResult = CreatePayOrder(BkgRateModel, orderTradeModel, orderDetailList, requestModel, havePay, nowTime, orderWithItemDict, inventoryRes.Data, isRemit);
                if (cashPayResult.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CustomOrderBusiness.GetInstance.CreateReturnStockTask(orderTradeModel, inventoryRes.Data,"");
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = cashPayResult.Code;
                    result.Message = cashPayResult.Message;
                    return result;
                }
                havePay.HaveCash = orderTradeModel.TotalAmount > 0;

                string errMessage = string.Empty;
                //如果商品是混合支付（xx元+xx积分），则必须要先创建支付单成功，若不是混合支付，则按正常流程走
                if (cashPayResult.Code == CodeEnum.Success)
                {
                    errMessage = MemberPointPay(orderTradeModel, batchCustomOrder, orderDetailList, requestModel, havePay, nowTime, true);
                }

                //不需要支付
                if (!havePay.HavePoint && !havePay.HaveCash)
                {
                    OrderNoPay(orderTradeModel, requestModel.MallID, nowTime, batchCustomOrder, orderDetailList);
                }

                //订单相关流程已经处理完成，更新所有订单的处理状态
                var orderCompleteResult = OrderComplete(requestModel.UserID, requestModel.UserName, orderTradeModel, batchCustomOrder);
                if (orderCompleteResult.Code != CodeEnum.Success)
                {
                    //还库存 任务还库存
                    CustomOrderBusiness.GetInstance.CreateReturnStockTask(orderTradeModel, inventoryRes.Data, "");
                    OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo, requestModel.promotionData);
                    result.Code = orderCompleteResult.Code;
                    result.Message = orderCompleteResult.Message;
                    return result;
                }

                if (cashPayResult.Data != null)
                {
                    batchCustomDrpRepository.Insert(cashPayResult.Data);
                }

                //发票
                SaveInvoice(orderTradeModel, requestModel.UserInvoiceId, batchCustomOrder, mallconfig);

                //无金额直接交易成功
                if (!havePay.HaveCash)
                {
                    //todo-perry: 添加支付成功事件

                    //todo-perry: 无现金支付 更新优惠明细的 OrderTime值
                    batchCustomOrderEventRep.Insert(new BatchCustomOrderEvent(batchCustomOrder.MallID, batchCustomOrder.BCOrderNo, BCOrderEvent.Payed));
                }
                orderTradeExpandRep.Insert(new OrderTradeExpand(orderTradeModel.MallID, orderTradeModel.ID, mallconfig.ProductMoney, mallconfig.ProductBonus));

                //解除并发锁
                orderRep_Redis.LockRelease(requestModel.UserID, "OS");

                //添加order未支付 15分钟后自动取消任务 （需要金额支付的情况）
                if (havePay.HaveCash)
                {
                    if (isRemit)
                    {
                        pay_ExpireMintues = (int)(PayConfigBusiness.GetInstance.GetPayConfig(mallId)?.ValidTime ?? 48) * 60;
                    }
                    AddUnPayOrderCancelTask(batchCustomOrder, pay_ExpireMintues);
                }

                result.Data = orderTradeModel;

                batchCustomOrderEventRep.Insert(new BatchCustomOrderEvent(batchCustomOrder.MallID, batchCustomOrder.BCOrderNo,BCOrderEvent.Created));

                return result;
            }
        }

        /// <summary>
        /// 获取OrderTrade
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="nowTime"></param>
        /// <param name="isOpenRebate"></param>
        /// <returns></returns>
        public OrderTrade GetOrderTrade(long mallID, long userID, DateTime nowTime, bool isOpenRebate)
        {
            OrderTrade orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = nowTime;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = 0;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = mallID;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Unpay;
            orderTradeModel.UID = userID;
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = AutoIncrementedBusiness.GetInstance.GetBatchOrderTradeNo(mallID);//编号需要先生成
            orderTradeModel.IsCombinePay = isOpenRebate;
            return orderTradeModel;
        }

        /// <summary>
        /// 订单总金额汇总
        /// </summary>
        /// <param name="batchCustomOrder"></param>
        /// <param name="orderTradeModel"></param>
        /// <returns></returns>
        public Result PriceSum(BatchCustomOrder batchCustomOrder, OrderTrade orderTradeModel)
        {
            Result result = new Result();
            //订单交易表
            orderTradeModel.SumPrice += batchCustomOrder.TotalPrice;
            orderTradeModel.TotalAmount += batchCustomOrder.TotalPrice2;

            return result;
        }

        /// <summary>
        /// Order实体赋值
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        public void OrderInit(BatchCustomOrder order, BatchCustomOrderDetail orderDetail)
        {
            //order.OrderPointsDeductionPrice += orderDetail.DiscountPrice;
            order.TotalPoints += orderDetail.SubTotalPoints;
            order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
            //销售金额
            order.TotalPrice += orderDetail.SubTotalPrice;
            order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;

        }

        /// <summary>
        /// 完成订单流程
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="errMessage"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="batchCustomOrder"></param>
        /// <returns></returns>
        public Result OrderComplete(long uid, string uName, OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder)
        {
            Result result = new Result();

            #region 完成订单流程
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.BatchCustomOrderRep.UpdateOrderStatus(batchCustomOrder.ID, batchCustomOrder.OrderProcessState, batchCustomOrder.PayType);

                    work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, uid, uName, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);

                    work.Save();
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "订单处理出错，请稍后重试";
            }
            #endregion

            return result;
        }

        /// <summary>
        /// 不需要支付处理
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="mallID"></param>
        /// <param name="nowTime"></param>
        /// <param name="batchCustomOrder"></param>
        /// <param name=""></param>
        public void OrderNoPay(OrderTrade orderTradeModel, long mallID, DateTime nowTime, BatchCustomOrder batchCustomOrder, List<BatchCustomOrderDetail> orderDetailList)
        {
            orderTradeModel.OrderPayStatus = OrderPayStatus.Payed;
            //将当前的所有订单置为已支付订单
            OrderBusiness.GetInstance.MemberPayOrderTrade(mallID, orderTradeModel.ID, orderTradeModel.OrderTradeNo, orderTradeModel.TotalPoints, orderTradeModel.OrderPayStatus, nowTime);

            OrderPayComplete(batchCustomOrder, orderDetailList);
        }

        /// <summary>
        /// 积分支付
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="batchCustomOrder"></param>
        /// <param name="requestModel"></param>
        /// <param name="havePay"></param>
        /// <param name="nowTime"></param>
        /// <param name="isCustom"></param>
        /// <returns></returns>
        public string MemberPointPay(OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder, List<BatchCustomOrderDetail> orderDetailList, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime, bool isCustom = false)
        {
            string errMessage = string.Empty;
            if (!havePay.HavePoint)
            {
                return errMessage;
            }
            //订单都生成成功且保存进数据库了，才能开始进行积分支付
            if (orderTradeModel.OrderProcessState != (OrderProcessState.Processed | OrderProcessState.Succes))
            {
                return errMessage;
            }

            var mbResult = MemberBusiness.GetInstance.ModifyVIPBonus(requestModel.UserID, requestModel.MallID, -orderTradeModel.TotalPoints, orderTradeModel.OrderTradeNo, isCustom);
            if (mbResult.ModifyOK)
            {
                #region 积分支付成功后做订单支付操作
                //如果只有积分支付的话，则是已支付，如果是 xx元+xx积分 则是已支付积分，等待支付现金
                OrderPayStatus payStatus = OrderPayStatus.Payed;
                if (havePay.HaveCash)
                {
                    payStatus = OrderPayStatus.Unpay;
                }
                orderTradeModel.OrderPayStatus = payStatus;
                //将当前的所有订单置为已支付订单
                OrderBusiness.GetInstance.MemberPayOrderTrade(requestModel.MallID, orderTradeModel.ID, orderTradeModel.OrderTradeNo, orderTradeModel.TotalPoints, payStatus, nowTime);
                #endregion

                #region 支付完成处理
                if (payStatus == OrderPayStatus.Payed)
                {
                    //订单支付成功处理
                    OrderPayComplete(batchCustomOrder, orderDetailList);
                }
                #endregion
            }
            else //如果积分扣除失败，则将订单交易表状态置为已处理完成但处理失败的状态
            {
                //订单处理中心会自动去退还库存
                var ops = (OrderProcessState.Processed | OrderProcessState.UnSucces); //已处理完成但订单生成失败
                batchCustomOrder.OrderProcessState = ops;

                orderTradeModel.OrderProcessState = ops;
                using (UnitOfWork work = new UnitOfWork())
                {
                    work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, orderTradeModel.UpdatorID, orderTradeModel.Updator, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                    work.Save();
                }
                errMessage = "酒币扣除失败，" + mbResult.Message;
            }
            return errMessage;
        }

        /// <summary>
        /// 订单支付完成的数据处理
        /// </summary>
        /// <param name="order">订单实体</param>
        /// <param name="cardNo">会员卡号</param>
        public void OrderPayComplete(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailList)
        {
            DateTime nowTime = DateTime.Now;
            var deliveryCoupon = new DeliveryCoupon();
            using (UnitOfWork work = new UnitOfWork())
            {
                BCOrderStatus bCOrderStatus = BCOrderStatus.Payed;

                //将Order变更为已支付状态
                work.BatchCustomOrderRep.PayOrder(nowTime, order.ID, bCOrderStatus);

                //累积商品规格的销售数 SaleCount
                UpdateProductSpecSaleCount(orderDetailList);

                work.Save();
            }
            //todo-perry 订单推入MQ任务
        }


        #region 修改商品规格的销售数 SaleCount 以及 商品表上的销售数 SaleCount
        public bool UpdateProductSpecSaleCount(List<BatchCustomOrderDetail> orderDetailList)
        {
            bool res = false;

            #region 销量数值汇总
            //获取其所有需要归还库存的对应规格
            var propertyValueIds = orderDetailList.Select(x => x.PropertyValueIds).ToList();
            var productIds = orderDetailList.Select(x => x.ProductID).ToList();
            var productSpecList = ProductBusiness.GetInstance.GetListByPropertyValueIds(propertyValueIds, productIds).ToList();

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
        /// 添加订单未支付 自动取消任务
        /// </summary>
        /// <param name="order"></param>
        public void AddUnPayOrderCancelTask(BatchCustomOrder order, int pay_ExpireMintues = 15)
        {
            BatchCustomOrderCancelTask task = new BatchCustomOrderCancelTask
            {
                MallID = order.MallID,
                OrderId = order.ID,
                OrderTime = order.CreateTime,
                ShopID = order.ShopID,
                CancelTime = order.CreateTime.AddMinutes(pay_ExpireMintues)
            };

            batchCustomOrderCancelTaskRep.Insert(task);
        }

        /// <summary>
        /// 保存发票
        /// </summary>
        /// <param name="orderTrade"></param>
        /// <param name="invoice"></param>
        public void SaveInvoice(OrderTrade orderTrade, long userInvoiceId, BatchCustomOrder batchCustomOrder, ShoppingMall.Entity.MallConfig mallconfig)
        {
            if (userInvoiceId == 0) return;
            var invoice = userInvoiceRep.Get(x => x.UID == orderTrade.UID && x.MallID == orderTrade.MallID);
            if (invoice == null) return;
            var entity = new OrderTradeInvoice();
            entity.MallID = orderTrade.MallID;
            entity.OrderTradeID = orderTrade.ID;
            entity.Title = invoice.Title;
            entity.TaxNO = invoice.TaxNO;
            entity.Email = invoice.Email;
            entity.TitleType = invoice.TitleType;
            entity.InvoiceType = invoice.InvoiceType;
            entity.CompanyAddress = invoice.CompanyAddress;
            entity.CompanyBank = invoice.CompanyBank;
            entity.CompanyMobile = invoice.CompanyMobile;
            entity.BackAccount = invoice.BackAccount;
            entity.AddrID = invoice.AddrId;
            entity.UpdateTime = DateTime.Now;
            entity.Updator = orderTrade.Updator;
            entity.UpdatorID = orderTrade.UpdatorID;
            if (invoice.AddrId > 0)
            {
                var m = UserInfoBusiness.GetInstance.GetByUidAndId(orderTrade.UID, invoice.AddrId);
                if (m != null)
                {
                    entity.ProvinceID = m.ProvinceID;
                    entity.Province = m.Province;
                    entity.CityID = m.CityID;
                    entity.City = m.City;
                    entity.DistrictID = m.DistrictID;
                    entity.District = m.District;
                    entity.TownID = m.TownID;
                    entity.Town = m.Town;
                    entity.Address = m.Address;
                    entity.Receiver = m.UserName;
                    entity.ReceiverTel = m.Mobile;
                }
            }
            if (mallconfig.IsSupportInvoice) { invoiceRep.Insert(entity); }
            if (invoice.TitleType != 0)
            {
                if (ShopBaseConfigBusiness.GetInstance.GetByShopId(batchCustomOrder.MallID, batchCustomOrder.ShopID)?.SupportInvoice ?? false)
                {
                    if (!mallconfig.IsSupportInvoice)
                    {
                        entity.OrderID = 0;//不填，否则会跟原始order表ID重复
                        invoiceRep.Insert(entity);
                    }
                }
            }
            SaveBCInvoice(entity.MallID, batchCustomOrder.ShopID, orderTrade.ID);
        }


        /// <summary>
        /// 重新计算order 表的总金额
        /// </summary>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailist"></param>
        /// <param name="list"></param>
        public void GetOrderTotal(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailist, List<OrderPromotionDetail> list)
        {
            if (list == null || list.Count <= 0)
            {
                return;
            }
            var orderDetailList = orderDetailist.Where(o => o.BCOrderNo == order.BCOrderNo).ToList();
            var orderPromotionDetail = list.Where(o => o.OrderNo == order.BCOrderNo).ToList();
            if (orderPromotionDetail.Count == 0)
            {
                return;
            }
            //修改订单总价以及总优惠价格
            //销售金额
            decimal orderAmount = 0;
            decimal OrderPoints = 0;
            decimal orderPromotion = 0;
            decimal orderPromotionPoints = 0;
            orderDetailList.ForEach(x =>
            {
                orderAmount += x.SubTotalPrice;
                OrderPoints += x.SubTotalPoints;
            });
            if (orderPromotionDetail != null && orderPromotionDetail.Count > 0)
            {
                orderPromotionDetail.ForEach(x =>
                {
                    orderPromotion += x.PromotionItems.Sum(s => s.SubPromotionPrice);
                    orderPromotionPoints += x.PromotionItems.Sum(s => s.SubPromotionPoints);
                });
            }
            order.TotalPrice = orderAmount;
            order.TotalPrice2 = order.TotalPrice - order.BackTotalPrice;
            order.TotalPoints = OrderPoints;
            order.TotalPoints2 = order.TotalPoints - order.BackTotalPoints;
            //订单折扣
            order.TotalDiscountPrice = orderPromotion;
            order.TotalDiscountPoints = orderPromotionPoints;

        }

        /// <summary>
        /// 优惠核销 返回优惠明细
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="batchCustomOrder"></param>
        /// <param name="mallconfig"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="list"></param>
        /// <returns></returns>
        public Result<List<OrderPromotionDetail>> GetPromotions(OrderSubmitSModel requestModel, OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder, ShoppingMall.Entity.MallConfig mallconfig,
            List<BatchCustomOrderDetail> orderDetailList, out PromotionDetailList list)
        {
            list = new PromotionDetailList();
            var result = new Result<List<OrderPromotionDetail>>();
            if (!string.IsNullOrEmpty(requestModel.promotionData))
            {
                var res = DeductPromtion(requestModel.promotionData, orderDetailList, orderTradeModel.OrderTradeNo, orderTradeModel.ID, requestModel.UserID, requestModel.MallID, requestModel.ProductModelList);
                if (!res.Item1)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "券核销失败";
                    return result;
                }
                list = res.Item2;
            }
            var promotionList = GetOrderPromotionDetail(requestModel, list, orderDetailList, mallconfig);
            if (promotionList.Code != CodeEnum.Success)
            {
                if (!string.IsNullOrEmpty(requestModel.promotionData))
                    OrderBusiness.GetInstance.OrderRollBack(requestModel.MallID, requestModel.UserID, orderTradeModel.OrderTradeNo);
                result.Code = promotionList.Code;
                result.Message = promotionList.Message;
                return result;
            }
            return promotionList;
        }

        /// <summary>
        /// 券核销
        /// </summary>
        /// <param name="orderTradNo"></param>
        /// <param name="userId"></param>
        /// <param name="mallId"></param>
        /// <param name="OrderRecord"></param>
        /// <param name="RightsID"></param>
        /// <param name="productSModels"></param>
        /// <returns>item1 表示是否成功;item2 表示优惠明细;item3 表示是否有积分抵扣；需要重新计算价格</returns>
        public Tuple<bool, PromotionDetailList> DeductPromtion(string promotionData, List<BatchCustomOrderDetail> orderDetailList, string orderTradNo, long orderTradeId, long userId, long mallId, List<OrderProductSModel> productSModels)
        {
            var promotionDeatailList = new PromotionDetailList();

            #region 核销ExtendField参数
            var request = new ExtendIn();
            request.ExtendIn_Items = new List<ExtendIn_Items>();
            foreach (var item in orderDetailList)
            {
                var product = productSModels.FirstOrDefault(o => o.PropertyValueIds == item.PropertyValueIds);
                request.ExtendIn_Items.Add(new ExtendIn_Items
                {
                    BuyCount = item.Quantity,
                    Price = item.Price,
                    Points = item.Point,
                    SumPrice = item.Price,
                    ShopID = item.ShopID,
                    PropertyValueIds = item.PropertyValueIds
                });
            }
            var ExtendField = JsonConvert.SerializeObject(request);
            #endregion
            #region 核销rightsList参数
            var param = JsonConvert.DeserializeObject<List<PromotionData>>(promotionData);
            var rightsList = new List<Mc.Park.DiscountService.ContractModel.RightsModel>();
            param.ForEach(x =>
            {
                rightsList.Add(new Mc.Park.DiscountService.ContractModel.RightsModel
                {
                    Amount = x.Amount,
                    OrderRecord = x.OrderRecord,
                    RightsID = x.RightsID,
                    RightsType = 0,
                });
            });
            #endregion

            #region 核销
            var result = Task.Run(async () =>
            {
                return await Mc.Park.DiscountService.Client.ServiceClient.GetInstance.DeductDiscounts(new Mc.Park.DiscountService.ContractModel.DeductDiscountRequest
                {
                    BusiType = 1,
                    BusinessID = orderTradNo,
                    UID = userId,
                    MallID = mallId,
                    ExtendFields = ExtendField,
                    rightsList = rightsList
                });
            }).Result;
            #endregion

            if (result.Code != 1 || !result.Data.IsSuc)
            {
                return new Tuple<bool, PromotionDetailList>(false, promotionDeatailList);
            }

            var dataList = new List<ExtendOut>();
            try
            {
                result.Data.DeductResultList.ForEach(x =>
                {
                    dataList.Add(JsonConvert.DeserializeObject<ExtendOut>(x.ExtendFields));

                });

                dataList.ForEach(o =>
                {
                    //优惠券
                    o.ExtendOut_Coupons?.ForEach(x =>
                    {
                        promotionDeatailList.promotionDetails?.Add(new PromotionDetailBModel
                        {
                            CouponCode = x.RuleNo,
                            CouponID = x.CouponID,
                            CouponType = x.CouponType,
                            DiscountPrice = x.Amount,
                            Discount = x.Discount,
                            ShopIds = x.ShopIDList,
                            SkuIdList = x.PropertyValueIdList,
                            VCode = x.VCode,
                            VerificationType = x.VerificationType,
                            GroupCouponCode = x.GroupRuleNo,
                            CouponCategory = (CouponCategoryEnum)x.CouponCategory
                        });
                    });

                });
            }
            catch (Exception e)
            {
                OrderBusiness.GetInstance.OrderRollBack(mallId, userId, orderTradNo);
                return new Tuple<bool, PromotionDetailList>(false, promotionDeatailList);
            }

            return new Tuple<bool, PromotionDetailList>(true, promotionDeatailList);
        }

        /// <summary>
        /// 保存订单优惠详情
        /// </summary>
        /// <param name="list"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        public Result<List<OrderPromotionDetail>> GetOrderPromotionDetail(OrderSubmitSModel requestModel, PromotionDetailList list, List<BatchCustomOrderDetail> orderDetailList
            , ShoppingMall.Entity.MallConfig mallconfig)
        {
            var result = new Result<List<OrderPromotionDetail>>();
            try
            {
                List<DiscountCoupon> discountCoupons = FilterDiscountCoupon(list.promotionDetails);
                List<OrderPromotionDetail> OrderPromotionDetailList = new List<OrderPromotionDetail>();
                FilterPromotionDetailBModel(orderDetailList, list.promotionDetails);
                Dictionary<string, List<PromotionItem>> productPromotion = CalculateProductCouponDiscount(discountCoupons, orderDetailList, list.promotionDetails);
                foreach (var item in orderDetailList)
                {
                    var promotionList = GetPromotionItem(item, discountCoupons, orderDetailList, list, productPromotion);
                    if (promotionList == null || promotionList.Count == 0)
                    {
                        continue;
                    }
                    var info = new OrderPromotionDetail();
                    info.CreateTime = DateTime.Now;
                    info.UpdateTime = DateTime.Now;
                    info.Updator = item.Updator;
                    info.UpdatorID = item.UpdatorID;
                    info.OrderID = item.BCOrderID;
                    info.OrderDetailId = item.ID;
                    info.MallID = item.MallID;
                    info.ShopID = item.ShopID;
                    info.PropertyValueIds = item.PropertyValueIds;
                    info.OrderNo = item.BCOrderNo;
                    info.OrderDetailNbr = item.OrderDetailNbr;
                    info.Type = OrderPromotionDetailType.Order;
                    info.PromotionItems = promotionList;
                    OrderPromotionDetailList.Add(info);

                    #region 重新计算订单明细中的 SubTotalPrice
                    item.SubTotalPrice = item.Price * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPrice);
                    item.SubTotalPrice2 = item.SubTotalPrice - item.BackPrice;
                    item.SubTotalPoints = item.Point * item.Quantity - info.PromotionItems.Sum(o => o.SubPromotionPoints);
                    item.SubTotalPoints2 = item.SubTotalPoints - item.BackPoints;
                    #endregion
                }

                result.Data = OrderPromotionDetailList;
                result.Code = CodeEnum.Success;
            }
            catch (Exception e)
            {
                result.Code = CodeEnum.Error;
                result.Message = e.Message;
            }
            return result;

        }

        /// <summary>
        /// 计算商品的优惠金额
        /// </summary>
        /// <param name="item"></param>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="PromotionList"></param>
        /// <returns></returns>
        private List<PromotionItem> GetPromotionItem(BatchCustomOrderDetail item, List<DiscountCoupon> discountCoupons, List<BatchCustomOrderDetail> orderDetailList,
            PromotionDetailList promotionList, Dictionary<string, List<PromotionItem>> couponPromotionDict)
        {
            var result = new List<PromotionItem>();

            #region 优惠券计算 优惠券与满减、勋章只能有其中一个
            if (promotionList != null && promotionList.promotionDetails.Count > 0)
            {
                if (couponPromotionDict.ContainsKey(item.PropertyValueIds + item.OrderDetailNbr))
                {
                    var promotions = couponPromotionDict[item.PropertyValueIds + item.OrderDetailNbr];

                    result.AddRange(promotions);
                }
            }
            return OrderBusiness.GetInstance.GetProtionItemByOver(item.Price * item.Quantity, result);
            #endregion

        }

        /// <summary>
        /// 获取使用的券
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        private List<DiscountCoupon> FilterDiscountCoupon(List<PromotionDetailBModel> list)
        {
            List<string> couponList = list.Select(o => o.CouponCode).ToList();
            List<string> groupCouponList = list.Select(o => o.GroupCouponCode).Distinct().ToList();
            List<DiscountCoupon> discountCoupons = discountCouponRep.GetList(o => ((couponList.Contains(o.CouponCode) && o.CouponCategory == CouponCategoryEnum.Mall)
            || (groupCouponList.Contains(o.CouponCode) && o.CouponCategory == CouponCategoryEnum.Group))
            && o.DiscountCouponStatus != DiscountCouponStatus.deleted);
            return discountCoupons;
        }

        /// <summary>
        /// 过滤金额为0 的sku 不参与优惠计算
        /// </summary>
        /// <param name="orderDetails"></param>
        /// <param name="list"></param>
        private void FilterPromotionDetailBModel(List<BatchCustomOrderDetail> orderDetails, List<PromotionDetailBModel> list)
        {
            foreach (var item in list)
            {
                #region 计算值初始化
                item.Index = 0;
                item.Amount = 0;
                #endregion
                List<string> skuIds = new List<string>();
                foreach (var it in item.SkuIdList)
                {
                    var info = orderDetails.FirstOrDefault(o => o.PropertyValueIds == it);
                    if (info?.Price > 0)
                    {
                        skuIds.Add(info.PropertyValueIds);
                    }
                }
                item.SkuIdList = skuIds;
            }
        }

        /// <summary>
        /// 计算所有商品使用优惠券
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <returns></returns>
        public Dictionary<string, List<PromotionItem>> CalculateProductCouponDiscount(List<DiscountCoupon> discountCoupons, List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList)
        {
            orderDetailList = orderDetailList.Where(x => x.SubTotalPrice > 0).ToList();
            Dictionary<string, List<PromotionItem>> dictPromotion = new Dictionary<string, List<PromotionItem>>();
            //优先使用商户券 再优先使用折扣券
            var itemList = new List<PromotionDetailBModel>();
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.ShopVerification && x.CouponType == (long)CouponType.Vouchers));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.DiscountCoupon));
            itemList.AddRange(productDiscountList.Where(x => x.VerificationType == CouponVerificationType.MallVerification && x.CouponType == (long)CouponType.Vouchers));
            CalculatePromotion(discountCoupons, orderDetailList, itemList, dictPromotion);
            return dictPromotion;
        }

        /// <summary>
        /// 按照商户下的所有商品的顺序，依次获取的优惠金额 并过滤不需要抵扣的优惠券
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        public void CalculatePromotion(List<DiscountCoupon> discountCoupons, List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            //计算逻辑：先按照商户分组 按照占比去分配每个商户的优惠金额 

            Dictionary<long, List<Tuple<long, decimal>>> shopPromotion = new Dictionary<long, List<Tuple<long, decimal>>>();

            Dictionary<long, decimal> dicShopForPrice = (from a in orderDetailList
                                                         group a by a.ShopID into gp
                                                         select new Tuple<long, decimal>(gp.Key, gp.Sum(x => x.SubTotalPrice))
                                     ).ToDictionary(x => x.Item1, x => x.Item2);
            //1、计算每张券的优惠金额
            CalculateCouponPrice(orderDetailList, productDiscountList);

            //2、按照商品级 分配优惠金额 
            CalculateProductDiscount(discountCoupons, orderDetailList, productDiscountList, dictPromotion);

            //3、优惠金额抹平以及向前补额
            CalculateError(orderDetailList, productDiscountList, dictPromotion);

        }

        /// <summary>
        /// 计算每张券的优惠金额（主要是折扣卡券 按照商户级总金额计算）以及每张券实际试用的商户
        /// </summary>
        /// <param name="dicShopForPrice"></param>
        /// <param name="productDiscountList"></param>
        private void CalculateCouponPrice(List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList)
        {

            Dictionary<long, decimal> dicShopForPrice = (from a in orderDetailList
                                                         group a by a.ShopID into gp
                                                         select new Tuple<long, decimal>(gp.Key, gp.Sum(x => x.SubTotalPrice))
                                     ).ToDictionary(x => x.Item1, x => x.Item2);
            var allShopIds = dicShopForPrice.Select(x => x.Key).ToList();
            foreach (var discount in productDiscountList)
            {
                var shopIds = new List<long>();

                //如果是商场核销则所有商户都可以使用
                if (discount.VerificationType == CouponVerificationType.MallVerification)
                {
                    discount.ShopIds = allShopIds;
                }
                shopIds = allShopIds.Intersect(discount.ShopIds).ToList();
                discount.ShopIds = shopIds;
                //获取符合该优惠券的所有商户商品价格总和
                decimal totalShopPromotion = dicShopForPrice.Where(x => shopIds.Contains(x.Key)).Sum(x => x.Value);

                //如果是折扣券 需要计算一下总的优惠金额
                if (discount.CouponType == (int)CouponType.DiscountCoupon)
                {
                    discount.DiscountPrice = (decimal)Math.Round(totalShopPromotion * discount.Discount, 2);
                }
            }
        }

        /// <summary>
        /// 计算每个商品的分的到优惠金额
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <param name="dictPromotion">key为PropertyValueIds</param>
        private void CalculateProductDiscount(List<DiscountCoupon> discountCoupons, List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {

            foreach (var item in productDiscountList)
            {
                var _orderDetailList = orderDetailList.Where(x => item.ShopIds.Contains(x.ShopID)).ToList();

                if (_orderDetailList.Count == 0) continue;

                //计算每个sku 每张券的优惠金额
                CalculateProductPromotionItem(discountCoupons, item, _orderDetailList, productDiscountList, dictPromotion);
            }
        }

        /// <summary>
        /// 抹平超过的优惠部分 按照优惠的占比计算
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <param name="productDiscountList"></param>
        /// <param name="dictPromotion"></param>
        private void CalculateError(List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            foreach (var item in dictPromotion)
            {
                var orderDetail = orderDetailList.FirstOrDefault(x => x.PropertyValueIds + x.OrderDetailNbr == item.Key);
                var promotionItems = item.Value;
                decimal totalPrmotion = promotionItems.Sum(x => x.PromotionPrice);
                if (totalPrmotion <= orderDetail.SubTotalPrice) continue;

                decimal remindPromotion = totalPrmotion;
                int count = promotionItems.Count;
                for (int i = 0; i < count; i++)
                {
                    var pItem = promotionItems[i];
                    if (i == count - 1)
                    {
                        decimal _discount = remindPromotion;
                        decimal balance = _discount - pItem.PromotionPrice;
                        pItem.PromotionPrice = _discount;
                        if (balance > 0)
                        {
                            pItem.PromotionPrice = pItem.SubPromotionPrice;
                            for (int j = 0; j < i; j++)
                            {
                                var _pItem = promotionItems[i];
                                if (_pItem.PromotionPrice < _pItem.SubPromotionPrice)
                                {
                                    decimal minPrince = Math.Min(balance, _pItem.SubPromotionPrice - _pItem.PromotionPrice);
                                    _pItem.PromotionPrice += minPrince;
                                    balance -= minPrince;
                                    if (balance == 0)
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        decimal _discount = Math.Floor(orderDetail.SubTotalPrice * 100 * pItem.PromotionPrice / totalPrmotion) / 100;
                        pItem.PromotionPrice = _discount;
                        remindPromotion -= _discount;
                    }
                }

                promotionItems.ForEach(t =>
                {
                    t.SubPromotionPrice = t.PromotionPrice;
                });
            }

        }

        /// <summary>
        /// 获取商品的优惠明细
        /// </summary>
        /// <param name="discountCoupons"></param>
        /// <param name="item"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="isTogether"></param>
        /// <returns></returns>
        private void CalculateProductPromotionItem(List<DiscountCoupon> discountCoupons, PromotionDetailBModel item, List<BatchCustomOrderDetail> orderDetailList, List<PromotionDetailBModel> productDiscountList, Dictionary<string, List<PromotionItem>> dictPromotion)
        {
            var _discountCoupon = discountCoupons.FirstOrDefault(o => (o.CouponCode == item.CouponCode && o.CouponCategory == CouponCategoryEnum.Mall)
                     || (o.CouponCode == item.GroupCouponCode && o.CouponCategory == CouponCategoryEnum.Group));
            decimal amount = orderDetailList.Sum(x => x.SubTotalPrice);
            decimal promotion = 0;

            foreach (var orderDetail in orderDetailList)
            {
                if (!dictPromotion.ContainsKey(orderDetail.PropertyValueIds + orderDetail.OrderDetailNbr))
                {
                    dictPromotion.Add(orderDetail.PropertyValueIds + orderDetail.OrderDetailNbr, new List<PromotionItem>());
                }
                decimal skuDiscountPrice = 0;

                int index = orderDetailList.IndexOf(orderDetail);
                if (index == orderDetailList.Count - 1)
                {
                    skuDiscountPrice = item.DiscountPrice - promotion;
                    if (skuDiscountPrice > orderDetail.SubTotalPrice)
                    {
                        bool isTogether = OrderBusiness.GetInstance.CheckCouponUseTogether(item, productDiscountList);
                        if (!isTogether)
                        {
                            decimal remindPrice = skuDiscountPrice - orderDetail.SubTotalPrice;
                            for (int i = 0; i < index; i++)
                            {
                                if (remindPrice == 0) break;
                                var detail = orderDetailList[i];
                                if (!dictPromotion.ContainsKey(detail.PropertyValueIds + orderDetail.OrderDetailNbr))
                                {
                                    continue;
                                }
                                var _promotionItem = dictPromotion[detail.PropertyValueIds + orderDetail.OrderDetailNbr].FirstOrDefault();
                                if (_promotionItem.PromotionPrice < detail.SubTotalPrice)
                                {
                                    decimal minPrice = Math.Min(remindPrice, detail.SubTotalPrice - _promotionItem.PromotionPrice);
                                    _promotionItem.PromotionPrice += minPrice;
                                    _promotionItem.SubPromotionPrice += minPrice;
                                    remindPrice -= minPrice;
                                }
                            }
                            skuDiscountPrice = orderDetail.SubTotalPrice;
                        }
                    }
                }
                else
                {
                    skuDiscountPrice = Math.Floor(item.DiscountPrice * orderDetail.SubTotalPrice * 100 / amount) / 100;
                    promotion += skuDiscountPrice;
                }

                var promotionItem = new PromotionItem
                {
                    CouponID = item.CouponID,
                    CouponCode = item.CouponCode,
                    PromotionPrice = skuDiscountPrice,
                    SubPromotionPrice = skuDiscountPrice,
                    VCode = item.VCode,
                    Type = OrderBusiness.GetInstance.GetPromotionType(item.CouponType),
                    ShopIds = item.ShopIds,
                    RefId = _discountCoupon.ID,
                    GroupCouponCode = item.GroupCouponCode,
                };

                dictPromotion[orderDetail.PropertyValueIds + orderDetail.OrderDetailNbr].Add(promotionItem);
            }
        }


        /// <summary>
        /// 保存优惠明细
        /// </summary>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="orderDetails"></param>
        public void SaveOrderPromotion(List<BCOrderPromotionDetail> orderPromotionDetails, List<BatchCustomOrderDetail> orderDetails, ShoppingMall.Entity.MallConfig mallConfig)
        {
            if (orderPromotionDetails == null || orderPromotionDetails.Count == 0)
            {
                return;
            }
            orderPromotionDetails.ForEach(o =>
            {
                var info = orderDetails.FirstOrDefault(x => x.OrderDetailNbr == o.OrderDetailNbr);

                o.ProductMoney = mallConfig.ProductMoney;
                o.ProductBonus = mallConfig.ProductBonus;
                o.OrderID = info.BCOrderID;
                o.OrderDetailId = info.ID;
                o.OrderNo = info.BCOrderNo;
            });
            bcOrderPromotionDetailRep.InsertBatch(orderPromotionDetails);
        }



        /// <summary>
        /// 获取批量定制单实体
        /// </summary>
        /// <param name="product"></param>
        /// <param name="requestModel"></param>
        /// <param name="cardLevel"></param>
        /// <param name="cardTitle"></param>
        /// <param name="user"></param>
        /// <param name="isRemit"></param>
        /// <returns></returns>
        public BatchCustomOrder GetOrderEntity(OrderSubmitSModel requestModel, long shopId, string cardNo, int cardLevel, string cardTitle, User user, bool isRemit, string userName)
        {
            BatchCustomOrder order = new BatchCustomOrder()
            {
                MallID = requestModel.MallID,
                ShopID = shopId,
                BCOrderNo = AutoIncrementedBusiness.GetInstance.GetBCOrderNo(requestModel.MallID),
                //OrderTradeID= 后面补充
                UID = requestModel.UserID,
                UserName = userName,
                Mobile = user.Mobile,
                CardNo = cardNo,
                CardLevel = cardLevel,
                CardTitle = cardTitle,
                TotalPrice = 0,
                TotalPoints = 0,
                PayType = isRemit ? PayType.OfflineRemit : PayType.NoSelect,
                CombineTradeNo = "",
                Creator = user.NickName,
                CreatorID = user.ID,
                Updator = user.NickName,
                UpdatorID = user.ID

            };

            return order;
        }

        /// <summary>
        /// 计算订单积分
        /// </summary>
        /// <param name="useBonus"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        private decimal CalculateOrderBonus(decimal useBonus, BatchCustomOrder batchCustomOrder, List<BatchCustomOrderDetail> orderDetailList, ShoppingMall.Entity.MallConfig mallconfig, OrderTrade orderTradeModel, List<OrderPromotionDetail> orderPromotionDetails)
        {
            if (useBonus <= 0)
            {
                return 0;
            }

            decimal tempBonus = useBonus;
            var totalPrice = batchCustomOrder.TotalPrice;
            if (totalPrice <= 0)
            {
                return 0;
            }

            if (orderPromotionDetails == null) { orderPromotionDetails = new List<OrderPromotionDetail>(); }
            var totalBonus = Math.Ceiling(mallconfig.ProductBonus * totalPrice);
            if (useBonus > totalBonus)
            {
                useBonus = totalBonus;
            }

            decimal discountAmount = Math.Floor(useBonus * 100 / mallconfig.ProductBonus) / 100;
            if (discountAmount > totalPrice)
            {
                discountAmount = totalPrice;
            }
            orderTradeModel.TotalAmount -= discountAmount;
            orderTradeModel.TotalPoints += useBonus;

            batchCustomOrder.TotalPoints = useBonus;
            batchCustomOrder.TotalPoints2 = useBonus;

            decimal deductMoney = Math.Ceiling(useBonus * 100 / mallconfig.ProductBonus) / 100M;
            if (deductMoney > batchCustomOrder.TotalPrice)
            {
                deductMoney = batchCustomOrder.TotalPrice;
            }
            batchCustomOrder.TotalPrice -= deductMoney;
            batchCustomOrder.TotalPrice2 -= deductMoney;

            CalculateOrderDetailBonus(batchCustomOrder, orderDetailList.Where(x => x.SubTotalPrice > 0).ToList(), mallconfig, deductMoney, useBonus, orderPromotionDetails);

            return useBonus;
        }

        /// <summary>
        /// 计算订单明细积分
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetails"></param>
        private void CalculateOrderDetailBonus(BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetails, ShoppingMall.Entity.MallConfig mallconfig, decimal productBonusPrice, decimal producBonus, List<OrderPromotionDetail> orderPromotionDetails)
        {
            int index = 1;
            var totalPrice = orderDetails.Sum(x => x.SubTotalPrice);
            decimal tempBonus = producBonus;
            decimal tempAmount = productBonusPrice;
            foreach (var item in orderDetails)
            {
                if (item.SubTotalPrice <= 0)
                {
                    continue;
                }
                if (tempBonus == 0 && tempAmount == 0)
                {
                    break;
                }
                var orderProductAmount = item.SubTotalPrice;
                decimal _bonus = 0;
                decimal _bonusAmount = 0;
                decimal _serviceBonus = 0;
                decimal _serviceBonusAmount = 0;
                if (index == orderDetails.Count)
                {
                    decimal deductMoney = tempAmount;
                    if (orderProductAmount < deductMoney)
                    {
                        deductMoney = orderProductAmount;
                    }
                    item.SubTotalPrice -= deductMoney;
                    item.SubTotalPrice2 = item.SubTotalPrice2 - deductMoney;
                    item.SubTotalPoints += tempBonus;
                    item.SubTotalPoints2 = item.SubTotalPoints2 + tempBonus;
                    _bonusAmount = deductMoney;
                    _bonus = tempBonus;

                    tempBonus = 0;
                    tempAmount = 0;
                }
                else
                {
                    decimal bonus = totalPrice == 0 ? 0 : Math.Ceiling((orderProductAmount * producBonus) / totalPrice);
                    item.SubTotalPoints += bonus;
                    item.SubTotalPoints2 = item.SubTotalPoints2 + bonus;
                    decimal deductMoney = totalPrice == 0 ? 0 : Math.Ceiling((orderProductAmount * productBonusPrice) / totalPrice);
                    if (deductMoney > orderProductAmount)
                    {
                        deductMoney = orderProductAmount;
                    }
                    _bonus = bonus;
                    _bonusAmount = deductMoney;
                    item.SubTotalPrice -= deductMoney;
                    item.SubTotalPrice2 = item.SubTotalPrice2 - deductMoney;

                    tempAmount -= deductMoney;
                    tempBonus -= bonus;

                }
                index++;
                SaveOrderDetailPromotion(item, orderPromotionDetails, _bonus, _bonusAmount, _serviceBonus, _serviceBonusAmount, mallconfig);
            }

        }

        /// <summary>
        /// 保存优惠明细
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderPromotionDetails"></param>
        /// <param name="orderBonus"></param>
        /// <param name="orderBonusPrice"></param>
        /// <param name="mallconfig"></param>
        private void SaveOrderDetailPromotion(BatchCustomOrderDetail item, List<OrderPromotionDetail> orderPromotionDetails, decimal productBonus, decimal productBonusPrice, decimal serviceBonus, decimal serviceBonusAmount, ShoppingMall.Entity.MallConfig mallconfig)
        {
            var info = orderPromotionDetails.FirstOrDefault(x => x.OrderID == item.BCOrderID && x.OrderDetailId == item.ID && x.OrderDetailNbr == item.OrderDetailNbr);
            if (info != null)
            {
                if (info.PromotionItems == null) { info.PromotionItems = new List<PromotionItem>(); }
                if (productBonusPrice > 0 || productBonus > 0)
                {
                    info.PromotionItems.Add(new PromotionItem
                    {

                        PromotionPrice = productBonusPrice,
                        PromotionPoints = -productBonus,
                        SubPromotionPrice = productBonusPrice,
                        SubPromotionPoints = -productBonus,
                        Type = PromotionType.ProductBonus,
                    });
                }
                if (serviceBonusAmount > 0 || serviceBonus > 0)
                {
                    info.PromotionItems.Add(new PromotionItem
                    {

                        PromotionPrice = serviceBonusAmount,
                        PromotionPoints = -serviceBonus,
                        SubPromotionPrice = serviceBonusAmount,
                        SubPromotionPoints = -serviceBonus,
                        Type = PromotionType.ServiceBonus,
                    });
                }
                info.ProductBonus = mallconfig.ProductBonus;
                info.ProductMoney = mallconfig.ProductMoney;
                return;
            }
            info = new OrderPromotionDetail();
            info.CreateTime = DateTime.Now;
            info.UpdateTime = DateTime.Now;
            info.Updator = item.Updator;
            info.UpdatorID = item.UpdatorID;
            info.OrderID = item.BCOrderID;
            info.OrderDetailId = item.ID;
            info.OrderDetailNbr = item.OrderDetailNbr;
            info.MallID = item.MallID;
            info.ShopID = item.ShopID;
            info.PropertyValueIds = item.PropertyValueIds;
            info.OrderNo = item.BCOrderNo;
            info.Type = OrderPromotionDetailType.Order;
            if (productBonusPrice > 0 || productBonus > 0)
            {
                info.PromotionItems.Add(new PromotionItem
                {

                    PromotionPrice = productBonusPrice,
                    PromotionPoints = -productBonus,
                    SubPromotionPrice = productBonusPrice,
                    SubPromotionPoints = -productBonus,
                    Type = PromotionType.ProductBonus,
                });
            }

            if (serviceBonusAmount > 0 || serviceBonus > 0)
            {
                info.PromotionItems.Add(new PromotionItem
                {

                    PromotionPrice = serviceBonusAmount,
                    PromotionPoints = -serviceBonus,
                    SubPromotionPrice = serviceBonusAmount,
                    SubPromotionPoints = -serviceBonus,
                    Type = PromotionType.ServiceBonus,
                });
            }

            info.ProductBonus = mallconfig.ProductBonus;
            info.ProductMoney = mallconfig.ProductMoney;
            orderPromotionDetails.Add(info);
        }

        /// <summary>
        /// 获取平台佣金比例信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="list"></param>
        /// <param name="shoppingCarts"></param>
        /// <returns></returns>
        private async Task<Result<ProductBkgRateModel>> GetShareRate(BCOrderSubmitRequest request, long mallID, long userID, List<BatchCustomOrderDetail> orderDetailList
            , OrderTrade orderTradeModel, List<OrderPromotionDetail> list, List<DeductModel> deductModels)
        {
            var result = new Result<ProductBkgRateModel>();
            result.Data = new ProductBkgRateModel();

            var req = new DistributeRateRequest(userID, mallID, list.Count > 0, orderTradeModel.ID, "");
            req.Products = GetInventoryProductModel(request, orderDetailList);
            var res = await DistributeRateService.GetInstance.Execute(req, mallID, orderTradeModel.ID.ToString());
            if (res.BizCode != 1)
            {
                //超时重试一次
                res = await DistributeRateService.GetInstance.Execute(req, mallID, orderTradeModel.ID.ToString());
            }
            if (res.BizCode != 1)
            {
                result.Data = new ProductBkgRateModel();
                //result.Code = CodeEnum.Error;
                //result.Message = "创建交易失败，请稍后重试";
                return result;
            }
            result.Data = new ProductBkgRateModel();
            result.Data.SharerID = res.Data.SharerID;
            result.Data.SharerType = res.Data.SharerType;
            result.Data.PlateformRateModel.BkgeRate = res.Data.PlatformInfo?.BkgeRate ?? 0;
            result.Data.PlateformRateModel.PkgSvcRate = res.Data.PlatformInfo?.PkgSvcRate ?? 0;
            result.Data.PlateformRateModel.ReBkgeRate = res.Data.PlatformInfo?.ReBkgeRate ?? 0;
            result.Data.PlateformRateModel.ShopID = res.Data.PlatformInfo?.ShopID ?? 0;
            if (result.Data.PlateformRateModel.ShopID == 0)
            {
                result.Data.PlateformRateModel.ShopID = orderDetailList.FirstOrDefault().ShopID;
            }
            result.Data.PlateformRateModel.UserID = res.Data.PlatformInfo?.UserID ?? 0;

            foreach (var item in res.Data.Products)
            {
                var deductModel = deductModels.FirstOrDefault(x => x.RefSkuID == item.RefSkuID && x.SkuID == item.SkuID) ?? new DeductModel();
                SkuBkgRateModel model = new SkuBkgRateModel();
                model.ProductID = item.ProductID;
                model.RefSkuID = item.RefSkuID;
                model.SkuID = item.SkuID;
                model.ShopID = deductModel.ShopID;
                model.AgentID = deductModel.AgentID;
                model.BkgeRate = item.DistributorInfo?.BkgeRate ?? 0;
                model.UserID = item.DistributorInfo?.UserID ?? 0;
                model.PayID = item.DistributorInfo?.PayID ?? 0;
                model.SuperiorBkgeRate = item.SuperiorInfo?.BkgeRate ?? 0;
                model.SuperiorUserID = item.SuperiorInfo?.UserID ?? 0;
                model.SuperiorPayID = item.SuperiorInfo?.PayID ?? 0;
                model.SharerID = res.Data.SharerID;
                model.SharerType = res.Data.SharerType;
                result.Data.SkuRateList.Add(model);
            }
            return result;
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="requestModel"></param>
        /// <param name="havePay"></param>
        /// <param name="nowTime"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="mallconfig"></param>
        /// <param name="item2"></param>
        /// <param name="isOpenRebate"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private Result<BatchCustomDrp> CreatePayOrder(ProductBkgRateModel bkgRateModel, OrderTrade orderTradeModel, List<BatchCustomOrderDetail> orderDetailList, OrderSubmitSModel requestModel, HavePay havePay, DateTime nowTime
            , Dictionary<BatchCustomOrder, List<long>> orderWithItemDict, List<DeductModel> deductModels, bool isRemit)
        {
            return DrpPay(bkgRateModel, orderTradeModel, deductModels, orderDetailList, requestModel, nowTime, false, havePay, orderWithItemDict, isRemit);
        }

        /// <summary>
        /// 分销创建支付单
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="deductModels"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result<BatchCustomDrp> DrpPay(ProductBkgRateModel bkgRateModel, OrderTrade orderTradeModel, List<DeductModel> deductModels, List<BatchCustomOrderDetail> orderDetailList, OrderSubmitSModel requestModel, DateTime nowTime,
            bool isDeposit, HavePay havePay, Dictionary<BatchCustomOrder, List<long>> orderWithItemDict, bool isRemit)
        {
            var result = new Result<BatchCustomDrp>();
            string completePay_Url = requestModel.CompletePay_Url.Replace("{MallID}", requestModel.MallID.ToString());
            completePay_Url = completePay_Url.Replace("{TradeNo}", orderTradeModel.OrderTradeNo);
            var payOrderRequest = new CombineOrderRequest()
            {
                OrderNo = orderTradeModel.OrderTradeNo,
                Amount = orderTradeModel.TotalAmount,
                MallId = requestModel.MallID,
                OrderDes = "积分商城",
                UserId = requestModel.UserID,
                ExpireMintues = requestModel.Pay_ExpireMintues,
                PayTarget = 35,
                ReturnUrl = completePay_Url,
                CreateTime = nowTime,
                OrderType = "积分商城订单"
            };
            //无金额支付 不能线下打款 
            if (isRemit && orderTradeModel.TotalAmount == 0)
            {
                orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                result.Code = CodeEnum.Error;
                result.Message = "当前订单无金额支付，不支持线下打款";
                return result;
            }


            payOrderRequest.CombineOrderNo = orderTradeModel.OrderTradeNo;
            //拼接订单描述
            payOrderRequest.ExtendStr = GetExtendStr(orderDetailList);

            payOrderRequest.PaymentOrderList = new List<SubPaymentOrder>();
            List<BatchCustomDrpItem> items = GetShopAmount(deductModels, orderDetailList, bkgRateModel, isDeposit);

            List<DrpSubAccount> drpSubAccounts = new List<DrpSubAccount>();
            List<Tuple<long, string>> tradeRebateNoTup = new List<Tuple<long, string>>();
            var list = items.Select(x => new BatchCustomDrpItem { ShopID = x.ShopID, Amount = x.Amount, Quantity = x.Quantity, RefShopID = x.RefShopID }).ToList();

            var gpList = list.GroupBy(x => x.ShopID).ToList();
            foreach (var gp in gpList)
            {
                if (gp.Sum(x => x.Amount) == 0) { continue; }
                string tradeRebateNo = AutoIncrementedBusiness.GetInstance.GetTradeRebateNo(requestModel.MallID, gp.Key);

                payOrderRequest.PaymentOrderList.Add(new SubPaymentOrder
                {
                    OrderNo = tradeRebateNo,
                    Amount = gp.Sum(x => x.Amount),
                    OrderDes = "电商订单",
                    MchId = 0,
                    ShopId = gp.Key,//商户ID
                    SharingDataExtend = new SharingDataExtend()
                    {
                        NeedShare = true,
                        NeedFreeze = true,
                        SharingData = new List<SharingData>()
                    }
                });
                //保存相关信息 合单支付信息
                DrpSubAccount drpSubAccount = new DrpSubAccount(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, gp.Key, tradeRebateNo);
                drpSubAccount.TotalPrice = gp.Sum(x => x.Amount);
                drpSubAccount.Quantity = gp.Sum(x => x.Quantity);
                drpSubAccounts.Add(drpSubAccount);
                tradeRebateNoTup.Add(new Tuple<long, string>(gp.FirstOrDefault().RefShopID, tradeRebateNo));
            }
            payOrderRequest.Amount = payOrderRequest.TotalAmount = payOrderRequest.PaymentOrderList.Sum(x => x.Amount);
            if (havePay.HaveCash && !isRemit)
            {
                var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                if (payOrderResponse.Code != (int)CodeEnum.Success)
                {
                    //将订单交易表的状态调整为：处理完成且失败的订单
                    orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processed);
                    result.Code = (CodeEnum)payOrderResponse.Code;
                    result.Message = payOrderResponse.Message;
                    return result;
                }
                orderTradeModel.PayOrderID = payOrderResponse.Data.PayOrderId;
                drpSubAccounts.ForEach(x => x.PayOrderId = payOrderResponse.Data.PayOrderId);
            }
            if (isRemit)
            {
                orderTradeModel.PayType = PayType.OfflineRemit;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Tuple<long, string>> orderTupList = new List<Tuple<long, string>>();
                foreach (var item in orderWithItemDict)
                {
                    var tradeRebate = tradeRebateNoTup.Where(x => x.Item1 == item.Key.ShopID).FirstOrDefault();

                    if (tradeRebate != null)
                    {
                        orderTupList.Add(new Tuple<long, string>(item.Key.ID, tradeRebate.Item2));
                    }
                }
                work.BatchCustomOrderRep.UpdateCombineTradeNo(orderTupList);
            }

            var task = new BatchCustomDrp(orderTradeModel.MallID, orderTradeModel.ID, orderTradeModel.UID, false);
            task.Items = items;
            result.Data = task;
            if (drpSubAccounts.Count > 0)
            {
                drpSubAccountRep.InsertBatch(drpSubAccounts);
            }
            return result;
        }


        /// <summary>
        /// 获取支付 收款账号信息
        /// </summary>
        /// <param name="deductModels"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="bkgRateModel"></param>
        /// <returns></returns>
        private List<BatchCustomDrpItem> GetShopAmount(List<DeductModel> deductModels, List<BatchCustomOrderDetail> orderDetailList, ProductBkgRateModel bkgRateModel, bool isDeposit)
        {
            var data = new List<BatchCustomDrpItem>();

            var deductsList = JsonConvert.DeserializeObject<List<DeductModel>>(JsonConvert.SerializeObject(deductModels));

            //先排序 好计算支付的价格 经销商的价格先计算
            var tempDeducts = deductsList.Where(x => x.StockItemID > 0).OrderByDescending(x => x.SkuID).ToList();
            tempDeducts.AddRange(deductsList.Where(x => x.StockItemID == 0).OrderByDescending(x => x.SkuID).ToList());
            foreach (var orderDetail in orderDetailList)
            {
                decimal tempAmount = 0;
                decimal tempBonus = 0;
                int quantity = orderDetail.Quantity;
                var _tempDeducts = tempDeducts.Where(x => x.RefSkuID == orderDetail.PropertyValueIds).ToList();
                foreach (var m in _tempDeducts)
                {
                    if (m.Quantity == 0) { continue; }
                    if (quantity == 0) { break; }
                    var bModel = bkgRateModel.SkuRateList.FirstOrDefault(x => x.RefSkuID == m.RefSkuID && x.SkuID == m.SkuID) ?? new SkuBkgRateModel();
                    int _quantity = m.Quantity;
                    if (m.Quantity > quantity)
                    {
                        _quantity = quantity;
                    }
                    quantity -= _quantity;
                    m.Quantity -= _quantity;
                    decimal amount = Math.Floor(((orderDetail.SubTotalPrice) * 100 * _quantity) / orderDetail.Quantity) / 100;
                    decimal bonus = Math.Floor((orderDetail.SubTotalPoints * 100 * _quantity) / orderDetail.Quantity) / 100;

                    if (quantity == 0)
                    {
                        amount = orderDetail.SubTotalPrice - tempAmount;
                        bonus = orderDetail.SubTotalPoints - tempBonus;

                    }
                    if (amount < 0) { amount = 0; }
                    tempAmount += amount;
                    tempBonus += bonus;

                    var item = new BatchCustomDrpItem();
                    item.SkuID = m.SkuID;
                    item.RefShopID = orderDetail.ShopID;
                    item.RefSkuID = m.RefSkuID;
                    item.OrderID = orderDetail.BCOrderID;
                    item.OrderDetailID = orderDetail.ID;
                    item.StockItemID = m.StockItemID;
                    item.Quantity = _quantity;
                    item.Price = m.Price;
                    item.Amount = amount;
                    item.Bonus = bonus;

                    item.AgentID = bModel.AgentID;
                    item.ShopID = m.StockItemID == 0 ? m.ShopID : bModel.ShopID;

                    item.OrderNo = orderDetail.BCOrderNo;
                    item.OrderType = isDeposit ? 2 : 1;

                    item.ShareID = bModel.SharerID;
                    item.SharerType = bModel.SharerType;
                    bkgRateModel.PlateformRateModel = bkgRateModel.PlateformRateModel ?? new PlateformRateModel();
                    //平台
                    item.PkgBkgeRate = bkgRateModel.PlateformRateModel.BkgeRate;
                    item.PkgSvcRate = bkgRateModel.PlateformRateModel.PkgSvcRate;
                    item.ReBkgeRate = bkgRateModel.PlateformRateModel.IsReOrder ? bkgRateModel.PlateformRateModel.ReBkgeRate : 0;
                    item.PlatformShopID = bkgRateModel.PlateformRateModel.ShopID;
                    item.PlatformUserID = bkgRateModel.PlateformRateModel.UserID;

                    //分销员
                    item.BkgeRate = bModel.BkgeRate;
                    item.PayID = bModel.PayID;
                    item.UserID = bModel.UserID;

                    //上级分销
                    item.SuperiorBkgeRate = bModel.SuperiorBkgeRate;
                    item.SuperiorPayID = bModel.SuperiorPayID;
                    item.SuperiorUserID = bModel.SuperiorUserID;

                    data.Add(item);
                }

            }


            return data;
        }

        /// <summary>
        /// 获取支付接口参数extendStr
        /// </summary>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private string GetExtendStr(List<BatchCustomOrderDetail> orderDetailList)
        {
            var str = string.Empty;
            StringBuilder sb_ExtendStr = new StringBuilder();
            foreach (var orderDetail in orderDetailList)
            {
                var key = string.Format("{0}[{1}]", orderDetail.ProductName, orderDetail.PropertyValueNames);
                var value = string.Format("数量 x {0}", orderDetail.Quantity);
                sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
            }
            str = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(str))
            {
                str = "{" + str.TrimEnd(',') + "}";
            }
            return str;
        }

        /// <summary>
        /// 获取支付方式
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="havePay"></param>
        private void GetPayMethod(OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder, HavePay havePay, bool isRemit)
        {
            // 提取支付方式
            if (orderTradeModel.TotalAmount > 0)
            {
                havePay.HaveCash = true;
            }
            if (orderTradeModel.TotalPoints > 0)
            {
                havePay.HavePoint = true;
            }
            // order的支付方式处理
            batchCustomOrder.PayType = isRemit ? PayType.OfflineRemit : PayType.NoSelect;
            batchCustomOrder.MemberPay = havePay.HavePoint;

            orderTradeModel.PayType = isRemit ? PayType.OfflineRemit : PayType.NoSelect;
            orderTradeModel.MemberPay = havePay.HavePoint;

            orderTradeModel.Status = Status.Normal;
            orderTradeModel.OrderProcessState = (OrderProcessState.UnSucces | OrderProcessState.Processing);
        }

        /// <summary>
        /// 扣存储
        /// </summary>
        /// <param name="requestModel"></param>
        /// <param name="productList"></param>
        /// <param name="specToUpdateQuaList_Mall"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="selfBuy"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> InventoryReduct(OrderSubmitSModel requestModel, List<Product> productList
            , List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall, OrderTrade orderTradeModel
            , List<BatchCustomOrderDetail> orderDetailList, BCOrderSubmitRequest request)
        {

            return await DrpBuyInventoryReduct(orderTradeModel, request, requestModel, orderDetailList, productList, specToUpdateQuaList_Mall);
        }


        /// <summary>
        /// 扣库存
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="request"></param>
        /// <param name="requestModel"></param>
        /// <param name="shoppingCarts"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="productList"></param>
        /// <param name="specToUpdateQuaList_Mall"></param>
        /// <returns></returns>
        private async Task<Result<List<DeductModel>>> DrpBuyInventoryReduct(OrderTrade orderTradeModel, BCOrderSubmitRequest request, OrderSubmitSModel requestModel,
            List<BatchCustomOrderDetail> orderDetailList, List<Product> productList, List<Tuple<int, ProductSpecBModel>> specToUpdateQuaList_Mall)
        {
            var result = new Result<List<DeductModel>>();
            //不是经销商自用提货 都需要去分销那边扣一下库存
            var req = new InventoryRequest(orderTradeModel.UID, orderTradeModel.ID, orderTradeModel.MallID);
            foreach (var item in orderDetailList)
            {
                req.Products.Add(new InventoryProductModel
                {
                    ProductID = item.ProductID,
                    RefSkuID = item.PropertyValueIds,
                    UserCode = "",
                    Quantity = item.Quantity
                });
            }

            var data = new List<DeductModel>();

            var drpRes = await InventoryDeductService.GetInstance.Execute(req, requestModel.MallID);
            if (drpRes.BizCode == 1)
            {
                foreach (var item in drpRes.Data)
                {
                    long shopID = item.ShopID;
                    if (shopID == 0)
                    {
                        shopID = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)?.ShopID ?? 0;
                    }
                    data.Add(new DeductModel
                    {
                        ProductID = item.ProductID,
                        RefSkuID = item.RefSkuID,
                        StockItemID = item.StockItemID,
                        SkuID = item.SkuID,
                        AgentID = item.AgentID,
                        ShopID = shopID,
                        Quantity = item.Quantity,
                    });
                }
            }
            else
            {
                foreach (var item in req.Products)
                {
                    long shopID = orderDetailList.FirstOrDefault(x => x.PropertyValueIds == item.RefSkuID)?.ShopID ?? 0;
                    data.Add(new DeductModel
                    {
                        ProductID = item.ProductID,
                        RefSkuID = item.RefSkuID,
                        StockItemID = 0,
                        SkuID = 0,
                        Quantity = item.Quantity,
                        ShopID = shopID
                    });
                }
            }

            var mallcooStockList = data.Where(a => a.StockItemID == 0).ToList();
            result.Data = data;
            //猫库库存扣减
            Result res = CustomOrderBusiness.GetInstance.MallcooDeductInventory(mallcooStockList, requestModel.MallID, productList, specToUpdateQuaList_Mall);

            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                if (drpRes.BizCode == 1)
                {
                    //退还 经销上库存
                    CustomOrderBusiness.GetInstance.CreateReturnStockTask(orderTradeModel, data.Where(x => x.StockItemID > 0).ToList(),"");
                }
            }
            return result;
        }


        /// <summary>
        /// 获取InventoryProductModel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="shoppingCarts"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private List<InventoryProductModel> GetInventoryProductModel(BCOrderSubmitRequest request, List<BatchCustomOrderDetail> orderDetailList)
        {
            var data = new List<InventoryProductModel>();
            foreach (var orderDetail in orderDetailList)
            {
                data.Add(new InventoryProductModel
                {
                    ProductID = orderDetail.ProductID,
                    RefSkuID = orderDetail.PropertyValueIds,
                    UserCode = "",
                    Quantity = orderDetail.Quantity
                });
            }

            return data;
        }

        /// <summary>
        /// 库存扣减成功
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderDictForShopAndTransportFormType"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        private void InventorySuccess(OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder, List<BatchCustomOrderDetail> orderDetailList, Dictionary<BatchCustomOrder, List<long>> orderWithItemDict)
        {
            ScreenOrder(orderTradeModel, batchCustomOrder, orderDetailList, orderWithItemDict, Code.CodeEnum.Success);
        }

        /// <summary>
        /// 筛选订单并创建（本地或第三方库存）
        /// </summary>
        /// <param name="orderTradeModel"></param>
        /// <param name="orderList"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="orderWithItemDict"></param>
        /// <param name="resultCode"></param>
        /// <returns></returns>
        public Result ScreenOrder(OrderTrade orderTradeModel, BatchCustomOrder batchCustomOrder, List<BatchCustomOrderDetail> odList, Dictionary<BatchCustomOrder, List<long>> orderWithItemDict, CodeEnum resultCode)
        {
            Result result = new Result();
            //保存订单及订单详细的数据
            var resultCreateOrder = CreateOrder(orderTradeModel.ID, orderTradeModel.OrderTradeNo, batchCustomOrder, odList, orderWithItemDict);
            if (resultCreateOrder.Code == CodeEnum.Success)
            {
                //订单和订单的处理状态都改为已成功加已处理完成
                var ops = (OrderProcessState.Processed | OrderProcessState.UnSucces);
                if (resultCode == CodeEnum.Success)
                {
                    ops = (OrderProcessState.Processed | OrderProcessState.Succes);
                }

                batchCustomOrder.OrderProcessState = ops;

                //OrderTrade、所有Order、所有OrderDetail都更新到数据库中成功，则将订单交易表的处理状态变更为已处理加成功的状态
                orderTradeModel.OrderProcessState = ops;
            }
            else
            {
                result.Code = resultCreateOrder.Code;
                result.Message = resultCreateOrder.Message;
                return result;
            }
            return result;
        }

        /// <summary>
        /// 创建订单
        /// </summary>
        /// <param name="orderDictForShop"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Result CreateOrder(long orderTradeID, string orderTradeNo, BatchCustomOrder order, List<BatchCustomOrderDetail> orderDetailList, Dictionary<BatchCustomOrder, List<long>> orderWithItemDict)
        {
            Result result = new Result();
            //插入订单
            using (UnitOfWork work = new UnitOfWork())
            {
                order.OrderTradeID = orderTradeID;
                order.OrderTradeNo = orderTradeNo;
                BatchCustomOrder oModel = work.BatchCustomOrderRep.Add(order);
                work.Save();
                if (oModel == null || oModel.ID == 0)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "提交订单失败";
                    return result;
                }
                orderDetailList.ForEach(o =>
                {
                    if (orderWithItemDict[order].Contains(o.ProductID))
                    {
                        o.BCOrderID = order.ID;
                        o.BCOrderNo = order.BCOrderNo;
                    }
                });

                //插入订单详情
                foreach (var item in orderDetailList)
                {
                    try
                    {

                        BatchCustomOrderDetail dModel = work.BatchCustomOrderDetailRep.Add(item);
                        work.Save();
                        if (dModel == null || dModel.ID == 0)
                        {
                            result.Code = CodeEnum.Error;
                            result.Message = "提交订单失败";
                            return result;
                        }
                    }
                    catch (Exception ex)
                    {

                        throw;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// 库存扣减失败
        /// </summary>
        /// <param name="orderTradeModel"></param>
        private void InventoryFail(OrderTrade orderTradeModel)
        {
            //修改订单交易为未成功
            orderTradeModel.OrderProcessState = OrderProcessState.UnSucces | OrderProcessState.Processed;
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeRep.UpdateOrderStatus(orderTradeModel.ID, orderTradeModel.UpdatorID, orderTradeModel.Updator, orderTradeModel.OrderProcessState, orderTradeModel.PayOrderID);
                work.Save();
            }
        }

        /// <summary>
        /// 订单回滚
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="orderTradeNo"></param>
        /// <param name="promotionData"></param>
        private void OrderRollBack(long mallID, long userID, string orderTradeNo, string promotionData)
        {
            if (!string.IsNullOrEmpty(promotionData))
            {
                OrderBusiness.GetInstance.OrderRollBack(mallID, userID, orderTradeNo);
            }
        }

        /// <summary>
        /// 库存校验 如果经销商库存不够需要校验电商库存
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="specList"></param>
        /// <param name="specExpensesList"></param>
        /// <param name="requestModel"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Result> CheckDrpStore(long mallID, long userID, List<ProductSpecBModel> specList, BCOrderSubmitRequest request, List<Product> productList)
        {
            Result result = new Result();
            var productQtyDict = request.ProductModelList.GroupBy(x => x.PropertyValueIds).ToDictionary(x => x.Key, x => x.Sum(t => t.Quantity));
            //校验分销库存分销立即下单
            InventoryQueryRequest req = new InventoryQueryRequest(mallID, 0, userID);
            foreach (var item in request.ProductModelList)
            {
                req.Products.Add(new QueryProductModel
                {
                    ProductID = item.ProductID,
                    RefSkuID = item.PropertyValueIds,
                    UserCode = "",
                });
            }
            var res = await InventoryQueryService.GetInstance.Execute(req, mallID, userID.ToString());
            //若失败 则全部验证猫酷库存
            if (res.BizCode == 1)
            {
                foreach (var item in res.Data)
                {
                    if (productQtyDict.ContainsKey(item.RefSkuID) && productQtyDict[item.RefSkuID] > 0)
                    {
                        productQtyDict[item.RefSkuID] -= item.Quantity;
                        if (productQtyDict[item.RefSkuID] < 0) { productQtyDict[item.RefSkuID] = 0; }
                    }
                }
            }
            //如果经销商库存不够需要校验本地库存
            foreach (var item in productQtyDict)
            {
                if (item.Value == 0) { continue; }
                var spec = specList.FirstOrDefault(x => x.PropertyValueIds == item.Key);
                if (spec.StoreCount >= item.Value) { continue; }
                var product = productList.FirstOrDefault(t => t.ID == spec.ProductID);
                result.Code = CodeEnum.ProductNoStock;
                result.Message = $"商品库存不足:{product.Name}({spec.PropertyValueNames})";
                return result;
            }
            return result;
        }

        /// <summary>
        /// 获取订单明细
        /// </summary>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="order"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="productModel"></param>
        /// <returns></returns>
        public BatchCustomOrderDetail GetOrderDetailEntity(Product product, ProductSpecBModel productSpec, BatchCustomOrder order, ProductSpecExpenses productSpecExpenses
        , OrderProductSModel productModel)
        {
            BatchCustomOrderDetail batchCustomOrderDetail = new BatchCustomOrderDetail();
            batchCustomOrderDetail.MallID = product.MallID;
            batchCustomOrderDetail.ShopID = product.ShopID;
            batchCustomOrderDetail.OrderDetailNbr = Guid.NewGuid().ToString("n");
            batchCustomOrderDetail.BCOrderID = order.ID;
            batchCustomOrderDetail.BCOrderNo = order.BCOrderNo;
            batchCustomOrderDetail.Quantity = productModel.Quantity;
            batchCustomOrderDetail.RemainQuantity = productModel.Quantity;

            batchCustomOrderDetail.ProductID = product.ID;
            batchCustomOrderDetail.ProductName = product.Name;
            batchCustomOrderDetail.ProductCode = product.Code;
            batchCustomOrderDetail.ProductSpecCode = productSpec.Code;
            batchCustomOrderDetail.PropertyIds = productSpec.PropertyIds;
            batchCustomOrderDetail.PropertyNames = productSpec.PropertyNames;
            batchCustomOrderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            batchCustomOrderDetail.PropertyValueNames = productSpec.PropertyValueNames;

            batchCustomOrderDetail.MarketPrice = product.MarketPrice;
            batchCustomOrderDetail.SumPrice = productSpecExpenses.SumPrice;
            batchCustomOrderDetail.Price = productSpecExpenses.Price;
            batchCustomOrderDetail.Point = productSpecExpenses.Points;
            batchCustomOrderDetail.CostPrice = productSpecExpenses.CostPrice;

            batchCustomOrderDetail.SalePrice = productSpecExpenses.Price;
            batchCustomOrderDetail.SalePoint = productSpecExpenses.Points;
            batchCustomOrderDetail.SubTotalPrice = batchCustomOrderDetail.SalePrice * batchCustomOrderDetail.Quantity;
            batchCustomOrderDetail.SubTotalPoints = batchCustomOrderDetail.SalePoint * batchCustomOrderDetail.Quantity;
            batchCustomOrderDetail.SubTotalPrice2 = batchCustomOrderDetail.SubTotalPrice - batchCustomOrderDetail.BackPrice;
            batchCustomOrderDetail.SubTotalPoints2 = batchCustomOrderDetail.SubTotalPoints - batchCustomOrderDetail.BackPoints;
            batchCustomOrderDetail.CustomTotalPoints = 0;
            batchCustomOrderDetail.CustomTotalPrice = 0;

            batchCustomOrderDetail.Creator = order.Creator;
            batchCustomOrderDetail.CreatorID = order.CreatorID;
            batchCustomOrderDetail.Updator = order.Updator;
            batchCustomOrderDetail.UpdatorID = order.UpdatorID;

            return batchCustomOrderDetail;
        }

        /// <summary>
        /// request 转成OrderSubmitSModel
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        private OrderSubmitSModel ConvertToRequestModel(BCOrderSubmitRequest request, long uid, long mallId, string userName, string mobile, string completePay_Url, int pay_ExpireMintues)
        {
            var model = ModelConverter.ConvertObject<BCOrderSubmitRequest, OrderSubmitSModel>(request);
            model.MallID = mallId;
            model.Mobile = mobile;
            model.OrderType = 0;
            model.UserID = uid;
            model.UserName = userName;
            model.CompletePay_Url = completePay_Url;
            model.Pay_ExpireMintues = pay_ExpireMintues;
            model.promotionData = request.PromotionData;
            model.UserInvoiceId = request.UserInvoiceId;
            return model;
        }
        #endregion

        #region 订单取消
        /// <summary>
        /// 取消订单
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="orderTradeId">订单交易Id</param>
        /// <returns></returns>
        public Result CancelOrder(long uid, string uName, long mid, long orderTradeId)
        {
            Result result = new Result();
            #region 并发锁
            bool locked = orderRep_Redis.LockeTake(orderTradeId, "CancelOrder");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            #endregion 

            #region 基础数据获取及校验
            OrderTrade orderTrade = null;
            BatchCustomOrder order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                orderTrade = work.OrderTradeRep.GetOrderTradeById(orderTradeId, mid, uid);
                if (orderTrade == null)
                {
                    result.Code = CodeEnum.OrderCollectIsNotExists;
                    result.Message = "订单不存在[01]";
                    //解除并发锁
                    orderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }
                //支付状态
                if (orderTrade.OrderPayStatus != OrderPayStatus.Unpay)
                {
                    result.Code = CodeEnum.OrderCollectOrderPayStatusError;
                    result.Message = "只能取消未支付订单";
                    orderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }


                //获取订单交易对应的所有订单详细
                order = work.BatchCustomOrderRep.GetList(x => x.OrderTradeID == orderTradeId).FirstOrDefault();

                if (order.BCOrderStatus == BCOrderStatus.CancelBySystem || order.BCOrderStatus == BCOrderStatus.CancelByUser)
                {
                    result.Code = CodeEnum.OrderCollectOrderPayStatusError;
                    result.Message = "订单已取消，请勿重复";
                    orderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
                    return result;
                }

            }
            #endregion

            //TransactionScope 中不能有多个Context
            //注：现在的配置只支持单数据库的本地事务（若要连接多个数据库做事务管理则需要打开服务和防火墙之类的配置）
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    //退库存，需要退经销商库存，能否使用DrpReturnStockTask
                    CustomReturnInventroy(order, work);

                    //退积分（如果有使用积分支付的话）
                    work.BatchCustomOrderRep.CancelOrder(uid, uName, orderTradeId);

                    //提交事务
                    scope.Complete();


                    //退积分（如果有使用积分支付的话）
                    ReturnBonus(orderTrade, order);

                    //todo-perry: 重置用户对于该商品的购买数量记录

                    //券回滚 
                    orderCancelRollbackCoupon(mid, uid, orderTrade, order);
                }
            }

            DelUnPayOrderCancelTask(order.ID);
            result.Message = "取消订单成功";
            orderRep_Redis.LockRelease(orderTradeId, "CancelOrder");
            return result;
        }


        /// <summary>
        /// 定制单取消
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetailList"></param>
        /// <param name="work"></param>
        private void CustomReturnInventroy(BatchCustomOrder order, UnitOfWork work)
        {
            var task = new DrpReturnStockTask();
            task.OrderTradeID = order.OrderTradeID;
            task.UID = order.UID;
            task.ReturnType = 3;
            task.MallID = order.MallID;
            drpReturnStockTaskRep.Insert(task);
        }

        /// <summary>
        /// 订单取消后需要删除任务
        /// </summary>
        /// <param name="orderIds"></param>
        public void DelUnPayOrderCancelTask(long orderId)
        {
            batchCustomOrderCancelTaskRep.DeleteMany(x => orderId == x.OrderId);
        }

        /// <summary>
        /// 退还积分
        /// </summary>
        /// <param name="orderTrade"></param>
        private void ReturnBonus(OrderTrade orderTrade, BatchCustomOrder order)
        {
            if (!orderTrade.MemberPay)
            {
                //没有积分支付方式时，无需做积分退还操作
                return;
            }

            #region 将退还积分任务添加到定时任务中
            BonusReturnTask brTaskEntity = new BonusReturnTask()
            {
                Bonus = (double)orderTrade.TotalPoints,
                BonusAction = (int)Mc.ClientUser.Enum.BonusAction.Product_Redu_Return,
                BonusTime = DateTime.Now,
                IdentityID = orderTrade.OrderTradeNo,
                OrderTradeNo = orderTrade.OrderTradeNo,
                MallID = orderTrade.MallID,
                UserID = orderTrade.UID,
                Reason = "批量定制订单取消（用户手动取消）退还酒币"
            };
            BonusReturnTaskRep.Insert(brTaskEntity);
            #endregion

            #region 将退还积分保存在订单交易流水中
            OrderTradeDetail tradeDetail = new OrderTradeDetail()
            {
                MallID = orderTrade.MallID,
                MemberPay = true,
                TradePipelineType = TradePipelineType.ManualRefund,
                OrderTradeID = orderTrade.ID,
                OrderTradeNo = orderTrade.OrderTradeNo,
                UpdateTime = DateTime.Now,
                PayType = Mc.Mall.Enum.PayType.NoSelect,
                TotalPoints = orderTrade.TotalPoints,
                Desc = brTaskEntity.Reason
            };
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderTradeDetailRep.Add(tradeDetail);
            }
            #endregion
        }

        /// <summary>
        /// 券回滚
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="orderTrade"></param>
        /// <param name="orderDetailList"></param>
        private void orderCancelRollbackCoupon(long mid, long uid, OrderTrade orderTrade, BatchCustomOrder batchCustomOrder)
        {
            List<BCOrderPromotionDetail> orderPromotionDetail = bcOrderPromotionDetailRep.GetList(o => o.OrderID == batchCustomOrder.ID && o.Type == OrderPromotionDetailType.Order);
            bool isPromotion = false;
            var promotions = orderPromotionDetail.SelectMany(o => o.PromotionItems);
            if (promotions.Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Count() > 0)
            {
                isPromotion = true;
            }
            if (isPromotion)
            {
                OrderBusiness.GetInstance.OrderRollBack(mid, uid, orderTrade.OrderTradeNo);
            }
        }

        #endregion

        #region 订单列表

        /// <summary>
        /// 订单列表（订单列表页面专用查询）
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <param name="orderType">查询状态：(0:全部，1：待付款，2：已付款，5：已生成订单，99：已取消,6：售后)</param>
        /// <param name="pi"></param>
        /// <param name="ps"></param>
        /// <returns></returns>
        public List<BatchCustomOrder> GetOrderList(long uid, long mid, int orderType, int pi = 0, int ps = 10)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                IQueryable<BatchCustomOrder> orderList = null;
                //生成成功的订单
                OrderProcessState orderProcessState = OrderProcessState.Processed | OrderProcessState.Succes;


                switch (orderType)
                {
                    case 1://未支付
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && x.BCOrderStatus == BCOrderStatus.UnPay, pi, ps);
                        break;
                    case 2://已付款
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && x.BCOrderStatus == BCOrderStatus.Payed, pi, ps);
                        break;
                    case 5://已生成订单（包含部分生成）
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && (x.BCOrderStatus == BCOrderStatus.PartCompleted || x.BCOrderStatus == BCOrderStatus.Completed), pi, ps);
                        break;
                    case 99://已取消
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                            && (x.BCOrderStatus == BCOrderStatus.CancelByUser || x.BCOrderStatus == BCOrderStatus.CancelBySystem), pi, ps);
                        break;

                    case 6://售后本期不支持，默认返回全部
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState
                       && (x.AllRefund || x.HasRefunding), pi, ps);
                        break;
                    case 0://全部
                    default://全部
                        orderList = work.BatchCustomOrderRep.GetListPage(x => x.UID == uid && x.MallID == mid && x.Status == Status.Normal && x.OrderProcessState == orderProcessState, pi, ps);
                        break;
                }

                return orderList.ToList();
            }
        }


        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public List<BatchCustomOrderDetail> GetListByOrderIds(IEnumerable<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderDetailRep.GetListByOrderIds(orderIds).ToList();
            }
        }

        /// <summary>
        /// 根据主订单ids集合获取对应的订单详细集合
        /// </summary>
        /// <param name="orderIds">主订单id集合</param>
        /// <returns></returns>
        public List<BatchCustomOrderDetail> GetListByOrderId(long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderDetailRep.GetListByOrderId(orderId).ToList();
            }
        }

        /// <summary>
        /// 获取批量定制单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public BatchCustomOrder GetById(long orderId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderRep.Get(x => x.ID == orderId);
            }
        }

        /// <summary>
        /// 获取批量定制单
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public bool ExsitByUserId(long mallId, long userId)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderRep.IsExists(x => x.MallID == mallId && x.UID == userId);
            }
        }

        #endregion

        #region 线下打款 -  用户确认已打款

        /// <summary>
        /// 下线打款订单确认汇款
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="tradeID"></param>
        /// <param name="uid"></param>
        public Result ConfirmRemit(long mallID, long tradeID, long uid, string uName)
        {
            var result = new Result();
            if (!orderRep_Redis.LockeTake(tradeID, "ConfirmRemit_FORCE", 1))
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "操作中，请勿重复提交";
                return result;
            }
            bool lockedForce = orderRep_Redis.LockeTake(tradeID, "OS_FORCE_ConfirmRemit", 5);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "操作中，请勿重复提交";
                return result;
            }
            var orderList = GetListByTradeId(tradeID, uid);
            if (orderList.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "未查到批量定制订单信息";
                return result;
            }
            var upPayTask = GetUnPayTask(orderList.Select(x => x.ID).ToList());
            //确认打款后 72小时 后再自动取消退款
            UpdateUnPayOrderCancelTask(upPayTask.Select(x => x.ID).ToList(), DateTime.Now.AddDays(3));

            using (UnitOfWork work = new UnitOfWork())
            {
                work.BatchCustomOrderRep.UpdateRemitStatus(mallID, tradeID, uid, uName, RemitStatusEnum.UnAudit);
            }

            orderRep_Redis.LockRelease(tradeID, "OS_FORCE_ConfirmRemit");
            return result;
        }

        #endregion


        /// <summary>
        /// 获取未支付取消任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public BatchCustomOrderCancelTask GetUnPayTask(long orderId)
        {
            return batchCustomOrderCancelTaskRep.Get(x => x.OrderId == orderId);
        }

        /// <summary>
        /// 获取未支付取消任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public List<BatchCustomOrderCancelTask> GetUnPayTask(List<long> orderIds)
        {
            if (orderIds == null || orderIds.Count == 0)
            {
                return new List<BatchCustomOrderCancelTask>();
            }
            return batchCustomOrderCancelTaskRep.GetList(x => orderIds.Contains(x.OrderId));
        }

        /// <summary>
        /// 更新订单取消任务时间
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="cancelTime"></param>
        public void UpdateUnPayOrderCancelTask(List<long> ids, DateTime cancelTime)
        {
            batchCustomOrderCancelTaskRep.UpdateMany(x => ids.Contains(x.ID), x => x.Set(t => t.CancelTime, cancelTime));
        }

        /// <summary>
        /// 获取订单对应的优惠金额
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Tuple<decimal, decimal> HandleOrderPromotionPrice(long orderId)
        {
            decimal promotionPrice = 0;
            decimal subPromotionPrice = 0;

            List<BCOrderPromotionDetail> promotionDetailList = bcOrderPromotionDetailRep.GetList(x => x.OrderID == orderId && x.Type == Enum.OrderPromotionDetailType.Order);
            if (promotionDetailList.Count == 0)
            {
                return new Tuple<decimal, decimal>(0, 0);
            }

            foreach (BCOrderPromotionDetail promotionDetail in promotionDetailList)
            {
                if (promotionDetail.PromotionItems == null || promotionDetail.PromotionItems.Count == 0)
                {
                    continue;
                }
                // 暂时只有优惠券优惠，如果有其它的优惠注意积分特殊情况
                subPromotionPrice += promotionDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
                promotionPrice += promotionDetail.PromotionItems.Sum(x => x.PromotionPrice);
            }

            return new Tuple<decimal, decimal>(promotionPrice, subPromotionPrice);
        }

        /// <summary>
        /// 获取订单对应的优惠金额
        /// </summary>
        /// <param name="orderId"></param>
        /// <returns></returns>
        public Dictionary<long, Tuple<decimal, decimal>> HandleOrderPromotionPrice(List<long> orderIds)
        {
            if (orderIds.Count == 0)
            {
                return null;
            }


            List<BCOrderPromotionDetail> promotionDetailList = bcOrderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order);
            if (promotionDetailList.Count == 0)
            {
                return new Dictionary<long, Tuple<decimal, decimal>>();
            }

            Dictionary<long, Tuple<decimal, decimal>> result = new Dictionary<long, Tuple<decimal, decimal>>();
            foreach (var orderId in orderIds)
            {
                var promotionDetails = promotionDetailList.Where(x => x.OrderID == orderId).ToList();
                if (promotionDetails == null || promotionDetails.Count == 0)
                {
                    result.Add(orderId, new Tuple<decimal, decimal>(0, 0));
                    continue;
                }

                decimal promotionPrice = 0;
                decimal subPromotionPrice = 0;
                foreach (BCOrderPromotionDetail promotionDetail in promotionDetails)
                {
                    if (promotionDetail.PromotionItems == null || promotionDetail.PromotionItems.Count == 0)
                    {
                        continue;
                    }
                    // 暂时只有优惠券优惠，如果有其它的优惠注意积分特殊情况
                    subPromotionPrice += promotionDetail.PromotionItems.Sum(x => x.SubPromotionPrice);
                    promotionPrice += promotionDetail.PromotionItems.Sum(x => x.PromotionPrice);
                }
                result.Add(orderId, new Tuple<decimal, decimal>(promotionPrice, subPromotionPrice));
            }

            return result;
        }

        /// <summary>
        /// 根据交易单ID获取批量定制单
        /// </summary>
        /// <param name="orderTradeId"></param>
        /// <returns></returns>
        public List<BatchCustomOrder> GetListByTradeId(long orderTradeId, long uid)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                return work.BatchCustomOrderRep.GetList(x => x.OrderTradeID == orderTradeId && x.UID == uid && x.Status == Status.Normal).ToList();
            }
        }


        #region 通用方法


        // <summary>
        /// 定制活动相关配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="productId"></param>
        /// <param name="depositUniqueID"></param>
        /// <returns></returns>
        public Result<Tuple<List<CustomActivity>, List<CustomConfig>>> CheckCustomActivity(long mallId, long uid, List<long> productIds, BCOrderSubmitRequest request)
        {
            var result = new Result<Tuple<List<CustomActivity>, List<CustomConfig>>>();
            List<CustomActivity> activities = CustomActRep.GetActivities(x => x.MallID == mallId && x.Status == Status.Normal && x.IsOnline && productIds.Contains(x.ProductID));
            if (activities.Count == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "未查到定制配置";
                return result;
            }
            var products = ProductBusiness.GetInstance.GetListByIds(productIds, Status.Normal);
            if (products.Count == 0 || products.Exists(x => x.OnSaleStatus != OnSaleStatus.OnSale))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "商品不存在或未上线";
                return result;
            }

            var actIds = activities.Select(x => x.ID).ToList();
            List<CustomConfig> customConfigs = customConfigRep.GetConfigs(x => x.Status == Status.Normal && actIds.Contains(x.ActID) && x.MallID == mallId);
            List<CustomConfig> newCustomConfigs = new List<CustomConfig>();
            Result res = new Result();
            res = GetCustomConfigsForCreation(activities, customConfigs, request, newCustomConfigs);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = res.Code;
                result.Message = res.Message;
                return result;
            }

            result.Data = new Tuple<List<CustomActivity>, List<CustomConfig>>(activities, newCustomConfigs);
            return result;
        }

        private Result GetCustomConfigsForCreation(List<CustomActivity> activities, List<CustomConfig> customConfigs, BCOrderSubmitRequest request, List<CustomConfig> newCustomConfigs)
        {
            Result result = new Result();
            var activity = activities.Where(x => x.ActType == ActTypeEnum.Creation).ToList();
            if (activity.Count == 0) { return result; }
            var productIds = activity.Select(x => x.ProductID).ToList();
            var models = request.ProductModelList.Where(x => productIds.Contains(x.ProductID)).ToList();
            foreach (var model in models)
            {
                var config = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.WineLabel);
                if (config == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config.ID)) { newCustomConfigs.Add(config); }
                var config1 = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.WineLabelBack);
                if (config1 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "酒标背景配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config1.ID)) { newCustomConfigs.Add(config1); }
                var config2 = customConfigs.FirstOrDefault(x => x.SkuID == model.PropertyValueIds && x.Type == CustomConfigType.Wishes);
                if (config2 == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "寄语配置不存在";
                    return result;
                }
                if (!newCustomConfigs.Exists(x => x.ID == config2.ID)) { newCustomConfigs.Add(config2); }
            }

            return result;
        }


        #endregion

        #region 退款相关
        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="work"></param>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<BatchCustomOrder, List<BatchCustomOrderDetail>> CheckData(EFContext context, long mallId, long bcOrderId, long uid)
        {
            var res = new ResponseModel<BatchCustomOrder, List<BatchCustomOrderDetail>>();
            var bcOrder = context.BatchCustomOrder.FirstOrDefault(x => x.MallID == mallId && x.UID == uid && x.ID == bcOrderId);
            if (bcOrder == null)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            res.Data = bcOrder;
            var orderDetails = context.BatchCustomOrderDetail.Where(x => x.BCOrderID == bcOrder.ID && x.Status == Status.Normal).ToList();
            if (bcOrder.BCOrderStatus != BCOrderStatus.Payed || orderDetails.Exists(x => x.RemainQuantity < x.Quantity))
            {
                res.Code = CodeEnum.Error;
                res.Message = "已开始定制，暂不支持申请退款";
                return res;
            }
            res.Data2 = orderDetails;
            var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.BCOrderID == bcOrder.ID 
            && x.ReturnStatus != BCReturnStatus.Reject && x.ReturnStatus != BCReturnStatus.Cancel && x.Status == Status.Normal);
            if (returnOrder != null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "已退款，请刷新后重试";
                return res;
            }
            return res;
        }


        /// <summary>
        /// 申请退款
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<BCReturnOrderDto> ApplyReturnOrder(ApplyReturnOrderRequest request, long uid)
        {
            var result = new ResponseModel<BCReturnOrderDto>();
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (!OrderRep_Redis.LockeTake(request.BCOrderID, "OS_BCOrderReturn", 1))
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "正在处理中，请勿重复提交";
                return result;
            }
            BatchCustomOrder batchOrder = null;
            using (EFContext context = new EFContext())
            {
                batchOrder = context.BatchCustomOrder.FirstOrDefault(x => x.ID == request.BCOrderID && x.UID == uid);
                if (batchOrder == null)
                {
                    result.Code = CodeEnum.ParameterError;
                    result.Message = "参数错误";
                    return result;
                }
                if (batchOrder.HasRefunding)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "订单正在退款中，请勿重复操作";
                    return result;
                }
                if (batchOrder.AllRefund)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "订单已全部退款，请勿重复操作";
                    return result;
                }
            }
            var res = Service.Client.APIClient.GetInstance.BCustomApplyReturnOrder(new ContractModel.Custom.request.BCApplyReturnOrderRequest
            {
                BCOrderID = batchOrder.ID,
                MallID = batchOrder.MallID,
                ForceAutoRefund = false,
                Operator = RepositoryConfig.GetEnCodeParam(user.NickName),
                OperatorID = user.ID,
                ReturnNote = request.ReturnNote,
                ReturnReason = request.ReturnReason,
                UID = batchOrder.UID
            });
            if (res.Code != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            result.Data = ModelConverter.ConvertObject<BatchCustomReturnOrderDto, BCReturnOrderDto>(res.Data);
            return result;
        }



        /// <summary>
        /// 批量退单取消
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel CancelOrderRefund(CancelBCRefundRequest request, long uid)
        {
            var res = new ResponseModel();
            if (!OrderRep_Redis.LockeTake(request.BCOrderRefundID, "BCOrderRefund"))
            {
                res.Code = CodeEnum.RepeatSubmit;
                res.Message = "正在处理中，请勿重复提交";
                return res;
            }
            TransactionOptions transactionOption = new TransactionOptions();

            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (EFContext context = new EFContext())
                {
                    var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.MallID == request.MallID && x.UID == uid && x.ID == request.BCOrderRefundID && x.Status == Status.Normal);
                    if (returnOrder == null)
                    {
                        res.Code = CodeEnum.ParameterError;
                        res.Message = "参数错误";
                        OrderRep_Redis.LockRelease(request.BCOrderRefundID, "BCOrderRefund");
                        return res;
                    }
                    if (returnOrder.ReturnStatus == BCReturnStatus.Cancel)
                    {
                        res.Code = CodeEnum.Error;
                        res.Message = "退单已取消，请勿重复操作";
                        OrderRep_Redis.LockRelease(request.BCOrderRefundID, "BCOrderRefund");
                        return res;
                    }
                    if (returnOrder.ReturnStatus != BCReturnStatus.Apply)
                    {
                        res.Code = CodeEnum.Error;
                        res.Message = "当前暂不支持取消，请刷新后重试";
                        OrderRep_Redis.LockRelease(request.BCOrderRefundID, "BCOrderRefund");
                        return res;
                    }
                    var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
                    var userName = string.IsNullOrWhiteSpace(user.NickName) ? "" : RepositoryConfig.GetEnCodeParam(user.NickName);
                    var row = UpdateReturnCancel(context, returnOrder.ID, uid, userName);
                    if (row < 1)
                    {
                        res.Code = CodeEnum.Error;
                        res.Message = "取消失败，请刷新后重试";
                        return res;
                    }
                    row = UpdateOrderReturnCancel(context, returnOrder.BCOrderID, uid, userName);
                    if (row < 1)
                    {
                        res.Code = CodeEnum.Error;
                        res.Message = "取消失败，请刷新后重试";
                        return res;
                    }
                    scope.Complete();
                    OrderRep_Redis.LockRelease(request.BCOrderRefundID, "BCOrderRefund");
                    return res;
                }
            }
        }

        /// <summary>
        /// 更新订单退款字段
        /// </summary>
        /// <param name="context"></param>
        /// <param name="bCOrderID"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private int UpdateOrderReturnCancel(EFContext context, long bCOrderID, long uid, string userName)
        {
            string sqlUpdate = "update `batch_custom_order` set has_refunding = 0,all_refund=0,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id;";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",bCOrderID)
           };
            int row = context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            context.SaveChanges();
            return row;
        }

        /// <summary>
        /// 更新退款单状态
        /// </summary>
        /// <param name="context"></param>
        /// <param name="id"></param>
        /// <param name="cancel"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private int UpdateReturnCancel(EFContext context, long id, long uid, string userName)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @OrderStatus,cancel_time=@updateTime,updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id and return_status=@conditionStatus";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@OrderStatus",(int)BCReturnStatus.Cancel),
                new MySqlParameter("@uid",uid),
                new MySqlParameter("@updator",userName),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@conditionStatus",(int)BCReturnStatus.Apply),
                new MySqlParameter("@id",id)
           };
            int row = context.Database.ExecuteSqlCommand(sqlUpdate, parms);
            context.SaveChanges();
            return row;
        }


        /// <summary>
        /// 获取退款明细
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetOrderRefundDetailDto> GetOrderRefundDetail(GetOrderRefundDetailRequest request, long uid)
        {
            var res = new ResponseModel<GetOrderRefundDetailDto>();
            res.Data = new GetOrderRefundDetailDto();
            using (EFContext context = new EFContext())
            {
                var returnOrder = context.BatchCustomReturnOrder.Where(x => x.MallID == request.MallID && x.UID == uid && x.BCOrderID == request.BCOrderID && x.Status == Status.Normal && x.ReturnStatus != BCReturnStatus.Cancel).OrderByDescending(x=>x.ID).FirstOrDefault();
                if (returnOrder == null)
                {
                    res.Code = CodeEnum.ParameterError;
                    res.Message = "未查询到退款信息";
                    return res;
                }
                var shop = ShopShowConfigBusiness.GetInstance.GetInfo(returnOrder.MallID, returnOrder.ShopID);
                res.Data.ReturnTime = GetReturnTime(returnOrder);
                
                res.Data.BCOrderID = returnOrder.BCOrderID;
                res.Data.BCOrderNo = returnOrder.BCOrderNo;
                res.Data.BCOrderRefundID = returnOrder.ID;
                res.Data.RejectReason = returnOrder.RejectReason;
                res.Data.ReturnAmount = returnOrder.ReturnAmount;
                res.Data.ReturnBonus = returnOrder.ReturnBonus;
                res.Data.ReturnNote = returnOrder.ReturnNote;
                res.Data.ReturnReason = returnOrder.ReturnReason;
                res.Data.ReturnStatus = GetReturnStatus(returnOrder.ReturnStatus);
                res.Data.ShopName = shop?.ShopName ?? "";
                return res;
            }
        }

        /// <summary>
        /// 退单详情时间
        /// </summary>
        /// <param name="returnOrder"></param>
        /// <returns></returns>
        private DateTime GetReturnTime(BatchCustomReturnOrder returnOrder)
        {
            var returnTime = returnOrder.ApplyTime;
            switch (returnOrder.ReturnStatus)
            {
                case BCReturnStatus.Reject:
                    returnTime = returnOrder.RejectTime.HasValue ? returnOrder.RejectTime.Value : returnTime;
                    break;
                case BCReturnStatus.Approved:
                case BCReturnStatus.WaitReturn:
                    returnTime = returnOrder.CheckTime.HasValue ? returnOrder.CheckTime.Value : returnTime;
                    break;
                case BCReturnStatus.Returned:
                    returnTime = returnOrder.CompleteTime.HasValue ? returnOrder.CompleteTime.Value : returnTime;
                    break;
                case BCReturnStatus.ReturnFail:
                case BCReturnStatus.Cancel:
                case BCReturnStatus.Apply:
                default:
                    break;
            }
            return returnTime;
        }

        /// <summary>
        /// 退单状态
        /// </summary>
        /// <param name="returnStatus"></param>
        /// <returns></returns>
        public int GetReturnStatus(BCReturnStatus returnStatus)
        {
            var status = 0;
            switch (returnStatus)
            {
                case BCReturnStatus.Apply:
                    status = 1;
                    break;
                case BCReturnStatus.Reject:
                    status = 4;
                    break;
                case BCReturnStatus.Approved:
                    status = 2;
                    break;
                case BCReturnStatus.WaitReturn:
                    status = 3;
                    break;
                case BCReturnStatus.Returned:
                    status = 5;
                    break;
                case BCReturnStatus.ReturnFail:
                case BCReturnStatus.Cancel:
                    break;
                default:

                    break;
            }
            return status;
        }


        #endregion


        /// <summary>
        /// 申请开票信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderTradeID"></param>
        internal void SaveBCInvoice(long mallID, long shopID, long orderTradeID)
        {
            var entity= bCOrderInvoiceRep.Get(x => x.MallID == mallID && x.BCOrderTradeID == orderTradeID,readPreference:ReadPreference.PrimaryPreferred);
            if (entity != null) { return; }
            entity = new BCOrderInvoice(mallID, shopID,orderTradeID);
            bCOrderInvoiceRep.Insert(entity);
        }

    }

}
