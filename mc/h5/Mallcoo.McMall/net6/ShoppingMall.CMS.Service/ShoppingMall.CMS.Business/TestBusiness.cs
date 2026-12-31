using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel.Test;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.XGCoupon;
using ShoppingMall.Entity;
using ShoppingMall.Open.Repository.Mongo;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.Fulu;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Service;
using ShoppingMall.ThirdParty.Service.Impl.OP.Service;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Service;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Service;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Service;
using System.Data.Entity.Validation;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDJingXuan;

namespace ShoppingMall.CMS.Business
{
    public class TestBusiness
    {
        #region GetInstance

        private static Lazy<TestBusiness> _instance = new Lazy<TestBusiness>(() => new TestBusiness());
        public static TestBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        /// <summary>
        /// 订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        InvoiceTaskRepository invoiceTaskRep => RepositoryContainer.Resolve<InvoiceTaskRepository>();

        public JDCPTAccessTokenRepository JDCPTAccessTokenRepository
        {
            get { return RepositoryContainer.Resolve<JDCPTAccessTokenRepository>(); }
        }

        PromotionCouponRepository promotionCouponRep => RepositoryContainer.Resolve<PromotionCouponRepository>();

        XiGuaCouponBuyTaskRepository xiGuaCouponBuyTaskRep => RepositoryContainer.Resolve<XiGuaCouponBuyTaskRepository>();
        XiGuaCouponTaskRepository xiGuaCouponTaskRep => RepositoryContainer.Resolve<XiGuaCouponTaskRepository>();

        /// <summary>
        /// 根据 OrderTradeId获取订单信息
        /// </summary>
        /// <param name="tradeId"></param>
        /// <returns></returns>
        public List<GetOrderDTO> GetOrder(long tradeId)
        {
            var result = new List<GetOrderDTO>();
            List<Order> orders = null;
            List<long> orderIds = new List<long>();
            List<OrderDetail> orderDetails = new List<OrderDetail>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orders = work.OrderRep.GetList(x => x.OrderTradeID == tradeId).ToList();
                if (orders == null || orders.Count == 0)
                {
                    return result;
                }
                orderIds = orders.Select(x => x.ID).ToList();
                orderDetails = work.OrderDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.OrderMode == Enum.OrderMode.Order).ToList();
            }
            List<OrderPromotionDetail> orderPromtions = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID) && x.Type == Enum.OrderPromotionDetailType.Order);
            foreach (var order in orders)
            {
                var dto = new GetOrderDTO();
                dto.Id = order.ID;
                dto.OrderNo = order.OrderNo;
                dto.TotalPrice = order.TotalPrice;
                dto.TotalPoints = order.TotalPoints;
                dto.PostFee = order.PostFee;
                dto.OrderDetails = new List<OrderDetailDTO>();
                foreach (var item in orderDetails)
                {
                    var detailDto = ConvertDto(item, orderPromtions);
                    dto.OrderDetails.Add(detailDto);
                }
                result.Add(dto);
            }
            return result;
        }



        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="item"></param>
        /// <param name="orderPromtions"></param>
        /// <returns></returns>
        private OrderDetailDTO ConvertDto(OrderDetail item, List<OrderPromotionDetail> orderPromtions)
        {
            OrderDetailDTO orderDetail = new OrderDetailDTO();
            orderDetail.ProductCode = item.ProductCode;
            orderDetail.ProductID = item.ProductID;
            orderDetail.ProductName = item.ProductName;
            orderDetail.ProductSpecCode = item.ProductSpecCode;
            orderDetail.PropertyValueIds = item.PropertyValueIds;
            orderDetail.PropertyValueNames = item.PropertyValueNames;
            orderDetail.Quantity = item.Quantity;
            orderDetail.SubTotalPrice = item.SubTotalPrice;
            orderDetail.SubTotalPoints = item.SubTotalPoints;
            var promotion = orderPromtions.FirstOrDefault(x => x.OrderDetailId == item.ID);
            if (promotion != null)
            {
                var promotionItems = promotion.PromotionItems ?? new List<PromotionItem>();
                orderDetail.CouponDiscount = promotionItems.Where(x => x.Type == Enum.PromotionType.DiscountCoupon || x.Type == Enum.PromotionType.Vouchers).Sum(x => x.PromotionPrice);
                orderDetail.CouponSC = promotionItems.Where(x => x.Type == Enum.PromotionType.DiscountCoupon || x.Type == Enum.PromotionType.Vouchers).Sum(x => x.SCAmount);

                orderDetail.MoneyOffDiscount = promotionItems.Where(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity).Sum(x => x.PromotionPrice);
                orderDetail.MoneyOffSC = promotionItems.Where(x => x.Type == Enum.PromotionType.FullMoney || x.Type == Enum.PromotionType.FullQuantity).Sum(x => x.SCAmount);

                var groupPoints = ProductHelper.GetPriceByPoint(promotion.ProductMoney, promotion.ProductBonus, promotionItems.Where(x => x.Type == Enum.PromotionType.Group).Sum(x => x.PromotionPoints));
                orderDetail.GroupDiscount = promotionItems.Where(x => x.Type == Enum.PromotionType.Group).Sum(x => x.PromotionPrice) + groupPoints;
                orderDetail.GroupSC = promotionItems.Where(x => x.Type == Enum.PromotionType.Group).Sum(x => x.SCAmount);

                var seckillPoints = ProductHelper.GetPriceByPoint(promotion.ProductMoney, promotion.ProductBonus, promotionItems.Where(x => x.Type == Enum.PromotionType.Seckill).Sum(x => x.PromotionPoints));
                orderDetail.SeckillDiscount = promotionItems.Where(x => x.Type == Enum.PromotionType.Seckill).Sum(x => x.PromotionPrice) + seckillPoints;
                orderDetail.SeckillSC = promotionItems.Where(x => x.Type == Enum.PromotionType.Seckill || x.Type == Enum.PromotionType.FullQuantity).Sum(x => x.SCAmount);
            }

            return orderDetail;
        }

        /// <summary>
        /// 享库存RAS加密解密测试
        /// </summary>
        /// <param name="con"></param>
        public void XKCUNRSATest(string con)
        {
            var ss = XKCUNRSA.RSAEncrypt(con);
            var gg = XKCUNRSA.RSADecrypt(ss);
        }


        public void UpdateInvoiceTime(long id)
        {
            invoiceTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteTime, DateTime.Now).Set(t => t.InvoiceNo, "").Inc(t => t.ExecuteCount, -1).Set(t => t.Status, Mc.Mall.Enum.Status.Normal));
        }

        public void JDCTAccessTokenUpd()
        {
            JDCPTAccessTokenRepository.UpdateMany(x => x.AccessToken != null, x => x.Set(t => t.ApiType, Enum.ThirdApiType.JDCPT));
        }

        public void UpdateCouponAct(long mallId, bool isCouponAndMoneyOff)
        {
            promotionCouponRep.UpdateMany(x => x.MallID == mallId && x.DiscountCouponStatus != Enum.DiscountCouponStatus.deleted, x => x.Set(t => t.CouponAndMoneyOff, isCouponAndMoneyOff));
        }

        public async Task<Object> GetAppId(long mallId)
        {
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = "wx2d72e437c5e8036f" }, mallId, "wx2d72e437c5e8036f");
            var res1 = await ExpressDeliveryService.GetInstance.Execute(new object(), mallId, res.Data, mallId.ToString());
            return GetWxAppIDListService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetWxAppIDListRequest { MallID = mallId }, mallId, mallId.ToString());
        }

        private OrderOnlineDeliveryRepository orderOnlineDeliveryRepo => RepositoryContainer.Resolve<OrderOnlineDeliveryRepository>();
        public async Task<object> CancelDelivery(long orderId)
        {
            var orderDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == orderId) ?? new OrderOnlineDelivery();
            orderDelivery.WxMiniAppID = "wx2d72e437c5e8036f";
            orderDelivery.MallID = 10365;
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = orderDelivery.WxMiniAppID }, orderDelivery.MallID, orderDelivery.WxMiniAppID);
            return await ExpressOrderCancelService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.ExpressOrderCancelRequest
            {
                delivery_id = "JDL",
                order_id = "smo134D6FC103651017364020240202110425",
                waybill_id = "JDVA25160957375"
            }, orderDelivery.MallID, res.Data, orderId.ToString());

        }

        public async Task<object> TestUpdateOrder(long orderId, string action_type, string action_msg)
        {
            var orderDelivery = orderOnlineDeliveryRepo.Get(x => x.OrderID == orderId) ?? new OrderOnlineDelivery();
            var res = await GetMiniAccessTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.OP.Request.GetMiniAccessTokenRequest { AppID = orderDelivery.WxMiniAppID }, orderDelivery.MallID, orderDelivery.WxMiniAppID);
            return await TestUpdateOrderService.GetInstance.Execute(new ThirdParty.Service.Impl.WxMini.Request.TestUpdateOrderRequest
            {
                action_msg = action_msg,
                action_time = TimeStampHelper.GetNowTimeStamp(),
                action_type = action_type,
                order_id = orderDelivery.DeliveryOrderID,
                waybill_id = orderDelivery.WaybillID,
                delivery_id = orderDelivery.DeliveryID,
                biz_id = orderDelivery.BizID
            }, orderDelivery.MallID, res.Data);
        }

        ShoppingCartRepository shoppingCartRep => RepositoryContainer.Resolve<ShoppingCartRepository>();

        /// <summary>
        /// 购物车更新
        /// </summary>
        public void UpdateCart()
        {
            shoppingCartRep.UpdateMany(x => x.Status != Mc.Mall.Enum.Status.Deleted && x.SourceType != Enum.CartSourceType.TakeOut, x => x.Set(t => t.SourceType, Enum.CartSourceType.Normal));
        }

        public async Task TestFulu()
        {

            String key = "4e2711d4db444d7d8e8f76539a02d9c5";
            String orderNo = "23112028412773231459";
            var encrypt = FuluAESUtil.Encrypt(orderNo, key, "测试测试测试");
            var dc = FuluAESUtil.Decrypt(orderNo, key, encrypt);
            string hh = dc;
            //await FuluProductTemplateService.GetInstance.Execute(new ThirdParty.Service.Impl.Fulu.Request.FuluProductTemplateRequest { 
            //templateId= "e38e6be3-5bac-422b-a23f-20f50b38022a"
            //}, new Entity.Fulu.FuluAccountConfig
            //{
            //    AppID = "973210",
            //    AppSecret = "f407b92bf5f6417da5e1b6a207ca12fb",
            //    ShopSecret = "f407b92bf5f6417da5e1b6a207ca12fb",
            //    Url = "https://it-dsagateway-api.suuyuu.cn/open/api",
            //}, 0, "");
        }

        public void updateXGTask(long id)
        {
            xiGuaCouponBuyTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteCount, 0).Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now));
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="id"></param>
        public void updateXGNotifyTask(long id)
        {
            xiGuaCouponTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteCount, 0).Set(t => t.ExecuteStatus, Enum.Custom.ExecuteStatusEnum.WaitExecute).Set(t => t.ExecuteTime, DateTime.Now));
        }
        /// <summary>
        /// 抖音小程序测试
        /// </summary>
        /// <returns></returns>
        public async Task<object> TestDY()
        {
            var res = await GetClientTokenService.GetInstance.Execute(new ThirdParty.Service.Impl.TiktokApplet.Request.GetClientTokenRequest
            {
                AppId = "ttd2f2a44f4dc341f701",
                Secret = "98a104001f011848caa3a43e9eecbe3a193d7570"
            }, 0, "").ConfigureAwait(false);
            return res;
        }


        /// <summary>
        /// 抖音加签验签处理
        /// </summary>
        public async void TestDYSign()
        {
            var res = TiktokRSAService.GetPhoneNumber("eyy+pFTSH7/c/7xJpveBpH3LvuexIgUCalkeMh/IW5wIh5o5LXgEXAPpbcBbOkX5QPwNHcszgwY6m6K4FzYNDuOjhDPiJQGPUGiXQJgkYf+gLknkAs90x6WL5zN5gYJW8blri/tKU0KkXW908Zp8Nh4MTrpAWs2lzvVOKMI//ERp7Mn4A8PRfT+/ph8Jfzrd1MeTN69mtSvXbbAr0mMu7w==", "SbdZPY+qk3eD762fEgu2Dg==", "9CcTxpo2Tb3joype6iTFTQ==");
            var req = new ThirdParty.Service.Impl.TiktokApplet.Request.Jscode2sessionRequest
            {
                appid = "tt4b8b3d36d4a1e064",
                code = "SI1o6tRUsq-gZBWQmKcVV8E5L-KeaGEJ7o5nueGqPdLiGEa-XgJ-3rL2ZLHpgFmzqvMFI4SoDI9Upz_j7o7VCBZLvPbdtt7MLbnO5E1a1BrYZ3B9_bg9y0EHIdg",
                secret = "d08112cb3b5180dbb7241e644396934c02a5e090"
            };
            var res1 = Jscode2sessionService.GetInstance.Execute(req,
               10365, "clt.95be2ae7a7e7555309149e718433171eMohtviHsEQ1h2AQ7tBwovPi9UYMd_hl").Result;
        }

        public async Task TestJDJX()
        {

            //await JDJXOrderVerifyService.GetInstance.Execute(new JDJXOrderVerifyRequest
            //{
            //    channelNo = JDJingXuanBaseConfig.ProjectId,
            //    mobile= "18221874232",
            //    packageNo= "RP0001772",
            //    itemNo= "RL0001767",
            //    requestId=DateTime.Now.ToString("yyyyMMddHHmmss"),
            //    userId= "18221874232",
            //    customerNo= "18221874232"
            //}, 0);

            //var res = await JDJXSubmitOrderService.GetInstance.Execute(new ThirdParty.Service.Impl.JDJingXuan.Request.JDJXSubmitOrderRequest
            //{
            //    orderNo = "1231231222341211",
            //    count = 1,
            //    mobile = "18855616256",
            //    packageNo = "RP0001772",
            //    sumPayAmount = "0",
            //    poolId = "jdy3155PL0001",
            //    projectId = "jdy3155P001",
            //    userId = "18855616256",
            //    requestId = Guid.NewGuid().ToString("N"),
            //    systemId = "UhlJp28",
            //    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"),
            //    orgNo = "335",
            //    secOrgNo = "335",
            //    itemNo = "RL0001767"
            //}, 0);


            //await JDJXQueryPackageOrderService.GetInstance.Execute(new ThirdParty.Service.Impl.JDJingXuan.Request.JDJXQueryPackageOrderRequest
            //{
            //    orderNo = "1231231232",
            //    projectId = "20231009P001",
            //    userId = "18855616256",
            //    requestId = Guid.NewGuid().ToString("N"),
            //    systemId = "222222",
            //    timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff"),
            //    orgNo = "335",
            //    secOrgNo = "335",
            //}, 0);
        }
    }
}
