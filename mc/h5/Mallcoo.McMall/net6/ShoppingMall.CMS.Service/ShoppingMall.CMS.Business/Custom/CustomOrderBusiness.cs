using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.Business.DownLoad;
using ShoppingMall.CMS.Business.Export.ExcelHelper;
using ShoppingMall.CMS.Business.Flush.Custom;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Response;
using ShoppingMall.CMS.BusinessModel.ExcelModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Code;
using ShoppingMall.ContractModel.ShoppingService.Refund;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Custom.YOD;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Enum.Express;
using ShoppingMall.General;
using ShoppingMall.General.Respository;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX.Service;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CodeEnum = ShoppingMall.CMS.BusinessModel.CodeEnum;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 商品定制活动相关
    /// </summary>
    public class CustomOrderBusiness
    {
        #region GetInstance

        private static Lazy<CustomOrderBusiness> _instance = new Lazy<CustomOrderBusiness>(() => new CustomOrderBusiness());
        public static CustomOrderBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 酒窖记录
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 活动
        /// </summary>
        CustomActivityRepository activityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 定制活动配置 仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// 酒窖寄存方式历史记录
        /// </summary>
        CellarDepositHositoryRepository cellarDepositHositoryRep => RepositoryContainer.Resolve<CellarDepositHositoryRepository>();

        /// <summary>
        ///订单优惠明细
        /// </summary>
        OrderPromotionDetailRepository orderPromotionDetailRep => RepositoryContainer.Resolve<OrderPromotionDetailRepository>();

        /// <summary>
        /// 积分商城下载中心 导出任务表
        /// </summary>
        private static DownLoadTaskRepositoryAsync DownLoadTaskRep => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();


        /// <summary>
        /// 酒窖定制明细
        /// </summary>
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        /// <summary>
        /// 订单定制配置
        /// </summary>
        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        /// <summary>
        /// 交易单拓展表
        /// </summary>
        OrderTradeExpandRepository orderTradeExpandRep => RepositoryContainer.Resolve<OrderTradeExpandRepository>();

        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();

        PromotionCouponRepository promotionCouponRepository => RepositoryContainer.Resolve<PromotionCouponRepository>();

        /// <summary>
        /// 发票
        /// </summary>
        OrderTradeInvoiceRepository orderTradeInvoiceRep => RepositoryContainer.Resolve<OrderTradeInvoiceRepository>();



        private OrderExpandRepository orderExpandRep => RepositoryContainer.Resolve<OrderExpandRepository>();

        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();

        /// <summary>
        /// 物流信息
        /// </summary>
        ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();


        CustomPhotoRepository customPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        private PrintWinTagTaskRepository PrintWinTagTaskRep => RepositoryContainer.Resolve<PrintWinTagTaskRepository>();

        /// <summary>
        /// 分销钱包生成任务
        /// </summary>
        private DrpVaultCreateTaskRepository drpVaultCreateTaskRep => RepositoryContainer.Resolve<DrpVaultCreateTaskRepository>();

        #endregion


        /// <summary>
        /// 后台 -  定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetCOrderListResponse> GetCOrderList(GetCOrderListRequest search, bool isExport = false)
        {
            Result<GetCOrderListResponse> result = new Result<GetCOrderListResponse>()
            {
                Data = new GetCOrderListResponse()
            };
            try
            {
                var filter = GetSearchWhere(search);

                var sortBy = CustomOrderRepository.Sort.Descending(r => r.CreateTime);
                search.PageSize = search.PageSize <= 0 ? 10 : search.PageSize;
                int limit = search.PageSize;
                int skip = (search.PageIndex - 1) * search.PageSize;
                var cOrderList = customOrderRep.GetList(filter, null, sortBy, limit, skip);
                if (cOrderList.Count == 0)
                {
                    return result;
                }
                var mallIds = cOrderList.Select(x => x.MallID).ToList();
                result.Data.MallConfigs = MallConfigBusiness.GetInstance.GetList(mallIds).Data ?? new List<MallConfig>();
                var cOrderIds = cOrderList.Select(x => x.ID).ToList();
                result.Data.Invoices = GetInvoices(cOrderList);
                var cOrderDetailList = customOrderDetailRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.Status == Status.Normal).ToList();

                //酒窖记录
                var wineCellarList = wineCellarRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.CellarStatus != CellarStatus.Transfered);

                //转赠记录
                var giftList = giftRecordRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.GiftStatus != GiftStatus.Canceled);

                //活动

                var orderIds = cOrderList.Select(x => x.OrderID).ToList();
                List<OrderPromotionDetail> orderPromotions = null;
                List<OrderCustomizeDetail> orderCustomizeDetails = null;
                List<CustomOrderSku> orderSkuList = null;
                List<OrderDeposit> orderDeposits = orderDepositRep.GetList(x => cOrderIds.Contains(x.COrderID));
                List<CellarDeliveryDetail> cellarDeliveryDetails = null;
                List<Express> expressList = null;
                List<RenewOrder> renewOrders = null;
                Dictionary<long, decimal> agentRebateDict = new Dictionary<long, decimal>();
                orderCustomizeDetails = orderCustomizeDetailRep.GetList(x => cOrderIds.Contains(x.COrderID));
                var actIds = cOrderDetailList.Select(x => x.ActID).Distinct().ToList();
                var actList = activityRep.GetList(x => actIds.Contains(x.ID));
                orderPromotions = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID));
                //Dictionary<long, Tuple<DrpUserType, long, DrpUserType, string, string>> userDict = new Dictionary<long, Tuple<DrpUserType, long, DrpUserType, string, string>>();
                if (isExport)
                {
                    orderSkuList = customOrderSkuRep.GetList(x => cOrderIds.Contains(x.COrderID));
                    cellarDeliveryDetails = cellarDeliveryDetailRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.Status == Status.Normal);
                    var deliverIds = cellarDeliveryDetails.Select(x => x.ID).ToList();
                    expressList = expressRep.GetList(x => (orderIds.Contains(x.OrderID) && x.SourceType == SourceType.Shopping) || (deliverIds.Contains(x.OrderID) && x.SourceType == SourceType.WineCellar));
                    //deliveryTasks = deliveryTaskRep.GetList(x => (cOrderIds.Contains(x.OrderID) && x.OrderType == 1) || (deliverIds.Contains(x.OrderID) && x.OrderType == 2));
                    renewOrders = renewOrderRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.OrderType == RenewOrderType.Renew && x.ReOrderStatus != ReOrderStatus.Canceled && x.ReOrderStatus != ReOrderStatus.UnPay);


                }
                var orderTradeIds = cOrderList.Select(x => x.OrderTradeID).ToList();
                foreach (CustomOrder customOrder in cOrderList)
                {
                    var model = ModelConverter.ConvertObject<CustomOrder, COrderListModel>(customOrder);
                    var cOrderDetails = cOrderDetailList.Where(x => x.COrderID == customOrder.ID).ToList();
                    var actId = cOrderDetails.FirstOrDefault().ActID;
                    var wineCellars = wineCellarList.Where(x => x.COrderID == customOrder.ID).ToList();
                    var act = actList.FirstOrDefault(x => x.ID == actId);

                    var gifts = giftList.Where(x => x.COrderID == customOrder.ID).ToList();

                    var wineCellarsWithDepositName = wineCellars.Where(x => string.IsNullOrEmpty(x.DepositName) == false).ToList();

                    var depositNameList = wineCellarsWithDepositName.Select(x => x.DepositName).Distinct().ToList();
                    if (depositNameList.Count == 0)
                    {
                        depositNameList = orderDeposits.Where(x => x.COrderID == customOrder.ID).Select(x => x.Name).Distinct().ToList();
                    }
                    model.DepositNames = depositNameList.Count == 0 ? "-- --" : string.Join(",", depositNameList);

                    var productNameList = cOrderDetails.Select(x => x.ProductName).Distinct().ToList();
                    model.ProductNames = string.Join(",", productNameList);

                    model.EstimateTime = act.EstimateTime;

                    model.Quantity = cOrderDetails.Sum(x => x.Quantity);
                    //转赠状态：
                    string GiftStatusDesc = "未转赠";
                    int totalQuantiy = cOrderDetails.Sum(x => x.Quantity - x.BackQuantity);
                    //全部退款 不导出
                    int giftQuantiy = gifts.Sum(x => x.Quantity);
                    if (totalQuantiy == giftQuantiy && giftQuantiy > 0)
                    {
                        GiftStatusDesc = "已转赠";
                    }
                    else if (giftQuantiy > 0)
                    {
                        GiftStatusDesc = "部分转赠";
                    }
                    model.GiftStatusDesc = GiftStatusDesc;

                    var orderPromotion = orderPromotions.FirstOrDefault(x => x.OrderID == customOrder.OrderID && x.Type == OrderPromotionDetailType.Order);
                    model.OrderTime = customOrder.CreateTime;
                    model.DeliverType = customOrder.DeliverType;
                    model.PayType = customOrder.PayType;
                    if (isExport)
                    {
                        GetExportData(model, customOrder, wineCellars, orderSkuList, cOrderDetails, orderCustomizeDetails, cellarDeliveryDetails, expressList, renewOrders);
                        if (agentRebateDict.ContainsKey(customOrder.OrderID))
                        {
                            model.AgentCouponRebate = agentRebateDict[customOrder.OrderID];
                        }
                        model.OrderDetails = cOrderDetails;
                        model.Channel = customOrder.ChannelDesc;
                        model.UserInfo = GetUserInfo(customOrder);
                    }
                    model.IsRemitPay = customOrder.PayType == PayType.OfflineRemit;
                    model.RemitStatus = customOrder.RemitStatus;
                    model.BackOrderAmount = (decimal)customOrder.BackTotalPrice;
                    GetBonusDiscount(model, orderPromotions.Where(x => x.OrderID == customOrder.OrderID).ToList());
                    result.Data.COrderListModels.Add(model);
                }

                result.Data.TotalCount = customOrderRep.Count(filter);

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }

        private UserDto GetUserInfo(CustomOrder customOrder)
        {
            var userDto = new UserDto();
            userDto.UID = customOrder.UID;
            userDto.UType = customOrder.UserType;
            userDto.PUID = customOrder.BindUserID;
            userDto.PUType = customOrder.BindUserType;
            userDto.PName = customOrder.BindUserName;
            userDto.PMobile = customOrder.BindUserMobile;
            userDto.PDistrType = customOrder.BindDistrType;
            userDto.Level = customOrder.BindUserLevel;
            userDto.PlatformUserMobile = customOrder.PlatformUserMobile;
            userDto.PlatformUserName = customOrder.PlatformUserName;
            userDto.ParentDistributorName = customOrder.ParentDistributorName;
            userDto.ParentDistributorMobile = customOrder.ParentDistributorMobile;
            return userDto;
        }

        /// <summary>
        /// 获取订单发票信息
        /// </summary>
        /// <param name="result"></param>
        /// <param name="cOrderList"></param>
        private List<OrderInvoiceDomain> GetInvoices(List<CustomOrder> cOrderList)
        {
            var orderTradeIds = cOrderList.Select(x => x.OrderTradeID).Distinct().ToList();
            var invoices = orderTradeInvoiceRep.GetList(x => orderTradeIds.Contains(x.OrderTradeID) && x.Status == Status.Normal);
            var list = new List<OrderInvoiceDomain>();
            var orderIds = cOrderList.Select(x => x.OrderID).ToList();
            var orderExpands = orderExpandRep.GetList(x => orderIds.Contains(x.OrderID));
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpShopOrders = work.DrpShopOrderRep.GetList(x => orderIds.Contains(x.RefOrderID)).Select(x => new
                {
                    x.RefOrderID,
                    x.InvoiceStatus
                }).ToList();
                foreach (var order in cOrderList)
                {
                    var item = invoices.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);
                    if (item == null) { continue; }
                    var orderExpad = orderExpands.FirstOrDefault(x => x.OrderID == order.OrderID);
                    var drpShopOrder = drpShopOrders.FirstOrDefault(x => x.RefOrderID == order.OrderID);
                    list.Add(new OrderInvoiceDomain
                    {
                        OrderID = order.OrderID,
                        OrderTradeID = item.OrderTradeID,
                        Email = item.Email,
                        InvoiceContent = item.InvoiceContent.GetDescription(),
                        TaxNO = item.TaxNO,
                        Title = item.Title,
                        Address = item.Province + item.City + item.District + item.Town + item.Address,
                        Receiver = item.Receiver,
                        ReceiverTel = item.ReceiverTel,
                        TitleType = item.TitleType,
                        InvoiceType = item.InvoiceType,
                        BackAccount = item.BackAccount,
                        CompanyAddress = item.CompanyAddress,
                        CompanyBank = item.CompanyBank,
                        CompanyMobile = item.CompanyMobile,
                        PlatformStatus = (int)(orderExpad?.InvoiceStatus ?? InvoiceStatusEnum.None),
                        AgentStatus = drpShopOrder?.InvoiceStatus ?? 0
                    });
                }
            }

            return list;
        }

        /// <summary>
        /// 获取导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="customOrder"></param>
        /// <param name="wineCellars"></param>
        /// <param name="orderSkuList"></param>
        /// <param name="cOrderDetails"></param>
        /// <param name="orderCustomizeDetails"></param>
        private void GetExportData(COrderListModel model, CustomOrder customOrder, List<WineCellar> wineCellars, List<CustomOrderSku> orderSkuList, List<CustomOrderDetail> cOrderDetails
            , List<OrderCustomizeDetail> orderCustomizeDetails, List<CellarDeliveryDetail> cellarDeliveryDetails, List<Express> expressList, List<RenewOrder> renewOrders)
        {
            model.WineCellars = new List<WineCellarDto>();
            if (wineCellars.Count > 0)
            {
                model.WineCellars = ModelConverter.ConvertObject<List<WineCellar>, List<WineCellarDto>>(wineCellars);
            }
            model.OrderSkus = new List<OrderSkuDto>();
            var orderSkuDtos = orderSkuList.Where(x => x.COrderID == customOrder.ID).ToList();
            if (orderSkuDtos.Count > 0)
            {
                model.OrderSkus = ModelConverter.ConvertObject<List<CustomOrderSku>, List<OrderSkuDto>>(orderSkuDtos);
                foreach (var item in model.OrderSkus)
                {
                    var cellarDeliveryDetail = cellarDeliveryDetails.FirstOrDefault(x => x.CellarID == item.CellarID && x.COrderDetailID == item.COrderDetailID && x.CustomOrderSkuList.Exists(t => t.BarCode == item.BarCode));
                    if (cellarDeliveryDetail != null)
                    {
                        var cellarDeliveryDateils = cellarDeliveryDetails.Where(x => x.CellarID == item.CellarID && x.COrderDetailID == item.COrderDetailID && x.CustomOrderSkuList.Exists(t => t.BarCode == item.BarCode)).ToList();
                        item.ShipTime = cellarDeliveryDetail.ShipTime;
                        item.ReceiptTime = cellarDeliveryDetail.ReceiptTime;
                        item.ReceiveAddress = cellarDeliveryDetail.Address();
                        item.Receiver = cellarDeliveryDetail.Receiver;
                        item.ReceiverPhone = cellarDeliveryDetail.ReceiverPhone;
                        var cellarDeliveryIds = cellarDeliveryDateils.Select(x => x.ID).ToList();
                        item.ExpressNo = string.Join(",", expressList.Where(x => x.SourceType == SourceType.WineCellar && cellarDeliveryIds.Contains(x.OrderID)).Select(x => x.ExpressNumber).Distinct().ToList());
                    }
                    if (customOrder.DeliverType == CDeliverTypeEnum.Logistics)
                    {
                        item.ExpressNo = string.Join(",", expressList.Where(x => x.SourceType == SourceType.Shopping && x.OrderID == customOrder.OrderID).Select(x => x.ExpressNumber).Distinct().ToList());
                    }
                    var wineCellar = wineCellars.FirstOrDefault(x => x.ID == item.CellarID) ?? new WineCellar();
                    var cellarIDs = wineCellar.ParentCellars?.Select(x => x.CellarID).ToList() ?? new List<long> {
                    wineCellar.ID
                    };
                    cellarIDs.Add(wineCellar.ID);
                    item.UpdateTime = orderSkuDtos.FirstOrDefault(x => x.BarCode == item.BarCode)?.OperateTime ?? default(DateTime);
                    item.RenewStatus = renewOrders.FirstOrDefault(x => cellarIDs.Contains(x.CellarID)) != null ? "已续费" : "未续费";
                    item.OrderDetailID = item.OrderDetailID;
                    item.COrdeID = item.COrdeID;
                }
            }

            model.UID = customOrder.UID;

            model.Receiver = customOrder.Receiver;
            model.ReceiverPhone = customOrder.ReceiverPhone;
            model.ReceiveAddress = customOrder.Address();
            model.ShipTime = customOrder.ShipTime;
            model.PayTime = customOrder.PayTime;
            model.CardNo = customOrder.CardNo;
            model.CardTitle = customOrder.CardTitle;

            model.CompleteTime = customOrder.CompleteTime;
            model.OrderTime = customOrder.CreateTime;
            model.ServiceFee = Convert.ToDecimal(customOrder.ServiceFee) - Convert.ToDecimal(customOrder.BackServiceFee);
            model.LastTime = customOrder.UpdateTime;
            model.Customizes = new List<CustomizeDto>();

            foreach (var item in cOrderDetails)
            {
                var orderCustomizeDetailList = orderCustomizeDetails.Where(x => x.COrderDetailID == item.ID).ToList();
                var wish = orderCustomizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                var size = wish?.FontAttr?.FirstOrDefault(t => t.Type == ColorTypeEnum.Wishes)?.Size ?? "";
                var m = new CustomizeDto();
                var splitList = item.PropertyValueNames.Split(',');
                m.WineBody = splitList[0];
                m.COrderDetailID = item.ID;
                m.OrderDetailID = item.OrderDetailID;
                m.Relish = splitList.Length > 1 ? splitList[1] : "";
                m.WineLabel = orderCustomizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.Property2;
                m.WineBackLabel = orderCustomizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2;
                m.WishTitle = wish?.Property1;
                m.WishContent = wish?.Property2;
                m.WishTitleFont = wish?.FontAttr?.FirstOrDefault(t => t.Type == ColorTypeEnum.MainTitle)?.Typeface ?? "";
                m.WishContentFont = wish?.FontAttr?.FirstOrDefault(t => t.Type == ColorTypeEnum.Wishes)?.Typeface ?? "";
                m.ContentSize = GetContentSize(size);
                m.Quantity = item.Quantity;
                m.BackQuantity = item.BackQuantity;
                model.Customizes.Add(m);
            }

            model.TransactionIds = customOrder.TransactionIds == null || customOrder.TransactionIds.Count == 0 ? "" : string.Join(",", customOrder.TransactionIds);

        }

        /// <summary>
        /// 获取酒币抵扣金额
        /// </summary>
        /// <param name="orderTradeExpand"></param>
        /// <param name="totalPoints"></param>
        /// <returns></returns>
        private void GetBonusDiscount(COrderListModel model, List<OrderPromotionDetail> orderPromotionDetails)
        {
            if (orderPromotionDetails.Count == 0) { return; }
            var items = orderPromotionDetails.Where(x => x.PromotionItems != null).SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.ProductBonus || x.Type == PromotionType.ServiceBonus);
            model.Bonus = (int)Math.Abs(items.Sum(x => x.PromotionPoints));
            model.BonusAmount = items.Sum(x => x.PromotionPrice);
            model.CouponPromotion = orderPromotionDetails.Where(x => x.PromotionItems != null && x.Type == OrderPromotionDetailType.Order).SelectMany(x => x.PromotionItems)?.Where(x => x.Type == PromotionType.DiscountCoupon || x.Type == PromotionType.Vouchers)?.Sum(x => x.PromotionPrice) ?? 0;
            model.MemberPromotion = orderPromotionDetails.Where(x => x.PromotionItems != null && x.Type == OrderPromotionDetailType.Order).SelectMany(x => x.PromotionItems)?.Where(x => x.Type == PromotionType.Member)?.Sum(x => x.PromotionPrice) ?? 0;
            model.SFeePromotion = orderPromotionDetails.Where(x => x.PromotionItems != null && x.Type == OrderPromotionDetailType.Order).SelectMany(x => x.PromotionItems).Where(x => x.Type == PromotionType.ServiceBonus).Sum(x => x.PromotionPrice);

            model.BackTotalPromotion = orderPromotionDetails.Where(x => x.PromotionItems != null && x.Type == OrderPromotionDetailType.OrderBack).SelectMany(x => x.PromotionItems).Sum(x => x.BackPromotionPrice);
            model.BackBonus = orderPromotionDetails.Where(x => x.PromotionItems != null && x.Type == OrderPromotionDetailType.OrderBack).SelectMany(x => x.PromotionItems).Sum(x => x.BackPromotionPoints);
        }


        /// <summary>
        /// 获取酒币抵扣金额
        /// </summary>
        /// <param name="orderTradeExpand"></param>
        /// <param name="totalPoints"></param>
        /// <returns></returns>
        private decimal GetBonusDiscount(OrderTradeExpand orderTradeExpand, double totalPoints)
        {
            if (orderTradeExpand == null || totalPoints <= 0) { return 0; }

            return Math.Floor(Convert.ToDecimal(totalPoints) * 100 / orderTradeExpand.ProductBonus) / 100M;
        }

        /// <summary>
        /// 获取字体大小
        /// </summary>
        /// <param name="size"></param>
        /// <returns></returns>
        private string GetContentSize(string size)
        {
            return CustomHelper.GetContentSize(size);
        }

        private FilterDefinition<CustomOrder> GetSearchWhere(GetCOrderListRequest search)
        {
            var filterList = new List<FilterDefinition<CustomOrder>>();
            var filterListCOrderDetail = new List<FilterDefinition<CustomOrderDetail>>();
            filterList.Add(CustomOrderRepository.Filter.Where(x => x.Status == Status.Normal));

            if (search.MallID > 0)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.MallID == search.MallID));
            }
            if (search.ShopID > 0)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.ShopID == search.ShopID));
            }
            long? orderID = null;
            long? corderId = null;
            if (!string.IsNullOrWhiteSpace(search.ExpressNbr))
            {
                search.ExpressNbr = search.ExpressNbr.ToUpper();
                var express = expressRep.Get(x => x.ExpressNumber == search.ExpressNbr && x.MallID == search.MallID);
                if (express == null) { orderID = 0; }
                else if (express.SourceType == SourceType.Shopping)
                {
                    orderID = express.OrderID;
                }
                else if (express.SourceType == SourceType.WineCellar)
                {
                    corderId = cellarDeliveryDetailRep.Get(x => x.ID == express.OrderID)?.COrderID ?? 0;
                }
                else
                {
                    orderID = 0;
                }
                if (corderId.HasValue)
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(r => r.ID == corderId.Value));
                }
                else if (orderID.HasValue)
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(r => r.OrderID == orderID.Value));
                }

            }
            if (!string.IsNullOrWhiteSpace(search.OrderNo))
            {
                if (!search.OrderNo.ToLower().StartsWith("smo"))
                {
                    search.OrderNo = search.OrderNo.ToUpper();
                }
                else
                {
                    search.OrderNo = search.OrderNo.ToUpper().Replace("SMO", "smo");
                }
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.OrderNo.Contains(search.OrderNo)));
            }

            if (!string.IsNullOrWhiteSpace(search.BCOrderNo))
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.BCOrderNo.Contains(search.BCOrderNo)));
            }
            if (!string.IsNullOrWhiteSpace(search.ProductName))
            {
                filterListCOrderDetail.Add(CustomOrderDetailRepository.Filter.Where(r => r.ProductName.Contains(search.ProductName)));
            }

            if (search.IsDeposit.HasValue && search.IsDeposit.Value != -1)
            {
                CDeliverTypeEnum cDeliverTypeEnum = search.IsDeposit == 1 ? CDeliverTypeEnum.Deposit : CDeliverTypeEnum.Logistics;
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.DeliverType == cDeliverTypeEnum));
            }

            //是否开票
            if (search.OpenInvice.HasValue)
            {
                if (search.OpenInvice.Value)
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(r => r.InvoiceType != InvoiceIssuedType.None));
                }
                else
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(r => r.InvoiceType == InvoiceIssuedType.None));
                }
            }

            //开票类型
            if (search.InvoiceType.HasValue)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.InvoiceType == search.InvoiceType.Value));
            }

            #region 定制开始时间

            if (search.StartTimeStart.HasValue)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.StartTime.HasValue && r.StartTime >= search.StartTimeStart.Value));
            }
            if (search.StartTimeEnd.HasValue)
            {
                var time = search.StartTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.StartTime.HasValue && r.StartTime <= time));
            }

            #endregion

            #region 定制结束时间

            if (search.EndTimeStart.HasValue)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.EndTime.HasValue && r.EndTime >= search.EndTimeStart.Value));
            }
            if (search.EndTimeEnd.HasValue)
            {
                var time = search.EndTimeEnd.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.EndTime.HasValue && r.EndTime <= time));
            }

            #endregion

            if (search.OrderSendStartTime.HasValue)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.ShipTime.HasValue && r.ShipTime >= search.OrderSendStartTime.Value));
            }
            if (search.OrderSendEndTime.HasValue)
            {
                var time = search.OrderSendEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.ShipTime.HasValue && r.ShipTime.HasValue && r.ShipTime <= time));
            }

            #region 下单人手机号

            if (!string.IsNullOrWhiteSpace(search.Mobile))
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.Mobile.Contains(search.Mobile)));
            }
            #endregion

            #region 定制单状态

            if (search.COrderStatus.HasValue && search.COrderStatus > 0)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => r.COrderStatus == search.COrderStatus));
            }

            if (search.COrderStatusList != null && search.COrderStatusList.Count > 0)
            {
                filterList.Add(CustomOrderRepository.Filter.Where(r => search.COrderStatusList.Contains(r.COrderStatus)));
            }

            #endregion

            if (filterListCOrderDetail.Count > 0)
            {
                var filterCOrderDetail = CustomOrderDetailRepository.Filter.And(filterListCOrderDetail);
                var customOrderDetails = customOrderDetailRep.GetList(filterCOrderDetail);

                var corderIds = customOrderDetails.Select(x => x.COrderID).Distinct().ToList();

                if (corderIds.Count > 0)
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(x => corderIds.Contains(x.ID)));
                }
                else
                {
                    filterList.Add(CustomOrderRepository.Filter.Where(x => x.ID == -1));
                    var filter_empty = CustomOrderRepository.Filter.And(filterList);
                    return filter_empty;//如果为空，则直接返回空数据
                }
            }
            if (search.OrderStartTime.HasValue)
            {

                filterList.Add(CustomOrderRepository.Filter.Where(x => x.CreateTime >= search.OrderStartTime.Value));
            }
            if (search.OrderEndTime.HasValue)
            {
                var time = search.OrderEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(CustomOrderRepository.Filter.Where(x => x.CreateTime <= time));
            }
            var filter = CustomOrderRepository.Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 后台 - 定制单详情
        /// </summary>
        /// <param name="customOrderID"></param>
        /// <returns></returns>
        public Result<CustomOrderRoot> GetCustomOrderDetail(long customOrderID)
        {
            Result<CustomOrderRoot> result = new Result<CustomOrderRoot>()
            {
                Data = new CustomOrderRoot()
            };

            try
            {
                var cOrder = customOrderRep.Get(customOrderID);
                if (cOrder == null)
                {
                    return result;
                }

                var cOrderDetailList = customOrderDetailRep.GetList(x => x.COrderID == cOrder.ID && x.Status == Status.Normal);

                var orderCustomizeDetails = orderCustomizeDetailRep.GetList(x => x.COrderID == cOrder.ID && x.Status == Status.Normal);

                var customRoot = new CustomOrderRoot();
                customRoot.CustomOrder = cOrder;
                customRoot.CustomOrderDetails = cOrderDetailList;
                customRoot.OrderCustomizeDetails = orderCustomizeDetails;
                var orderDetailIds = cOrderDetailList.Select(x => x.ID).ToList();
                customRoot.CustomPhotos = customPhotoRep.GetList(x => orderDetailIds.Contains(x.RID) && x.Status == Status.Normal && (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle));
                if (cOrder.DeliverType == CDeliverTypeEnum.Logistics)
                {
                    customRoot.Expresses = expressRep.GetList(x => x.OrderID == cOrder.OrderID && x.SourceType == SourceType.Shopping);
                }
                else
                {
                    customRoot.CellarDeliveryDetails = cellarDeliveryDetailRep.GetList(x => x.COrderID == cOrder.ID && x.Status == Status.Normal);
                    var deliveryIds = customRoot.CellarDeliveryDetails.Select(x => x.ID).ToList();
                    customRoot.Expresses = expressRep.GetList(x => deliveryIds.Contains(x.OrderID) && x.SourceType == SourceType.WineCellar);
                    customRoot.CellarCustomizeDetails = cellarCustomizeDetailRep.GetList(x => deliveryIds.Contains(x.RID));
                    customRoot.CellarPhotos = customPhotoRep.GetList(x => deliveryIds.Contains(x.RID) && x.Status == Status.Normal && (x.Type == CustomPhotoType.Delivery_WishTitle || x.Type == CustomPhotoType.Delivery_WishContent));
                }
                result.Data = customRoot;

            }
            catch (Exception ex)
            {
                result.Exception = ex;
                result.Code = CodeEnum.Error;
                result.Message = ex.Message;
            }
            return result;
        }


        /// <summary>
        /// 获取转库记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public Result<List<GetRenewOrderDto>> GetRenewOrder(GetRenewOrdersRequest request)
        {
            var result = new Result<List<GetRenewOrderDto>>();
            result.Data = new List<GetRenewOrderDto>();
            var renewOrders = renewOrderRep.GetList(x => x.MallID == request.MallID && x.COrderID == request.COrderID && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && (x.ReOrderStatus == ReOrderStatus.Paid || x.ReOrderStatus == ReOrderStatus.Complete), sortExp: x => x.ID, sortType: SortType.Ascending);
            if (renewOrders.Count == 0) { return result; }
            var cOrderIds = renewOrders.Select(x => x.COrderID).ToList();
            var cOrderDetailIds = renewOrders.Select(x => x.COrderDetailID).ToList();
            List<CustomOrder> cOrders = customOrderRep.GetList(x => cOrderIds.Contains(x.ID) && x.Status == Status.Normal);
            List<CustomOrderDetail> cOrderDetails = customOrderDetailRep.GetList(x => cOrderDetailIds.Contains(x.ID) && x.Status == Status.Normal);
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetList(x => cOrderDetailIds.Contains(x.COrderDetailID) && x.Status == Mc.Mall.Enum.Status.Normal);

            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(cOrderDetails.Select(x => x.ProductID).ToList(), ShoppingMall.Enum.PhotoType.ProductPhoto);
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(request.MallID, customizeDetailList);
            foreach (var item in renewOrders)
            {
                var m = new GetRenewOrderDto();
                m.ID = item.ID;
                CustomOrder customOrder = cOrders.FirstOrDefault(x => x.ID == item.COrderID);
                CustomOrderDetail customOrderDetail = cOrderDetails.FirstOrDefault(x => x.ID == item.COrderDetailID);
                var valueNames = customOrderDetail.PropertyValueNames.Split(',');
                m.ProductName = customOrderDetail.ProductName;
                m.Property1ValueName = valueNames.Length >= 1 ? valueNames[0] : "";
                m.Property2ValueName = valueNames.Length >= 2 ? valueNames[1] : "";
                var wineLable = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
                m.WineLabel = wineLable != null ? wineLable.Property2 : "";
                m.Photo = photoList.FirstOrDefault(x => x.RID == customOrderDetail.ProductID)?.Url;
                m.SalePrice = customOrderDetail.OrlSalePrice;
                m.DepositName = item.DepositName;
                m.DepositPeriod = 1;
                m.IsDeposit = item.ReOrderStatus == ReOrderStatus.Complete;
                m.Quantity = item.Quantity;
                m.UserName = customOrder.UserName;
                m.Mobile = customOrder.Mobile;
                List<OrderCustomizeDetail> customizeList = customizeDetailList.Where(x => x.COrderDetailID == item.COrderDetailID).ToList();
                var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    string bottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                    m.Photo = GetPrePhoto(prePhotos[key], bottleType);
                }
                result.Data.Add(m);
            }
            result.Data = result.Data.OrderBy(x => x.IsDeposit).ToList();
            return result;
        }

        /// <summary>
        /// 转库单确认转库
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result RennewOrderDeposit(RennewOrderDepositRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();
            var renewOrder = renewOrderRep.Get(x => x.MallID == request.MallID && x.ID == request.ID && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.ReOrderStatus == ReOrderStatus.Paid);
            if (renewOrder == null)
            {
                result.SetError("数据不存在，请刷新后重试");
                return result;
            }
            WineCellar wineCellar = wineCellarRep.Get(x => x.ID == renewOrder.CellarID);
            if (renewOrder.OrderType == RenewOrderType.Change || renewOrder.OrderType == RenewOrderType.PartChange)
            {
                ChangeComplete(renewOrder, wineCellar, currentCMSUser);
            }
            else
            {
                result.SetError("当前数据状态不可以调整");
                return result;
            }
            renewOrderRep.UpdateOne(x => x.ID == renewOrder.ID, x => x.Set(t => t.ReOrderStatus, ReOrderStatus.Complete)
              .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));


            return result;
        }


        /// <summary>
        /// 转库完成
        /// </summary>
        /// <param name="renewOrder"></param>
        /// <param name="wineCellar"></param>
        /// <param name="currentCMSUser"></param>
        private void ChangeComplete(RenewOrder renewOrder, WineCellar wineCellar, CMSUserSModel currentCMSUser)
        {
            DateTime startChargeTime = GetTime(wineCellar.ExpireTime.Value, renewOrder.ReOrderDeposit.BillTime, renewOrder.ReOrderDeposit.BillType);
            DateTime LastPayTime = GetTime(renewOrder.ExpireTime.Value, -renewOrder.ReOrderDeposit.RenewTime, renewOrder.ReOrderDeposit.RenewType);
            wineCellarRep.UpdateOne(x => x.ID == renewOrder.NewCellarID, x => x.Set(t => t.CellarStatus, CellarStatus.Depositing)
                  .Set(t => t.StartChargeTime, startChargeTime).Set(t => t.LastPayTime, LastPayTime)
                  .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
            var newWineCellar = wineCellarRep.Get(x => x.ID == renewOrder.NewCellarID);
            AddCellarDepositHository(newWineCellar, renewOrder, currentCMSUser.ID, currentCMSUser.NickName);
        }


        /// <summary>
        /// 根据类型获取时间
        /// </summary>
        /// <param name="now"></param>
        /// <param name="time"></param>
        /// <param name="recycleType"></param>
        /// <returns></returns>
        private DateTime GetTime(DateTime now, int time, DateTimePeriodType recycleType)
        {
            switch (recycleType)
            {
                case DateTimePeriodType.Day:
                    return now.AddDays(time);
                case DateTimePeriodType.Week:
                    return now.AddDays(time * 7);
                case DateTimePeriodType.Mouth:
                    return now.AddMonths(time);
                case DateTimePeriodType.YEAR:
                    return now.AddYears(time);
                default:
                    return default(DateTime);
            }

        }
        /// <summary>
        /// 酒窖历史
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="renewOrder"></param>
        private void AddCellarDepositHository(WineCellar wineCellar, RenewOrder renewOrder, long uid, string uName)
        {
            var history = new CellarDepositHository(uid, uName);
            history.MallID = wineCellar.MallID;
            history.COrderID = wineCellar.COrderID;
            history.COrderDetailID = wineCellar.COrderDetailID;
            history.CellarID = wineCellar.ID;
            history.ShopID = wineCellar.ShopID;
            history.UID = wineCellar.UID;
            history.Quantity = renewOrder.Quantity;
            history.Name = renewOrder.DepositName;
            history.Photo = renewOrder.Photo;
            history.Amount = Convert.ToDouble(renewOrder.Amount);
            history.DepositID = renewOrder.DepositID;
            history.DUniqueID = renewOrder.DUniqueID;
            history.Desc = renewOrder.Desc;
            history.BillTime = renewOrder.ReOrderDeposit.BillTime;
            history.BillType = renewOrder.ReOrderDeposit.BillType;
            history.EffectTime = renewOrder.ReOrderDeposit.EffectTime;
            history.RecycleTime = renewOrder.ReOrderDeposit.RecycleTime;
            history.RecycleType = renewOrder.ReOrderDeposit.RecycleType;
            history.RenewTime = renewOrder.ReOrderDeposit.RenewTime;
            history.RenewType = renewOrder.ReOrderDeposit.RenewType;
            cellarDepositHositoryRep.Insert(history);
        }


        /// <summary>
        /// 定制单导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> Export(GetCOrderListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.CustomOrder;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/customorder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetCOrderList(request).Data.TotalCount;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetCOrderList(request, true);

                if (searchResult.Code != CodeEnum.Success)
                {
                    throw new Exception("获取订单数据异常");
                }

                if (searchResult == null || searchResult.Data.TotalCount == 0)
                {
                    continue;
                }

                ToExcel(searchResult.Data.COrderListModels, searchResult.Data.Invoices, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;

        }

        /// <summary>
        /// 导入到excel
        /// </summary>
        /// <param name="cOrderListModels"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcel(List<COrderListModel> cOrderListModels, List<OrderInvoiceDomain> invoices, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<CustomOrderExcelModel>();
            excelUtils.SetHeaderForAuto();
            var orderDetailIdList = cOrderListModels.Where(x => x.Customizes != null).SelectMany(o => o.Customizes).Select(x => x.OrderDetailID).Distinct().ToList();

            var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderDetailIdList.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
            var RefIds = orderPromotionDetailList.SelectMany(o => o.PromotionItems).Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.RefId);
            var CouponList = promotionCouponRepository.GetList(o => RefIds.Contains(o.ID));
            var rowIndex = 1;
            for (int i = 0; i < cOrderListModels.Count; i++)
            {
                var order = cOrderListModels[i];
                var tr = new CustomOrderExcelModel();
                GetBaseData(tr, order, invoices);
                int mergeStart = rowIndex;
                var orderDetailIds = order.Customizes.Select(o => o.OrderDetailID).Distinct().ToList();
                var orderPromotionDetails = orderPromotionDetailList.Where(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
                var promotionItems = orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();

                var promotionList = (from a in promotionItems
                                     join c in CouponList on a.RefId equals c.ID
                                     where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                     group new { a, c } by a.CouponCode into gp
                                     select new
                                     {
                                         CouponCode = gp.Key,
                                         //Type = gp.Select(o => o.a.Type).FirstOrDefault(),
                                         //Price = gp.Sum(o => o.a.PromotionPrice),
                                         //Count = gp.Select(o => o.a.VCode).Distinct().Count(),
                                         CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault()
                                     }).ToList();
                if (promotionList.Count > 0)
                {
                    tr.CouponName = string.Join(",", promotionList.Select(x => x.CouponName).Distinct().ToList());
                    tr.CouponCode = string.Join(",", promotionList.Select(x => x.CouponCode).Distinct().ToList());
                }
                for (int e = 0; e < order.OrderDetails.Count; e++)
                {
                    var orderDeatil = order.OrderDetails[e];
                    var customize = order.Customizes.FirstOrDefault(x => x.COrderDetailID == orderDeatil.ID) ?? new CustomizeDto();

                    var quantity = orderDeatil.Quantity;
                    var orderSkuList = order.OrderSkus.Where(x => x.COrderDetailID == orderDeatil.ID).ToList();
                    var qty = orderSkuList.Count;
                    var agentStock = orderDeatil.AgentStock;
                    for (int j = 0; j < quantity; j++)
                    {
                        tr.COrderStatus = order.COrderStatus.GetDescription();
                        GetCustomizeData(tr, customize);
                        var orderSku = (j < qty && qty > 0) ? orderSkuList[j] : new OrderSkuDto();
                        if (orderDeatil.BackQuantity > 0 && orderSku.COrdeID == 0)
                        {
                            if (orderDeatil.COrderDetailStatus == COrderDetailStatus.Refunding || orderDeatil.COrderDetailStatus == COrderDetailStatus.SaleAftering)
                            {
                                tr.COrderStatus = "退款中";
                            }
                            else
                            {
                                tr.COrderStatus = "已退款";
                            }
                        }
                        tr.ProductName = orderDeatil.ProductName;
                        tr.BarCode = orderSku.BarCode;
                        tr.ExpressNO = orderSku.ExpressNo;
                        if (agentStock > 0)
                        {
                            tr.IsAgentStock = "是";
                            --agentStock;
                        }
                        else
                        {
                            tr.IsAgentStock = "否";
                        }
                        if (order.DeliverType == CDeliverTypeEnum.Logistics)
                        {
                            excelUtils.SetRowForAuto(rowIndex, tr);

                            rowIndex++;
                            continue;
                        }

                        //寄存单则需要按照出库单来
                        tr.ReceiverMobile = orderSku.ReceiverPhone;
                        tr.Receiver = orderSku.Receiver;
                        tr.ReceiverAddr = orderSku.ReceiveAddress;

                        tr.ShipTime = orderSku.ShipTime.HasValue ? orderSku.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        tr.CompleteTime = orderSku.ReceiptTime.HasValue ? orderSku.ReceiptTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";

                        tr.LastTime = orderSku.UpdateTime.ToString("yyyy-MM-dd HH:mm:ss");

                        var wineCellar = order.WineCellars.FirstOrDefault(x => x.ID == orderSku.CellarID);
                        if (wineCellar != null)
                        {
                            tr.TotalDay = wineCellar.StartTime.HasValue ? WineCellarBusiness.GetInstance.DateDiff(wineCellar.StartTime.Value, DateTime.Now) : 1;
                            int overDay = wineCellar.ExpireTime.HasValue ? WineCellarBusiness.GetInstance.DateDiff(wineCellar.ExpireTime.Value, DateTime.Now) : 1;
                            tr.OverDay = overDay < 0 ? 0 : overDay;

                            tr.ChangeStatus = wineCellar.CellarStatus == CellarStatus.Transfer ? "转库中" : "";
                            tr.RenewStatus = orderSku.RenewStatus;

                            tr.CellarStatus = wineCellar.CellarStatus.GetDescription();
                            tr.DepositName = wineCellar.DepositName;
                            tr.Depositor = wineCellar.UserName;
                            tr.DepositorMobile = wineCellar.Mobile;
                            tr.StartTime = wineCellar.StartTime.HasValue ? wineCellar.StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                            tr.EndTime = wineCellar.ExpireTime.HasValue ? wineCellar.ExpireTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        }


                        excelUtils.SetRowForAuto(rowIndex, tr);
                        rowIndex++;
                    }
                }
                if (mergeStart != rowIndex)
                {
                    for (int d = 28; d < 43; d++)
                    {
                        excelUtils.Merge(mergeStart, rowIndex - 1, d, d);
                    }
                    for (int t = 57; t <= 61; t++)
                    {
                        excelUtils.Merge(mergeStart, rowIndex - 1, t, t);
                    }
                }
            }
            excelUtils.WriteToFile(tempFilePath, fileName);

        }

        private void SetInvoice(List<OrderInvoiceDomain> invoices, COrderListModel order, CustomOrderExcelModel tr)
        {
            var invoice = invoices.FirstOrDefault(x => x.OrderID == order.OrderID) ?? new OrderInvoiceDomain();
            tr.AgentInvoiceStatus = invoice.AgentStatus == 0 ? "无需开票" : invoice.AgentStatus == 1 ? "待开票" : invoice.AgentStatus == 2 ? "已开票" : "";
            tr.PlatformInvoiceStatus = invoice.PlatformStatus == 0 ? "无需开票" : invoice.PlatformStatus == 1 ? "待开票" : invoice.PlatformStatus == 10 ? "已开票" : invoice.PlatformStatus == 20 ? "开票失败" : "";
            tr.InvoiceType = invoice.InvoiceType == 0 ? "" : invoice.InvoiceType == InvoiceIssuedType.VATInvoice ? "增值税发票" : "电子普通发票";
        }

        /// <summary>
        /// 获取定制定制定制信息
        /// </summary>
        /// <param name="tr"></param>
        /// <param name="customize"></param>
        private void GetCustomizeData(CustomOrderExcelModel tr, CustomizeDto customize)
        {
            tr.WineBody = customize.WineBody;
            tr.Label = customize.WineLabel;
            tr.LabelBack = customize.WineBackLabel;
            tr.Relish = customize.Relish;
            tr.Title = customize.WishTitle;
            tr.Content = customize.WishContent;
            tr.TitleTypeface = customize.WishTitleFont;
            tr.ContentTypeface = customize.WishContentFont;
            tr.FontSize = customize.ContentSize;
        }

        /// <summary>
        /// 基本信息
        /// </summary>
        /// <param name="tr"></param>
        /// <param name="order"></param>
        private void GetBaseData(CustomOrderExcelModel tr, COrderListModel order, List<OrderInvoiceDomain> invoices)
        {
            tr.OrderNo = order.OrderNo;
            tr.BCOrderNo = order.BCOrderNo;
            tr.OrderTime = order.OrderTime.ToString("yyyy-MM-dd HH:mm:ss");
            tr.PayTime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            tr.OrderType = order.DeliverType == CDeliverTypeEnum.Deposit ? "储存单" : "邮寄单";
            tr.GiftStatusDesc = order.GiftStatusDesc;
            tr.SelfBuyDesc = order.OrderType == CustomOrderType.SelfBuy ? "是" : order.OrderType == CustomOrderType.StaffBuy ? "是（员工代下单）"
                : order.OrderType == CustomOrderType.SellorBuy ? "是（平台代下单）" : "否";

            tr.CouponPromotion = order.CouponPromotion.ToString();
            tr.MemberPromotion = order.MemberPromotion.ToString();
            tr.BonusAmount = order.BonusAmount.ToString();
            tr.Bonus = order.Bonus.ToString();
            tr.CardNo = order.CardNo;
            tr.CardTitle = order.CardTitle;
            tr.Mobile = order.Mobile;
            tr.UID = order.UID.ToString();
            tr.UserName = order.UserName;
            tr.TotalPromotion = (order.CouponPromotion + order.BonusAmount + order.MemberPromotion).ToString();
            tr.ProductName = order.ProductNames;
            tr.IsDeposit = order.DeliverType == CDeliverTypeEnum.Deposit ? "是" : "否";

            tr.OrderTotal = (Convert.ToDecimal(order.SubTotalPrice) + Convert.ToDecimal(tr.TotalPromotion)).ToString();
            tr.OrderTotalAct = order.SubTotalPrice.ToString();
            tr.PayType = order.PayType.GetDescription();
            tr.ServiceFee = (order.ServiceFee + order.SFeePromotion).ToString();
            tr.SFeePromotion = order.SFeePromotion.ToString();
            tr.SFeeAct = order.ServiceFee.ToString();
            tr.ReceiverMobile = order.ReceiverPhone;
            tr.Receiver = order.Receiver;
            tr.ReceiverAddr = order.ReceiveAddress;
            tr.CompleteTime = order.CompleteTime.HasValue ? order.CompleteTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            tr.ShipTime = order.ShipTime.HasValue ? order.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            tr.LastTime = order.LastTime.ToString("yyyy-MM-dd HH:mm:ss");
            tr.CustomStartTime = order.StartTime.HasValue ? order.StartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            tr.CustomEndTime = order.EndTime.HasValue ? order.EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            tr.ReceiverMobile = order.ReceiverPhone;
            tr.Receiver = order.Receiver;
            tr.ReceiverAddr = order.ReceiveAddress;
            tr.BackOrderAmount = order.BackOrderAmount.ToString();
            tr.BackTotalPromotion = order.BackTotalPromotion.ToString();
            tr.BackBonus = Math.Abs(order.BackBonus).ToString();
            tr.RenewStatus = "";
            tr.AgentCouponRebate = order.AgentCouponRebate;
            tr.TransactionIds = order.TransactionIds;
            tr.UType = order.UserInfo.UType == 0 ? DrpUserType.General.GetDescription() : order.UserInfo.UType.GetDescription();
            tr.PUType = order.UserInfo.PUType == 0 ? "" : order.UserInfo.PUType.GetDescription();
            if (order.UserInfo.PUType == DrpUserType.Distributor && order.UserInfo.Level == 2)
            {
                tr.PUType = "下级分享官";
            }
            tr.PName = order.UserInfo.PName;
            tr.PMobile = order.UserInfo.PMobile;
            tr.PlatformUserName = order.UserInfo.PlatformUserName;
            tr.PlatformUserMobile = order.UserInfo.PlatformUserMobile;
            tr.PDName = order.UserInfo.ParentDistributorName;
            tr.PDMobile = order.UserInfo.ParentDistributorMobile;
            tr.PIsStaffDistr = (order.UserInfo.PDistrType == DrpUserType.Distributor || order.UserInfo.PDistrType == DrpUserType.Staff) ? "是" : "否";
            tr.Channel = order.Channel;
            tr.OrderAmount = order.OrderDetails.Sum(x => Convert.ToDecimal(x.OrlSalePrice) * x.Quantity).ToString();
            SetInvoice(invoices, order, tr);
        }


        /// <summary>
        /// 更新定制单订单明细skucode
        /// </summary>
        /// <param name="orderDetailID"></param>
        /// <param name="skuCode"></param>
        public void UpdateOrderDetailSkuCode(long orderDetailID, string skuCode)
        {
            customOrderDetailRep.UpdateOne(x => x.ID == orderDetailID, x => x.Set(t => t.ProductSpecCode, skuCode));
        }


        #region 刷数接口

        public void UpdateCOrderDetailActID()
        {

            var orderList = customOrderRep.GetList(x => x.Status == Status.Normal);
            foreach (var item in orderList)
            {
                customOrderDetailRep.UpdateMany(x => x.COrderID == item.ID, x => x.Set(t => t.ActID, item.ActID));
            }
        }

        public void UpdateCOrderStateTime(Dictionary<long, DateTime> dict)
        {
            foreach (var item in dict)
            {
                customOrderRep.UpdateOne(x => x.OrderID == item.Key, x => x.Set(t => t.StartTime, item.Value));
            }
        }
        public void UpdateCOrderEndTime(Dictionary<long, DateTime> dict)
        {
            foreach (var item in dict)
            {
                customOrderRep.UpdateOne(x => x.OrderID == item.Key, x => x.Set(t => t.EndTime, item.Value));
            }
        }


        public void UpdateOrderCustomizeDetail(Dictionary<long, Tuple<string, string>> dict)
        {

            foreach (var item in dict)
            {
                orderCustomizeDetailRep.UpdateOne(x => x.ID == item.Key, x => x.Set(t => t.Property1, item.Value.Item1).Set(t => t.Property2, item.Value.Item2));
            }
        }


        public void UpdateOrderPromotionDetail(List<long> orderIds)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                foreach (var orderId in orderIds)
                {
                    var orderDetails = work.OrderDetailRep.GetList(x => x.OrderID == orderId && x.OrderMode == OrderMode.Order).ToList();
                    var orderPromotion = orderPromotionDetailRep.Get(x => x.OrderID == orderId);
                    var prmotionItem = orderPromotion.PromotionItems.FirstOrDefault(x => x.Type == PromotionType.ProductBonus);
                    foreach (var orderDetail in orderDetails)
                    {
                        if (orderDetail.ID == orderPromotion.OrderDetailId)
                        {
                            orderPromotion.PromotionItems = new List<PromotionItem> { prmotionItem };
                            orderPromotionDetailRep.UpdateOne(x => x.ID == orderPromotion.ID, x => x.Set(t => t.PromotionItems, orderPromotion.PromotionItems));
                            continue;
                        }
                        var _orderPromotion = ModelConverter.ConvertObject<OrderPromotionDetail, OrderPromotionDetail>(orderPromotion);
                        _orderPromotion.OrderDetailId = orderDetail.ID;
                        _orderPromotion.PromotionItems = new List<PromotionItem> { prmotionItem };
                        _orderPromotion.PropertyValueIds = orderDetail.PropertyValueIds;
                        _orderPromotion.ID = 0;
                        orderPromotionDetailRep.Insert(_orderPromotion);
                    }
                }
            }

        }

        public void DeleDeliveryTask(long orderId)
        {
            deliveryTaskRep.DeleteMany(x => x.OrderID == orderId);
        }

        public void InsertDeliveryTask(long orderID, string orderNO)
        {
            DeliveryTask task = new DeliveryTask();
            task.MallID = 12317;
            task.ShopID = 1327261;
            task.OrderType = 1;
            task.OrderID = orderID;
            task.OrderNo = orderNO;
            task.Address = "湖南省吉首市峒河街道振武营村酒鬼酒股份有限公司";
            task.Moblie = "18707436867";
            task.Contact = "杨宁欣";
            task.CreateTime = DateTime.Now;
            task.Creator = "132726104";
            task.CreatorID = 259188;
            task.UpdateTime = DateTime.Now;
            task.ExecuteStatus = 1;
            deliveryTaskRep.Insert(task);
        }

        public void UpdateOrderExpressNumber(long orderID, string expressNumber, long oldAExpressNum)
        {

            var cOrder = customOrderRep.Get(x => x.OrderID == orderID);
            var service = new ExpressService();
            using (UnitOfWork work = new UnitOfWork())
            {
                work.OrderRep.UpdateExpressNumber(orderID, expressNumber);
            }
            customOrderRep.UpdateOne(x => x.OrderID == orderID, x => x.Set(t => t.ExpressNumber, expressNumber));

            service.DeleteOldExpress(cOrder.OrderID, oldAExpressNum);
            Express express = new Express();
            var expressCompany = expressCompanyRep.Get(x => x.CompanyCode == "shunfeng");
            express = CustomMgBusiness.GetInstance.AddExpress(cOrder.MallID, cOrder.OrderID, cOrder.OrderNo, cOrder.ShopID, expressCompany, cOrder.Address(), expressNumber, 0, "手动刷数据", SourceType.Shopping);
            express.Updator = "手动刷数据";
            express.UpdatorID = 0;
            ShoppingMall.General.Helper.SubscribeKuaidi100(express);
            service.Success(express);
        }

        /// <summary>
        /// 删除指定的发货记录
        /// </summary>
        /// <param name="expressId"></param>
        public void DeleteExpress(long expressId)
        {
            var service = new ExpressService();
            service.DeleteOldExpress(expressId);
        }

        /// <summary>
        /// 更新邮寄单 寄语 主标题
        /// </summary>
        /// <param name="id"></param>
        /// <param name="title"></param>
        public void UpdateWish(long id, string title)
        {
            orderCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property1, title));
        }

        /// <summary>
        /// 更新邮寄单 寄语 主标题以及图片（创世版）
        /// </summary>
        /// <param name="id"></param>
        /// <param name="title"></param>
        public void UpdateWish(long id, string title, string photo)
        {
            orderCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property1, title).Set(t => t.Photo1, photo));
        }

        /// <summary>
        /// 更新出库单定制信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="content"></param>
        public void UpdateWishForCellar(long id, string title, string content)
        {
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property2, content).Set(t => t.Property1, title));
        }


        /// <summary>
        /// 更新出库单定制信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="content"></param>
        public void UpdateWishForCellar(long id, string title)
        {
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property1, title));
        }

        public void UpdateWishContent(long id, string title)
        {
            orderCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Property2, title));
        }

        public void UpdateWishFont(int id, string typeface)
        {
            var info = orderCustomizeDetailRep.Get(x => x.ID == id);
            var fontAttr = info.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            fontAttr.Typeface = typeface;
            orderCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.FontAttr, info.FontAttr));
        }

        public void UpdateWishFontSize(int id, string fontSize)
        {
            var info = orderCustomizeDetailRep.Get(x => x.ID == id);
            var fontAttr = info.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            fontAttr.Size = fontSize;
            orderCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.FontAttr, info.FontAttr));
        }

        public void UpdateWishFontSizeForCellar(int id, string fontSize)
        {
            var info = cellarCustomizeDetailRep.Get(x => x.ID == id);
            var fontAttr = info.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            fontAttr.Size = fontSize;
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.FontAttr, info.FontAttr));
        }

        /// <summary>
        /// 更新寄语主标题 合成图片
        /// </summary>
        /// <param name="id"></param>
        /// <param name="url"></param>
        public void UpdateCustomPhoto(long id, string url)
        {
            customPhotoRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.Url, url));
        }
        #endregion




        #region 获取用户订单列表
        /// <summary>
        /// 获取用户订单信息
        /// </summary>
        /// <param name="uID"></param>
        /// <param name="v"></param>
        /// <returns></returns>
        public Result<GetUserOrderModel> GetUserOrders(GetUserOrdersRequest request, int count = 10)
        {
            var res = new Result<GetUserOrderModel>();
            if (request.MallID < 1000 || string.IsNullOrWhiteSpace(request.UserCode))
            {
                res.Code = CodeEnum.Error;
                res.Message = "参数错误";
                return res;
            }
            var list = new List<GetUserOrdersModel>();
            var mid = request.MallID;
            long uid = UserBusiness.GetInstance.GetUserNo(request.UserCode);
            if (uid == 0)
            {
                res.Code = CodeEnum.Error;
                res.Message = "参数错误";
                return res;
            }
            //获取Order集合
            List<CustomOrder> uppayOrderList = customOrderRep.GetListByUser(mid, uid, request.Mobile, ListOrderStatus.UnPay, request.PageID, count);
            var orderIds = uppayOrderList.Select(x => x.ID).ToList();
            count -= uppayOrderList.GroupBy(x => x.OrderTradeID).Count();
            List<CustomOrder> orderList = customOrderRep.GetListByUser(mid, uid, request.Mobile, ListOrderStatus.All, request.PageID, count);
            orderIds.AddRange(orderList.Select(x => x.ID).ToList());

            if (orderIds.Count == 0) { return new Result<GetUserOrderModel>(); }

            //获取符合条件的订单总数量
            long totalCount = GetUserOrderTotalCount(mid, uid, request.Mobile, ListOrderStatus.UnPay);

            List<CustomOrderDetail> orderDetailList = GetOrderDetailList(orderIds);

            //获取对应定制单明细集合
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderIds(orderIds);

            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(orderDetailList.Select(x => x.ProductID), ShoppingMall.Enum.PhotoType.ProductPhoto);

            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mid, customizeDetailList);
            var _orderIds = orderList.Select(x => x.OrderID).ToList();
            var orderPromotions = orderPromotionDetailRep.GetList(x => _orderIds.Contains(x.OrderID));
            //获取未支付的订单对应的所有订单交易信息集合
            var orderTradeIds = uppayOrderList.Where(x => x.COrderStatus == COrderStatus.UnPay).Select(x => x.OrderTradeID).Distinct().ToList();
            orderList.InsertRange(0, uppayOrderList);

            //结果集拼接
            res.Data = new GetUserOrderModel()
            {
                TotalCount = totalCount,
                PageID = orderIds.Min()
            };
            res.Data.OrderModelList = HandleGetListData(orderList, orderTradeIds, orderDetailList, customizeDetailList, photoList, prePhotos, orderPromotions);
            return res;
        }

        /// <summary>
        /// 获取列表总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="mobile"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        private long GetUserOrderTotalCount(long mallID, long userID, string mobile, ListOrderStatus status)
        {
            long unPayCount = customOrderRep.GetListByUserTotalCount(mallID, userID, mobile, ListOrderStatus.UnPay);
            long allCount = customOrderRep.GetListByUserTotalCount(mallID, userID, mobile, ListOrderStatus.All);

            return unPayCount + allCount;
        }

        /// <summary>
        /// 支持修改物流地址的定制单状态集合
        /// </summary>
        private readonly List<COrderStatus> canUpdateAddressOsList = new List<COrderStatus>() { COrderStatus.UnPay, COrderStatus.UnCustom, COrderStatus.PickUp, COrderStatus.Customing, COrderStatus.UnSend };
        /// <summary>
        /// 支持修改定制信息的定制状态集合
        /// </summary>
        private readonly List<OrderPostStatusEnum> canUpdateCustomList = new List<OrderPostStatusEnum>() { OrderPostStatusEnum.MakeTag };
        /// <summary>
        /// 不支持修改定制信息的定制单状态集合
        /// </summary>
        private readonly List<COrderStatus> canUpdateCsList = new List<COrderStatus>() { COrderStatus.UnCustom };
        private List<GetUserOrdersModel> HandleGetListData(List<CustomOrder> orderList, List<long> orderTradeIds, List<CustomOrderDetail> orderDetailList, List<OrderCustomizeDetail> customizeDetailList, List<Photo> photoList, Dictionary<string, Tuple<string, string>> prePhotos, List<OrderPromotionDetail> orderPromotions)
        {
            List<OrderDeposit> depositList = orderDepositRep.GetListByCOrderIds(orderList.Select(x => x.ID));

            List<GetUserOrdersModel> modelList = new List<GetUserOrdersModel>();

            foreach (CustomOrder order in orderList)
            {
                OrderDeposit deposit = depositList.FirstOrDefault(x => x.COrderID == order.ID);

                GetUserOrdersModel model = new GetUserOrdersModel();
                bool isExist = false;
                if (orderTradeIds.Contains(order.OrderTradeID) && modelList.Exists(x => x.OrderTradeID == order.OrderTradeID))
                {
                    isExist = true;
                }
                else
                {
                    model.OrderStatus = GetOrderStatusName(order);
                    model.OrderTime = order.CreateTime;
                    model.OrderNo = order.OrderNo;
                    model.COrderID = order.ID;

                    HandleDeliver(model, order, deposit);

                    #region 订单可修改标识
                    //是否可修改物流收货地址
                    model.CanUpdateReceiveAddress = CanUpdateAddress(order); ;
                    //是否可修改定制信息
                    //model.CanUpdateCustomInfo = CanUpdateCustomizeInfo(order);

                    //客服不可修改定制信息
                    model.CanUpdateCustomInfo = false;
                    #endregion
                }
                model.TotalPrice = Convert.ToDecimal(order.TotalPrice);
                model.Promotion = orderPromotions.Where(x => x.OrderID == order.OrderID && x.PromotionItems != null).SelectMany(x => x.PromotionItems).Sum(x => x.SubPromotionPrice);
                //订单对应的所有定制单
                List<OrderCustomizeDetail> customizeOrderListForOrder = customizeDetailList.Where(x => x.COrderID == order.ID).ToList();
                //订单明细拼接
                List<CustomOrderDetail> orderDetailListForOrder = orderDetailList.Where(x => x.COrderID == order.ID).ToList();
                GetOrderDetailModelList(model, orderDetailListForOrder, customizeOrderListForOrder, photoList, prePhotos);

                if (!isExist)
                {
                    GetLogistics(model, order);
                    modelList.Add(model);
                }
                else
                {
                    GetUserOrdersModel modelOld = modelList.FirstOrDefault(x => x.OrderTradeID == order.OrderTradeID);
                    modelOld.TotalPrice = (Convert.ToDecimal(modelOld.TotalPrice) + Convert.ToDecimal(order.TotalPrice));
                    modelOld.Promotion = (Convert.ToDecimal(modelOld.Promotion) + Convert.ToDecimal(model.Promotion));
                    modelOld.OrderItem.AddRange(model.OrderItem);
                }
            }

            return modelList;
        }

        /// <summary>
        /// 处理订单寄存方式描述
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        /// <param name="deposit"></param>
        private void HandleDeliver(GetUserOrdersModel model, CustomOrder order, OrderDeposit deposit)
        {
            model.DeliverType = order.DeliverType;
            model.DeliverDesc = order.DeliverType.GetDesc();
            if (order.DeliverType != CDeliverTypeEnum.Deposit)
            {
                return;
            }

            if (deposit != null)
            {
                model.DeliverDesc = $"{model.DeliverDesc}（{deposit.Name}）";
            }
        }

        /// <summary>
        /// 订单状态
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        public string GetOrderStatusName(CustomOrder order)
        {
            string statusDesc = order.COrderStatus.GetDesc();
            if (order.PayType == Mc.Mall.Enum.PayType.OfflineRemit && order.COrderStatus == COrderStatus.UnPay && order.RemitStatus == RemitStatusEnum.UnAudit)
            {
                statusDesc = "支付待审核";
            }
            return statusDesc;
        }

        /// <summary>
        /// 获取物流信息
        /// </summary>
        /// <param name="model"></param>
        /// <param name="order"></param>
        private void GetLogistics(GetUserOrdersModel model, CustomOrder order)
        {
            if (order.DeliverType != CDeliverTypeEnum.Logistics) { return; }

            model.Logistics = model.Logistics ?? new LogisticsInfo();
            model.Logistics.ShowLogistics = true;
            model.Logistics.ExpressComCode = order.ExpressComCode;
            model.Logistics.ExpressComName = order.ExpressComName;
            model.Logistics.ExpressNumber = order.ExpressNumber;
            model.Logistics.Receiver = order.Receiver;
            model.Logistics.ReceiverPhone = order.ReceiverPhone;
            model.Logistics.SendAddress = $"{order.Province}{order.City}{order.District}{order.Town}{order.ReceiveAddress}";
            model.Logistics.ExpressStatus = string.IsNullOrWhiteSpace(order.ExpressNumber) ? "待发货" : "已发货";
            model.Logistics.ProvinceID = order.ProvinceID;
            model.Logistics.Province = order.Province;
            model.Logistics.CityID = order.CityID;
            model.Logistics.City = order.City;
            model.Logistics.DistrictID = order.DistrictID;
            model.Logistics.District = order.District;
            model.Logistics.TownID = order.TownID;
            model.Logistics.Town = order.Town;
            model.Logistics.ReceiveAddress = order.ReceiveAddress;
            if (order.COrderStatus == COrderStatus.Accomplished)
            {
                model.Logistics.ExpressStatus = "已收货";
            }
        }

        private void GetOrderDetailModelList(GetUserOrdersModel model, List<CustomOrderDetail> orderDetailList, List<OrderCustomizeDetail> customizeDetailList, List<Photo> photoList, Dictionary<string, Tuple<string, string>> prePhotos)
        {
            if (orderDetailList.Count == 0) { return; }

            model.ActID = orderDetailList.First().ActID;
            model.OrderItem = model.OrderItem ?? new List<UserOrderItem>();
            foreach (var item in orderDetailList)
            {
                UserOrderItem orderDetailModel = new UserOrderItem();
                orderDetailModel.COrderDetailID = item.ID;
                //商品默认图片
                orderDetailModel.Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url;
                orderDetailModel.ProductName = item.ProductName;
                orderDetailModel.Quantity = item.Quantity;
                orderDetailModel.SalePrice = Convert.ToDecimal(item.OrlSalePrice);
                orderDetailModel.TotalPrice = item.Quantity * Convert.ToDecimal(item.OrlSalePrice);
                //定制单明细
                List<OrderCustomizeDetail> customizeOrderListForOrderDetail = customizeDetailList.Where(x => x.COrderDetailID == item.ID).ToList();
                var key = $"{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    string bottleType = customizeOrderListForOrderDetail.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                    orderDetailModel.Photo = GetPrePhoto(prePhotos[key], bottleType);
                }

                model.OrderItem.Add(orderDetailModel);
            }
        }

        private List<CustomOrderDetail> GetOrderDetailList(List<long> orderIds)
        {
            return customOrderDetailRep.GetListByOrderIds(orderIds);
        }

        /// <summary>
        /// 是否可修改物流地址
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        private bool CanUpdateAddress(CustomOrder cOrder)
        {
            //不是邮寄单、且不在指定状态的，肯定不能修改
            if (cOrder.DeliverType != CDeliverTypeEnum.Logistics || !canUpdateAddressOsList.Contains(cOrder.COrderStatus))
            {
                return false;
            }

            //DeliveryTask表中有数据，且OrderType是邮寄单，则不能修改
            DeliveryTask task = deliveryTaskRep.GetByOrderAndMail(cOrder.ID);
            if (task != null)
            {
                return false;
            }

            return true;
        }

        /// <summary>
        /// 是否可修改定制信息
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        private bool CanUpdateCustomizeInfo(CustomOrder cOrder)
        {
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                return false;
            }
            if (cOrder.DeliverType != CDeliverTypeEnum.Logistics || !canUpdateCustomList.Contains(cOrder.OrderPostStatus)
                || !canUpdateCsList.Contains(cOrder.COrderStatus))
            {
                return false;
            }

            return true;
        }
        #endregion


        #region 修改订单物流信息
        /// <summary>
        /// 修改订单物流信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result UpdateReceiveAddress(UpdateReceiveAddressRequest request, CMSUserSModel currentCMSUser)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0)
            {
                return new Result() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }
            if (string.IsNullOrWhiteSpace(request.Receiver) || string.IsNullOrWhiteSpace(request.ReceiverPhone)
                || request.ProvinceID <= 0 || string.IsNullOrWhiteSpace(request.Province) || request.CityID <= 0 || string.IsNullOrWhiteSpace(request.City)
                || request.DistrictID <= 0 || string.IsNullOrWhiteSpace(request.District) || string.IsNullOrWhiteSpace(request.ReceiveAddress))
            {
                return new Result() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            //获取对应定制单信息，做数据验证
            CustomOrder cOrder = customOrderRep.GetByID(request.COrderID, request.MallID);
            if (cOrder == null)
            {
                return new Result() { Code = CodeEnum.ParamError, Message = "未找到对应定制单信息" };
            }
            //是否可修改物流收货地址
            if (!CanUpdateAddress(cOrder))
            {
                if (cOrder.COrderStatus == COrderStatus.UserClose || cOrder.COrderStatus == COrderStatus.SystemClose)
                {
                    return new Result() { Code = CodeEnum.CanNotUpdateAddress_OrderClose, Message = "订单已取消，不支持修改" };
                }
                else
                {
                    return new Result() { Code = CodeEnum.CanNotUpdateAddress_OrderClose, Message = "订单已创建快递，不支持修改" };
                }
            }

            //修改对应Order表上的物流信息
            OrderBusiness.GetInstance.UpdateAddress(cOrder.OrderID, request.Receiver, request.ReceiverPhone, request.ProvinceID, request.Province, request.CityID, request.City
                , request.DistrictID, request.District, request.TownID, request.Town, request.ReceiveAddress, currentCMSUser.ID, currentCMSUser.Name);

            //更新CustomOrder上的收货地址相关信息
            customOrderRep.UpdateAddress(request.COrderID, request.MallID, request.Receiver, request.ReceiverPhone, request.ProvinceID, request.Province, request.CityID, request.City
                , request.DistrictID, request.District, request.TownID, request.Town, request.ReceiveAddress, currentCMSUser.ID, currentCMSUser.Name);

            return new Result();
        }
        #endregion



        #region 定制信息修改

        #region 获取指定订单的定制明细
        /// <summary>
        /// 获取指定订单的定制明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<GetCustomizeInfoModel> GetCustomizeInfo(GetCustomizeInfoRequest request)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0 || request.COrderDetailID <= 0)
            {
                return new Result<GetCustomizeInfoModel>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            CustomOrder cOrder = customOrderRep.GetByID(request.COrderID, request.MallID);
            CustomOrderDetail cOrderDetail = customOrderDetailRep.GetDetailById(request.MallID, request.COrderID, request.COrderDetailID);
            if (cOrder == null || cOrderDetail == null)
            {
                return new Result<GetCustomizeInfoModel>() { Code = CodeEnum.ParamError, Message = "未找到对应定制单信息" };
            }

            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderDetail(request.MallID, request.COrderID, request.COrderDetailID);

            #region 拼接结果集
            GetCustomizeInfoModel model = new GetCustomizeInfoModel();
            OrderCustomizeDetail wineBodyCustomizeDetail = customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody);
            model.Year = wineBodyCustomizeDetail.Property2;
            model.WineLabel = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
            model.WineLabelBack = GetWineLabel(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
            model.Wishes = GetWishs(customizeDetailList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes));
            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                Get3DImg(model);
            }
            else
            {
                Get3DImg(model, request.COrderDetailID);
            }
            #endregion

            return new Result<GetCustomizeInfoModel>() { Data = model };
        }

        /// <summary>
        /// 获取酒标和寄语相关图片
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private WineLabelAndBackModel GetWineLabel(OrderCustomizeDetail item)
        {
            WineLabelAndBackModel _item = new WineLabelAndBackModel();
            _item.ID = item.CustomConfigID;
            _item.Code = item.Property1;
            _item.Name = item.Property2;
            _item.Photo = item.Photo1;
            return _item;
        }

        /// <summary>
        /// 获取寄语相关信息
        /// </summary>
        /// <param name="wishesConfig"></param>
        /// <returns></returns>
        private WishesModel GetWishs(OrderCustomizeDetail wishesConfig)
        {
            return new WishesModel()
            {
                ID = wishesConfig.CustomConfigID,
                Title = wishesConfig.Property1,
                Content = wishesConfig.Property2,
                ContentSize = wishesConfig.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes).Size,
                TitleTypeface = wishesConfig.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle).Typeface,
                ContentTypeface = wishesConfig.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes).Typeface,
                FrontEffectPhoto = wishesConfig.Photo1,
                BackEffectPhoto = wishesConfig.Photo2
            };
        }

        /// <summary>
        /// 创世版预览图
        /// </summary>
        /// <param name="data"></param>
        private void Get3DImg(GetCustomizeInfoModel data)
        {
            data.TitleImg = data.Wishes?.FrontEffectPhoto ?? "";
            data.ContentImg = data.Wishes?.BackEffectPhoto ?? "";
        }

        /// <summary>
        /// 获取3d效果图
        /// </summary>
        /// <param name="data"></param>
        /// <param name="cOrderDetailID"></param>
        private void Get3DImg(GetCustomizeInfoModel data, long cOrderDetailID)
        {
            var photos = customPhotoRep.GetListByOrderDetailAndWish(cOrderDetailID);
            data.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
            data.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";
        }
        #endregion

        #region 修改定制信息
        /// <summary>
        /// 修改定制信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        [Obsolete]
        public Result UpdateCustomizeInfo(UpdateCustomizeInfoRequest request, CMSUserSModel currentCMSUser)
        {
            //入参校验
            Result<CustomOrder> checkResult = CheckUpdateCustomizeRequest(request);
            if (checkResult.Code != CodeEnum.Success)
            {
                return checkResult;
            }
            CustomOrder cOrder = checkResult.Data;
            CustomOrderDetail cOrderDetail = customOrderDetailRep.GetDetailById(request.MallID, request.COrderID, request.COrderDetailID);
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderDetail(request.MallID, request.COrderID, request.COrderDetailID);
            List<long> configIds = new List<long>() { request.WineLabelID, request.WineLabelBackID };
            List<CustomConfig> configList = customConfigRep.GetListByIds(request.MallID, configIds);
            if (cOrderDetail == null || customizeDetailList.Count == 0 || configIds.Count != configList.Count
                || configList.Count(x => x.Type != CustomConfigType.WineLabel && x.Type != CustomConfigType.WineLabelBack) > 0)
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "未找到对应定制信息" };
            }

            //保存定制配置
            SaveCustomizeInfoUpdate(request, cOrder, customizeDetailList, configList, currentCMSUser);

            //重新处理预生成酒标PDF任务
            PrintWinTagTaskRep.AgainReserveLable(request.COrderID, request.MallID);

            return new Result();
        }

        /// <summary>
        /// 保存定制信息修改
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="configList"></param>
        /// <param name="currentCMSUser"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void SaveCustomizeInfoUpdate(UpdateCustomizeInfoRequest request, CustomOrder cOrder, List<OrderCustomizeDetail> customizeDetailList
            , List<CustomConfig> configList, CMSUserSModel currentCMSUser)
        {
            //修改酒标（Logo、背景）
            SaveWineImg(request, customizeDetailList, configList, currentCMSUser);
            //修改文字（私定人姓名、寄语）
            SaveWishText(request, cOrder, customizeDetailList, currentCMSUser);
        }

        /// <summary>
        /// 保存寄语信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="currentCMSUser"></param>
        private void SaveWishText(UpdateCustomizeInfoRequest request, CustomOrder cOrder, List<OrderCustomizeDetail> customizeDetailList
            , CMSUserSModel currentCMSUser)
        {
            //修改私定人姓名 和 寄语
            OrderCustomizeDetail wishesCustomize = customizeDetailList.First(x => x.Type == CustomConfigType.Wishes);
            wishesCustomize.Property1 = request.WishTitle;
            wishesCustomize.Property2 = request.WishContent;

            if (cOrder.ActType == ActTypeEnum.Creation)
            {
                wishesCustomize.Photo1 = request.TitleImg;
                wishesCustomize.Photo2 = request.ContentImg;
            }
            else
            {
                List<CustomPhoto> photos = customPhotoRep.GetListByOrderDetailAndWish(wishesCustomize.COrderDetailID);
                CustomPhoto titlePhoto = photos.First(x => x.Type == CustomPhotoType.Order_WishTitle);
                customPhotoRep.UpdateByID(titlePhoto.ID, request.TitleImg);

                CustomPhoto contentPhoto = photos.First(x => x.Type == CustomPhotoType.Order_WishContent);
                customPhotoRep.UpdateByID(contentPhoto.ID, request.ContentImg);
            }

            //同步修改数据库
            orderCustomizeDetailRep.UpdatePropertyInfo(wishesCustomize, currentCMSUser.ID, currentCMSUser.Name);
        }

        /// <summary>
        /// 保存酒标信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="customizeDetailList"></param>
        /// <param name="configList"></param>
        /// <param name="currentCMSUser"></param>
        private void SaveWineImg(UpdateCustomizeInfoRequest request, List<OrderCustomizeDetail> customizeDetailList
            , List<CustomConfig> configList, CMSUserSModel currentCMSUser)
        {
            //修改logo
            CustomConfig logoConfig = configList.First(x => x.ID == request.WineLabelID);
            OrderCustomizeDetail logoCustomize = customizeDetailList.First(x => x.Type == CustomConfigType.WineLabel);
            //处理定制信息变更
            HandleProperty(logoCustomize, logoConfig, currentCMSUser);

            //修改背景
            CustomConfig bgConfig = configList.First(x => x.ID == request.WineLabelBackID);
            OrderCustomizeDetail bgCustomize = customizeDetailList.First(x => x.Type == CustomConfigType.WineLabelBack);
            //处理定制信息变更
            HandleProperty(bgCustomize, bgConfig, currentCMSUser);
        }

        /// <summary>
        /// 处理定制信息变更
        /// </summary>
        /// <param name="customizeDetail"></param>
        /// <param name="config"></param>
        /// <param name="currentCMSUser"></param>
        private void HandleProperty(OrderCustomizeDetail customizeDetail, CustomConfig config, CMSUserSModel currentCMSUser)
        {
            customizeDetail.Property1 = config.Property1;
            customizeDetail.Property2 = config.Property2;
            customizeDetail.Property3 = config.Property3;
            customizeDetail.Photo1 = config.Photo1;
            customizeDetail.Photo2 = config.Photo2;
            customizeDetail.CustomConfigID = config.ID;

            //同步修改数据库
            orderCustomizeDetailRep.UpdatePropertyInfo(customizeDetail, currentCMSUser.ID, currentCMSUser.Name);
        }

        /// <summary>
        /// 修改定制信息 入参校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private Result<CustomOrder> CheckUpdateCustomizeRequest(UpdateCustomizeInfoRequest request)
        {
            if (request == null || request.MallID <= 0 || request.COrderID <= 0 || request.COrderDetailID <= 0)
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            CustomOrder cOrder = customOrderRep.GetByID(request.COrderID, request.MallID);
            if (cOrder == null)
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "未找到对应定制单信息" };
            }

            if (!CanUpdateCustomizeInfo(cOrder))
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "该定制单当前不可修改定制信息" };
            }

            if (cOrder.ActType == ActTypeEnum.Normal && (request.WineLabelID <= 0 || request.WineLabelBackID <= 0))
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }
            if (string.IsNullOrWhiteSpace(request.WishContent) || string.IsNullOrWhiteSpace(request.WishTitle))
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }
            //if (cOrder.ActType == ActTypeEnum.Normal && (string.IsNullOrWhiteSpace(request.WTFont) || string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WCFontSize)))
            //{
            //    return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            //}

            if (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg))
            {
                return new Result<CustomOrder>() { Code = CodeEnum.ParamError, Message = "参数错误" };
            }

            return new Result<CustomOrder>() { Data = cOrder };
        }
        #endregion

        #endregion

        #region 导出对账单

        public async Task<Result> AccountStatementExport(GetCOrderListRequest request, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;

            //创建一条导出任务
            var downloadType = DownLoadType.AccountStatement;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, 0, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/customorder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            long totalCount = GetListForStatement(request).Count;
            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Empty;
            #region 按批次循环导出
            int batchCount = (int)totalCount / exportMaxCount + 1;
            for (int i = 0; i < batchCount; i++)
            {
                fileName = string.Format("{0}-[{1}].xls", nowTime.ToString("yyyyMMddHHmmss"), i);

                request.PageIndex = i + 1;
                request.PageSize = exportMaxCount;

                var searchResult = this.GetListForStatement(request).Data;

                if (searchResult == null || searchResult.Count == 0)
                {
                    continue;
                }

                ToExcelForStatement(searchResult, tempFilePath, fileName);
            }
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);

            #endregion

            return result;

        }

        private void ToExcelForStatement(List<CustomStatementExcelDto> list, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<CustomStatementExcelModel>();
            excelUtils.SetHeaderForAuto();

            var rowIndex = 1;
            for (int i = 0; i < list.Count; i++)
            {
                var order = list[i];
                var tr = new CustomStatementExcelModel();
                tr.ShopName = order.ShopName;
                tr.RefundAmonut = order.RefundAmonut;
                tr.ReceiptTime = order.ReceiptTime;
                tr.PayTime = order.PayTime;
                tr.AgentAmount = order.AgentAmount;
                tr.BonusPromotion = order.BonusPromotion;
                tr.DistBrokerage = order.DistBrokerage;
                tr.OrderAmount = order.OrderAmount;
                tr.OrderNo = order.OrderNo;
                tr.OrderStatus = order.OrderStatus;
                tr.OrderTotal = order.OrderTotal;
                tr.PayType = order.PayType;
                tr.PlatAmount = order.PlatAmount;
                tr.RefundBonus = order.RefundBonus;
                tr.RefundOrderStatus = order.RefundOrderStatus;
                tr.ThirdOrderNo = order.ThirdOrderNo;
                tr.CouponPromotion = order.CouponPromotion;
                var mergeStart = rowIndex;
                if (order.CouponItems != null && order.CouponItems.Count > 0)
                {
                    foreach (var item in order.CouponItems)
                    {
                        tr.CouponDiscount = item.CouponDiscount;
                        tr.CouponName = item.CouponName;
                        tr.CouponQty = item.CouponQty;
                        tr.CouponType = item.CouponType;
                        tr.VCode = item.VCode;
                        excelUtils.SetRowForAuto(rowIndex, tr);
                        rowIndex++;
                    }
                }
                else
                {
                    excelUtils.SetRowForAuto(rowIndex, tr);
                    rowIndex++;
                }

                if (mergeStart != rowIndex)
                {
                    for (int d = 0; d < 17; d++)
                    {
                        excelUtils.Merge(mergeStart, rowIndex - 1, d, d);
                    }

                }
            }
            excelUtils.WriteToFile(tempFilePath, fileName);
        }

        public PageResult<List<CustomStatementExcelDto>> GetListForStatement(GetCOrderListRequest request)
        {
            var pageData = new PageResult<List<CustomStatementExcelDto>>();
            var filter = GetSearchWhere(request);
            var list = customOrderRep.GetListForExport(filter, request.PageIndex, request.PageSize);
            pageData.Count = (int)customOrderRep.Count(filter);
            if (pageData.Count == 0)
            {
                return pageData;
            }
            List<CustomStatementExcelDto> data = new List<CustomStatementExcelDto>();
            var shopIds = list.Select(x => x.ShopID).Distinct().ToList();
            var shopDict = MallShopBusiness.GetInstance.GetShopByMallID(request.MallID, shopIds).ToDictionary(x => x.ShopID);
            var orderIds = list.Select(x => x.OrderID).ToList();
            var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderIds.Contains(o.OrderID)) ?? new List<OrderPromotionDetail>();
            var RefIds = orderPromotionDetailList.SelectMany(o => o.PromotionItems).Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.RefId).Distinct().ToList();
            var CouponList = promotionCouponRepository.GetList(o => RefIds.Contains(o.ID));
            List<ReturnOrder> orderReturns = new List<ReturnOrder>();
            List<DrpCharge> drpChages = new List<DrpCharge>();
            List<DrpShopOrder> drpShopOrders = new List<DrpShopOrder>();
            using (UnitOfWork work = new UnitOfWork())
            {
                orderReturns = work.ReturnOrderRep.GetReadOnlyDbSet().Where(r => orderIds.Contains(r.OrderID) && r.ReturnOrderStatus != ReturnOrderStatus.Canceled
                && r.ReturnOrderStatus != ReturnOrderStatus.Reject).OrderByDescending(r => r.CreateTime).ToList();
                drpShopOrders = work.DrpShopOrderRep.GetReadOnlyDbSet().Where(x => orderIds.Contains(x.RefOrderID)).ToList();
                var drpOrderIds = drpShopOrders.Select(x => x.OrderID).Distinct();
                drpChages = work.DrpChargeRep.GetReadOnlyDbSet().Where(x => drpOrderIds.Contains(x.OrderID)).ToList();
            }
            foreach (var item in list)
            {
                CustomStatementExcelDto model = new CustomStatementExcelDto();
                model.OrderNo = item.OrderNo;
                model.OrderAmount = (decimal)item.TotalPrice;
                model.OrderStatus = item.COrderStatus.GetDescription();
                model.PayType = item.PayType.GetDescription();
                model.PayTime = item.PayTime.HasValue ? item.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                model.ReceiptTime = item.ReceiptTime.HasValue ? item.ReceiptTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                model.ShopName = shopDict[item.ShopID].ShopName;
                model.ThirdOrderNo = item.TransactionIds != null ? string.Join(",", item.TransactionIds) : "";
                model.OrderTotal = model.OrderAmount - orderReturns.Where(x => x.OrderID == item.OrderID).Sum(x => x.ReturnAmount);
                var promotionItems = orderPromotionDetailList.Where(x => x.OrderID == item.OrderID && x.Type == OrderPromotionDetailType.Order).SelectMany(o => o.PromotionItems).ToList();
                var promotionList = (from a in promotionItems
                                     join c in CouponList on a.RefId equals c.ID
                                     where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                     group new { a, c } by a.CouponCode into gp
                                     select new
                                     {
                                         CouponCode = gp.Key,
                                         Type = gp.Select(o => o.a.Type).FirstOrDefault(),
                                         Price = gp.Sum(o => o.a.PromotionPrice),
                                         Count = gp.Select(o => o.a.VCode).Distinct().Count(),
                                         CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault(),
                                         VCode = gp.Select(x => x.a.VCode).ToList()
                                     }).ToList();
                model.CouponPromotion = promotionList.Sum(x => x.Price);
                foreach (var promotion in promotionList)
                {
                    model.CouponItems.Add(new CouponItemDto
                    {
                        CouponName = promotion.CouponName,
                        CouponDiscount = promotion.Price,
                        CouponQty = promotion.Count,
                        CouponType = promotion.Type.GetDescription(),
                        VCode = string.Join(",", promotion.VCode),
                    });
                }

                model.BonusPromotion = orderPromotionDetailList.Where(x => x.OrderID == item.OrderID && x.Type == OrderPromotionDetailType.Order).SelectMany(o => o.PromotionItems)
                     .Where(a => a.Type == PromotionType.ProductBonus || a.Type == PromotionType.ServiceBonus).Sum(x => x.PromotionPrice);
                var _returnOrders = orderReturns.Where(x => x.OrderID == item.OrderID).ToList();
                var orderReturnIds = _returnOrders.Where(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned).Select(x => x.ID).ToList();
                model.RefundAmonut = _returnOrders.Where(x => x.ReturnOrderStatus == ReturnOrderStatus.Returned).Sum(x => x.ReturnAmount);
                model.RefundBonus = orderPromotionDetailList.Where(x => orderReturnIds.Contains(x.ReturnOrderID)).SelectMany(o => o.PromotionItems)
                    .Where(a => a.Type == PromotionType.ProductBonus || a.Type == PromotionType.ServiceBonus).Sum(x => x.BackPromotionPrice);
                var _drpOrderIds = drpShopOrders.Where(x => x.RefOrderID == item.OrderID).Select(x => x.OrderID).Distinct().ToList();
                model.PlatAmount = drpChages.Where(x => x.Side == DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && x.ShopID == item.ShopID && (x.Type == DrpChargeType.Payment || x.Type == DrpChargeType.StoreServiceFee)).Sum(x => x.Amount)
                    - drpChages.Where(x => x.Side != DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && x.ShopID == item.ShopID && (x.Type == DrpChargeType.Payment || x.Type == DrpChargeType.StoreServiceFee)).Sum(x => x.Amount);
                model.AgentAmount = drpChages.Where(x => x.Side == DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && x.ShopID != item.ShopID && x.Type == DrpChargeType.Payment).Sum(x => x.Amount)
                    - drpChages.Where(x => x.Side != DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && x.ShopID != item.ShopID && x.Type == DrpChargeType.Payment).Sum(x => x.Amount);
                model.DistBrokerage = drpChages.Where(x => x.Side == DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && (x.Type == DrpChargeType.Brokerage || x.Type == DrpChargeType.SuperiorBkge)).Sum(x => x.Amount)
                    - drpChages.Where(x => x.Side != DrpFinanceType.Income && _drpOrderIds.Contains(x.OrderID) && (x.Type == DrpChargeType.Brokerage || x.Type == DrpChargeType.SuperiorBkge)).Sum(x => x.Amount);
                if (_returnOrders.Count > 0)
                {
                    if (_returnOrders.Exists(x => x.ReturnOrderStatus != ReturnOrderStatus.Returned))
                    {
                        model.RefundOrderStatus = "退款中";
                    }
                    else
                    {
                        model.RefundOrderStatus = "部分退款";
                        if (item.SubTotalPoints == 0 || item.SubTotalPrice == 0)
                        {
                            model.RefundOrderStatus = "已退款";
                        }
                    }
                }
                data.Add(model);
            }
            pageData.Data = data;
            return pageData;
        }
        #endregion

        /// <summary>
        /// 订单取消逻辑
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="OrderTradeID"></param>
        /// <param name="uid"></param>
        /// <param name="uname"></param>
        /// <returns></returns>
        public Result OrderCancel(long mallID, long OrderTradeID, long uid, string uname)
        {
            var result = new Result();
            if (mallID <= 0 || OrderTradeID <= 0)
            {
                result.SetErrorMsg("参数错误");
                return result;
            }
            var order = customOrderRep.Get(x => x.OrderTradeID == OrderTradeID && x.MallID == mallID);
            if (order == null)
            {
                result.SetErrorMsg("参数错误，未找到对应订单");
                return result;
            }
            if (order.PayType != PayType.OfflineRemit)
            {
                result.SetErrorMsg("该订单不支持后台取消");
                return result;
            }
            if (order.COrderStatus != COrderStatus.UnPay)
            {
                result.SetErrorMsg($"该订单不支持取消，当前订单状态为：{order.COrderStatus.GetDesc()}");
                return result;
            }

            var res = ShoppingMall.Service.Client.APIClient.GetInstance.OrderCancel(new ContractModel.OrderModel.CancelOrderRequest
            {
                MallID = mallID,
                Operator = uname,
                OperatorID = uid,
                OrderTradeID = OrderTradeID
            });
            if (res.Code != 1)
            {
                result.SetErrorMsg(res.Message);
            }
            return result;
        }

        /// <summary>
        /// 更新寄语相关信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<Result> UpdateWish(UpdateWishRequest request, string env)
        {
            var result = new Result();
            var order = customOrderRep.Get(x => x.MallID == request.MallID && x.OrderNo == request.OrderNo);
            if (order == null)
            {
                result.SetError("订单信息有误");
                return result;
            }
            var orderCustomizes = orderCustomizeDetailRep.GetList(x => x.COrderID == order.ID);
            string year = orderCustomizes.FirstOrDefault(x => x.Type == CustomConfigType.WineBody).Property2;
            var wish = orderCustomizes.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            string wishContent = "";
            string font = "";
            string fontSize = "";
            var wishFont = wish.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            if (request.Type == 2)
            {
                wishFont = wish.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            }
            if (string.IsNullOrWhiteSpace(request.Content))
            {
                wishContent = request.Type == 1 ? wish.Property1 : wish.Property2;
            }
            else
            {
                wishContent = request.Content;
                if (request.Type == 1)
                {
                    wish.Property1 = wishContent;
                }
                else
                {
                    wish.Property2 = wishContent;
                }
            }

            if (string.IsNullOrWhiteSpace(request.Font))
            {
                font = wishFont.Typeface;
            }
            else
            {
                font = request.Font;
                wishFont.Typeface = font;
            }
            if (string.IsNullOrWhiteSpace(request.FontSize))
            {
                fontSize = wishFont.Size;
            }
            else
            {
                fontSize = request.FontSize;
                wishFont.Size = fontSize;
            }
            string imgUrl = "";

            CustomOrderFlushBusiness.GetInstance.baseUrl = string.Format(CustomOrderFlushBusiness.GetInstance.baseUrl, env);
            if (request.Type == 1)
            {
                imgUrl = await CustomOrderFlushBusiness.GetInstance.GetImg(wishContent, 2, year, font, fontSize);
            }
            else if (request.Type == 2)
            {
                imgUrl = await CustomOrderFlushBusiness.GetInstance.GetImg(wishContent, 3, year, font, fontSize);
            }
            if (string.IsNullOrWhiteSpace(imgUrl))
            {
                result.SetError("生成图片错误");
                return result;
            }
            if (order.ActType == ActTypeEnum.Creation)
            {
                if (request.Type == 1)
                {
                    wish.Photo1 = imgUrl;
                }
                else
                {
                    wish.Photo2 = imgUrl;
                }

            }
            orderCustomizeDetailRep.UpdateOne(x => x.ID == wish.ID, wish);
            if (order.ActType == ActTypeEnum.Normal)
            {
                CustomPhotoType photoType = CustomPhotoType.Order_WishTitle;
                if (request.Type == 2)
                {
                    photoType = CustomPhotoType.Order_WishContent;
                }
                customPhotoRep.UpdateOne(x => x.RID == wish.COrderDetailID && x.Type == photoType, x => x.Set(t => t.Url, imgUrl));
            }

            return result;
        }


        #region 刷数据
        private ConsumeTaskRepository consumeTaskRep => RepositoryContainer.Resolve<ConsumeTaskRepository>();

        /// <summary>
        /// 添加消费积分任务
        /// </summary>
        /// <param name="mallID"></param>
        public void AddConsumeTask(long mallID)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                List<Order> orders = work.OrderRep.GetList(x => x.MallID == mallID && x.Status == Status.Normal
                && x.OrderStatus != OrderStatus.Unpay && x.OrderStatus != OrderStatus.SystemClose && x.OrderStatus != OrderStatus.AuditClose
                && x.TotalPrice2 > 0).ToList();
                foreach (var order in orders)
                {
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };
                    consumeTaskRep.Insert(consumeTask);
                }
            }
        }

        /// <summary>
        /// 更新批量下单  定制单支付时间
        /// </summary>
        public void UpdateOrderPayTime()
        {
            var list = customOrderRep.GetList(x => x.MallID == 12317 && x.BCOrderID > 0 && !x.PayTime.HasValue);
            foreach (var item in list)
            {
                customOrderRep.UpdateOne(x => x.ID == item.ID, x => x.Set(t => t.PayTime, item.CreateTime));
            }
        }

        /// <summary>
        /// 更新定制单手机号
        /// </summary>
        /// <param name="orderid"></param>
        /// <param name="phone"></param>
        public void UpdateOrderPhone(long orderid, string phone)
        {
            customOrderRep.UpdateOne(x => x.ID == orderid, x => x.Set(t => t.ReceiverPhone, phone));
        }

        #endregion


        #region 订单发货记录导出

        public List<COrderListModel> GetOrderSendList(GetCOrderListRequest search)
        {
            List<COrderListModel> result = new List<COrderListModel>();

            var filter = GetSearchWhere(search);
            var sortBy = CustomOrderRepository.Sort.Descending(r => r.ID);
            var cOrderList = customOrderRep.GetList(filter: filter, sort: sortBy);
            if (cOrderList.Count == 0)
            {
                return result;
            }
            var cOrderIds = cOrderList.Select(x => x.ID).ToList();
            var cOrderDetailList = customOrderDetailRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.Status == Status.Normal).ToList();
            var orderIds = cOrderList.Select(x => x.OrderID).ToList();
            List<OrderPromotionDetail> orderPromotions = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID));
            Dictionary<long, Tuple<DrpUserType, long, DrpUserType, string, string>> userDict = new Dictionary<long, Tuple<DrpUserType, long, DrpUserType, string, string>>();

            List<CustomOrderSku> orderSkuList = customOrderSkuRep.GetList(x => cOrderIds.Contains(x.COrderID));

            List<Express> expressList = expressRep.GetList(x => (orderIds.Contains(x.OrderID) && x.SourceType == SourceType.Shopping));


            var orderTradeIds = cOrderList.Select(x => x.OrderTradeID).ToList();
            foreach (CustomOrder customOrder in cOrderList)
            {
                var model = ModelConverter.ConvertObject<CustomOrder, COrderListModel>(customOrder);
                var cOrderDetails = cOrderDetailList.Where(x => x.COrderID == customOrder.ID).ToList();
                var productNameList = cOrderDetails.Select(x => x.ProductName).Distinct().ToList();
                model.ProductNames = string.Join(",", productNameList);
                model.Quantity = cOrderDetails.Sum(x => x.Quantity);
                int totalQuantiy = cOrderDetails.Sum(x => x.Quantity - x.BackQuantity);
                var orderPromotion = orderPromotions.FirstOrDefault(x => x.OrderID == customOrder.OrderID && x.Type == OrderPromotionDetailType.Order);
                model.OrderTime = customOrder.CreateTime;
                model.DeliverType = customOrder.DeliverType;
                model.PayType = customOrder.PayType;
                GetExportData(model, customOrder, orderSkuList, cOrderDetails, new List<CellarDeliveryDetail>(), expressList);
                model.OrderDetails = cOrderDetails;
                model.IsRemitPay = customOrder.PayType == PayType.OfflineRemit;
                model.RemitStatus = customOrder.RemitStatus;
                model.BackOrderAmount = (decimal)customOrder.BackTotalPrice;
                GetBonusDiscount(model, orderPromotions.Where(x => x.OrderID == customOrder.OrderID).ToList());
                result.Add(model);
            }

            return result;
        }

        public List<COrderListModel> GetCellarSendList(GetCOrderListRequest search)
        {
            List<COrderListModel> result = new List<COrderListModel>();
            var endTime = search.OrderSendEndTime.Value;
            endTime = endTime.AddDays(1).AddMilliseconds(-1);
            var cellarDeliveryDetails = cellarDeliveryDetailRep.GetList(x => x.MallID == search.MallID && x.ShopID == search.ShopID
            && x.ShipTime.HasValue && x.ShipTime >= search.OrderSendStartTime && x.ShipTime <= endTime);
            var corderIds = cellarDeliveryDetails.Select(x => x.COrderID).Distinct().ToList();
            if (corderIds.Count == 0)
            {
                return result;
            }
            var filter = CustomOrderRepository.Filter.Where(x => corderIds.Contains(x.ID));
            var sortBy = CustomOrderRepository.Sort.Descending(r => r.ID);
            var cOrderList = customOrderRep.GetList(filter: filter, sort: sortBy);

            var cOrderIds = cOrderList.Select(x => x.ID).ToList();
            var cOrderDetailList = customOrderDetailRep.GetList(x => cOrderIds.Contains(x.COrderID) && x.Status == Status.Normal).ToList();
            var orderIds = cOrderList.Select(x => x.OrderID).ToList();

            List<OrderPromotionDetail> orderPromotions = orderPromotionDetailRep.GetList(x => orderIds.Contains(x.OrderID));
            var orderSkuIDs = cellarDeliveryDetails.SelectMany(x => x.CustomOrderSkuList).Select(x => x.CustomOrderSkuID).ToList();
            List<CustomOrderSku> orderSkuList = customOrderSkuRep.GetList(x => cOrderIds.Contains(x.COrderID) && orderSkuIDs.Contains(x.ID));
            var deliverIds = cellarDeliveryDetails.Select(x => x.ID).ToList();
            List<Express> expressList = expressRep.GetList(x => (deliverIds.Contains(x.OrderID) && x.SourceType == SourceType.WineCellar));
            var orderTradeIds = cOrderList.Select(x => x.OrderTradeID).ToList();
            foreach (CustomOrder customOrder in cOrderList)
            {
                var model = ModelConverter.ConvertObject<CustomOrder, COrderListModel>(customOrder);
                var cOrderDetails = cOrderDetailList.Where(x => x.COrderID == customOrder.ID).ToList();
                var productNameList = cOrderDetails.Select(x => x.ProductName).Distinct().ToList();
                model.ProductNames = string.Join(",", productNameList);
                model.Quantity = cOrderDetails.Sum(x => x.Quantity);
                var orderPromotion = orderPromotions.FirstOrDefault(x => x.OrderID == customOrder.OrderID && x.Type == OrderPromotionDetailType.Order);
                model.OrderTime = customOrder.CreateTime;
                model.DeliverType = customOrder.DeliverType;
                model.PayType = customOrder.PayType;
                GetExportData(model, customOrder, orderSkuList, cOrderDetails, cellarDeliveryDetails, expressList);
                model.OrderDetails = cOrderDetails;
                model.BackOrderAmount = (decimal)customOrder.BackTotalPrice;
                result.Add(model);
            }

            return result;
        }

        private void GetExportData(COrderListModel model, CustomOrder customOrder, List<CustomOrderSku> orderSkuList, List<CustomOrderDetail> cOrderDetails
          , List<CellarDeliveryDetail> cellarDeliveryDetails, List<Express> expressList)
        {
            model.WineCellars = new List<WineCellarDto>();

            model.OrderSkus = new List<OrderSkuDto>();
            var orderSkuDtos = orderSkuList.Where(x => x.COrderID == customOrder.ID).ToList();
            if (orderSkuDtos.Count > 0)
            {
                model.OrderSkus = ModelConverter.ConvertObject<List<CustomOrderSku>, List<OrderSkuDto>>(orderSkuDtos);
                foreach (var item in model.OrderSkus)
                {
                    if (item.OrderSkuStatus == CustomOrderSkuStatus.GoodsRejected || item.OrderSkuStatus == CustomOrderSkuStatus.Reclaim)
                    {
                        continue;
                    }
                    var cellarDeliveryDetail = cellarDeliveryDetails.FirstOrDefault(x => x.CellarID == item.CellarID && x.COrderDetailID == item.COrderDetailID && x.CustomOrderSkuList.Exists(t => t.BarCode == item.BarCode));
                    if (cellarDeliveryDetail != null)
                    {
                        var cellarDeliveryDateils = cellarDeliveryDetails.Where(x => x.CellarID == item.CellarID && x.COrderDetailID == item.COrderDetailID && x.CustomOrderSkuList.Exists(t => t.BarCode == item.BarCode)).ToList();
                        item.ShipTime = cellarDeliveryDetail.ShipTime;
                        item.ReceiptTime = cellarDeliveryDetail.ReceiptTime;
                        item.ReceiveAddress = cellarDeliveryDetail.Address();
                        item.Receiver = cellarDeliveryDetail.Receiver;
                        item.ReceiverPhone = cellarDeliveryDetail.ReceiverPhone;
                        var cellarDeliveryIds = cellarDeliveryDateils.Select(x => x.ID).ToList();
                        item.ExpressNo = string.Join(",", expressList.Where(x => x.SourceType == SourceType.WineCellar && cellarDeliveryIds.Contains(x.OrderID)).Select(x => x.ExpressNumber).Distinct().ToList());
                    }
                    if (customOrder.DeliverType == CDeliverTypeEnum.Logistics)
                    {
                        item.ExpressNo = string.Join(",", expressList.Where(x => x.SourceType == SourceType.Shopping && x.OrderID == customOrder.OrderID).Select(x => x.ExpressNumber).Distinct().ToList());
                    }

                    item.UpdateTime = orderSkuDtos.FirstOrDefault(x => x.BarCode == item.BarCode)?.OperateTime ?? default(DateTime);
                    item.OrderDetailID = item.OrderDetailID;
                    item.COrdeID = item.COrdeID;
                }
            }

            model.UID = customOrder.UID;

            model.Receiver = customOrder.Receiver;
            model.ReceiverPhone = customOrder.ReceiverPhone;
            model.ReceiveAddress = customOrder.Address();
            model.ShipTime = customOrder.ShipTime;
            model.PayTime = customOrder.PayTime;
            model.CardNo = customOrder.CardNo;
            model.CardTitle = customOrder.CardTitle;
            model.CompleteTime = customOrder.CompleteTime;
            model.OrderTime = customOrder.CreateTime;
            model.ServiceFee = Convert.ToDecimal(customOrder.ServiceFee) - Convert.ToDecimal(customOrder.BackServiceFee);
            model.LastTime = customOrder.UpdateTime;
            model.Customizes = new List<CustomizeDto>();

            foreach (var item in cOrderDetails)
            {
                var m = new CustomizeDto();
                var splitList = item.PropertyValueNames.Split(',');
                m.WineBody = splitList[0];
                m.COrderDetailID = item.ID;
                m.OrderDetailID = item.OrderDetailID;
                m.Relish = splitList.Length > 1 ? splitList[1] : "";
                m.Quantity = item.Quantity;
                m.BackQuantity = item.BackQuantity;
                model.Customizes.Add(m);
            }
        }


        /// <summary>
        /// 定制单导出
        /// </summary>
        /// <param name="request"></param>
        /// <param name="exportMaxCount"></param>
        /// <param name="uploadUrl"></param>
        /// <param name="uploadBaseKey"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<Result> OrderSendExport(OrderSendExportRequest search, int exportMaxCount, string uploadUrl, string uploadBaseKey, CMSUserSModel user)
        {
            Result result = new Result();
            DateTime nowTime = DateTime.Now;
            GetCOrderListRequest request = new GetCOrderListRequest();
            request.MallID = search.MallID;
            request.ShopID = search.ShopID;
            var tup = TimeHelper.GetTimeByMouth(search.OrderSendTime);
            request.OrderSendStartTime = tup.Item1;
            request.OrderSendEndTime = tup.Item2;
            request.IsDeposit = 0;
            request.COrderStatusList = new List<COrderStatus> { COrderStatus.Accomplished, COrderStatus.Send };
            //创建一条导出任务
            var downloadType = DownLoadType.CustomOrderSend;
            var exportExcel = await DownLoadBusiness.GetInstance.CreateDownLoadTask(request.MallID, request.ShopID, user.ID, user.Name, downloadType, DownLoadStatus.ExportIn, request);
            //临时目录，导出完成后会删除
            string tempFilePath = AppDomain.CurrentDomain.BaseDirectory + nowTime.ToString("yyyyMMdd") + "/customorder/" + user.ID + "/" + Guid.NewGuid().ToString("N") + "/";
            request.PageIndex = 1;
            request.PageSize = 1;
            var list = GetOrderSendList(request);

            list.AddRange(GetCellarSendList(request));
            long totalCount = list.Count;

            if (totalCount <= 0)
            {
                result.Code = CodeEnum.Error;
                result.Message = "暂无数据，无法导出Excel";
                await DownLoadTaskRep.ExportFail(exportExcel.ID, result.Message, downloadType);
                return result;
            }
            //临时目录，导出完成后会删除
            string fileName = string.Format("{0}.xls", nowTime.ToString("yyyyMMddHHmmss"));
            ToExcelForSend(list, tempFilePath, fileName);
            //将生成的多个文件打包成一个压缩包并上传到文件服务器上
            var downloadUrl = DownLoadBusiness.GetInstance.ZipAndUploadNew(uploadUrl, user.ID, tempFilePath, uploadBaseKey, nowTime, "order");

            //将导出任务置为成功
            await DownLoadTaskRep.ExportSuccess(exportExcel.ID, downloadUrl, downloadType);

            //删除临时目录
            System.IO.Directory.Delete(tempFilePath, true);
            return result;

        }

        /// <summary>
        /// 订单发货导出
        /// </summary>
        /// <param name="cOrderListModels"></param>
        /// <param name="tempFilePath"></param>
        /// <param name="fileName"></param>
        private void ToExcelForSend(List<COrderListModel> cOrderListModels, string tempFilePath, string fileName)
        {
            var excelUtils = new ExcelUtils<CustomOrderSendExcelModel>();
            excelUtils.SetHeaderForAuto();
            var orderDetailIdList = cOrderListModels.Where(x => x.Customizes != null).SelectMany(o => o.Customizes).Select(x => x.OrderDetailID).Distinct().ToList();

            var orderPromotionDetailList = orderPromotionDetailRep.GetList(o => orderDetailIdList.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
            var RefIds = orderPromotionDetailList.SelectMany(o => o.PromotionItems).Where(o => o.Type == PromotionType.DiscountCoupon || o.Type == PromotionType.Vouchers).Select(o => o.RefId);
            var CouponList = promotionCouponRepository.GetList(o => RefIds.Contains(o.ID));
            var rowIndex = 1;
            for (int i = 0; i < cOrderListModels.Count; i++)
            {
                var order = cOrderListModels[i];
                var tr = new CustomOrderSendExcelModel();
                tr.OrderNo = order.OrderNo;
                tr.OrderTime = order.OrderTime.ToString("yyyy-MM-dd HH:mm:ss");
                tr.OrderType = order.DeliverType == CDeliverTypeEnum.Deposit ? "储存单" : "邮寄单";
                tr.CouponPromotion = order.CouponPromotion.ToString();
                tr.ShipTime = order.ShipTime.HasValue ? order.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";

                int mergeStart = rowIndex;
                var orderDetailIds = order.Customizes.Select(o => o.OrderDetailID).Distinct().ToList();
                var orderPromotionDetails = orderPromotionDetailList.Where(o => orderDetailIds.Contains(o.OrderDetailId) && o.Type == OrderPromotionDetailType.Order) ?? new List<OrderPromotionDetail>();
                var promotionItems = orderPromotionDetails.SelectMany(o => o.PromotionItems).ToList() ?? new List<PromotionItem>();

                var promotionList = (from a in promotionItems
                                     join c in CouponList on a.RefId equals c.ID
                                     where a.Type == PromotionType.DiscountCoupon || a.Type == PromotionType.Vouchers
                                     group new { a, c } by a.CouponCode into gp
                                     select new
                                     {
                                         CouponCode = gp.Key,
                                         CouponName = gp.Select(o => o.c.CouponName).FirstOrDefault()
                                     }).ToList();
                if (promotionList.Count > 0)
                {
                    tr.CouponName = string.Join(",", promotionList.Select(x => x.CouponName).Distinct().ToList());
                    tr.CouponCode = string.Join(",", promotionList.Select(x => x.CouponCode).Distinct().ToList());
                }
                for (int e = 0; e < order.OrderDetails.Count; e++)
                {
                    var orderDeatil = order.OrderDetails[e];
                    var customize = order.Customizes.FirstOrDefault(x => x.COrderDetailID == orderDeatil.ID) ?? new CustomizeDto();

                    var quantity = orderDeatil.Quantity;
                    var orderSkuList = order.OrderSkus.Where(x => x.COrderDetailID == orderDeatil.ID).ToList();
                    var qty = orderSkuList.Count;
                    for (int j = 0; j < quantity; j++)
                    {
                        tr.COrderStatus = order.COrderStatus.GetDescription();
                        if (j >= qty) { continue; }
                        var orderSku = (j < qty && qty > 0) ? orderSkuList[j] : new OrderSkuDto();
                        tr.WineBody = customize.WineBody;
                        tr.Relish = customize.Relish;
                        tr.ProductName = orderDeatil.ProductName;
                        tr.BarCode = orderSku.BarCode;
                        tr.ExpressNO = orderSku.ExpressNo;

                        if (order.DeliverType == CDeliverTypeEnum.Logistics)
                        {
                            excelUtils.SetRowForAuto(rowIndex, tr);

                            rowIndex++;
                            continue;
                        }
                        tr.ShipTime = orderSku.ShipTime.HasValue ? orderSku.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                        excelUtils.SetRowForAuto(rowIndex, tr);
                        rowIndex++;
                    }
                }
                if (mergeStart != rowIndex)
                {
                    for (int d = 10; d < 13; d++)
                    {
                        excelUtils.Merge(mergeStart, rowIndex - 1, d, d);
                    }
                }
            }
            excelUtils.WriteToFile(tempFilePath, fileName);
        }


        #endregion


        /// <summary>
        /// 保存订单备注
        /// </summary>
        /// <param name="request"></param>
        /// <param name="currentCMSUser"></param>
        /// <returns></returns>
        public Result SaveOrderNote(SaveOrderNoteRequest request, CMSUserSModel currentCMSUser)
        {
            var result = new Result();
            if (request.COrderID <= 0 || string.IsNullOrWhiteSpace(request.Note))
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            customOrderRep.UpdateOne(x => x.ID == request.COrderID, x => x.Set(t => t.Note, request.Note)
                  .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, currentCMSUser.Name).Set(t => t.UpdatorID, currentCMSUser.ID));
            return result;
        }


        public void UpdateProductSaleTotal(long id, int sale_qty)
        {
            using (EFContext context = new EFContext())
            {
                var str = $"update  product_sale_total set sale_qty=sale_qty+{sale_qty} where id={id}";
                context.Database.ExecuteSqlCommand(str);
            }
        }

        #region 刷数据
        /// <summary>
        /// 定制单 添加 发票开具方式
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public int UpdateOrderInvoiceType(long mid)
        {
            customOrderRep.UpdateMany(x => x.MallID == mid, x => x.Set(t => t.InvoiceType, InvoiceIssuedType.None));
            var list = orderTradeInvoiceRep.GetList(x => x.MallID == mid);
            foreach (var item in list)
            {
                if (item.OrderID > 0)
                {
                    customOrderRep.UpdateOne(x => x.OrderID == item.OrderID, x => x.Set(t => t.InvoiceType, item.InvoiceType));
                    continue;
                }

                customOrderRep.UpdateMany(x => x.OrderTradeID == item.OrderTradeID, x => x.Set(t => t.InvoiceType, item.InvoiceType));
            }

            return list.Count;
        }

        #endregion


        /// <summary>
        /// 退押金
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result ReturnDeposit(ReturnDepositRequest request, CMSUserSModel currentCMSUser)
        {

            var corder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == request.MallID && x.Status == Status.Normal && x.COrderStatus != COrderStatus.UnPay
            && x.COrderStatus != COrderStatus.SystemClose && x.COrderStatus != COrderStatus.UserClose);
            if (corder == null)
            {
                return Result.Error(CodeEnum.Error, "参数错误，未查询到指定订单数据");
            }
            var corderDetail = customOrderDetailRep.Get(x => x.COrderID == corder.ID);
            var req = new AutoRefundRequest()
            {
                Timestamp = DateTime.UtcNow.ToString(),
                MallID = corder.MallID,
                OrderID = corder.OrderID,
                OrderDetailID = corderDetail.OrderDetailID,
                ShopID = corder.ShopID,
                UID = currentCMSUser.ID,
                UName = currentCMSUser.Name,
                ReturnReason = "退押金",
                ReturnNote = "",
                BackQuantity = corderDetail.Quantity - corderDetail.BackQuantity,
                IsForce = true
            };
            req.Sign = SignAndValidateHelper.SignRequest(req, "shoppingmall");
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.AutoRefundSigned(req);
            if (res.Code != 1)
            {
                return Result.Error(CodeEnum.Error, res.Message);
            }
            return Result.Success();
        }

        /// <summary>
        /// 保存订单所属渠道
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task FlushOrderChannel(long mallId, string orderNo = "")
        {

            int page = 1;
            int size = 500;
            int count = 0;
            Console.WriteLine("开始执行");
            int index = 1;
            do
            {
                var orders = customOrderRep.GetList(x => x.MallID == mallId && x.OrderNo == orderNo, limit: size, skip: (page - 1) * size, sortExp: x => x.ID, sortType: SortType.Ascending);
                count = orders.Count;
                foreach (var order in orders)
                {
                    var res = await GetChannelService.GetInstance.Execute(new GetChannelRequest
                    {
                        CustomerID = order.UID,
                        ProjectID = mallId,
                    }, mallId, order.UID.ToString());
                    if (res.BizCode != 1 || res.Data == null)
                    {
                        throw new Exception("获取用户所属渠道接口报错");
                    }
                    string channelDesc = GetChannel(res.Data.ChannelCode);
                    Console.WriteLine($"当前开始执行第{index}条数据");
                    index++;
                    customOrderRep.UpdateMany(x => order.ID == x.ID,
                        x => x.Set(t => t.Channel, res.Data.ChannelCode).Set(t => t.ChannelDesc, channelDesc));
                }
                page++;
            } while (size == count);
            Console.WriteLine("执行结束");
        }
        private string GetChannel(int channel)
        {
            switch (channel)
            {

                case 0:
                case 1:
                    return "酉无忌自拓";
                case 2:
                    return "酒鬼酒（厂家）";
                case 3:
                    return "服务商（名庄荟）";
                default:
                    return "无";
            }
        }

        /// <summary>
        /// 获取预览图片
        /// </summary>
        /// <param name="prePhotos"></param>
        /// <param name="wineBody"></param>
        /// <returns></returns>
        public string GetPrePhoto(Tuple<string, string> prePhotos, string bottleType)
        {
            var photo = prePhotos.Item1;
            if (bottleType == BottleType.liquor_gold.ToString())
            {
                photo = prePhotos.Item2;
            }
            return photo;
        }

        /// <summary>
        /// 更新分销单 渠道信息
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<string> UpdateDrpOrderChannel(int pageIndex = 1, int pageSize = 50)
        {
            using (UnitOfWork work = new UnitOfWork())
            {
                var drpShopOrders = work.DrpShopOrderRep.GetList(x => !x.IsDelete).OrderBy(x => x.ID).Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
                foreach (var shopOrder in drpShopOrders)
                {
                    long count = work.DrpOrderChannelRep.Count(x => x.OrderID == shopOrder.OrderID);
                    if (count > 0)
                    {
                        continue;
                    }
                    var res = await GetChannelService.GetInstance.Execute(new GetChannelRequest
                    {
                        CustomerID = shopOrder.RefUserID,
                        ProjectID = shopOrder.ProjectID
                    }, shopOrder.ProjectID, shopOrder.RefUserID.ToString());
                    if (res.BizCode != 1 || res.Data == null)
                    {
                        return "接口错误";
                    }
                    var entity = new DrpOrderChannel();
                    entity.OrderID = shopOrder.RefOrderID;
                    entity.ChannelCode = res.Data.ChannelCode;
                    entity.ChannelDesc = GetChannel(res.Data.ChannelCode);
                    entity.CreateTime = DateTime.Now;
                    entity.UpdateTime = DateTime.Now;
                    try
                    {
                        work.DrpOrderChannelRep.Insert(entity);
                        work.Save();
                    }
                    catch (Exception ex)
                    {

                    }

                }

                return "ok";
            }
        }
    }
}
