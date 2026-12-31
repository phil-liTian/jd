using Mallcoo.Lib.Enum;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.BatchCustom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Response;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace ShoppingMall.CMS.Business.BatchCustom
{
    /// <summary>
    /// 平台代下单
    /// </summary>
    public class AgentOrderBusiness
    {
        #region GetInstance

        private static Lazy<AgentOrderBusiness> _instance = new Lazy<AgentOrderBusiness>(() => new AgentOrderBusiness());
        public static AgentOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        /// <summary>
        /// 定制活动
        /// </summary>
        private CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 定制活动配置
        /// </summary>
        private CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();


        private _AutoIncrementedRepository autoIncrementedRep => RepositoryContainer.Resolve<_AutoIncrementedRepository>();

        /// <summary>
        /// 订单相关事件任务
        /// </summary>
        private OrderEventTaskRepository orderEventTaskRep => RepositoryContainer.Resolve<OrderEventTaskRepository>();


        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单 明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 商品销量批次
        /// </summary>
        private ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();

        /// <summary>
        /// 商品定制活动 -  仓储
        /// </summary>
        private CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();


        /// <summary>
        /// 定制明细
        /// </summary>
        private OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 状态变更任务
        /// </summary>
        private DrpOrderStatusTaskRepository drpOrderStatusTaskRep => RepositoryContainer.Resolve<DrpOrderStatusTaskRepository>();

        private DrpAgentOrderTaskRepository drpAgentOrderTaskRep => RepositoryContainer.Resolve<DrpAgentOrderTaskRepository>();

        /// <summary>
        /// 定制活动数据添加任务
        /// </summary>
        private CustomStatisticsTaskRepository customStatisticsTaskRep => RepositoryContainer.Resolve<CustomStatisticsTaskRepository>();

        /// <summary>
        /// 分销订单生成任务
        /// </summary>
        private DrpOrderCreateTaskRepository drpOrderCreateTaskRep => RepositoryContainer.Resolve<DrpOrderCreateTaskRepository>();

        private DrpSubAccountRepository drpSubAccountRep => RepositoryContainer.Resolve<DrpSubAccountRepository>();

        private WorkShopPrintConfigRepository workShopPrintConfigRep=>RepositoryContainer.Resolve<WorkShopPrintConfigRepository>();

        /// <summary>
        /// 订单生成事件
        /// </summary>
        private OrderCreateEventTaskRepository orderCreateEventTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<OrderCreateEventTaskRepository>();

        #endregion

        /// <summary>
        /// 平台代下单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public async Task<Result> OrderSubmit(AgentOrderSubmitRequest request, CMSUserSModel currentCMSUser)
        {
            var res = CheckData(request);
            if (res.Code != CodeEnum.Success)
            {
                return Result.Error(res.Code, res.Message);
            }

            var productSpecRes = GetProduct(request);
            if (productSpecRes.Code != CodeEnum.Success)
            {
                return Result.Error(productSpecRes.Code, res.Message);
            }
            long shopId = productSpecRes.Data.ShopID;
            var split = request.ReceiveAddress.Split('/');
            string provice = split[0];
            string city = split[1];
            string district = split[2];
            string address = split[3];
            var agentRes = await GetUserInfoService.GetInstance.Execute(new GetUserInfoRequest
            {
                ProjectID = request.MallID,
                Mobile = request.AgentMobile,
            }, request.MallID, request.AgentMobile);
            if (agentRes.BizCode != 1 || agentRes.Data?.Type!=(int)DrpUserType.Agency)
            {
                return Result.Error(CodeEnum.Error, "未查询到经销商身份");
            }

            var agentInfo = agentRes.Data;
            // 根据商品的生产车间配置获取地址信息
            var checkRes = await CheckAddr(request.MallID, Guid.NewGuid().ToString("n"), res.Data, provice, city, district, request.Receiver, request.ReceiverPhone, address, request.Quantity);
            if (checkRes.BizCode != 1)
            {
                return Result.Error(CodeEnum.Error, checkRes.Msg);
            }
            Product product = productSpecRes.Data;
            ProductSpec productSpec = productSpecRes.Data2;
            ProductSpecExpenses productSpecExpenses = productSpecRes.Data3;

            var userRes = Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCard(new Mc.ClientUser.Service.ContractModel.MallCardGetRequest
            {
                MallID = request.MallID,
                UserID = agentInfo.UserID
            });
            if (userRes.Code != 1)
            {
                return Result.Error(CodeEnum.Error, userRes.Message);
            }
            var shop = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(request.MallID, shopId).Data;
            //扣库存
            bool isSuccess = InventoryUpdate(product.ID, productSpec.ID, request.Quantity);
            if (!isSuccess)
            {
                return Result.Error(CodeEnum.Error, "扣减库存失败");
            }
            var result = CreateOrder(request, res.Data, split, agentInfo, shopId, shop.ShopCode, product, productSpec, productSpecExpenses, userRes.Data.CardNo, userRes.Data.CardLevel, userRes.Data.CardTitle, currentCMSUser);

            if (result.Code != CodeEnum.Success)
            {
                //还库存
                InventoryUpdate(product.ID, productSpec.ID, -request.Quantity);
            }
            return result;
        }

        /// <summary>
        /// 库存扣减
        /// </summary>
        /// <param name="productId"></param>
        /// <param name="productSpecID"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private bool InventoryUpdate(long productId, long productSpecID, int quantity)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var isSuccess = work.ProductSpec.UpdateInventoryWishSaleCount(-quantity, productId, productSpecID);
                work.Save();
                return isSuccess;
            }
        }


        /// <summary>
        /// 获取商品相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<Product, ProductSpec, ProductSpecExpenses> GetProduct(AgentOrderSubmitRequest request)
        {
            var result = new Result<Product, ProductSpec, ProductSpecExpenses>();
            using (UnitOfWork work = new UnitOfWork())
            {
                var product = work.ProductRep.Get(x => x.MallID == request.MallID && x.ID == request.ProductID && x.Status == Status.Normal);
                if (product == null)
                {
                    result.SetError("参数错误，未查询到指定商品信息");
                    return result;
                }
                var productSpec = work.ProductSpec.Get(x => x.MallID == request.MallID && x.ProductID == request.ProductID && x.PropertyValueIds == request.SkuID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (productSpec == null)
                {
                    result.SetError("参数错误，未查询到指定商品sku信息");
                    return result;
                }
                if (productSpec.StoreCount < request.Quantity)
                {
                    result.SetError("该商品sku库存不足，请重新选择");
                    return result;
                }
                var prductSpecExpenses = work.ProductSpecExpenses.Get(x => x.ProductSpecID == productSpec.ID);
                result.Data = product;
                result.Data2 = productSpec;
                result.Data3 = prductSpecExpenses;
            }
            return result;
        }

        /// <summary>
        /// 生成定制单
        /// </summary>
        /// <param name="request"></param>
        /// <param name="split"></param>
        /// <param name="agentInfo"></param>
        /// <param name="shopId"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="productSpecExpenses"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private Result CreateOrder(AgentOrderSubmitRequest request, CustomActivity act, string[] split, GetUserInfoModel agentInfo, long shopId, string shopCode, Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExpenses, string cardNo, Mc.ClientUser.Enum.CardLevel cardLevel, string cardTitle, CMSUserSModel currentCMSUser)
        {
            var configList = customConfigRep.GetList(x => x.MallID == request.MallID && x.Status == Status.Normal);
          
            TransactionOptions transactionOption = new TransactionOptions();
            transactionOption.IsolationLevel = IsolationLevel.RepeatableRead;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, transactionOption))
            {
                using (var context = new EFContext())
                {
                    try
                    {
                        OrderTrade orderTrade = GetOrderTrade(context, request, agentInfo.UserID);
                        Order order = GetOrderEntity(context, request, shopCode, agentInfo, orderTrade, cardNo, split, shopId, currentCMSUser);
                        OrderDetail orderDetail = GetOrderDetail(context, request, agentInfo, order, product, productSpec, productSpecExpenses);

                        //创建定制单相关
                        CreateCustomOrder(order, request, act, orderDetail, orderTrade, configList, cardLevel, cardTitle, currentCMSUser);

                        context.SaveChanges();
                        scope.Complete();

                        //添加支付成功事件
                        orderEventTaskRep.AddTask(orderTrade.MallID, orderTrade.ID, OrderEventType.Paid);
                       
                        //订单生成任务，保存订单优惠类型
                        SaveOrderCreateTask(orderTrade.MallID, orderTrade.ID);
                    }
                    catch (Exception ex)
                    {
                        return Result.Error(CodeEnum.Error, ex.Message);
                    }

                }
            }

            return Result.Success();
        }

        /// <summary>
        /// 订单生成事件
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="orderTradeId"></param>
        private void SaveOrderCreateTask(long mallId, long orderTradeId)
        {
            orderCreateEventTaskRep.Insert(new OrderCreateEventTask(mallId, orderTradeId));
        }

        /// <summary>
        /// 生成定制单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="request"></param>
        /// <param name="orderDetail"></param>
        /// <param name="orderTrade"></param>
        /// <param name="configList"></param>
        /// <param name="currentCMSUser"></param>
        private void CreateCustomOrder(Order order, AgentOrderSubmitRequest request, CustomActivity act, OrderDetail orderDetail, OrderTrade orderTrade, List<CustomConfig> configList, Mc.ClientUser.Enum.CardLevel cardLevel, string cardTitle, CMSUserSModel currentCMSUser)
        {
            CustomOrder customOrder = SaveCustomOrder(order, request.ActType, act, cardLevel, cardTitle, currentCMSUser);
            CustomOrderDetail cOrderDetail = SaveCustomOrderDetail(customOrder, request, orderDetail, configList);

            SaveSustomStatisticsTask(customOrder, cOrderDetail);

            if (request.ActType != ActTypeEnum.Normal)
            {
                return;
            }
            DrpOrderCreateTask task = SaveDrpOrderCreateTask(customOrder, cOrderDetail);
            SaveDrpOrderStatusTask(customOrder);
            SaveDrpAgentOrderTask(customOrder);
            drpOrderCreateTaskRep.Insert(task);
            SaveDrpSubAccount(task, orderTrade, cOrderDetail);
        }

        /// <summary>
        ///  分销 订单数据
        /// </summary>
        /// <param name="task"></param>
        /// <param name="orderTrade"></param>
        /// <param name="cOrderDetail"></param>
        private void SaveDrpSubAccount(DrpOrderCreateTask task, OrderTrade orderTrade, CustomOrderDetail cOrderDetail)
        {
            var drpSubAccount = new DrpSubAccount(orderTrade.MallID, orderTrade.ID, orderTrade.UID, cOrderDetail.ShopID, "");
            drpSubAccount.TotalPrice = 0;
            drpSubAccount.Quantity = cOrderDetail.Quantity;
            drpSubAccount.PayOrderId = "";
            drpSubAccountRep.Insert(drpSubAccount);
        }

        /// <summary>
        /// 活动数据统计任务
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetail"></param>
        private void SaveSustomStatisticsTask(CustomOrder customOrder, CustomOrderDetail cOrderDetail)
        {
            customStatisticsTaskRep.Insert(new CustomStatisticsTask(customOrder.UID, customOrder.UserName)
            {
                ActID = cOrderDetail.ActID,
                MallID = customOrder.MallID,
                ShopID = customOrder.ShopID,
                COrderID = customOrder.ID,
                TotalPrice = 0,
                TotalPoints = 0,
            });
        }

        /// <summary>
        /// 经销商订单通知
        /// </summary>
        /// <param name="customOrder"></param>
        private void SaveDrpAgentOrderTask(CustomOrder customOrder)
        {
            drpAgentOrderTaskRep.Insert(new DrpAgentOrderTask(customOrder.MallID, customOrder.OrderID, customOrder.UID));
        }

        /// <summary>
        /// 分销订单状态变更任务
        /// </summary>
        /// <param name="customOrder"></param>
        private void SaveDrpOrderStatusTask(CustomOrder customOrder)
        {
            drpOrderStatusTaskRep.Insert(new DrpOrderStatusTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.OrderID, customOrder.COrderStatus));
        }

        /// <summary>
        /// 生成分销单生成任务
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetail"></param>
        /// <returns></returns>
        private DrpOrderCreateTask SaveDrpOrderCreateTask(CustomOrder customOrder, CustomOrderDetail cOrderDetail)
        {
            var task = new DrpOrderCreateTask(customOrder.MallID, customOrder.OrderTradeID, customOrder.UID, false);
            task.CreateVaultTask = true;
            task.Items.Add(new DrpOrderCreateTaskItem(0, cOrderDetail.PropertyValueIds, cOrderDetail.ShopID, 0, customOrder.OrderID, customOrder.OrderNo, 1, cOrderDetail.OrderDetailID, 0, cOrderDetail.Quantity, 0, 0));
            return task;
        }

        /// <summary>
        /// 生成定制单明细
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="request"></param>
        /// <param name="orderDetail"></param>
        /// <param name="configList"></param>
        /// <returns></returns>
        private CustomOrderDetail SaveCustomOrderDetail(CustomOrder customOrder, AgentOrderSubmitRequest request, OrderDetail orderDetail, List<CustomConfig> configList)
        {
            CustomOrderDetail cOrderDetail = ModelConverter.ConvertObject<OrderDetail, CustomOrderDetail>(orderDetail);
            cOrderDetail.ID = 0;
            cOrderDetail.COrderID = customOrder.ID;
            cOrderDetail.OrderDetailID = orderDetail.ID;
            cOrderDetail.COrderDetailStatus = Enum.Custom.COrderDetailStatus.UnCustom;
            cOrderDetail.TotalPrice = cOrderDetail.SubTotalPrice;
            cOrderDetail.TotalPoints = cOrderDetail.SubTotalPoints;
            cOrderDetail.Creator = customOrder.Creator;
            cOrderDetail.Updator = customOrder.Updator;
            cOrderDetail.ActID = request.ActID;
            cOrderDetail.SalePrice = 0;
            cOrderDetail.SalePoints = 0;
            customOrderDetailRep.Insert(cOrderDetail);

            if (request.ActType != ActTypeEnum.Normal)
            {
                return cOrderDetail;
            }
            //添加sku批次销量统计任务 
            SaveBatchSaleTask(cOrderDetail);
            SaveOrderCustionize(request, customOrder, cOrderDetail, configList);
            SaveImg(cOrderDetail, request.TitleImg, request.ContentImg);

            return cOrderDetail;
        }

        /// <summary>
        /// 保存合成图
        /// </summary>
        /// <param name="cOrderDetail"></param>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        private void SaveImg(CustomOrderDetail cOrderDetail, string titleImg, string contentImg)
        {
            var title_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishTitle, titleImg);
            var content_photo = new CustomPhoto(cOrderDetail.MallID, cOrderDetail.ID, CustomPhotoType.Order_WishContent, contentImg);
            customPhotoRep.InsertBatch(new List<CustomPhoto> {
             title_photo,
             content_photo
            });
        }

        List<CustomConfigType> types = new List<CustomConfigType> {
        CustomConfigType.WineBody,
        CustomConfigType.Relish,
        CustomConfigType.WineLabel,
        CustomConfigType.WineLabelBack,
        CustomConfigType.Wishes,
        };

        /// <summary>
        /// 保存定制相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="customOrder"></param>
        /// <param name="cOrderDetail"></param>
        /// <param name="configList"></param>
        private void SaveOrderCustionize(AgentOrderSubmitRequest request, CustomOrder customOrder, CustomOrderDetail cOrderDetail, List<CustomConfig> configList)
        {
            List<OrderCustomizeDetail> orderCustomizeDetails = new List<OrderCustomizeDetail>();
            int i = 1;
            var split = cOrderDetail.PropertyValueIds.Split(',');
            long.TryParse(split[0], out long wineBodyID);
            long.TryParse(split[1], out long relishID);
            Dictionary<CustomConfigType, long> dict = new Dictionary<CustomConfigType, long>();
            dict.Add(CustomConfigType.WineBody, wineBodyID);
            dict.Add(CustomConfigType.Relish, relishID);
            dict.Add(CustomConfigType.WineLabel, request.LabelID);
            dict.Add(CustomConfigType.WineLabelBack, request.LabelBackID);
            dict.Add(CustomConfigType.Wishes, 0);

            foreach (var type in types)
            {

                long configID = dict[type];
                var config = configList.FirstOrDefault(x => x.Type == type && configID == x.ID) ?? new CustomConfig();
                if (type == CustomConfigType.WineBody || type == CustomConfigType.Relish)
                {
                    config = configList.FirstOrDefault(x => x.Type == type && x.PropertyValueID == configID);
                }
                else if (type == CustomConfigType.Wishes)
                {
                    config = configList.FirstOrDefault(x => x.Type == type);
                }
                OrderCustomizeDetail detail = ModelConverter.ConvertObject<CustomConfig, OrderCustomizeDetail>(config);
                detail.ID = 0;
                detail.ShopID = cOrderDetail.ShopID;
                detail.COrderID = customOrder.ID;
                detail.COrderDetailID = cOrderDetail.ID;
                detail.Sort = i;
                detail.Type = type;
                i++;
                detail.CustomStatus = CustomStatus.UnCustom;
                detail.CreateTime = DateTime.Now;
                detail.Creator = customOrder.Creator;
                detail.CreatorID = customOrder.CreatorID;
                detail.UpdateTime = DateTime.Now;
                detail.Updator = customOrder.Creator;
                detail.UpdatorID = customOrder.CreatorID;
                detail.CustomConfigID = config.ID;
                detail.Status = Status.Normal;
                if (detail.Type != CustomConfigType.Wishes)
                {
                    orderCustomizeDetails.Add(detail);
                    continue;
                }
                detail.FontAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<FontAttribute>>(config.ColorAttr);
                detail.Property1 = request.Title;
                detail.Property2 = request.Content;
                foreach (var item in detail.FontAttr)
                {
                    int index = detail.FontAttr.IndexOf(item);
                    if (customOrder.ActType == ActTypeEnum.Creation)
                    {
                        item.Typeface = config.ColorAttr[index].Font;
                        //if (item.Type == ColorTypeEnum.Wishes) { item.Size = item.Size; }
                    }
                    else
                    {
                        item.Typeface = item.Type == ColorTypeEnum.MainTitle ? request.WTFont : request.WCFont;
                        if (item.Type == ColorTypeEnum.Wishes) {
                            item.Size = request.WCFontSize;
                            item.TextAlign = request.WCTextAlign;
                            item.VerticalAlign= request.WCTextAlign;
                        }
                    }

                }
                orderCustomizeDetails.Add(detail);
            }
            if (orderCustomizeDetails.Count > 0) { orderCustomizeDetailRep.InsertBatch(orderCustomizeDetails); }
        }

        /// <summary>
        /// 保存商品销售统计任务
        /// </summary>
        /// <param name="cOrderDetail"></param>
        private void SaveBatchSaleTask(CustomOrderDetail cOrderDetail)
        {
            var tasks = new List<ProductSaleTask>();
            for (int i = 0; i < cOrderDetail.Quantity; i++)
            {
                tasks.Add(new ProductSaleTask(cOrderDetail.MallID, cOrderDetail.ShopID, cOrderDetail.ProductID, SaleType.Order, cOrderDetail.ID, cOrderDetail.PropertyValueIds, ""));
            }
            if (tasks.Count > 0)
            {
                productSaleTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 保存定制单
        /// </summary>
        /// <param name="order"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private CustomOrder SaveCustomOrder(Order order, ActTypeEnum actType, CustomActivity act, Mc.ClientUser.Enum.CardLevel cardLevel, string cardTitle, CMSUserSModel currentCMSUser)
        {
            CustomOrder customOrder = ModelConverter.ConvertObject<Order, CustomOrder>(order);
            customOrder.ID = 0;
            customOrder.OrderID = order.ID;
            customOrder.SubTotalPrice = customOrder.TotalPrice;
            customOrder.SubTotalPoints = customOrder.TotalPoints;
            customOrder.DeliverType = CDeliverTypeEnum.Logistics;
            customOrder.COrderStatus = COrderStatus.UnCustom;
            customOrder.OrderPostStatus = OrderPostStatusEnum.MakeTag;
            customOrder.OrderDepositStatus = OrderDepositStatusEnum.MakeTag;
            customOrder.CreateTime = DateTime.Now;
            customOrder.Creator = currentCMSUser.NickName;
            customOrder.CreatorID = currentCMSUser.ID;
            customOrder.UpdateTime = DateTime.Now;
            customOrder.Updator = currentCMSUser.NickName;
            customOrder.UpdatorID = currentCMSUser.ID;
            customOrder.ActType = actType;//Attention
            customOrder.OrderType = CustomOrderType.SellorBuy;//Attention
            customOrder.PayType = order.PayType;
            customOrder.CardLevel = (int)cardLevel;
            customOrder.CardTitle = cardTitle;
            customOrder.TransactionIds = new List<string>();
            customOrder.PayTime = DateTime.Now;
            customOrder.WorkShopType = act.WorkShopType;
            //如果是 品鉴相关 则需要为待装配状态
            if (actType != ActTypeEnum.Normal && actType != ActTypeEnum.Creation) {
                customOrder.OrderPostStatus = OrderPostStatusEnum.ToBeShipped;
            }
            customOrderRep.Insert(customOrder);
            return customOrder;
        }

        /// <summary>
        /// 保存订单明细
        /// </summary>
        /// <param name="context"></param>
        /// <param name="request"></param>
        /// <param name="agentInfo"></param>
        /// <param name="order"></param>
        /// <param name="product"></param>
        /// <param name="productSpec"></param>
        /// <param name="productSpecExpenses"></param>
        /// <returns></returns>
        private OrderDetail GetOrderDetail(EFContext context, AgentOrderSubmitRequest request, GetUserInfoModel agentInfo, Order order, Product product, ProductSpec productSpec, ProductSpecExpenses productSpecExpenses)
        {
            OrderDetail orderDetail = new OrderDetail();
            orderDetail.CreateTime = DateTime.Now;
            orderDetail.PropertyIds = productSpec.PropertyIds;
            orderDetail.PropertyNames = productSpec.PropertyNames;
            orderDetail.PropertyValueIds = productSpec.PropertyValueIds;
            orderDetail.PropertyValueNames = productSpec.PropertyValueNames;
            orderDetail.UID = agentInfo.UserID;
            orderDetail.UserName = agentInfo.Name;
            orderDetail.ProductID = productSpecExpenses.ProductID;
            orderDetail.ProductName = product.Name;
            orderDetail.ProductSpecCode = productSpec.Code;
            orderDetail.OrlSalePrice = productSpecExpenses.Price;
            orderDetail.OrlSalePoint = productSpecExpenses.Points;
            orderDetail.OrderTradeID = order.OrderTradeID;
            orderDetail.OrderTradeNo = order.OrderTradeNo;
            orderDetail.OrderID = order.ID;
            orderDetail.OrderNo = order.OrderNo;
            orderDetail.VipCode = order.CardNo;
            orderDetail.MallID = order.MallID;
            orderDetail.ShopID = order.ShopID;
            orderDetail.ShopCode = order.ShopCode;

            //商品编码
            orderDetail.ProductCode = product.Code;

            orderDetail.MarketPrice = productSpecExpenses.MarketPrice;
            orderDetail.Price = productSpecExpenses.SumPrice;

            orderDetail.Quantity = request.Quantity;
            orderDetail.BackQuantity = 0;

            orderDetail.ExpensesType = ExpensesType.Cash;

            orderDetail.OrderDetailNbr = Guid.NewGuid().ToString("n");

            //订单详情保存成本价
            orderDetail.CostPrice = productSpecExpenses.CostPrice;

            orderDetail.Status = Status.Normal;
            orderDetail.OrderDetailStatus = OrderDetailStatus.Normal;
            orderDetail.OrderMode = OrderMode.Order;

            //商品类别
            orderDetail.ProductPrepaidType = ProductPrepaidType.Common;
            orderDetail.OrderProcessState = (OrderProcessState)(OrderProcessState.Processed | OrderProcessState.Succes);

            orderDetail.SubTotalPrice = 0;
            orderDetail.SubTotalPoints = 0;

            orderDetail.SubTotalPrice2 = (double)orderDetail.SubTotalPrice;
            orderDetail.SubTotalPoints2 = (double)orderDetail.SubTotalPoints;


            order.TotalPrice += orderDetail.SubTotalPrice;
            order.TotalPoints += orderDetail.SubTotalPoints;
            order.TotalPrice2 = order.TotalPrice3 = order.TotalPrice;
            order.TotalPoints2 = order.TotalPoints;
            order.TotalPoints3 = order.TotalPoints;
            context.OrderDetails.Add(orderDetail);
            context.SaveChanges();
            return orderDetail;
        }

        /// <summary>
        /// 保存订单信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="request"></param>
        /// <param name="agentInfo"></param>
        /// <param name="orderTrade"></param>
        /// <param name="split"></param>
        /// <param name="shopId"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        private Order GetOrderEntity(EFContext context, AgentOrderSubmitRequest request, string shopCode, GetUserInfoModel agentInfo, OrderTrade orderTrade, string cardNo, string[] split, long shopId, CMSUserSModel currentCMSUser)
        {
            var order = new Order();
            order.CreateTime = DateTime.Now;
            order.UpdateTime = DateTime.Now;
            order.Updator = currentCMSUser.NickName;
            order.UpdatorID = currentCMSUser.ID;
            order.Mobile = agentInfo.Mobile;
            order.CardNo = cardNo;
            order.OrderType = GetOrderType(request.ActType);// Attention
            order.OrderTradeID = orderTrade.ID;
            order.OrderTradeNo = orderTrade.OrderTradeNo;
            order.PayType = orderTrade.PayType;
            #region 收货地址

            order.Province = split[0];
            order.ProvinceID = 0;
            order.City = split[1];
            order.CityID = 0;
            order.District = split[2];
            order.DistrictID = 0;
            order.ReceiveAddress = split[3];
            order.Receiver = request.Receiver;
            order.ReceiverPhone = request.ReceiverPhone;

            #endregion

            order.OrderStatus = OrderStatus.Payed;
            order.PayTime = DateTime.Now;
            order.ThirdPartyOrderStatus = ThirdPartyOrderStatus.UnCreated;//第三方订单状态
            order.OrderPayStatus = OrderPayStatus.Payed;
            order.LogisticsStatus = LogisticsStatus.UnSend;
            order.ProductSource3TP = ProductSource3TP.MallCoo;//订单的商品来源(订单已经按商品渠道拆分过，所以同一个订单下的商品来源应该是一致的)
            order.IsComment = false;
            order.IsConsumed = true;
            order.UID = agentInfo.UserID;
            order.UserName = agentInfo.Name;
            order.MallID = request.MallID;
            order.ShopID = shopId;
            order.ShopCode = shopCode;
            order.ChannelID = 0;
            order.TransportFormType = TransportFormType.Express;

            order.DeliverType = DeliverType.Logistics;

            order.OrderPoints = 0;
            order.OrderPointsDeductionPrice = 0;
            order.TotalPrice = 0;
            order.TotalPoints = 0;
            order.PostFee = 0;
            order.BackTotalPrice = 0;
            order.InvoiceIssuedType = InvoiceIssuedType.Ordinary;
            order.Status = Status.Normal;
            order.DataSource = 0;

            //订单
            order.OrderProcessState = (OrderProcessState)(OrderProcessState.Processed | OrderProcessState.Succes);
            //在此时还没有调用第三方接口·
            order.OrderThirdPartyProcess = OrderThirdPartyProcess.NoCall;

            order.OrderNo = autoIncrementedRep.GetOrderNo(request.MallID);

            context.Orders.Add(order);
            context.SaveChanges();
            return order;
        }

        /// <summary>
        /// 获取订单类型
        /// </summary>
        /// <param name="actType"></param>
        /// <returns></returns>
        private OrderType GetOrderType(ActTypeEnum actType)
        {
            switch (actType)
            {

                case ActTypeEnum.Normal:
                    return OrderType.Custom;
                case ActTypeEnum.TastWineBoxDeposit:
                    return OrderType.CustomTastWineBoxDeposit;
                case ActTypeEnum.TastWineBox:
                    return OrderType.CustomTastWineBox;
                case ActTypeEnum.TasteWine:
                    return OrderType.CustomTasteWine;
                default:
                    return OrderType.Common;
            }
        }

        /// <summary>
        /// 保存交易单信息
        /// </summary>
        /// <param name="context"></param>
        /// <param name="request"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        private OrderTrade GetOrderTrade(EFContext context, AgentOrderSubmitRequest request, long userID)
        {
            OrderTrade orderTradeModel = new OrderTrade();
            orderTradeModel.CreateTime = DateTime.Now;
            orderTradeModel.SumPrice = 0;
            orderTradeModel.TotalAmount = 0;
            orderTradeModel.TotalPoints = 0;
            orderTradeModel.MallID = request.MallID;
            orderTradeModel.OrderPayStatus = OrderPayStatus.Payed;
            orderTradeModel.UID = userID;
            orderTradeModel.PayType = Mallcoo.Lib.Enum.PayType.NoSelect;
            orderTradeModel.PayDateTime = DateTime.Now;
            orderTradeModel.PaymentTradeNo = "";
            orderTradeModel.PayOrderID = "";
            orderTradeModel.OrderMode = OrderMode.Order;
            orderTradeModel.OrderTradeNo = autoIncrementedRep.GetOrderTradeNo(request.MallID);//编号需要先生成
            orderTradeModel.IsCombinePay = true;
            context.OrderTrades.Add(orderTradeModel);
            context.SaveChanges();
            return orderTradeModel;
        }

        /// <summary>
        /// 数据校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Result<CustomActivity> CheckData(AgentOrderSubmitRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AgentMobile))
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误,请填写经销商手机号");
            }
            if (request.MallID <= 0 || request.ProductID <= 0 || string.IsNullOrWhiteSpace(request.SkuID) || request.ActID <= 0 || request.ActType <= 0)
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误");
            }
            var act = customActivityRep.Get(x => x.MallID == request.MallID && x.ActType == request.ActType && x.ProductID == request.ProductID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            if (act == null)
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，未查询到指定私定商品活动信息");
            }
            if (string.IsNullOrWhiteSpace(request.Receiver) || string.IsNullOrWhiteSpace(request.ReceiveAddress) || string.IsNullOrWhiteSpace(request.ReceiverPhone))
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，收件人相关信息不完整");
            }
            var split = request.ReceiveAddress.Split('/');
            if (split.Length != 4)
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，收件人地址填写有误，请检查");
            }
            if (request.Quantity < 1)
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，商品数量不能小于1");
            }

            if (request.ActType != Enum.Custom.ActTypeEnum.Normal)
            {
                return Result<CustomActivity>.Success(act);
            }

            if (request.LabelID <= 0 || request.LabelBackID <= 0)
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，请选择徽标或酒标");
            }

            if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.WTFont))
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，私定人信息相关配置不完善");
            }

            if (string.IsNullOrWhiteSpace(request.Content) || string.IsNullOrWhiteSpace(request.WCFont)
                || string.IsNullOrWhiteSpace(request.WCFontSize) || string.IsNullOrWhiteSpace(request.WCTextAlign) || string.IsNullOrWhiteSpace(request.WCVerticalAlign))
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，寄语内容相关配置不完善");
            }

            if (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg))
            {
                return Result<CustomActivity>.Error(CodeEnum.ParamError, "参数错误，请先生成主题或寄语合成图");
            }


            return Result<CustomActivity>.Success(act);
        }


        /// <summary>
        /// 顺丰地址校验
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uniqueCode"></param>
        /// <param name="provice"></param>
        /// <param name="city"></param>
        /// <param name="district"></param>
        /// <param name="receiver"></param>
        /// <param name="receiverPhone"></param>
        /// <param name="receiverAddress"></param>
        /// <param name="jdSendConfig"></param>
        /// <param name="qty"></param>
        /// <returns></returns>
        private async Task<ERPBase<object>> CheckAddr(long mallID, string uniqueCode, CustomActivity act, string provice, string city, string district, string receiver, string receiverPhone
            , string receiverAddress, int qty)
        {
            var request = new SfOrderPreRequest();
            request.CargoName = "酒";
            request.MallID = mallID;
            request.OrderNo = uniqueCode;
            request.Quantity = qty;
            request.ActType = (int)act.ActType;
            var info = workShopPrintConfigRep.Get(x => x.WorkShopType == act.WorkShopType) ?? new Entity.Custom.ERP.WorkShopPrintConfig(); ;
            request.LogisticyType = (int)info.LogisticyType;
            var contactInfos = new List<SfContactInfoModel>();
            contactInfos.Add(new SfContactInfoModel
            {
                ContactType = 1,
                Province = "省",
                City = "市",
                County = "区",
                Contact = info.Sender,
                Mobile = info.SenderMobile,
                Address = info.SendAddress
            });
            contactInfos.Add(new SfContactInfoModel
            {
                ContactType = 2,
                Province = provice,
                City = city,
                County = district,
                Contact = receiver,
                Mobile = receiverPhone,
                Address = receiverAddress
            });
            request.ContactInfos = contactInfos;
            return await SfOrderPreService.GetInstance.Execute(request, mallID, uniqueCode);
        }
    }
}
