using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.Entity;
using ShoppingMall.ClientApp.BusinessModel;
using Newtonsoft.Json;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.Enum;

namespace ShoppingMall.ClientApp.Business
{
    public static class BusinessModelHelper
    {
        /// <summary>
        /// 序列化设置项
        /// </summary>
        public static JsonSerializerSettings settings = new JsonSerializerSettings()
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        #region 用户地址
        ///// <summary>
        ///// 用户地址 model
        ///// </summary>
        ///// <param name="entity"></param>
        ///// <returns></returns>
        //public static UserAddressBModel CreateUserAddress_BModel(UserAddress entity)
        //{
        //    return new UserAddressBModel
        //    {
        //        ID = entity.ID,
        //        UID = entity.UID,
        //        Mobile = entity.Mobile,
        //        UserName = entity.UserName,
        //        ProvinceID = entity.ProvinceID,
        //        Province = entity.Province,
        //        CityID = entity.CityID,
        //        City = entity.City,
        //        CountyID = entity.CountyID,
        //        County = entity.County,
        //        Address = entity.Address,
        //        ZipCode = entity.ZipCode,
        //        IsFrequent = entity.IsFrequent,
        //        InvoiceID = entity.InvoiceID
        //    };
        //}

        /// <summary>
        /// 用户地址 entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static UserAddress CreateUserAddress(UserAddress model)
        {
            return new UserAddress
            {
                ID = model.ID,
                UID = model.UID,
                Mobile = model.Mobile,
                UserName = model.UserName,
                ProvinceID = model.ProvinceID,
                Province = model.Province,
                CityID = model.CityID,
                City = model.City,
                DistrictID = model.DistrictID,
                District = model.District,
                TownID = model.TownID,
                Town = model.Town,
                Address = model.Address,
                ZipCode = model.ZipCode,
                IsFrequent = model.IsFrequent,
                InvoiceID = model.InvoiceID,
                IsValid = model.IsValid


            };
        }

        #endregion

        #region  商品评价

        /// <summary>
        /// 添加商品评价时的对象转换（CommentStaticsSModel转换为CommentStatics对象）
        /// </summary>
        /// <param name="sModel">需要转换的对象</param>
        /// <returns></returns>
        public static CommentStatics ConvertToCommentStatics(CommentStaticsSModel sModel)
        {
            if (sModel != null)
            {
                CommentStatics model = new CommentStatics() { ID = sModel.ID, AVGScore = sModel.AVGScore, CommentSum = sModel.CommentSum, RefID = sModel.RefID, Type = sModel.Type, Status = Mc.Mall.Enum.Status.Normal, UpdateTime = DateTime.Now };
                if (sModel.CommentStaticsList != null)
                {
                    model.CommentStaticsList = new List<CommentStaticsValue>();
                    foreach (var a in sModel.CommentStaticsList)
                    {
                        CommentStaticsValue b = new CommentStaticsValue() { Type = a.Type, CommentSum = a.CommentSum };
                        model.CommentStaticsList.Add(b);
                    }
                }
                return model;

            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 添加商品评价时的对象转换（CommentStatics转换为CommentStaticsSModel对象）
        /// </summary>
        /// <param name="sModel">需要转换的对象</param>
        /// <returns></returns>
        public static CommentStaticsSModel ConvertToCommentStaticsSModel(CommentStatics sModel)
        {
            if (sModel != null)
            {
                CommentStaticsSModel model = new CommentStaticsSModel() { ID = sModel.ID, AVGScore = sModel.AVGScore, CommentSum = sModel.CommentSum, RefID = sModel.RefID, Type = sModel.Type };
                if (sModel.CommentStaticsList != null)
                {
                    model.CommentStaticsList = new List<CommentStaticsValueSModel>();
                    foreach (var a in sModel.CommentStaticsList)
                    {
                        CommentStaticsValueSModel b = new CommentStaticsValueSModel() { Type = a.Type, CommentSum = a.CommentSum };
                        model.CommentStaticsList.Add(b);
                    }
                }
                return model;

            }
            else
            {
                return null;
            }
        }

        #endregion

        #region 订单确认相关

        /// <summary>
        /// 将 OrderConfirmProductBModel 转换成 OrderConfirmProductSModel 
        /// </summary>
        /// <param name="bModel">OrderConfirmProductBModel对象</param>
        /// <returns></returns>
        public static OrderConfirmProductSModel ConvertToOrderConfirmProductSModel(OrderConfirmProductBModel bModel)
        {
            if (bModel == null)
            {
                return null;
            }
            OrderConfirmProductSModel sModel = new OrderConfirmProductSModel()
            {
                ProductImage = bModel.ImgUrl,
                ProductID = bModel.Product.ID,
                ProductName = bModel.Product.Name,
                GroupID = bModel.Product.GroupID,
                MallID = bModel.Product.MallID,
                ShopID = bModel.Product.ShopID,
                ChannelID = bModel.Product.ChannelID,
                ProductSpecID = bModel.ProductSpec.Item1.ID,
                PropertyValueIds = bModel.ProductSpec.Item1.PropertyValueIds,
                PropertyValueNames = bModel.ProductSpec.Item1.PropertyValueNames,
                Quantity = bModel.Quantity,
                ProductSpecPrice = bModel.ProductSpec.Item2.Price,
                SumPrice = bModel.ProductSpec.Item2.SumPrice,
                MarketPrice = bModel.ProductSpec.Item2.MarketPrice,
                ProductSpecBonus = bModel.ProductSpec.Item2.Points,
                ExpensesType = bModel.Product.ExpensesType,
                IsOpenCLDiscount = bModel.Product.IsOpenCLDiscount,
                IsSBDTime = bModel.Product.IsSBDTime,
                BackupField1 = bModel.BackupField1,
                BackupField2 = bModel.BackupField2,
                DistributerNo = bModel.DistributerNo,
                DAID = bModel.DAID,
                ChannelCode = bModel.ChannelCode,
                PrePickUp = bModel.PrePickUp,
                PickUpList = ModelConverter.ConvertObject<List<PickUpConfigModel>, List<PickUpConfigSModel>>(bModel.PickUpList ?? new List<PickUpConfigModel>())
            };

            sModel.DeliverTypeList = new List<Enum.DeliverType>();
            if ((int)(bModel.Product.DeliverType & Enum.DeliverType.Logistics) > 0)
            {
                sModel.DeliverTypeList.Add(Enum.DeliverType.Logistics);
            }
            if ((int)(bModel.Product.DeliverType & Enum.DeliverType.StorePickup) > 0)
            {
                sModel.DeliverTypeList.Add(Enum.DeliverType.StorePickup);
            }
            //餐饮订单暂时以自提处理
            if (bModel.Product.ProductPrepaidType == ProductPrepaidType.TakeOut)
            {
                sModel.DeliverTypeList.Add(Enum.DeliverType.StorePickup);
            }
            return sModel;
        }

        /// <summary>
        /// 将 Dictionary<string, List<OrderConfirmDeliverBModel>> 转换成 List<OrderConfirmDeliverAllSModel>
        /// </summary>
        /// <typeparam name="dicData">Dictionary<long, List<OrderConfirmDeliverBModel>>对象</typeparam>
        /// <returns></returns>
        public static List<OrderConfirmDeliverAllSModel> ConvertToListWithOrderConfirmDeliverAllSModel(Dictionary<string, List<OrderConfirmDeliverBModel>> dicData)
        {
            if (dicData == null)
            {
                return null;
            }
            List<OrderConfirmDeliverAllSModel> list = new List<OrderConfirmDeliverAllSModel>();
            foreach (var data in dicData)
            {
                List<OrderConfirmDeliverSModel> orderConfirmDeliverSModelList = new List<OrderConfirmDeliverSModel>();
                long shopID = 0;
                long channelID = 0;
                HashSet<long> productIDList = new HashSet<long>();
                Enum.DeliverType deliverType = Enum.DeliverType.Logistics;
                foreach (var value in data.Value)
                {
                    shopID = value.ShopID;
                    channelID = value.ChannelID;
                    foreach (var productID in value.ProductIDList)
                    {
                        productIDList.Add(productID);
                    }
                    deliverType = value.DeliverType;
                    OrderConfirmDeliverSModel valueModel = new OrderConfirmDeliverSModel()
                    {
                        TransportFormType = value.TransportForm,
                        Amount = value.Amount,
                        AmountToBonus = value.AmountToBonus,
                        ShoulderFreightType = value.ShoulderFreightType,
                        JDSendCheckCode = value.JDSendCheckCode,
                        JDSendCheckMessage = value.JDSendCheckMessage,
                        PrePickUp = value.PrePickUp,
                        PickUpList = ModelConverter.ConvertObject<List<PickUpConfigModel>, List<PickUpConfigSModel>>(value.PickUpList ?? new List<PickUpConfigModel>())

                    };
                    if (value.TransportForm == Enum.TransportFormType.EMS)
                    {
                        valueModel.TransportFormTypeName = "EMS";
                        valueModel.Rank = 3;
                    }
                    else if (value.TransportForm == Enum.TransportFormType.Express)
                    {
                        valueModel.TransportFormTypeName = "快递";
                        valueModel.Rank = 4;
                    }
                    else if (valueModel.TransportFormType == Enum.TransportFormType.General)
                    {
                        valueModel.TransportFormTypeName = "平邮";
                        valueModel.Rank = 2;
                    }
                    else if (valueModel.TransportFormType == Enum.TransportFormType.JDSend)
                    {
                        valueModel.TransportFormTypeName = "京东速配";
                        valueModel.Rank = 5;
                    }

                    else if (valueModel.TransportFormType == TransportFormType.DineIn)
                    {
                        valueModel.TransportFormTypeName = "堂食";
                        valueModel.TransportFormTypeItem = TransportFormType.DineIn;
                        valueModel.TransportFormType = 0;
                        deliverType = DeliverType.DineIn;
                        valueModel.Rank = 6;
                    }
                    else if (valueModel.TransportFormType == 0 && valueModel.PrePickUp)
                    {
                        valueModel.TransportFormTypeName = "到店自提";
                        valueModel.TransportFormTypeItem = 0;
                        valueModel.TransportFormType = 0;
                        deliverType = 0;
                        valueModel.Rank = 7;
                    }

                    else if (valueModel.TransportFormType == Enum.TransportFormType.JustInTime)
                    {
                        valueModel.TransportFormTypeName = "及时送";
                        valueModel.TransportFormTypeItem = TransportFormType.JustInTime;
                        valueModel.TransportFormType = 0;
                        deliverType = DeliverType.JustInTime;
                        valueModel.Rank = 8;
                    }
                    else if (value.DeliverType == Enum.DeliverType.StorePickup)
                    {
                        valueModel.TransportFormTypeName = "自提";
                        valueModel.Rank = 1;
                    }
                    else if (value.DeliverType == Enum.DeliverType.Coupon)
                    {
                        valueModel.TransportFormTypeName = "兑换点兑换";
                        valueModel.Rank = 0;
                    }
                    else
                    {
                        valueModel.TransportFormTypeName = valueModel.TransportFormType.GetDescription();
                        valueModel.Rank = 0;
                    }

                    orderConfirmDeliverSModelList.Add(valueModel);
                }
                #region 对orderConfirmDeliverSModelList排序
                IEnumerable<OrderConfirmDeliverSModel> query = null;
                query = from items in orderConfirmDeliverSModelList orderby items.Rank descending select items;
                orderConfirmDeliverSModelList = query.ToList();

                #endregion
                if (orderConfirmDeliverSModelList.Exists(x => x.TransportFormTypeItem == TransportFormType.JustInTime))
                {
                    deliverType = DeliverType.JustInTime;
                }
                else if (orderConfirmDeliverSModelList.Exists(x => x.TransportFormTypeItem == 0 && x.PrePickUp))
                {
                    deliverType = 0;
                }

                OrderConfirmDeliverAllSModel allModel = new OrderConfirmDeliverAllSModel()
                {
                    ShopID = shopID,
                    ChannelID = channelID,
                    ProductIDList = productIDList,
                    DeliverType = deliverType,
                    DeliverKey = data.Key,
                    OrderConfirmDeliverSModelList = orderConfirmDeliverSModelList
                };
                list.Add(allModel);
            }
            return list;
        }

        /// <summary>
        /// 计算优惠金额
        /// </summary>
        /// <param name="dataList"></param>
        /// <returns></returns>
        public static List<PromotionItemModel> ConverToListWithOrderProductSModel(List<OrderConfirmProductSModel> dataList)
        {
            ///暂时只有会员等级金额会在确认页面预先显示优惠的金额
            var list = new List<PromotionItemModel>();
            if (dataList != null && dataList.Count > 0)
            {
                var oPSM = new PromotionItemModel();
                oPSM.PromotionType = PromotionCatetory.Member;
                foreach (var item in dataList)
                {
                    oPSM.PromotionPrice += (item.ProductSpecPrice - item.ProductSpecPrice2) * item.Quantity;
                    oPSM.PromotionPoints += item.DiscountBonus * item.Quantity;
                }
                oPSM.PromotionName = PromotionCatetory.Member.GetDescription();
                if (oPSM.PromotionPrice > 0 || oPSM.PromotionPoints > 0)
                {
                    list.Add(oPSM);
                }
            }
            return list;
        }
        #endregion

        #region 提交订单相关
        /// <summary>
        /// 将OrderTrade对象转换成OrderSubmitInfoSModel对象
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static OrderSubmitInfoSModel ConvertToOrderSubmitInfoSModel(OrderTrade model)
        {
            if (model == null)
            {
                return null;
            }
            OrderSubmitInfoSModel sModel = new OrderSubmitInfoSModel();
            sModel.PayType = model.PayType;
            sModel.MemberPay = model.MemberPay;
            sModel.OrderPayStatus = model.OrderPayStatus;
            sModel.OrderTradeID = model.ID;
            sModel.OrderTradeNo = model.OrderTradeNo;
            sModel.PayOrderID = model.PayOrderID;
            sModel.Price = Convert.ToDouble(model.TotalAmount);
            sModel.CreateTime = model.CreateTime;
            return sModel;
        }
        #endregion

        #region 订单列表接口使用
        /// <summary>
        /// 将Order对象转换成OrderListSModel对象
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public static OrderListSModel ConvertToOrderListSModel(Order model, Express express)
        {
            if (model == null)
            {
                return null;
            }
            bool showTiktokComponent = false;
            if (model.OrderType == OrderType.TiktokCode && model.OrderStatus != OrderStatus.Unpay
                && model.OrderStatus != OrderStatus.AuditClose && model.OrderStatus != OrderStatus.SystemClose)
            {
                showTiktokComponent = true;
            }
            express= express??new Express();
            OrderListSModel sModel = new OrderListSModel()
            {
                CreateTime = model.CreateTime,
                DeliverType = model.DeliverType,
                Desc = model.Desc,
                ExpressComCode = model.ExpressComCode,
                ExpressComName = model.ExpressComName,
                ExpressNumber = model.ExpressNumber,
                LastFollow = express?.LastFollow ?? "",
                LastFollowTime = express.LastFollowTime==default(DateTime) ? model?.ShipTime??DateTime.Now : DateTime.Now,
                LastFollowNode = express?.CurrentStatus.GetDescription() ?? "已发货",
                ID = model.ID,
                IsAllRefund = model.IsAllRefund,
                IsComment = model.IsComment,
                IsRefund = model.IsRefund,
                IsRefunding = model.IsRefunding,
                LogisticsStatus = model.LogisticsStatus,
                OrderNo = model.OrderNo,
                OrderPayStatus = model.OrderPayStatus,
                OrderStatus = model.OrderStatus,
                OrderTradeID = model.OrderTradeID,
                PayType = model.PayType,
                MemberPay = model.MemberPay,
                PostFee = model.PostFee,
                PostFeeToBonus = model.PostFeeToBonus,
                ShopID = model.ShopID,
                TotalPoints = model.TotalPoints,
                TotalPoints2 = model.TotalPoints2,
                TotalPoints3 = model.TotalPoints3,
                TotalPrice = model.TotalPrice,
                TotalPrice2 = model.TotalPrice2,
                TotalPrice3 = model.TotalPrice3,
                TransportFormType = model.TransportFormType,
                UserRemark = model.UserRemark,
                ShipTime = model.ShipTime,
                ReceiptTime = model.ReceiptTime,
                OrderType = model.OrderType,
                ThirdPartyOrderStatus = model.ThirdPartyOrderStatus,
                PayTime = model.PayTime,
                ProductSource3TP = model.ProductSource3TP,
                TiktokOutOrderNo = model.OrderTradeNo,
                ShowTiktokComponent = showTiktokComponent
            };
            return sModel;
        }

        /// <summary>
        /// 将OrderDetail对象转换成OrderDetailListSModel对象
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static OrderDetailListSModel ConvertToOrderDetailListSModel(OrderDetail model)
        {
            if (model == null)
            {
                return null;
            }
            OrderDetailListSModel sModel = new OrderDetailListSModel()
            {
                ID = model.ID,
                MarketPrice = model.MarketPrice,
                OrderDetailStatus = model.OrderDetailStatus,
                OrderID = model.OrderID,
                ShopID = model.ShopID,
                OrderMode = model.OrderMode,
                OrderNo = model.OrderNo,
                OrderTradeID = model.OrderTradeID,
                Price = model.SalePrice,
                Bonus = model.Points,
                ExpensesType = model.ExpensesType,
                ProductID = model.ProductID,
                ProductName = model.ProductName,
                PropertyValueNames = model.PropertyValueNames,
                PropertyValueIds = model.PropertyValueIds,
                Quantity = model.Quantity,
                BackQuantity = model.BackQuantity
            };
            return sModel;
        }

        #endregion

        #region 订单详情接口使用

        /// <summary>
        /// 将Order对象转换成OrderSModel对象
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static OrderSModel ConvertToOrderSModel(Order model)
        {
            if (model == null)
            {
                return null;
            }
            bool showTiktokComponent = false;
            if (model.OrderType == OrderType.TiktokCode && model.OrderStatus != OrderStatus.Unpay
                && model.OrderStatus != OrderStatus.AuditClose && model.OrderStatus != OrderStatus.SystemClose)
            {
                showTiktokComponent = true;
            }
            OrderSModel sModel = new OrderSModel()
            {
                OrderTradeID = model.OrderTradeID,
                ShopID = model.ShopID,
                ID = model.ID,
                BackTotalPoints = model.BackTotalPoints,
                BackTotalPrice = model.BackTotalPrice,
                City = model.City,
                CityID = model.CityID,
                ClientRemark = model.ClientRemark,
                CreateTime = model.CreateTime,
                DeliverType = model.DeliverType,
                Desc = model.Desc,
                District = model.District,
                DistrictID = model.DistrictID,
                ExpressComCode = model.ExpressComCode,
                ExpressComName = model.ExpressComName,
                ExpressNumber = model.ExpressNumber,
                InvoiceContent = model.InvoiceContent,
                InvoiceIssuedType = model.InvoiceIssuedType,
                InvoiceNO = model.InvoiceNO,
                InvoiceTitle = model.InvoiceTitle,
                InvoiceTitleType = model.InvoiceTitleType,
                IsAllRefund = model.IsAllRefund,
                IsComment = model.IsComment,
                IsRefund = model.IsRefund,
                IsRefunding = model.IsRefunding,
                LogisticsStatus = model.LogisticsStatus,
                MallID = model.MallID,
                OrderNo = model.OrderNo,
                OrderPayStatus = model.OrderPayStatus,
                OrderPoints = model.OrderPoints,
                OrderPointsDeductionPrice = model.OrderPointsDeductionPrice,
                OrderStatus = model.OrderStatus,
                OrderTradeNo = model.OrderTradeNo,
                PayTime = model.PayTime,
                PayType = model.PayType,
                MemberPay = model.MemberPay,
                PostFee = model.PostFee,
                PostFeeToBonus = model.PostFeeToBonus,
                Province = model.Province,
                ProvinceID = model.ProvinceID,
                ReceiptTime = model.ReceiptTime,
                ReceiveAddress = model.ReceiveAddress,
                Receiver = model.Receiver,
                ReceiverPhone = model.ReceiverPhone,
                ReceivingExtension = model.ReceivingExtension,
                SendAddress = model.SendAddress,
                ShipTime = model.ShipTime,
                SourceOrderID = model.SourceOrderID,
                TotalPoints = model.TotalPoints,
                TotalPoints2 = model.TotalPoints2,
                TotalPoints3 = model.TotalPoints3,
                TotalPrice = model.TotalPrice,
                TotalPrice2 = model.TotalPrice2,
                TotalPrice3 = model.TotalPrice3,
                TotalDiscountPrice = model.TotalDiscountPrice,
                TotalDiscountPoints = model.TotalDiscountPoints,
                TransportFormType = model.TransportFormType,
                UID = model.UID,
                UserRemark = model.UserRemark,
                ZipCode = model.ZipCode,
                IsPrepaidCard = model.IsPrepaidCard,
                SBDTimeStart = model.SBDTimeStart,
                SBDTimeEnd = model.SBDTimeEnd,
                OrderType = model.OrderType,
                ThirdPartyOrderStatus = model.ThirdPartyOrderStatus,
                ProductSource3TP = model.ProductSource3TP,
                DataSource = model.DataSource,
                TiktokOutOrderNo = model.OrderTradeNo,
                ShowTiktokComponent = showTiktokComponent
            };
            return sModel;
        }

        /// <summary>
        /// 将OrderDetail对象转换成OrderDetailSModel对象
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static OrderDetailSModel ConvertToOrderDetailSModel(OrderDetail model)
        {
            if (model == null)
            {
                return null;
            }
            OrderDetailSModel sModel = new OrderDetailSModel()
            {
                ProductID = model.ProductID,
                BackPoints = model.BackPoints,
                BackPrice = model.BackPrice,
                BackQuantity = model.BackQuantity,
                CreateTime = model.CreateTime,
                DiscountPrice = model.DiscountPrice,
                ExpensesType = model.ExpensesType,
                ID = model.ID,
                MallID = model.MallID,
                MarketPrice = model.MarketPrice,
                OrderDetailStatus = model.OrderDetailStatus,
                OrderID = model.OrderID,
                OrderMode = model.OrderMode,
                OrderNo = model.OrderNo,
                OrderTradeID = model.OrderTradeID,
                OrderTradeNo = model.OrderTradeNo,
                Points = model.Points,
                Price = model.Price,
                ProductName = model.ProductName,
                ProductSpecCode = model.ProductSpecCode,
                PropertyIds = model.PropertyIds,
                PropertyNames = model.PropertyNames,
                PropertyValueIds = model.PropertyValueIds,
                PropertyValueNames = model.PropertyValueNames,
                Quantity = model.Quantity,
                SalePrice = model.SalePrice,
                ShopID = model.ShopID,
                SourceOrderDetailID = model.SourceOrderDetailID,
                SubTotalPoints = model.SubTotalPoints,
                SubTotalPoints2 = model.SubTotalPoints2,
                SubTotalPrice = model.SubTotalPrice,
                SubTotalPrice2 = model.SubTotalPrice2,
                UID = model.UID,
                VipCode = model.VipCode
            };
            return sModel;
        }

        #endregion

        #region 商户基本信息
        /// <summary>
        /// 将商户实体转换为DTO对象
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static ShopSModel ConvertToShopSModel(Mall.Entity.Shop model)
        {
            ShopSModel sModel = null;
            if (model != null)
            {
                sModel = new ShopSModel()
                {
                    Address = model.Address,
                    ID = model.ID,
                    MallID = model.MallID,
                    Name = model.Name,
                    PinYin = model.PinYin,
                    Status = model.Status,
                    Telphone = model.Telphone,
                    Logo = model.Logo,
                    Photo = model.Photo
                };
                if (model.ShopFloorList != null)
                {
                    sModel.ShopFloorList = new List<ShopFloorModel>();
                    foreach (var floorModel in model.ShopFloorList)
                    {
                        ShopFloorModel sf = new ShopFloorModel()
                        {
                            DelLoc = floorModel.DelLoc,
                            DoorNo = floorModel.DoorNo,
                            FloorID = floorModel.FloorID,
                            FloorName = floorModel.FloorName,
                            InnerLocationX = floorModel.InnerLocationX,
                            InnerLocationY = floorModel.InnerLocationY,
                            MapAreaID = floorModel.MapAreaID
                        };
                        sModel.ShopFloorList.Add(sf);
                    }
                }
            }
            return sModel;
        }
        #endregion
    }
}
