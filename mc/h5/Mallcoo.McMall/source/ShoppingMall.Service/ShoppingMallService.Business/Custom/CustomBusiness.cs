using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo;
using ShoppingMall.Service.Repository.Mongo.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum.Express;
using ShoppingMall.General;
using ShoppingMallService.Business.Express;
using ShoppingMall.Entity.Task;
using ShoppingMall.ContractModel.Message;
using Newtonsoft.Json;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Service.Repository;
using ShoppingMall.Entity.Custom.Curve;
using ShoppingMall.Service.Repository.Mongo.Custom.Curve;
using ShoppingMall.General.Custom;

namespace ShoppingMallService.Business.Custom
{
    public class CustomBusiness
    {
        #region GetInstance
        private static Lazy<CustomBusiness> _instance = new Lazy<CustomBusiness>(() => new CustomBusiness());

        public static CustomBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储

        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// 物流
        /// </summary>
        ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();
        ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();

        ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();

        ClientMessageTaskRepository clientMessageTaskRep => RepositoryContainer.Resolve<ClientMessageTaskRepository>();

        CustomOrderStatusTaskRepository customOrderStatusTaskRep => RepositoryContainer.Resolve<CustomOrderStatusTaskRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        ShopShowConfigRepository shopShowConfigRep => RepositoryContainer.Resolve<ShopShowConfigRepository>();

        /// <summary>
        /// 消费积分任务表
        /// </summary>
        ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 酒窖
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();
        #endregion

        /// <summary>
        /// 更新定制单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateOrderAddress(UpdateAddressRequest request)
        {
            if (request == null || request.MallID <= 0 || request.OrderID <= 0)
            {
                return new ResponseModel() { Code = -1, Message = "参数错误" };
            }
            if (string.IsNullOrWhiteSpace(request.Receiver) || string.IsNullOrWhiteSpace(request.ReceiverPhone)
                || request.ProvinceID <= 0 || string.IsNullOrWhiteSpace(request.Province) || request.CityID <= 0 || string.IsNullOrWhiteSpace(request.City)
                || request.DistrictID <= 0 || string.IsNullOrWhiteSpace(request.District) || string.IsNullOrWhiteSpace(request.ReceiveAddress))
            {
                return new ResponseModel() { Code = -1, Message = "参数错误" };
            }

            //获取对应定制单信息，做数据验证
            CustomOrder cOrder = customOrderRep.GetByID(request.OrderID, request.MallID);
            if (cOrder == null)
            {
                return new ResponseModel() { Code = -1, Message = "未找到对应定制单信息" };
            }
            //是否可修改物流收货地址
            if (cOrder.COrderStatus == COrderStatus.UserClose || cOrder.COrderStatus == COrderStatus.SystemClose)
            {
                return new ResponseModel() { Code = -1, Message = "订单已取消，不支持修改" };
            }
            else if (cOrder.COrderStatus != COrderStatus.UnSend)
            {
                return new ResponseModel() { Code = -1, Message = "订单未处于待发货状态，不支持修改" };
            }
            else if (cOrder.DeliverType != CDeliverTypeEnum.Logistics)
            {
                return new ResponseModel() { Code = -1, Message = "订单不是物流单，不支持修改" };
            }
            //修改对应Order表上的物流信息
            OrderBusiness.GetInstance.UpdateAddress(cOrder.OrderID, request.Receiver, request.ReceiverPhone, request.ProvinceID, request.Province, request.CityID, request.City
                , request.DistrictID, request.District, request.TownID, request.Town, request.ReceiveAddress, request.OperatorID, request.Operator);

            //更新CustomOrder上的收货地址相关信息
            customOrderRep.UpdateAddress(request.OrderID, request.MallID, request.Receiver, request.ReceiverPhone, request.ProvinceID, request.Province, request.CityID, request.City
                , request.DistrictID, request.District, request.TownID, request.Town, request.ReceiveAddress, request.OperatorID, request.Operator);

            return new ResponseModel();
        }




        /// <summary>
        /// 更新出库单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateDeliveryAddress(UpdateAddressRequest request)
        {
            if (request == null || request.MallID <= 0 || request.OrderID <= 0)
            {
                return new ResponseModel() { Code = -1, Message = "参数错误" };
            }
            if (string.IsNullOrWhiteSpace(request.Receiver) || string.IsNullOrWhiteSpace(request.ReceiverPhone)
                || request.ProvinceID <= 0 || string.IsNullOrWhiteSpace(request.Province) || request.CityID <= 0 || string.IsNullOrWhiteSpace(request.City)
                || request.DistrictID <= 0 || string.IsNullOrWhiteSpace(request.District) || string.IsNullOrWhiteSpace(request.ReceiveAddress))
            {
                return new ResponseModel() { Code = -1, Message = "参数错误" };
            }

            var cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.OrderID && x.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
            if (cellarDelivery == null)
            {
                return new ResponseModel() { Code = -1, Message = "未找到对应出库单单信息" };
            }

            cellarDeliveryDetailRep.UpdateAddress(request.OrderID, request.MallID, request.Receiver, request.ReceiverPhone, request.ProvinceID, request.Province, request.CityID, request.City
                , request.DistrictID, request.District, request.TownID, request.Town, request.ReceiveAddress, request.OperatorID, request.Operator);
            return new ResponseModel();
        }

        #region 发货接口

        /// <summary>
        /// 发货接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel COrderSend(CustomSendRequest request)
        {
            var result = new ResponseModel();
            if (request.MallID < 1000 || request.COrderID <= 0 || request.WaybillNoList == null || request.WaybillNoList.Count == 0 || request.WaybillNoList.Any(x => string.IsNullOrWhiteSpace(x.ExpressComCode)) || request.WaybillNoList.Any(x => string.IsNullOrWhiteSpace(x.ExpressNo)))
            {
                result.Code = -1;
                result.Message = "参数错误";
                return result;
            }

            var cOrder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == request.MallID);

            bool isDeposit = cOrder.DeliverType == CDeliverTypeEnum.Deposit;
            if (cOrder.DeliverType == CDeliverTypeEnum.Deposit && !request.CellarDeliveryDetailID.HasValue)
            {
                result.Code = -1;
                result.Message = "当前为寄存订单不可直接发货";
                return result;
            }
            var expressCompany = expressCompanyRep.Get(x => x.CompanyCode == request.WaybillNoList[0].ExpressComCode);
            if (expressCompany == null)
            {
                result.Code = -1;
                result.Message = "发货公司不存在";
                return result;
            }
            if (expressCompany.Status != Mallcoo.Lib.Enum.Status.Normal)
            {
                result.Code = -1;
                result.Message = "当前快递公司未被启用";
                return result;
            }

            if (!isDeposit)
            {
                return COrderWholeSend(request, cOrder, expressCompany);
            }
            CellarDeliveryDetail cellarDelivery = null;
            if (request.CellarDeliveryDetailID.HasValue)
            {
                cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.CellarDeliveryDetailID.Value);
            }
            if (cellarDelivery == null)
            {
                result.Code = -1;
                result.Message = "参数错误，未找到发货记录";
                return result;
            }
            if (cellarDelivery.DeliveryStatus == CDeliveryStatus.SendSuccess)
            {
                result.Code = -1;
                result.Message = "当前已发货";
                return result;
            }

            //酒窖发货
            return COrderCellarSend(request, cOrder, cellarDelivery, expressCompany);
        }
        #region 酒窖单发货
        private ResponseModel COrderCellarSend(CustomSendRequest request, CustomOrder cOrder, CellarDeliveryDetail cellarDelivery, ExpressCompany company)
        {
            var result = new ResponseModel();
            var expressList = expressRep.GetList(x => x.OrderID == cellarDelivery.ID && x.SourceType == SourceType.WineCellar);
            var expressNoList = request.WaybillNoList.Select(x => x.ExpressNo).ToList();
            var exsitExpress = expressList.Where(x => expressNoList.Contains(x.ExpressNumber) && x.CompanyCode == company.CompanyCode).FirstOrDefault();
            if (exsitExpress != null)
            {
                result.Code = -1;
                result.Message = "存在相同物流公司的相同物流单号";
                return result;
            }
            ShoppingMall.Entity.Express lastExpress = new ShoppingMall.Entity.Express();
            foreach (var item in request.WaybillNoList)
            {
                ShoppingMall.Entity.Express express = new ShoppingMall.Entity.Express();
                express = AddExpress(cOrder.MallID, cellarDelivery.ID, cOrder.OrderNo, cOrder.ShopID, company, cellarDelivery.Address(), item.ExpressNo, request.OperatorID, request.Operator, SourceType.WineCellar);
                express.Updator = request.Operator;
                express.UpdatorID = request.OperatorID;
                var service = new ExpressService();
                expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(cellarDelivery.MallID, express.ID, cellarDelivery.ReceiverPhone));
                service.Success(express);
                lastExpress = express;
            }

            var wineCellars = wineCellarRep.GetList(x => x.COrderID == cellarDelivery.COrderID);
            var isGifting = giftRecordRep.Count(x => x.COrderID == cellarDelivery.COrderID && x.GiftStatus == GiftStatus.Request) > 0;
            if (wineCellars.Sum(x => x.Quantity) == 0 && !isGifting)
            {
                UpdateOrder(lastExpress, cOrder, request.Operator, request.OperatorID);
            }
            cellarDeliveryDetailRep.UpdateOne(x => x.ID == cellarDelivery.ID, x => x.Set(t => t.DeliveryStatus, CDeliveryStatus.SendSuccess)
              .Set(t => t.ExpressComCode, lastExpress.CompanyCode)
              .Set(t => t.ReceiptTime, DateTime.Now)
              .Set(t => t.ExpressComName, lastExpress.CompanyName).Set(t => t.ExpressNumber, lastExpress.ExpressNumber)
             .Set(t => t.ShipTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, request.Operator).Set(t => t.UpdatorID, request.OperatorID));

            InsertTask(cellarDelivery.ID, cellarDelivery.MallID, cellarDelivery.ShopID, (int)cellarDelivery.DeliveryStatus, (int)CDeliveryStatus.SendSuccess, "发货成功", request.OperatorID, request.Operator, 4);
            SaveBatchSaleTask(cellarDelivery);
            var wineCellar = wineCellars.FirstOrDefault(x => x.ID == cellarDelivery.CellarID);
            return result;
        }

        private void SaveBatchSaleTask(CellarDeliveryDetail cellarDelivery)
        {
            var cOrderDetail = customOrderDetailRep.Get(x => x.ID == cellarDelivery.COrderDetailID);

            for (int i = 0; i < cellarDelivery.Quantity; i++)
            {
                productSaleTaskRep.Insert(new ProductSaleTask(cellarDelivery.MallID, cellarDelivery.ShopID, cOrderDetail.ProductID, SaleType.Send, cellarDelivery.ID, cOrderDetail.PropertyValueIds, ""));
            }
        }

        #endregion

        /// <summary>
        /// 订单发货 
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="company"></param>
        /// <returns></returns>
        private ResponseModel COrderWholeSend(CustomSendRequest request, CustomOrder cOrder, ExpressCompany company)
        {
            var result = new ResponseModel();
            var expressList = expressRep.GetList(x => x.OrderID == cOrder.OrderID && x.SourceType == SourceType.Shopping);
            var expressNoList = request.WaybillNoList.Select(x => x.ExpressNo).ToList();
            var exsitExpress = expressList.Where(x => expressNoList.Contains(x.ExpressNumber) && x.CompanyCode == company.CompanyCode).FirstOrDefault();
            if (exsitExpress != null)
            {
                result.Code = -1;
                result.Message = "存在相同物流公司的相同物流单号";
                return result;
            }

            ShoppingMall.Entity.Express lastExpress = new ShoppingMall.Entity.Express();
            foreach (var item in request.WaybillNoList)
            {
                ShoppingMall.Entity.Express express = new ShoppingMall.Entity.Express();
                express = AddExpress(cOrder.MallID, cOrder.OrderID, cOrder.OrderNo, cOrder.ShopID, company, cOrder.Address(), item.ExpressNo, request.OperatorID, request.Operator, SourceType.Shopping);
                express.Updator = request.Operator;
                express.UpdatorID = request.OperatorID;
                var service = new ExpressService();
                //ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(cOrder.MallID, express.ID, cOrder.ReceiverPhone));
                service.Success(express);
                lastExpress = express;
            }

            int cOrderStatus = (int)cOrder.COrderStatus;
            UpdateOrder(lastExpress, cOrder, request.Operator, request.OperatorID);
            InsertTask(cOrder.ID, cOrder.MallID, cOrder.ShopID, (int)cOrder.OrderPostStatus, (int)OrderPostStatusEnum.SendingGoods, "发货成功", request.OperatorID, request.Operator, 1);
            AddTaskForOrderDelivery(new Order
            {
                ID = cOrder.OrderID,
                MallID = cOrder.MallID
            });
            return result;
        }

        public ShoppingMall.Entity.Express AddExpress(long mallID, long orderID, string orderNo, long shopID, ExpressCompany company, string address, string expressNo, long userID, string uName, SourceType sourceType)
        {
            var express = new ShoppingMall.Entity.Express()
            {
                AddressFrom = "",
                AddressTo = address,
                CheckStatus = ExpressCheckStatus.NoResults,
                CompanyCode = company.CompanyCode,
                CompanyName = company.CompanyName,
                CreateTime = DateTime.Now,
                CreatorID = userID,
                CreatorName = uName,
                CurrentStatus = ExpressCurrentStatus.OnWay,
                Desc = "",
                ErrorNumber = 0,
                ExpressNumber = expressNo,
                MallID = mallID,
                Message = "",
                OrderID = orderID,
                OrderNo = orderNo,
                ShopID = shopID,
                SourceType = sourceType,
                UpdateTime = DateTime.Now,
            };

            expressRep.Insert(express);
            return express;
        }


        /// <summary>
        /// 状态变更记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="mallId"></param>
        /// <param name="shopId"></param>
        /// <param name="beforeChangeStatus"></param>
        /// <param name="changeStatus"></param>
        /// <param name="executeContent"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        private void InsertTask(long id, long mallId, long shopId, int beforeChangeStatus, int changeStatus, string executeContent, long uid, string userName, int billType = 5)
        {
            var task = new CustomOrderStatusTask();
            task.MallID = mallId;
            task.ShopID = shopId;
            task.UserID = uid;
            task.UserName = userName;
            task.BillType = billType;
            task.BeforeChangeStatus = beforeChangeStatus;
            task.ChangeStatus = changeStatus;
            task.COrderID = id;
            task.ExecuteContent = executeContent;
            task.Desc = executeContent;
            customOrderStatusTaskRep.Insert(task);
        }
        private void UpdateOrder(ShoppingMall.Entity.Express express, CustomOrder cOrder, string @operator, long operatorID)
        {
            Order order = null;
            //如果酒窖全部发货则 订单变成已完成
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(cOrder.OrderID);
                order.OrderStatus = cOrder.DeliverType == CDeliverTypeEnum.Deposit ? OrderStatus.Accomplished : OrderStatus.Send;
                order.LogisticsStatus = LogisticsStatus.Sent;
                if (cOrder.DeliverType == CDeliverTypeEnum.Deposit)
                {
                    order.ReceiptTime = DateTime.Now;
                }
                order.ShipTime = DateTime.Now;
                order.UpdateTime = DateTime.Now;
                order.Updator = @operator;
                order.UpdatorID = operatorID;
                order.ExpressComCode = express.CompanyCode;
                order.ExpressComName = express.CompanyName;
                order.ExpressNumber = express.ExpressNumber;
                work.OrderRep.Update(order);
                work.Save();
                OrderBusiness.GetInstance.AddOneOrderHistory(order.ID, order.UID, order.UserName, "猫酷订单后台发货", OrderOperateType.Order_Send);
            }
            var cOrderStatus = cOrder.DeliverType == CDeliverTypeEnum.Deposit ? COrderStatus.Accomplished : COrderStatus.Send;
            cOrder.COrderStatus = cOrderStatus;
            var orderPostStatus = cOrder.DeliverType == CDeliverTypeEnum.Deposit ? OrderPostStatusEnum.MakeTag : OrderPostStatusEnum.SendingGoods;
            DateTime? complateTime = null;
            if (cOrder.DeliverType == CDeliverTypeEnum.Deposit)
            {
                complateTime = DateTime.Now;
            }
            customOrderRep.UpdateOne(x => x.ID == cOrder.ID, x => x.Set(t => t.COrderStatus, cOrderStatus)
            .Set(t => t.OrderPostStatus, orderPostStatus).Set(t => t.CompleteTime, complateTime)
            .Set(t => t.ReceiptTime, order.ReceiptTime)
            .Set(t => t.ExpressComCode, express.CompanyCode).Set(t => t.ExpressComName, express.CompanyName).Set(t => t.ExpressNumber, express.ExpressNumber)
            .Set(t => t.ShipTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, @operator).Set(t => t.UpdatorID, operatorID));
            if (cOrderStatus == COrderStatus.Accomplished)
            {
                AddConsume(order);
            }
        }



        private void AddConsume(Order order)
        {
            if (order.PayType != PayType.NoSelect && order.TotalPrice2 > 0)
            {
                //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                var shopConfig = shopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                if (shopConfig != null && shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };

                    consumeTaskRep.Insert(consumeTask);
                }
            }
        }

        /// <summary>
        /// 添加订单发货消息推送任务（不含京东发货）
        /// </summary>
        /// <param name="order"></param>
        public void AddTaskForOrderDelivery(Order order)
        {
            if (order == null)
            {
                return;
            }
            var task = new ClientMessageTask();
            var json = new OrderDeliveryMessageMv { OrderID = order.ID, Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") };
            task.MallID = order.MallID;
            task.ClientMessageType = ClientMessageType.OrderDelivery;
            task.JsonStr = JsonConvert.SerializeObject(json);
            clientMessageTaskRep.Insert(task);
        }
        #endregion

        /// <summary>
        /// 添加酒窖单过期提醒任务
        /// </summary>
        /// <param name="cellarId"></param>
        public void SaveCellarExpireTask(long mallID, long cellarID, DateTime? expireTime = null)
        {
            if (!expireTime.HasValue)
            {
                var cellar = wineCellarRep.Get(x => x.ID == cellarID,readPreference:ReadPreference.PrimaryPreferred);
                if (cellar == null || !cellar.ExpireTime.HasValue) { return; }
                expireTime = cellar.ExpireTime;
            }
            CellarNotifyTaskService.GetInstance.SaveCellarExpireTask(mallID, cellarID, expireTime);
        }

    }
}
