using Mc.Mall.Enum;
using Mc.PayCenter.Protocol.Std;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ThirdPlatform.Request;
using ShoppingMall.ContractModel.ThirdPlatform.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Entity.ThirdPlatform;
using ShoppingMall.Enum;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Redis;
using ShoppingMall.Service.Settlement;
using ShoppingMall.Service.ThirdPlatform;
using ShoppingMall.ThirdParty.Service.Impl.Settlement;
using ShoppingMallService.Business;

namespace ShoppingMall.Service.ChengQuan
{
    /// <summary>
    /// 橙券订单相关
    /// </summary>
    public class CQOrderService
    {
        #region GetInstance
        private static Lazy<CQOrderService> _lazy = new Lazy<CQOrderService>(() => { return new CQOrderService(); });
        public static CQOrderService GetInstance
        {
            get { return _lazy.Value; }
        }
        private CQOrderService() { }



        #endregion

        #region 仓储

        private static ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        private static OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 第三方订单自主创建任务
        /// </summary>
        private ThirdPartyOrderBuyTaskRepository thirdPartyOrderBuyTaskRep => RepositoryContainer.Resolve<ThirdPartyOrderBuyTaskRepository>();

        /// <summary>
        /// 下游分销商 与猫酷订单对应关系
        /// </summary>
        private DownstreamOrderRepository downstreamOrderRep => RepositoryContainer.Resolve<DownstreamOrderRepository>();


        /// <summary>
        /// 订单redis仓储
        /// </summary>
        private ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        #endregion

        private static string OrderSubmit_Lock_Prefix = "downstream_orderSubimit";

        /// <summary>
        /// 订单提交
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<ResponseModel<VirtualSubmitForCQModel>> OrderSubmit(VirtualSubmitForCQRequest request)
        {
            var response = CheckRequest(request);
            if (response.Code != 1)
            {
                return response;
            }
            string key = $"{request.MallID}_{request.ThirdOrderID}";
            var isLock = rep_Redis.LockeTake(key, OrderSubmit_Lock_Prefix, 10);
            if (!isLock)
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.InSubmitOrder, "正在执行中，请勿重复下单");
            }
            var isExist = downstreamOrderRep.IsExist(request.MallID, request.ThirdOrderID);
            if (isExist)
            {
                rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.OrderNoExist, "订单已存在，请勿重复下单");
            }

            ProductSpec sku;
            Product product;
            ProductSpecExpenses specExp;
            Order order;
            OrderTrade orderTradeModel;
            OrderDetail orderDetail;
            var nowTime = DateTime.Now;

            using (UnitOfWork work = new UnitOfWork())
            {
                var checkRes = await CheckProduct(request, work);
                if (checkRes.Code != 1)
                {
                    rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                    response.Code = checkRes.Code;
                    response.Message = checkRes.Message;
                    return response;
                }
                product = checkRes.Data.Item1;
                sku = checkRes.Data.Item2;
                specExp = checkRes.Data.Item3;
            }
            //京东plus会员 需要验证手机号是否可以
            var checkReq = new ThirdPlatform.Param.ThirdOrderCheckParam();
            checkReq.ProductSource3TP = product.ProductSource3TP;
            checkReq.ProductCode = product.Code;
            checkReq.ProductSpecCode = sku.Code;
            checkReq.MallID = request.MallID;
            checkReq.Mobile = request.RechargeNumber;
            var PreCheckRes = await ThirdPlatformFactory.GetInstance.OrderPreCheck(checkReq);
            if (PreCheckRes.Code != 1)
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail(PreCheckRes.Code, PreCheckRes.Message);
            }
            var shop = shopShowConfigRep.Get(x => x.MallID == request.MallID && x.ShopID == product.ShopID);
            if (shop == null)
            {
                rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服");
            }
            decimal totalAmount = request.Quantity * specExp.SumPrice;
            bool decuctStockOk = false;
            using (UnitOfWork work = new UnitOfWork())
            {
                //1、创建交易单
                orderTradeModel = GetOrderTrade(work, request.MallID, request.OperatorID, request.Operator, totalAmount, nowTime);

                //2、创建订单
                order = GetOrder(work, orderTradeModel, product, shop, request.OperatorID, request.Operator, totalAmount, nowTime);

                //3、创建订单明细
                orderDetail = GetOrderDetail(work, order, shop, product, sku, specExp, request.Quantity, nowTime);

                //4、扣库存
                decuctStockOk = work.ProductSpecRep.StockDeductSingle(product.ID, sku.ID, request.Quantity);
            }
            OrderExpand orderExpand = new OrderExpand();
            orderExpand.OrderID = order.ID;
            orderExpand.MallID = order.MallID;
            orderExpand.ShopID = order.ShopID;
            orderExpand.DownstreamOrderNo = request.ThirdOrderID;
            orderExpand.Recharge = new ProductRecharge
            {
                OrderType = product.ProductPlatform == ProductPlatformEnum.ChengQuan_Tel ? 3 : 2,
                ThirdOrderNo = request.ThirdOrderID,
                RechargeNumger = request.RechargeNumber
            };
            orderExpandRep.Insert(orderExpand);

            if (!decuctStockOk)
            {
                // 取消已有订单
                CancelOrder(request.MallID, orderTradeModel.ID, request.OperatorID, request.Operator);
                rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ProductNoStock, "商品库存不足");
            }


            //记录下游订单
            downstreamOrderRep.Insert(new DownstreamOrder(order.MallID, order.OrderTradeID, order.ID, request.ThirdOrderID, order.ProductSource3TP));

            //5、清计算中心扣款
            var res = await SettlementService.GetInstance.CallSettlementPre(order.MallID, order.OrderNo, order.TotalPrice, SettlementConfig.ISPNOChengQuan, SettlementConfig.CashBusinessID_ChengQuan, request.OperatorID, request.Operator);
            if (res.Code != 1)
            {
                // 取消已有订单
                CancelOrder(request.MallID, orderTradeModel.ID, request.OperatorID, request.Operator);
                rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.BalanceNotEnough, "账户余额不足，扣款失败");
            }

            //6、支付成功更新订单状态
            AppPayNewNotify payNotify = new AppPayNewNotify();
            payNotify.AppId = "";
            payNotify.PayOrderId = res.Data?.No ?? "";
            payNotify.Amount = order.TotalPrice;
            payNotify.OrderNo = orderTradeModel.OrderTradeNo;
            payNotify.TransactionId = res.Data?.No ?? "";
            payNotify.PayChannel = 0;
            payNotify.PaymentTime = nowTime;
            var payRes = PayCenterService.GetInstance.PayCallBack(payNotify);
            if (payRes.Code != 1)
            {
                // 取消已有订单
                CancelOrder(request.MallID, orderTradeModel.ID, request.OperatorID, request.Operator);
                rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请稍后重试");
            }

            ////7、添加异步充值任务 支持成功接口已经添加 
            //SaveThirdOrderTask(order);

            //返回结果
            VirtualSubmitForCQModel model = new VirtualSubmitForCQModel();
            model.ThirdOrderID = request.ThirdOrderID;
            model.OrderNo = order.OrderNo;
            model.RechargeNumber = request.RechargeNumber;
            model.State = 10;
            rep_Redis.LockRelease(key, OrderSubmit_Lock_Prefix);
            return ResponseModel<VirtualSubmitForCQModel>.Success(model);
        }

        /// <summary>
        /// 检查商品数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="work"></param>
        /// <param name="prodctSpec"></param>
        /// <param name="product"></param>
        /// <param name="specExp"></param>
        /// <returns></returns>
        private static async Task<ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>> CheckProduct(VirtualSubmitForCQRequest request, UnitOfWork work)
        {
            var sku = work.ProductSpecRep.Get(x => x.ID == request.SkuID);
            ProductSpec prodctSpec = sku;
            Product product = null;
            ProductSpecExpenses specExp = null;
            if (sku == null)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.ProductNotExist, "参数异常，未查询到指定商品");
            }
            product = work.ProductRep.Get(x => x.ID == sku.ProductID);
            if (product == null)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服");
            }
            if (product.Status != Status.Normal || product.OnSaleStatus != OnSaleStatus.OnSale || !sku.IsSale)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.ProductNotSale, "商品已下架");
            }
            if (product.ProductSource3TP != ProductSource3TP.ChengQuan && product.ProductSource3TP != ProductSource3TP.JDJingXuan)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.SystemError, "商品异常，请联系客服");
            }
            if (product.ProductPlatform == Enum.ProductPlatformEnum.ChengQuan_Tel && request.Quantity > 1)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.OrderProductOverQuantity, "话费商品下单数量不能超过1");
            }
            if (product.ProductPlatform == Enum.ProductPlatformEnum.ChengQuan_Direct && request.Quantity > 99)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.OrderProductOverQuantity, "直充商品下单数量不能超过99");
            }
            if (product.ProductPlatform == Enum.ProductPlatformEnum.JDPlus_Direct && request.Quantity > 1)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.OrderProductOverQuantity, "京东PLUS商品下单数量不能超过1");
            }
            if (sku.StoreCount < request.Quantity)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.ProductNoStock, "商品库存不足");
            }
            specExp = work.ProductSpecExpensesRep.Get(x => x.MallID == request.MallID && x.ProductSpecID == request.SkuID);
            if (specExp == null)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服");
            }

            if (request.SalePrice.HasValue && specExp.SumPrice != request.SalePrice.Value)
            {
                return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Fail((int)DownstreamApiCode.ProductPriceError, "商品价格有误，请检查");
            }


            return ResponseModel<Tuple<Product, ProductSpec, ProductSpecExpenses>>.Success(new Tuple<Product, ProductSpec, ProductSpecExpenses>(product, prodctSpec, specExp));
        }

        /// <summary>
        ///添加异步充值任务
        /// </summary>
        /// <param name="order"></param>
        private void SaveThirdOrderTask(Order order)
        {
            ThirdPartyOrderBuyTask tpobTask = new ThirdPartyOrderBuyTask()
            {
                MallID = order.MallID,
                ShopID = order.ShopID,
                OrderID = order.ID,
                OrderNo = order.OrderNo,
                ProductSource3TPP = ProductSource3TP.ChengQuan,
                CreatorID = order.UID,
                Creator = order.UserName,
                CreateTime = DateTime.Now,
            };
            tpobTask.CreatorID = tpobTask.UpdatorID = order.UID;
            tpobTask.Creator = tpobTask.Updator = order.UserName;
            tpobTask.CreateTime = tpobTask.UpdateTime = DateTime.Now;
            thirdPartyOrderBuyTaskRep.Add(tpobTask);
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private static ResponseModel<VirtualSubmitForCQModel> CheckRequest(VirtualSubmitForCQRequest request)
        {
            if (request == null)
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ParamError, "参数不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.ThirdOrderID))
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ParamError, "单号不能为空");
            }
            if (string.IsNullOrWhiteSpace(request.RechargeNumber))
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ParamError, "充值账号不能为空");
            }
            if (request.SkuID <= 0)
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ParamError, "商品信息不能为空");
            }
            if (request.Quantity <= 0)
            {
                return ResponseModel<VirtualSubmitForCQModel>.Fail((int)DownstreamApiCode.ParamError, "商品数量不能为空");
            }

            return ResponseModel<VirtualSubmitForCQModel>.Success(null);
        }

        /// <summary>
        /// 订单取消
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderTradeId"></param>
        /// <param name="operatorId"></param>
        /// <param name="operator"></param>
        private void CancelOrder(long mallId, long orderTradeId, long operatorId, string @operator)
        {
            try
            {
                downstreamOrderRep.DelRecrod(mallId, orderTradeId);
                OrderBusiness.GetInstance.CancelOrder(operatorId, @operator, mallId, orderTradeId);
            }
            catch (Exception ex)
            {

            }

        }

        /// <summary>
        /// 创建交易单
        /// </summary>
        /// <param name="work"></param>
        /// <param name="product"></param>
        /// <param name="uid"></param>
        /// <param name="totalAmount"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private OrderTrade GetOrderTrade(UnitOfWork work, long mallId, long operatorId, string @operator, decimal totalAmount, DateTime nowTime)
        {
            var orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = nowTime;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = totalAmount;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = mallId;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Unpay;
            orderTradeModel.UID = 0;
            orderTradeModel.Updator = @operator;
            orderTradeModel.UpdatorID = operatorId;
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = AutoIncrementedBusiness.GetInstance.GetOrderTradeNo(mallId);//编号需要先生成
            orderTradeModel.IsCombinePay = false;
            orderTradeModel.PaymentTradeNo = "";
            orderTradeModel.PayOrderID = "";
            work.OrderTradeRep.Insert(orderTradeModel);
            work.Save();
            return orderTradeModel;
        }

        /// <summary>
        /// 生成订单
        /// </summary>
        /// <param name="work"></param>
        /// <param name="orderTradeModel"></param>
        /// <param name="product"></param>
        /// <param name="shop"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="totalAmount"></param>
        /// <param name="discount"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private Order GetOrder(UnitOfWork work, OrderTrade orderTradeModel, Product product, ShopShowConfig shop, long uid, string uName, decimal totalAmount, DateTime nowTime)
        {
            uName = RepositoryConfig.GetEnCodeParam(uName);
            var order = new Order();
            order.CreateTime = nowTime;
            order.UpdateTime = nowTime;
            order.Updator = uName;
            order.UpdatorID = uid;
            order.Mobile = "";
            order.CardNo = "";
            order.UID = uid;
            order.UserName = uName;

            order.OrderTradeID = orderTradeModel.ID;
            order.OrderTradeNo = orderTradeModel.OrderTradeNo;
            order.TradeRebateNo = "";

            order.OrderStatus = OrderStatus.Unpay;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Unpay;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = product.ProductSource3TP;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;

            order.MallID = orderTradeModel.MallID;
            order.ShopID = product.ShopID;
            order.ShopCode = shop.ShopCode;
            order.ChannelID = product.ChannelID;
            //order.TransportFormType = TransportFormType.Coupon;
            order.DeliverType = DeliverType.Virtual;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = totalAmount;
            order.TotalPrice2 = totalAmount;
            order.TotalPrice3 = totalAmount;
            order.TotalPoints = order.TotalPoints2 = 0;
            order.TotalPoints3 = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;
            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.DataSource = 0;

            //订单
            order.OrderProcessState = OrderProcessState.Processed | OrderProcessState.Succes;
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = AutoIncrementedBusiness.GetInstance.GetOrderNo(orderTradeModel.MallID);

            order.OrderType = OrderType.Common;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;


            work.OrderRep.Insert(order);
            work.Save();
            return order;
        }

        /// <summary>
        /// 生成订单明细
        /// </summary>
        /// <param name="work"></param>
        /// <param name="order"></param>
        /// <param name="shop"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="buyCount"></param>
        /// <param name="nowTime"></param>
        /// <returns></returns>
        private OrderDetail GetOrderDetail(UnitOfWork work, Order order, ShopShowConfig shop, Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExpenses, int buyCount, DateTime nowTime)
        {
            var orderDetail = new OrderDetail();
            orderDetail.OrderID = order.ID;
            orderDetail.OrderTradeNo = order.OrderTradeNo;
            orderDetail.OrderTradeID = order.OrderTradeID;

            orderDetail.CreateTime = nowTime;
            orderDetail.UpdateTime = nowTime;
            orderDetail.Updator = order.Updator;
            orderDetail.UpdatorID = order.UpdatorID;

            orderDetail.PropertyIds = productSpec.PropertyIds;
            orderDetail.PropertyNames = productSpec.PropertyNames;
            orderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = productSpec.PropertyValueNames;
            orderDetail.UID = order.UID;
            orderDetail.UserName = order.UserName;
            orderDetail.ProductID = product.ID;
            orderDetail.ProductName = product.Name;
            orderDetail.ProductSpecCode = productSpec.Code;
            orderDetail.OrlSalePrice = productSpecExpenses.SumPrice;
            orderDetail.OrlSalePoint = 0;
            //商品备用字段
            orderDetail.ProductRemark1 = product.Remark1;
            orderDetail.ProductRemark2 = product.Remark2;

            orderDetail.OrderNo = order.OrderNo;
            orderDetail.VipCode = order.CardNo;
            orderDetail.MallID = order.MallID;
            orderDetail.ShopID = product.ShopID;
            orderDetail.ShopCode = shop.ShopCode;
            orderDetail.SubTotalPrice = order.TotalPrice;
            orderDetail.SubTotalPrice2 = Convert.ToDouble(order.TotalPrice);
            orderDetail.ProductPrepaidType = ProductPrepaidType.Virtual;
            orderDetail.ProductPlatform = product.ProductPlatform;

            //商品编码
            orderDetail.ProductCode = product.Code;

            orderDetail.OrderProcessState = order.OrderProcessState;

            orderDetail.MarketPrice = productSpecExpenses.MarketPrice;
            orderDetail.Price = productSpecExpenses.SumPrice;
            orderDetail.SalePrice = productSpecExpenses.SumPrice;
            orderDetail.CostPrice= productSpecExpenses.CostPrice;
            orderDetail.Quantity = buyCount;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = product.ExpensesType;

            work.OrderDetailRep.Insert(orderDetail);
            work.Save();
            return orderDetail;
        }

        /// <summary>
        /// 获取订单详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public ResponseModel<GetOrderForCQModel> GetOrderInfo(GetOrderForCQRequest request)
        {
            if (request == null || request.MallID <= 0 || string.IsNullOrWhiteSpace(request.ThirdOrderID))
            {
                return ResponseModel<GetOrderForCQModel>.Fail((int)DownstreamApiCode.ParamError, "参数错误,业务单号必填");
            }
            Order order = null;
            GetOrderForCQModel model = new GetOrderForCQModel();
            var downstreamOrder = downstreamOrderRep.GetByThirdOrderID(request.MallID, request.ThirdOrderID);
            if (downstreamOrder == null)
            {
                return ResponseModel<GetOrderForCQModel>.Fail((int)DownstreamApiCode.OrderNotExist, "订单不存在");
            }
            var orderExpand = orderExpandRep.Get(x => x.MallID == request.MallID && x.OrderID == downstreamOrder.OrderID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (orderExpand == null)
            {
                return ResponseModel<GetOrderForCQModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服处理");
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.MallID == request.MallID && x.ID == orderExpand.OrderID);
                if (order == null)
                {
                    return ResponseModel<GetOrderForCQModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服处理");
                }

                var orderDetial = work.OrderDetailRep.Get(x => x.OrderID == order.ID && x.OrderMode == OrderMode.Order);
                if (orderDetial == null)
                {
                    return ResponseModel<GetOrderForCQModel>.Fail((int)DownstreamApiCode.SystemError, "系统异常，请联系客服处理");
                }
                model.SpuID = orderDetial.ProductID;
                model.SkuID = work.ProductSpecRep.Get(x => x.PropertyValueIds == orderDetial.PropertyValueIds)?.ID ?? 0;
                model.SpuName = orderDetial.ProductName;
                model.SkuName = orderDetial.PropertyValueNames;
                model.ThirdOrderID = request.ThirdOrderID;
                model.OrderNo = order.OrderNo;
                model.Quantity = orderDetial.Quantity;
                model.Price = orderDetial.SalePrice;
                model.OrderTotalPrice = order.TotalPrice;
                model.CreateTime = order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.ComplateTime = order.ReceiptTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
                model.Type = (int)orderDetial.ProductPlatform;

                if (order.OrderStatus == OrderStatus.Payed)
                {
                    model.State = 10;
                }
                else if (order.OrderStatus == OrderStatus.Accomplished)
                {
                    model.State = 20;
                }
                else if (order.OrderStatus == OrderStatus.SystemClose)
                {
                    model.State = 30;
                }
            }
            return ResponseModel<GetOrderForCQModel>.Success(model);

        }
    }
}
