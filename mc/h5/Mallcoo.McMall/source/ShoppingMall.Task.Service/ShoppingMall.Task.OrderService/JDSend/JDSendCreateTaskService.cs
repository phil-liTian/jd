using MongoDB.Driver;
using MongoDB.Repository;
//using MongoDB.Repository;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.General;
//using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.JD;
//using ShoppingMall.ThirdParty.Service.Impl.TXGIS;
//using ShoppingMall.ThirdParty.Service.Model.GIS;
using ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace ShoppingMall.Task.OrderService.JDSend
{
    public class JDSendCreateService
    {
        #region GetInstance
        private static Lazy<JDSendCreateService> _instance = new Lazy<JDSendCreateService>(() => new JDSendCreateService());
        public static JDSendCreateService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        /// <summary>
        /// 每条任务最多处理次数
        /// </summary>
        private static int ExcuteCount = 3;

        /// <summary>
        /// 京东速配超时订单重试次数
        /// </summary>
        private static int RetryCount = 3;

        /// <summary>
        /// 每次处理的任务条数-用户京东下单任务
        /// </summary>
        static int _pageSize_create = 30;

        /// <summary>
        /// 每次处理的任务条数-用户京东重新下单任务
        /// </summary>
        static int _pageSize_retry = 30;


        #region 仓储
        private static JDSendCreateTaskRepository JDSendCreateTaskRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<JDSendCreateTaskRepository>(); }
        }

        /// <summary>
        /// 京东速配配置信息
        /// </summary>
        private static JDSendConfigRepository JDSendConfigRep
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<JDSendConfigRepository>(); }
        }
        
        private static ExpressCompanyRepository expressCompanyRep
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ExpressCompanyRepository>(); }
        }
        #endregion
        
        /// <summary>
        /// 京东速配订单超时未接单时的3次重新下单
        /// </summary>
        public  void AutoRetryJDSend()
        {
            var timeOutOrders = GetJDSendTimeOutOrders(_pageSize_retry);

            var service = new ExpressService();
            foreach (var order in timeOutOrders)
            {
                //获取对应已经执行完成的订单创建任务表
                var jdSCT = JDSendCreateTaskRepo.GetList(x => x.OrderID == order.ID, sortExp: x => x.CreateTime, sortType: SortType.Descending).FirstOrDefault() ;
                
                //创建京东速配订单
                var jdSendOrderResponse = JDSendCreate(jdSCT, order);

                if (jdSendOrderResponse.response.content.statusCode == 0)
                {
                    #region 订阅快递100，京东速配的物流通过全程跟踪回调接口获取

                    var jdExpressCompany = expressCompanyRep.GetList(x => x.CompanyName.Contains("京东")).FirstOrDefault();
                    Express express = new Express();
                    express = service.AddExpress(order, jdExpressCompany, jdSendOrderResponse.response.content.data.waybillCode, jdSCT.UserID, jdSCT.UserName);
                    express.Updator = "系统自动重试创建";
                    express.UpdatorID = jdSCT.UserID;
                    service.Success(express);
                    #endregion

                    order.JDSendMark = "";
                    order.JDSendStatus = JDSendStatus.Created;
                    order.ShipTime = DateTime.Now;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = jdSCT.UserName;
                    order.UpdatorID = jdSCT.UserID;
                    order.ExpressComCode = jdExpressCompany.CompanyCode;
                    order.ExpressComName = jdExpressCompany.CompanyName;
                    order.ExpressNumber = jdSendOrderResponse.response.content.data.waybillCode;

                    jdSCT.JDSendStatus = JDSendStatus.Created;
                }
                else {
                    order.JDSendMark = jdSendOrderResponse.response.content.statusMessage.ToString();
                    order.JDSendStatus = JDSendStatus.CreateFail;
                    order.UpdateTime = DateTime.Now;
                    order.Updator = jdSCT.UserName;
                    order.UpdatorID = jdSCT.UserID;

                    jdSCT.JDSendStatus = JDSendStatus.CreateFail;
                    jdSCT.JDSendMark= jdSendOrderResponse.response.content.statusMessage.ToString();
                }

                order.JDSendRetryCount += 1;//重试次数加1

                #region 更新订单Order表
                using (var work = new ShoppingMall.Repository.EFContext())
                {
                    work.Update<Order>(order);
                    work.SaveChanges();
                }
                #endregion

                #region 更新JDSendCreateTask
                JDSendCreateTaskRepo.UpdateOne(x => x.ID == jdSCT.ID, u=>u
                                .Set(r => r.JDSendStatus,jdSCT.JDSendStatus)
                                .Set(r => r.JDSendMark, jdSCT.JDSendMark));

                #endregion
            }
        }

        /// <summary>
        /// 自动创建京东订单
        /// </summary>
        public void AutoCreateJDSendOrder()
        {
            //获取自动创建京东速配单任务表
            //1.京东状态=未创建 且 当前时间晚于或者等于预约提货时间
            //2.京东状态=超时未接单 且重试次数<3次 且 当前时间晚于或者等于预约提货时间
            var jdSCTasks = JDSendCreateTaskRepo.GetList(x =>(x.JDSendStatus==JDSendStatus.None || (x.JDSendStatus == JDSendStatus.TimeOut && x.JDSendRetryCount < RetryCount)) && DateTime.Now>=x.PickUpStartTime);

            if (jdSCTasks == null || jdSCTasks.Count <= 0)
            {
                return;
            }
            
            var orderIds = jdSCTasks.Select(x => x.OrderID).Distinct().ToList();
            var orderList = GetOrderListByIds(orderIds).ToDictionary(x=>x.ID);
            var service = new ExpressService();

            foreach (var jdSCT in jdSCTasks)
            {
                if (orderList.ContainsKey(jdSCT.OrderID) == false)
                {
                    jdSCT.JDSendStatus = JDSendStatus.CreateFail;
                    jdSCT.JDSendMark = "订单查询失败";
                }
                else {

                    var order = orderList[jdSCT.OrderID];

                    //创建京东速配订单
                    var jdSendOrderResponse = JDSendCreate(jdSCT, order);

                    if (jdSendOrderResponse.response.content.statusCode == 0)
                    {
                        #region 订阅快递100，京东速配的物流通过全程跟踪回调接口获取

                        var jdExpressCompany = expressCompanyRep.GetList(x => x.CompanyName.Contains("京东")).FirstOrDefault();
                        Express express = new Express();
                        express = service.AddExpress(order, jdExpressCompany, jdSendOrderResponse.response.content.data.waybillCode, jdSCT.UserID, jdSCT.UserName);
                        express.Updator = "系统自动创建";
                        express.UpdatorID = jdSCT.UserID;
                        service.Success(express);
                        #endregion

                        order.JDSendMark = "";
                        order.JDSendStatus = JDSendStatus.Created;
                        order.ExpressComCode = jdExpressCompany.CompanyCode;
                        order.ExpressComName = jdExpressCompany.CompanyName;
                        order.ExpressNumber = jdSendOrderResponse.response.content.data.waybillCode;

                        jdSCT.JDSendStatus = JDSendStatus.Created;
                    }

                    else
                    {
                        order.JDSendMark = jdSendOrderResponse.response.content.statusMessage.ToString();
                        order.JDSendStatus = JDSendStatus.CreateFail;
                        
                        jdSCT.JDSendMark = jdSendOrderResponse.response.content.statusMessage.ToString();
                        jdSCT.JDSendStatus = JDSendStatus.CreateFail;
                    }
                    
                    #region 更新订单Order表
                    using (var work = new ShoppingMall.Repository.EFContext())
                    {
                        order.ShipTime = DateTime.Now;
                        order.UpdateTime = DateTime.Now;
                        order.Updator = jdSCT.UserName;
                        order.UpdatorID = jdSCT.UserID;
                        order.JDSendRetryCount += 1;//重试次数加1
                        work.Update<Order>(order);
                        work.SaveChanges();
                    }
                    #endregion

                }

                #region 更新JDSendCreateTask
                JDSendCreateTaskRepo.UpdateOne(x => x.ID == jdSCT.ID, u => u
                                .Set(r => r.JDSendStatus, jdSCT.JDSendStatus)
                                .Set(r=>r.JDSendMark,jdSCT.JDSendMark)
                                .Set(r => r.JDSendRetryCount, jdSCT.JDSendRetryCount+1));

                #endregion
            }

        }

        /// <summary>
        /// 获取京东超时未抢单情况下的猫库订单
        /// </summary>
        /// <param name="page"></param>
        /// <returns></returns>
        private  List<Order> GetJDSendTimeOutOrders(int page)
        {
            List<Order> timeOutOrders = new List<Order>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                timeOutOrders = work.Orders.Where(x => x.OrderStatus==OrderStatus.Send && x.TransportFormType==TransportFormType.JDSend 
                && x.JDSendStatus==JDSendStatus.TimeOut && x.JDSendRetryCount< RetryCount).Take(page).ToList();
            }

            return timeOutOrders;
        }

        /// <summary>
        /// 根据订单IDs获取订单列表
        /// </summary>
        /// <param name="orderIds"></param>
        /// <returns></returns>
        private  List<Order> GetOrderListByIds(List<long> orderIds)
        {
            List<Order> Orders = new List<Order>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                Orders = work.Orders.Where(x => orderIds.Contains(x.ID)).Distinct().ToList();
            }
            return Orders;
        }

        /// <summary>
        /// 京东速配下单
        /// </summary>
        /// <param name="jdSCT"></param>
        /// <param name="order"></param>
        /// <returns></returns>
        private  ResultDTO JDSendCreate(JDSendCreateHistory jdSCT,Order order)
        {

            #region 获取商品相关信息
            List<ProductDetailDTO> ProductDetailDTOList = new List<ProductDetailDTO>();
            using (var work = new ShoppingMall.Repository.EFContext())
            {
                var OrderDetails = work.OrderDetails.Where(r => r.OrderID == order.ID && r.IsAllRefund == false).ToList();

                OrderDetails.ForEach(x =>
                {
                    ProductDetailDTOList.Add(new ProductDetailDTO()
                    {
                        ProductName = x.ProductName,
                        ProductCount = x.Quantity - x.BackQuantity,
                    });
                });
            }

            #endregion

            #region 构建request
            var VendorOrderCode = order.ID.ToString() + order.JDSendRetryCount.ToString();
            
            var PickUpStartTime = jdSCT.PickUpStartTime.Value > DateTime.Now ? jdSCT.PickUpStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):DateTime.UtcNow.AddHours(8).AddMinutes(15).ToString("yyyy-MM-dd HH:mm:ss");
            var PickUpEndTime = jdSCT.PickUpStartTime.Value > DateTime.Now ? jdSCT.PickUpEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.UtcNow.AddHours(9).ToString("yyyy-MM-dd HH:mm:ss"); 
            var ExpectFinishTime = jdSCT.PickUpStartTime.Value > DateTime.Now ? jdSCT.ExpectFinishTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.UtcNow.AddHours(10).ToString("yyyy-MM-dd HH:mm:ss"); 

            JDSendRequst request = new JDSendRequst()
            {
                VendorCode = WebConfig.VendorCode,
                VendorName = WebConfig.VendorName,
                WayBillCount = jdSCT.WaybillCount,
                VendorOrderCode = VendorOrderCode,
                FromAddress = new WaybillAddress()
                {
                    Address = jdSCT.ShopAddress,
                    Contact = jdSCT.ContactName,
                    Phone = jdSCT.ContactPhone,
                    Longitude = jdSCT.ShopLongitude,
                    Latitude = jdSCT.ShopLatitude,
                    CoordinateType = jdSCT.CoordinateType
                },
                ToAddress = new WaybillAddress()
                {
                    Address = order.Address(),
                    Contact = order.Receiver,
                    Phone = order.ReceiverPhone,
                    Longitude = jdSCT.UserLongitude,
                    Latitude = jdSCT.UserLatitude,
                    CoordinateType = "T"
                },
                Weight = jdSCT.Weight,
                Volume = jdSCT.Volume,
                GoodsName = jdSCT.productNameSum,
                GoodsMoney = order.TotalPrice,
                PayType = 0,//当前仅支持在线支付，付款方式 0-在线支付，1-货到付款
                ShouldPayMoney = 0,//在线支付默认为0
                NeedGuarantee = false,
                GuaranteeMoney = 0,
                ProductDetailDTOList = ProductDetailDTOList,
                PickUpStartTime = PickUpStartTime,
                PickUpEndTime = PickUpEndTime,
                ExpectFinishTime = ExpectFinishTime,
                GenerateSmallNo = false,
                JobSerialNo = order.OrderNo.Substring(order.OrderNo.Length - 4, 4),
                WayBillType = 5,
                Source = "VA",
                OrderProductType = "TCSP",
                OrderSubmitTime = DateTime.UtcNow.AddHours(8).ToString("yyyy-MM-dd HH:mm:ss"),
                GoodsType = jdSCT.GoodsType,
                SalePlatform = "0030001",
                AssignShop = true,//是否门店发货，如果是，则需要同步门店信息到京东、
                ShopChannel = "VA",//门店类型，当门店发货时必填
                ChannelVendorCode = order.MallID.ToString(),//商家编码，当门店发货时必填,填写mallID
                ChannelShopCode = order.ShopID.ToString(),//商家的门店编码，当门店发货时，必填,填写shopID
                OperateType = 1,//运营类型，当门店发货时，必填
                ProductType = "TCSP"
            };

            #endregion

            ResultDTO jdSendOrderResponse = JDSendService.GetInstance.InvokeJDSendRecieveAPI(request, JDUrlConfig.CrowdReceive);

            return jdSendOrderResponse;
        }
    }
}
