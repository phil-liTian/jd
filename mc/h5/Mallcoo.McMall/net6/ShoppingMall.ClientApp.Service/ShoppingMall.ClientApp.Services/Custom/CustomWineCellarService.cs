using Mc.Mall.Entity;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.ClientApp.Business.Custom;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.BusinessModel.Request;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Response;
using ShoppingMall.Code;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 酒鬼酒- 酒窖 Service
    /// </summary>
    public class CustomWineCellarService
    {
        #region GetInstance

        private static Lazy<CustomWineCellarService> _instance = new Lazy<CustomWineCellarService>(() => new CustomWineCellarService());
        public static CustomWineCellarService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region 仓储
        /// <summary>
        /// 酒窖仓储
        /// </summary>
        private WineCellarRepository WineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 定制相关图片
        /// </summary>
        private CustomPhotoRepository CustomPhotoRep => RepositoryContainer.Resolve<CustomPhotoRepository>();

        /// <summary>
        /// 商品定制信息
        /// </summary>
        private CustomConfigRepository CustomConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        private CustomOrderSkuRepository CustomOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();

        #endregion

        /// <summary>
        /// 获取酒窖列表
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetWineCellarListResponse> GetCellarList(long mid, long uid, int pi = 0, int ps = 10)
        {
            var res = new ResponseModel<GetWineCellarListResponse>();

            GetWineCellarListResponse data = new GetWineCellarListResponse()
            {
                WineCellars = new List<WineCellarSModel>(),
                ServiceTime = DateTime.Now
            };

            #region 基础数据获取

            //获取酒窖基础数据
            List<WineCellar> wineCellars = WineCellarBusiness.GetInstance.getList(mid, uid, pi, ps);

            //获取定制订单数据
            var cOrderIds = wineCellars.Select(x => x.COrderID).ToList();
            List<CustomOrder> cOrders = CustomOrderBusiness.GetInstance.GetCustomOrders(cOrderIds);

            //获取订单订单明细
            var cOrderDetailIds = wineCellars.Select(x => x.COrderDetailID).ToList();
            List<CustomOrderDetail> cOrderDetails = CustomOrderBusiness.GetInstance.GetCustomOrderDetails(cOrderDetailIds);

            //获取对应定制单明细集合
            List<OrderCustomizeDetail> customizeDetailList = CustomOrderBusiness.GetInstance.GetListByOrderIds(cOrderIds);

            //获取历史寄存配置
            List<OrderDeposit> orderDeposits = CustomOrderBusiness.GetInstance.getOrderDeposits(cOrderIds, cOrderDetailIds);

            //获取订单对应商品默认图片
            List<ShoppingMall.Entity.Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(cOrderDetails.Select(x => x.ProductID), PhotoType.ProductPhoto);

            var cellarIds = wineCellars.Select(x => x.ID).ToList();
            var _cellarIds = wineCellars.Where(x => x.ParentCellars != null && x.ParentCellars.Count > 0 && x.CellarStatus == CellarStatus.Transfer).Select(x => x.ParentCellars.OrderByDescending(t => t.CellarID).FirstOrDefault().CellarID).ToList();
            cellarIds.AddRange(_cellarIds);
            List<CellarCustomizeDetail> cellarCustomizeList = WineCellarBusiness.GetInstance.GetCellarCustomizeDetails(mid, cellarIds);
            //获取所有的寄送明细、转赠记录
            var deliveryList = WineCellarBusiness.GetInstance.GetCellarDeliveryDetails(cellarIds);
            var giftRecordList = GiftBusiness.GetInstance.GetGiftRecord(cellarIds);

            var renewOrders = WineCellarBusiness.GetInstance.GetRenewOrders(cellarIds);
            var orderTransfers = WineCellarBusiness.GetInstance.GetTransfers(cellarIds);

            List<long> wineLabelIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            wineLabelIds.AddRange(cellarCustomizeList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList());
            wineLabelBackIds.AddRange(cellarCustomizeList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList());
            wineLabelIds = wineLabelIds.Distinct().ToList();
            wineLabelBackIds = wineLabelBackIds.Distinct().ToList();
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mid, wineLabelIds, wineLabelBackIds);
            #endregion

            Dictionary<long, decimal> SkuGuidePriceDict = GetSkuGuidePrice(cOrders, cOrderDetails);

            foreach (WineCellar item in wineCellars)
            {
                #region 拼接数据返回

                CustomOrder customOrder = cOrders.FirstOrDefault(x => x.ID == item.COrderID);
                CustomOrderDetail customOrderDetail = cOrderDetails.FirstOrDefault(x => x.ID == item.COrderDetailID);
                if (customOrder == null || customOrderDetail == null) { continue; }
                List<OrderCustomizeDetail> orderCustomizeDetails = customizeDetailList.Where(x => x.COrderDetailID == item.COrderDetailID).ToList();
                List<CellarCustomizeDetail> cellarCustomizeDetails = cellarCustomizeList.Where(x => x.CellarID == item.ID).ToList();
                WineCellarSModel wineCellarSModel = new WineCellarSModel();

                wineCellarSModel.ID = item.ID;
                wineCellarSModel.CellarNo = item.CellarNo;
                wineCellarSModel.ShopID = item.ShopID;
                wineCellarSModel.DepositID = item.DepositID;
                wineCellarSModel.DUniqueID = item.DUniqueID;
                wineCellarSModel.COrderID = item.COrderID;
                wineCellarSModel.COrderDetailID = item.COrderDetailID;
                wineCellarSModel.StartTime = item.StartTime;

                wineCellarSModel.ExpireTime = item.ExpireTime;
                wineCellarSModel.LastPayTime = item.LastPayTime;
                wineCellarSModel.RecycleTime = item.RecycleTime;
                wineCellarSModel.StartChargeTime = item.StartChargeTime;
                wineCellarSModel.Quantity = item.Quantity;
                wineCellarSModel.CellarStatus = item.CellarStatus;
                wineCellarSModel.CellarStatusDesc = GetCellarStatusDesc(item, deliveryList, giftRecordList, renewOrders, orderTransfers);
                wineCellarSModel.IsGift = item.IsGift;
                wineCellarSModel.ActType = item.ActType;

                var valueNames = customOrderDetail.PropertyValueNames.Split(',');
                wineCellarSModel.ProductName = customOrderDetail.ProductName;
                wineCellarSModel.PropertyValueNames = customOrderDetail.PropertyValueNames;

                wineCellarSModel.PropertyValueName1 = valueNames.Length >= 1 ? valueNames[0] : "";
                wineCellarSModel.PropertyValueName2 = valueNames.Length >= 2 ? valueNames[1] : "";


                var wineLable = orderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
                wineCellarSModel.WineLabel = wineLable != null ? wineLable.Property2 : "";


                var depositConfig = orderDeposits.FirstOrDefault(x => x.COrderDetailID == item.COrderDetailID);
                wineCellarSModel.DepositName = item.DepositName;

                //商品默认图片
                wineCellarSModel.Photo = photoList.FirstOrDefault(x => x.RID == customOrderDetail.ProductID)?.Url;
                wineCellarSModel.SalePrice = customOrderDetail.OrlSalePrice;
                var deliveryQuantity = deliveryList.Where(x => x.CellarID == item.ID).Sum(x => x.Quantity);
                var giftQuantity = giftRecordList.Where(x => x.CellarID == item.ID).Sum(x => x.Quantity);
                var renewOrderList = renewOrders.Where(x => (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.CellarID == item.ID && x.ReOrderStatus != ReOrderStatus.Canceled);
                wineCellarSModel.TransferNum = renewOrderList.Sum(x => x.Quantity);
                wineCellarSModel.SubTotalPrice = Convert.ToDouble(Math.Floor(Convert.ToDecimal(customOrderDetail.TotalPrice) * 100 * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum) / customOrderDetail.Quantity) / 100);
                wineCellarSModel.SubTotalPoints = Convert.ToDouble(Math.Floor(Convert.ToDecimal(customOrderDetail.TotalPoints) * 100 * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum) / customOrderDetail.Quantity) / 100);
                //如是寄送则展示原价
                if (item.IsGift)
                {
                    wineCellarSModel.SubTotalPrice = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.OrlSalePrice * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum)));
                    wineCellarSModel.SubTotalPoints = Convert.ToDouble(Convert.ToDecimal(customOrderDetail.OrlSalePoint * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum)));
                }
                wineCellarSModel.SubTotalPoints = customOrderDetail.SubTotalPoints;
                wineCellarSModel.ServiceFee = Convert.ToDecimal(customOrderDetail.ServiceFee) / customOrderDetail.Quantity;
                wineCellarSModel.CanCharge = item.LastPayTime.HasValue && item.LastPayTime.Value <= DateTime.Now
                        && item.ExpireTime.HasValue && item.ExpireTime.Value >= DateTime.Now;
                wineCellarSModel.IsRecycled = item.RecycleTime < DateTime.Now;


                var deliverys = deliveryList.Where(x => x.CellarID == item.ID).ToList();
                wineCellarSModel.DeliveryNum = deliverys.Sum(x => x.Quantity);

                var giftRecords = giftRecordList.Where(x => x.CellarID == item.ID).ToList();
                wineCellarSModel.GiftNum = giftRecords.Sum(x => x.Quantity);
                wineCellarSModel.GiftedNum = giftRecords.Where(x=>x.GiftStatus==GiftStatus.Received).Sum(x => x.Quantity);
                wineCellarSModel.GiftingNum = giftRecords.Where(x => x.GiftStatus == GiftStatus.Request).Sum(x => x.Quantity);

                wineCellarSModel.CanGift = true;
                wineCellarSModel.CanDelivery = true;
                wineCellarSModel.CanChangeCellar = true;
                if (renewOrderList.Any(x => x.OrderType == RenewOrderType.Change && x.ReOrderStatus == ReOrderStatus.UnPay))
                {
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanChangeCellar = false;
                }
                if (wineCellarSModel.IsRecycled || item.CellarStatus == CellarStatus.Transfer)
                {
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanChangeCellar = false;
                    wineCellarSModel.CanCharge = false;
                }

                if (wineCellarSModel.Quantity == 0 && giftRecords.Count(x => x.GiftStatus == GiftStatus.Request) == 0
                    && deliverys.Count(x => x.DeliveryStatus == CDeliveryStatus.SendGoods || x.DeliveryStatus == CDeliveryStatus.SendingGoods) == 0)
                {
                    wineCellarSModel.HideTime = true;
                }

                var transfer = renewOrders.OrderByDescending(x => x.ID).FirstOrDefault(x => x.NewCellarID == item.ID && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange));
                if (transfer != null && (item.CellarStatus == CellarStatus.UnDeposit || item.CellarStatus == CellarStatus.Transfer || item.CellarStatus == CellarStatus.Customing || item.CellarStatus == CellarStatus.UnCustom))
                {
                    wineCellarSModel.HideTime = false;
                }
                //如酒窖状态为未寄存的状态则都不展示按钮，主要是转库 后还没有审核的流程
                if (item.CellarStatus == CellarStatus.UnDeposit || item.CellarStatus == CellarStatus.UnCustom || item.CellarStatus == CellarStatus.Customing)
                {
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CanChangeCellar = false;
                    wineCellarSModel.CanCharge = false;
                    wineCellarSModel.CanGift = false;
                    //wineCellarSModel.CellarStatusDesc = "转库中";
                    wineCellarSModel.HideTime = true;
                }
                if (item.CellarStatus == CellarStatus.UnDeposit && customOrder.OrderDepositStatus != OrderDepositStatusEnum.MakingTag)
                {
                    wineCellarSModel.CanGift = true;
                }

                if (renewOrders.Any(x => x.NewCellarID == item.ID && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.ReOrderStatus == ReOrderStatus.UnPay))
                {
                    wineCellarSModel.CanDelivery = false;
                    //wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanChangeCellar = false;
                }

                if (item.Quantity == 0)
                {
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanCharge = false;
                    wineCellarSModel.CanChangeCellar = false;
                }

                //无时间则不展示
                if (!wineCellarSModel.StartTime.HasValue)
                {
                    wineCellarSModel.HideTime = true;
                }
                var transfers = orderTransfers.OrderByDescending(x => x.ID).Where(x => x.CellarID == item.ID).ToList();
                if (transfers.Count > 0)
                {
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanCharge = false;
                    wineCellarSModel.CanChangeCellar = false;
                }

                var unpayRenewOrder = renewOrders.FirstOrDefault(x => x.ReOrderStatus == ReOrderStatus.UnPay && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.NewCellarID == item.ID);
                wineCellarSModel.ChangeUnPay = unpayRenewOrder != null;
                wineCellarSModel.ChangeTime = unpayRenewOrder?.CreateTime;
                if (unpayRenewOrder != null) { wineCellarSModel.ChangeTime = unpayRenewOrder.CreateTime.AddMinutes(15); }
                wineCellarSModel.ReOrderNo = unpayRenewOrder?.ReOrderNo ?? "";
                wineCellarSModel.PayOrderId = unpayRenewOrder?.PayOrderNo ?? "";
                if (wineCellarSModel.ChangeUnPay)
                {
                    wineCellarSModel.CellarStatusDesc = "转库待支付";
                    wineCellarSModel.HideTime = false;
                }
                //过期处理
                if (wineCellarSModel.CellarStatus == CellarStatus.Depositing && wineCellarSModel.ExpireTime.HasValue && wineCellarSModel.ExpireTime.Value < DateTime.Now)
                {
                    wineCellarSModel.HideTime = true;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanCharge = true;
                    wineCellarSModel.CanChangeCellar = false;
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CellarStatusDesc = "已过期";
                }
                //达到回收时间
                if (wineCellarSModel.CellarStatus == CellarStatus.Depositing && wineCellarSModel.RecycleTime.HasValue && wineCellarSModel.RecycleTime < DateTime.Now)
                {
                    wineCellarSModel.HideTime = true;
                    wineCellarSModel.CanGift = false;
                    wineCellarSModel.CanCharge = false;
                    wineCellarSModel.CanChangeCellar = false;
                    wineCellarSModel.CanDelivery = false;
                    wineCellarSModel.CellarStatusDesc = "已回收";
                }
                var key = $"{orderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{orderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key) && cellarCustomizeDetails.Count==0)
                {
                    string bottleType = orderCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                    wineCellarSModel.Photo =CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key],bottleType, wineCellarSModel.Photo);
                }
                if (cellarCustomizeDetails.Count > 0)
                {
                    var _wineLable = cellarCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
                    wineCellarSModel.WineLabel = _wineLable?.Property2 ?? "";
                    key = $"{cellarCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{cellarCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                    if (prePhotos.ContainsKey(key))
                    {
                        string bottleType = cellarCustomizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                        wineCellarSModel.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key], bottleType, wineCellarSModel.Photo);
                    }
                }
                if (SkuGuidePriceDict.ContainsKey(item.COrderDetailID))
                {
                    wineCellarSModel.ShowGuidePrice = SkuGuidePriceDict[item.COrderDetailID] > 0 ? true : false;
                    wineCellarSModel.GuidePrice = SkuGuidePriceDict[item.COrderDetailID];
                }
                data.WineCellars.Add(wineCellarSModel);
                #endregion
            }

            res.Data = data;
            return res;

        }


        /// <summary>
        /// 获取指导价
        /// </summary>
        /// <param name="orderList"></param>
        /// <param name="orderDetailList"></param>
        /// <returns></returns>
        private Dictionary<long, decimal> GetSkuGuidePrice(List<CustomOrder> orderList, List<CustomOrderDetail> orderDetailList)
        {
            var orderIds = orderList.Select(x => x.ID).ToList();
            var skuIds = orderDetailList.Select(x => x.PropertyValueIds).Distinct().ToList();
            var orderDetailIDs = orderDetailList.Select(x => x.ID).ToList();
            var orderSkuList = CustomOrderSkuRep.GetList(x => orderIds.Contains(x.COrderID) && orderDetailIDs.Contains(x.COrderDetailID));
            Dictionary<long, decimal> dict = new Dictionary<long, decimal>();
            if (orderSkuList.Count == 0)
            {
                return dict;
            }
            //List<Tuple<long, string>> batchs = new List<Tuple<long, string>>();
            Dictionary<long, string> batchDict = new Dictionary<long, string>();
            foreach (var orderSku in orderSkuList)
            {
                if (batchDict.ContainsKey(orderSku.COrderDetailID)) { continue; }
                var batch = orderSku.BarCode.Substring(0, orderSku.BarCode.Length - 4);
                batch = batch.Substring(batch.Length - 3, 3);
                batchDict.Add(orderSku.COrderDetailID, batch);
                //batchs.Add(new Tuple<long, string>(orderSku.COrderDetailID, batch));
            }
            List<string> batchList = batchDict.Select(x => x.Value).Distinct().ToList();
            string dateStr = DateTime.Now.AddDays(-1).ToString("yyyyMMdd");
            using (UnitOfWork work = new UnitOfWork())
            {
                var skuPriceDailyList = work.SkuPriceDailyRep.GetList(x => skuIds.Contains(x.SkuID) && batchList.Contains(x.Batch) && x.DateStr == dateStr).ToList();
                if (skuPriceDailyList.Count == 0)
                {
                    return dict;
                }

                foreach (var item in orderDetailList)
                {
                    if (!batchDict.ContainsKey(item.ID)) { continue; }
                    long.TryParse(item.PropertyValueIds.Split(',')[0], out long winebodyId);
                    var list = skuPriceDailyList.Where(x => x.WineBodyID == winebodyId && x.Batch == batchDict[item.ID]).ToList();
                    //取最高的价格
                    if (list.Count > 0)
                    {
                        var saleQty = list.Sum(t => (int?)t.SaleQty) ?? 0;
                        var depositQty = list.Sum(t => (int?)t.DepositQty) ?? 0;
                        var depositRate = BatchHelper.GetDepositRate(saleQty, depositQty);
                        var batchOver = list.Exists(x => x.SalePrice != x.GuidePrice);
                        var guidePrice = BatchHelper.GetGuidePrice(batchOver, list.FirstOrDefault().SalePrice, depositRate);
                        dict.Add(item.ID, guidePrice);
                    }
                }
            }
            return dict;
        }


        /// <summary>
        /// 获取酒窖状态
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="deliveryList"></param>
        /// <param name="giftRecordList"></param>
        /// <returns></returns>
        private string GetCellarStatusDesc(WineCellar wineCellar, List<CellarDeliveryDetail> deliveryList, List<GiftRecord> giftRecordList, List<RenewOrder> renewOrders, List<CustomOrderTransfer> orderTransfers)
        {
            var strList = new List<string>();
            if (wineCellar.CellarStatus == CellarStatus.Depositing)
            {
                strList.Add("储存中");
            }
            if (wineCellar.CellarStatus == CellarStatus.Customing || wineCellar.CellarStatus == CellarStatus.UnCustom)
            {
                return wineCellar.CellarStatus.GetDescription();
            }
            var renOrders = renewOrders.Where(x => x.CellarID == wineCellar.ID && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange)).ToList();
            var transfers = orderTransfers.OrderByDescending(x => x.ID).Where(x => x.CellarID == wineCellar.ID).ToList();
            var deliveryData = deliveryList.Where(x => x.CellarID == wineCellar.ID).ToList();
            var giftRecordData = giftRecordList.Where(x => x.CellarID == wineCellar.ID).ToList();
            if (transfers.Count == 0 && giftRecordData.Count == 0 && deliveryData.Count == 0 &&
                (wineCellar.CellarStatus == CellarStatus.UnDeposit || wineCellar.CellarStatus == CellarStatus.Transfer || wineCellar.CellarStatus == CellarStatus.Customing || wineCellar.CellarStatus == CellarStatus.UnCustom))
            {
                return "储存中";
            }
            if (transfers.Count > 0)
            {
                strList.Add("转库中");
            }
            if (transfers.Count == 0 && wineCellar.CellarStatus == CellarStatus.UnDeposit)
            {
                return "定制中";
            }

            if (deliveryData.Count > 0 && deliveryData.Count(x => x.DeliveryStatus != CDeliveryStatus.SendSuccess) == 0)
            {
                strList.Add("已发货");
            }
            if (giftRecordData.Count(x => x.GiftStatus == GiftStatus.Request) > 0) { strList.Add("转赠中"); }
            //全部转赠
            if (deliveryData.Count == 0 && giftRecordData.Count > 0 && (wineCellar.Quantity) == 0)
            {
                strList.Add(giftRecordData.Any(x => x.GiftStatus == GiftStatus.Received) ? "已转赠" : "转赠中");
            }
            //全部寄送
            else if (giftRecordData.Count == 0 && deliveryData.Count > 0 && (wineCellar.Quantity == 0))
            {
                strList.Add(deliveryData.Any(x => x.DeliveryStatus == CDeliveryStatus.SendSuccess) ? "已完成" : "寄送中");
            }
            else if (deliveryData.Count(x => x.DeliveryStatus != CDeliveryStatus.SendSuccess && x.DeliveryStatus != CDeliveryStatus.Complete) > 0)
            {
                strList.Add("寄送中");
            }
            strList = strList.Distinct().ToList();
            if (strList.Count == 0 && renOrders.Count > 0)
            {
                if (renOrders.All(x => x.ReOrderStatus == ReOrderStatus.Complete || x.ReOrderStatus == ReOrderStatus.Canceled)) { strList.Add("已转库"); }
            }
            //若订单已完成 则只展示已完成
            if (strList.Contains("已完成")) { strList = new List<string>() { "已完成" }; }
            return string.Join("/", strList);
        }

        /// <summary>
        /// 获取酒窖详情
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetWineCellarDetailModel> GetCellarDetail(long mid, long uid, GetCellarRequest request)
        {
            var res = new ResponseModel<GetWineCellarDetailModel>();

            GetWineCellarDetailModel data = new GetWineCellarDetailModel();

            WineCellar item = WineCellarBusiness.GetInstance.getByID(request.ID, mid, uid);
            if (item == null) { return res; }

            CustomOrder cOrder = CustomOrderBusiness.GetInstance.GetCustomOrder(item.COrderID);
            CustomOrderDetail cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(item.COrderDetailID);
            List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(item.COrderID, item.COrderDetailID);
            List<CellarCustomizeDetail> cellarCustomizeList = CustomBusiness.GetInstance.GetCellarCustomizeList(item.MallID, item.ID);
            List<OrderDeposit> orderDeposits = CustomOrderBusiness.GetInstance.getOrderDeposits(cOrder.ID, item.COrderDetailID);
            ShoppingMall.Entity.Photo photo = PhotoBusiness.GetInstance.GetPhotos(cOrderDetail.ProductID, PhotoType.ProductPhoto).FirstOrDefault();
            List<long> cellarIds = new List<long>() { item.ID };
            var orderTransfers = WineCellarBusiness.GetInstance.GetTransfers(cellarIds);
            //获取所有的寄送明细、转赠记录
            var deliverys = WineCellarBusiness.GetInstance.GetCellarDeliveryDetails(item.ID, mid);
            var giftRecords = GiftBusiness.GetInstance.GetGiftRecord(item.ID);
            var renewOrders = WineCellarBusiness.GetInstance.GetRenewOrders(item.ID, item.MallID, item.UID);
            #region 拼接数据返回
            if (cOrder == null || cOrderDetail == null) { return res; }
            WineCellarSModel wineCellarSModel = new WineCellarSModel();

            wineCellarSModel.ID = item.ID;
            wineCellarSModel.ShopID = item.ShopID;
            wineCellarSModel.CellarNo = item.CellarNo;
            wineCellarSModel.DepositID = item.DepositID;
            wineCellarSModel.DUniqueID = item.DUniqueID;
            wineCellarSModel.COrderID = item.COrderID;
            wineCellarSModel.COrderDetailID = item.COrderDetailID;
            wineCellarSModel.StartTime = item.StartTime;

            wineCellarSModel.ExpireTime = item.ExpireTime;
            wineCellarSModel.LastPayTime = item.LastPayTime;
            wineCellarSModel.RecycleTime = item.RecycleTime;
            wineCellarSModel.StartChargeTime = item.StartChargeTime;
            wineCellarSModel.Quantity = item.Quantity;
            wineCellarSModel.CellarStatus = item.CellarStatus;
            wineCellarSModel.CellarStatusDesc = GetCellarStatusDesc(item, deliverys, giftRecords, renewOrders, orderTransfers);
            wineCellarSModel.IsGift = item.IsGift;
            wineCellarSModel.ActType = item.ActType;

            wineCellarSModel.ProductName = cOrderDetail.ProductName;
            wineCellarSModel.ProductID = cOrderDetail.ProductID;
            wineCellarSModel.PropertyValueNames = cOrderDetail.PropertyValueNames;

            var valueNames = cOrderDetail.PropertyValueNames.Split(',');
            wineCellarSModel.PropertyValueName1 = valueNames.Length >= 1 ? valueNames[0] : "";
            wineCellarSModel.PropertyValueName2 = valueNames.Length >= 2 ? valueNames[1] : "";
            var valueIds = cOrderDetail.PropertyValueIds.Split(',');
            wineCellarSModel.Property1ValueID = valueIds.Length >= 1 ? long.Parse(valueIds[0]) : 0;
            wineCellarSModel.Property2ValueID = valueIds.Length >= 2 ? long.Parse(valueIds[1]) : 0;

            var depositConfig = orderDeposits.FirstOrDefault(x => x.COrderDetailID == item.COrderDetailID);
            wineCellarSModel.DepositName = item.DepositName;

            //获取定制配置
            GetCustomiz(cOrder, request, wineCellarSModel, customizeList, cellarCustomizeList);

            Dictionary<string, Tuple<string,string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(mid, new List<long> { wineCellarSModel.WineLabelId }, new List<long> { wineCellarSModel.WineLabelBackId });

            //商品默认图片
            wineCellarSModel.Photo = photo?.Url;
            wineCellarSModel.SalePrice = cOrderDetail.OrlSalePrice;
            wineCellarSModel.SalePoints = cOrderDetail.OrlSalePoint;
            var deliveryQuantity = deliverys.Where(x => x.CellarID == item.ID).Sum(x => x.Quantity);
            var giftQuantity = giftRecords.Where(x => x.CellarID == item.ID).Sum(x => x.Quantity);
            var renewOrderList = renewOrders.Where(x => (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.CellarID == item.ID && x.ReOrderStatus != ReOrderStatus.Canceled);
            wineCellarSModel.TransferNum = renewOrderList.Sum(x => x.Quantity);
            wineCellarSModel.SubTotalPrice = Convert.ToDouble(Math.Floor(Convert.ToDecimal(cOrderDetail.TotalPrice) * 100 * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum) / cOrderDetail.Quantity) / 100);
            wineCellarSModel.SubTotalPoints = Convert.ToDouble(Math.Floor(Convert.ToDecimal(cOrderDetail.TotalPoints) * 100 * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum) / cOrderDetail.Quantity) / 100);
            if (item.IsGift)
            {
                wineCellarSModel.SubTotalPrice = Convert.ToDouble(Convert.ToDecimal(cOrderDetail.OrlSalePrice * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum)));
                wineCellarSModel.SubTotalPoints = Convert.ToDouble(Convert.ToDecimal(cOrderDetail.OrlSalePoint * (item.Quantity + giftQuantity + deliveryQuantity + wineCellarSModel.TransferNum)));
            }
            wineCellarSModel.ServiceFee = item.DepositFee;
            wineCellarSModel.CanCharge = item.StartChargeTime.HasValue && item.StartChargeTime.Value <= DateTime.Now
                    && item.ExpireTime.HasValue && item.ExpireTime.Value >= DateTime.Now;
            wineCellarSModel.IsRecycled = item.RecycleTime < DateTime.Now;

            wineCellarSModel.DeliveryNum = deliverys.Sum(x => x.Quantity);
            wineCellarSModel.GiftNum = giftRecords.Sum(x => x.Quantity);
            wineCellarSModel.GiftedNum = giftRecords.Where(x => x.GiftStatus == GiftStatus.Received).Sum(x => x.Quantity);
            wineCellarSModel.GiftingNum = giftRecords.Where(x => x.GiftStatus == GiftStatus.Request).Sum(x => x.Quantity);
            wineCellarSModel.ActType = item.ActType;

            if (renewOrders.Any(x => x.OrderType == RenewOrderType.Change && (x.ReOrderStatus == ReOrderStatus.Paid || x.ReOrderStatus == ReOrderStatus.UnPay)))
            {
                wineCellarSModel.CanDelivery = false;
                wineCellarSModel.CanGift = false;
                wineCellarSModel.CanChangeCellar = false;
            }

            data.wineCellar = wineCellarSModel;

            if (request.IsSend)
            {
                wineCellarSModel.Quantity = item.Quantity;
                var userAddress = OrderBusiness.GetInstance.GetUserAddressByDefault(false, request.AddrID, uid);
                if (userAddress != null)
                {
                    data.UserAddressModel = ModelConverter.ConvertObject<UserAddress, OrderConfirmUserAddressSModel>(userAddress);
                }
            }

            var unpayRenewOrder = renewOrders.FirstOrDefault(x => x.ReOrderStatus == ReOrderStatus.UnPay && (x.OrderType == RenewOrderType.Change || x.OrderType == RenewOrderType.PartChange) && x.CellarID == item.ID);
            wineCellarSModel.ChangeUnPay = unpayRenewOrder != null;
            wineCellarSModel.ChangeTime = unpayRenewOrder?.CreateTime;
            wineCellarSModel.ReOrderNo = unpayRenewOrder?.ReOrderNo ?? "";
            wineCellarSModel.PayOrderId = unpayRenewOrder?.PayOrderNo ?? "";
            //如酒窖状态为未寄存的状态则都不展示按钮，主要是转库 后还没有审核的流程
            //if (item.CellarStatus == CellarStatus.UnDeposit)
            //{
            //    wineCellarSModel.CellarStatusDesc = "转库中";
            //}

            if (wineCellarSModel.ChangeUnPay)
            {
                wineCellarSModel.CellarStatusDesc = "转库待支付";
            }
            #endregion

            if (!wineCellarSModel.StartTime.HasValue)
            {
                wineCellarSModel.HideTime = true;
            }
            //过期处理
            if (wineCellarSModel.CellarStatus == CellarStatus.Depositing && wineCellarSModel.ExpireTime.HasValue && wineCellarSModel.ExpireTime.Value < DateTime.Now)
            {
                wineCellarSModel.HideTime = true;
                wineCellarSModel.CanGift = false;
                wineCellarSModel.CanCharge = true;
                wineCellarSModel.CanChangeCellar = false;
                wineCellarSModel.CanDelivery = false;
                wineCellarSModel.CellarStatusDesc = "已过期";
            }
            //达到回收时间
            if (wineCellarSModel.CellarStatus == CellarStatus.Depositing && wineCellarSModel.RecycleTime.HasValue && wineCellarSModel.RecycleTime < DateTime.Now)
            {
                wineCellarSModel.HideTime = true;
                wineCellarSModel.CanGift = false;
                wineCellarSModel.CanCharge = false;
                wineCellarSModel.CanChangeCellar = false;
                wineCellarSModel.CanDelivery = false;
                wineCellarSModel.CellarStatusDesc = "已回收";
            }

            var key = $"{ wineCellarSModel.WineLabelId}_{ wineCellarSModel.WineLabelBackId}";
            if (prePhotos.ContainsKey(key))
            {
                wineCellarSModel.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key],wineCellarSModel.BottleType, wineCellarSModel.Photo);
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var order = work.OrderRep.Get(x => x.ID == cOrder.OrderID);
                wineCellarSModel.OrderTime = order.CreateTime;
                wineCellarSModel.OrderNo = order.OrderNo;
            }
            var transfers = orderTransfers.OrderByDescending(x => x.ID).Where(x => x.CellarID == wineCellarSModel.ID).ToList();
            //仅待定制 与 储存中 可以修改定制信息
            wineCellarSModel.CanUpdCustomize = transfers.Count == 0 && cOrder.ActType == ActTypeEnum.Normal && (cOrder.COrderStatus == COrderStatus.UnCustom || cOrder.COrderStatus == COrderStatus.Deposit) && wineCellarSModel.Quantity > 0;

            //若再免费期间转库，需要前端给用户提示
            if (item.FreeDuration > 0 && item.StartTime.HasValue && DateTime.Now < item.StartTime.Value.AddMonths((int)item.FreeDuration))
            {
                wineCellarSModel.FreeTips = true;
            }
            res.Data = data;
            return res;
        }

        /// <summary>
        /// 获取配置
        /// </summary>
        /// <param name="wineCellarSModel"></param>
        /// <param name="customizeList"></param>
        private void GetCustomiz(CustomOrder cOrder, GetCellarRequest request, WineCellarSModel wineCellarSModel, List<OrderCustomizeDetail> customizeList, List<CellarCustomizeDetail> cellarCustomizeList)
        {
            if (cellarCustomizeList.Count > 0)
            {
                GetCustomizByCellar(cOrder, request, wineCellarSModel, cellarCustomizeList);
            }
            else
            {
                GetCustomizByOrder(cOrder, request, wineCellarSModel, customizeList);
            }

        }

        /// <summary>
        ///  根据订单定制信息获取
        /// </summary>
        /// <param name="cOrder"></param>
        /// <param name="request"></param>
        /// <param name="wineCellarSModel"></param>
        /// <param name="customizeList"></param>
        private void GetCustomizByOrder(CustomOrder cOrder, GetCellarRequest request, WineCellarSModel wineCellarSModel, List<OrderCustomizeDetail> customizeList)
        {
            var wineLabelBack = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            if (request.IsSend && request.Customize != null)
            {
                wineCellarSModel.WineLabelId = request?.Customize?.WineLabelId ?? 0;
                wineCellarSModel.WineWishId = request?.Customize?.WineWishId ?? 0;
                wineCellarSModel.WineLabelBackId = request?.Customize?.WineLabelBackId ?? 0;
                wineCellarSModel.WishTitle = request?.Customize?.WishTitle ?? "";
                wineCellarSModel.WishSubTitle = request?.Customize?.WishSubTitle ?? "";
                wineCellarSModel.WTFont = request?.Customize?.WTFont ?? "";
                wineCellarSModel.WCFont = request?.Customize?.WCFont ?? "";
                wineCellarSModel.WCFontSize = request?.Customize?.WCFontSize ?? "";
                wineCellarSModel.TitleImg = request?.Customize?.TitleImg ?? "";
                wineCellarSModel.ContentImg = request?.Customize?.ContentImg ?? "";
                wineCellarSModel.TitleID = request?.Customize?.TitleConfigID ?? 0;
                wineCellarSModel.TitleTemplateID = request?.Customize?.TemplateConfigID ?? 0;
                var newCustomizeList = CustomConfigRep.GetList(x => x.ProductID == wineCellarSModel.ProductID && x.Status == Mc.Mall.Enum.Status.Normal);
                if (request.Customize.TitleConfigID > 0)
                {
                    newCustomizeList = CustomOrderBusiness.GetInstance.GetCustomConfigsByTitleIds(cOrder.MallID, new List<long> { request.Customize.TitleConfigID });
                }
                if (wineLabelBack.CustomConfigID == wineCellarSModel.WineLabelBackId)
                {
                    wineCellarSModel.WineLabel = wineLabelBack?.Property2 ?? "";
                    wineCellarSModel.WineLabelBackImg = wineLabelBack?.Photo1 ?? "";
                }
                else
                {
                    var newWineLabelBack = newCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack
                      && x.ID == wineCellarSModel.WineLabelBackId);
                    wineCellarSModel.WineLabel = newWineLabelBack?.Property2;
                    wineCellarSModel.WineLabelBackImg = newWineLabelBack?.Photo1;
                }

                var wineLabel = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
                if (wineLabel.CustomConfigID == request.Customize.WineLabelId)
                {
                    wineCellarSModel.WineLabelImg = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.Photo1 ?? "";
                }
                else
                {
                    wineCellarSModel.WineLabelImg = newCustomizeList.FirstOrDefault(x => x.ID == wineCellarSModel.WineLabelId)?.Photo1 ?? "";
                }
                wineCellarSModel.WineBodyImg = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Photo1 ?? "";
                wineCellarSModel.RelishImg = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Relish)?.Photo1 ?? "";
                wineCellarSModel.BottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
                return;
            }

            wineCellarSModel.WineLabel = wineLabelBack?.Property2 ?? "";
            wineCellarSModel.WineLabelBackId = wineLabelBack?.CustomConfigID ?? 0;
            var wishes = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            wineCellarSModel.WishTitle = wishes != null ? wishes.Property1 : "";
            wineCellarSModel.WishSubTitle = wishes != null ? wishes.Property2 : "";
            wineCellarSModel.WineWishId = wishes?.CustomConfigID ?? 0;
            var label = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            wineCellarSModel.WineLabelId = label?.CustomConfigID ?? 0;
            wineCellarSModel.WTFont = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Typeface;
            wineCellarSModel.WCFont = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Typeface;
            wineCellarSModel.WCFontSize = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Size;
            wineCellarSModel.WCTextAlign = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.TextAlign;
            wineCellarSModel.WCVerticalAlign = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.VerticalAlign;
            wineCellarSModel.WineTitlePreImg = wishes.Photo1;
            wineCellarSModel.WinesContentPreImg = wishes.Photo2;
            wineCellarSModel.TitleImg = wishes.Photo1;
            wineCellarSModel.ContentImg = wishes.Photo2;
            wineCellarSModel.BottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4??BottleType.liquor.ToString();
            if (cOrder.ActType == ActTypeEnum.Normal)
            {
                var photos = CustomPhotoRep.GetList(x => x.RID == wishes.COrderDetailID && (x.Type == CustomPhotoType.Order_WishContent || x.Type == CustomPhotoType.Order_WishTitle));
                wineCellarSModel.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
                wineCellarSModel.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";
                wineCellarSModel.WineTitlePreImg = wineCellarSModel.TitleImg;
                wineCellarSModel.WinesContentPreImg = wineCellarSModel.ContentImg;
            }
            wineCellarSModel.TitleID = label?.TitleConfigID ?? 0;
            wineCellarSModel.TitleTemplateID = label?.TitleTemplateID ?? 0;
        }

        /// <summary>
        /// 根据酒窖单定制信息获取
        /// </summary>
        /// <param name="cOrder"></param>
        /// <param name="request"></param>
        /// <param name="wineCellarSModel"></param>
        /// <param name="cellarCustomizeList"></param>
        private void GetCustomizByCellar(CustomOrder cOrder, GetCellarRequest request, WineCellarSModel wineCellarSModel, List<CellarCustomizeDetail> cellarCustomizeList)
        {
            var wineLabelBack = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            if (request.IsSend && request.Customize != null)
            {
                wineCellarSModel.WineLabelId = request?.Customize?.WineLabelId ?? 0;
                wineCellarSModel.WineWishId = request?.Customize?.WineWishId ?? 0;
                wineCellarSModel.WineLabelBackId = request?.Customize?.WineLabelBackId ?? 0;
                wineCellarSModel.WishTitle = request?.Customize?.WishTitle ?? "";
                wineCellarSModel.WishSubTitle = request?.Customize?.WishSubTitle ?? "";
                wineCellarSModel.WTFont = request?.Customize?.WTFont ?? "";
                wineCellarSModel.WCFont = request?.Customize?.WCFont ?? "";
                wineCellarSModel.WCFontSize = request?.Customize?.WCFontSize ?? "";
                wineCellarSModel.TitleImg = request?.Customize?.TitleImg ?? "";
                wineCellarSModel.ContentImg = request?.Customize?.ContentImg ?? "";
                wineCellarSModel.TitleID = request?.Customize?.TitleConfigID ?? 0;
                wineCellarSModel.TitleTemplateID = request?.Customize?.TemplateConfigID ?? 0;
                var newCustomizeList = CustomConfigRep.GetList(x => x.ProductID == wineCellarSModel.ProductID && x.Status == Mc.Mall.Enum.Status.Normal);
                if (request.Customize.TitleConfigID > 0)
                {
                    newCustomizeList = CustomOrderBusiness.GetInstance.GetCustomConfigsByTitleIds(cOrder.MallID, new List<long> { request.Customize.TitleConfigID });
                }
                if (wineLabelBack.CustomConfigID == wineCellarSModel.WineLabelBackId)
                {
                    wineCellarSModel.WineLabel = wineLabelBack?.Property2 ?? "";
                    wineCellarSModel.WineLabelBackImg = wineLabelBack?.Photo1 ?? "";
                }
                else
                {
                    var newWineLabelBack = newCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack
                      && x.ID == wineCellarSModel.WineLabelBackId);
                    wineCellarSModel.WineLabel = newWineLabelBack?.Property2;
                    wineCellarSModel.WineLabelBackImg = newWineLabelBack?.Photo1;
                }

                var wineLabel = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
                if (wineLabel.CustomConfigID == request.Customize.WineLabelId)
                {
                    wineCellarSModel.WineLabelImg = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.Photo1 ?? "";
                }
                else
                {
                    wineCellarSModel.WineLabelImg = newCustomizeList.FirstOrDefault(x => x.ID == wineCellarSModel.WineLabelId)?.Photo1 ?? "";
                }
                wineCellarSModel.WineBodyImg = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Photo1 ?? "";
                wineCellarSModel.RelishImg = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.Relish)?.Photo1 ?? "";
                wineCellarSModel.BottleType = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
                return;
            }

            wineCellarSModel.WineLabel = wineLabelBack?.Property2 ?? "";
            wineCellarSModel.WineLabelBackId = wineLabelBack?.CustomConfigID ?? 0;
            var wishes = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            wineCellarSModel.WishTitle = wishes != null ? wishes.Property1 : "";
            wineCellarSModel.WishSubTitle = wishes != null ? wishes.Property2 : "";
            wineCellarSModel.WineWishId = wishes?.CustomConfigID ?? 0;
            var label = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            wineCellarSModel.WineLabelId = label?.CustomConfigID ?? 0;
            wineCellarSModel.WTFont = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Typeface;
            wineCellarSModel.WCFont = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Typeface;
            wineCellarSModel.WCFontSize = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.Size;
            wineCellarSModel.WCTextAlign = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.TextAlign;
            wineCellarSModel.WCVerticalAlign = wishes.FontAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes)?.VerticalAlign;
            wineCellarSModel.WineTitlePreImg = wishes.Photo1;
            wineCellarSModel.WinesContentPreImg = wishes.Photo2;
            wineCellarSModel.TitleImg = wishes.Photo1;
            wineCellarSModel.ContentImg = wishes.Photo2;
            wineCellarSModel.BottleType = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? BottleType.liquor.ToString();
            if (cOrder.ActType == ActTypeEnum.Normal)
            {
                var photos = CustomPhotoRep.GetList(x => x.RID == wineCellarSModel.ID && (x.Type == CustomPhotoType.Cellar_WishContent || x.Type == CustomPhotoType.Cellar_WishTitle));
                wineCellarSModel.TitleImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishTitle)?.Url ?? "";
                wineCellarSModel.ContentImg = photos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishContent)?.Url ?? "";
                wineCellarSModel.WineTitlePreImg = wineCellarSModel.TitleImg;
                wineCellarSModel.WinesContentPreImg = wineCellarSModel.ContentImg;
            }

            wineCellarSModel.TitleID = label?.TitleConfigID ?? 0;
            wineCellarSModel.TitleTemplateID = label?.TitleTemplateID ?? 0;
        }

        /// <summary>
        /// 获取续费记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<RenewOrderSModel>> GetRenewOrders(long mallID, long uid, GetCellarDetailRequest request)
        {
            var response = new ResponseModel<List<RenewOrderSModel>>() { Data = new List<RenewOrderSModel>() };

            var items = WineCellarBusiness.GetInstance.GetRenewOrders(request.ID, mallID, uid, new List<RenewOrderType>() { RenewOrderType.Renew });

            if (items != null && items.Count > 0)
            {
                response.Data = ModelConverter.ConvertObject<List<RenewOrder>, List<RenewOrderSModel>>(items);
            }

            return response;
        }

        /// <summary>
        /// 获取转库记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<ChangeOrderSModel>> GetChangeOrders(long mallID, long uid, GetCellarDetailRequest request)
        {
            var response = new ResponseModel<List<ChangeOrderSModel>>() { Data = new List<ChangeOrderSModel>() };

            var items = WineCellarBusiness.GetInstance.GetRenewOrderList(request.ID, mallID, uid, new List<RenewOrderType>() { RenewOrderType.Change, RenewOrderType.PartChange });
            if (items == null || items.Count == 0) { return response; }
            var cellarIds = items.SelectMany(x => new List<long> { x.CellarID, x.NewCellarID }).Distinct().ToList();
            var wineCellars = WineCellarBusiness.GetInstance.GetListByIds(mallID, cellarIds);
            foreach (var item in items)
            {
                var model = ModelConverter.ConvertObject<RenewOrder, ChangeOrderSModel>(item);
                model.DepositName = wineCellars.FirstOrDefault(x => x.ID == item.CellarID)?.DepositName;
                model.NewDepositName = wineCellars.FirstOrDefault(x => x.ID == item.NewCellarID)?.DepositName;
                if (item.StartTime.HasValue)
                {
                    var timeSpan = item.CreateTime - item.StartTime.Value;
                    int totalDays = (int)Math.Floor(timeSpan.TotalDays);
                    model.DepositDuration = $"{totalDays}天{timeSpan.Hours}时{timeSpan.Minutes}分{timeSpan.Seconds}";
                }
                response.Data.Add(model);
            }
            return response;
        }


        /// <summary>
        /// 获取寄送记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<List<CellarDeliveryDetailSModel>> GetDeliveries(long mallID, long uid, GetCellarDetailRequest request)
        {
            var response = new ResponseModel<List<CellarDeliveryDetailSModel>>()
            {
                Data = new List<CellarDeliveryDetailSModel>()
            };
            var wineCellar = WineCellarBusiness.GetInstance.getByID(request.ID, mallID, uid);
            if (wineCellar == null)
            {
                response.Code = Code.CodeEnum.Error;
                response.Message = "数据不存在";
                return response;
            }
            var items = WineCellarBusiness.GetInstance.GetCellarDeliveryDetails(request.ID, mallID);
            if (items != null && items.Count > 0)
            {
                response.Data = ModelConverter.ConvertObject<List<CellarDeliveryDetail>, List<CellarDeliveryDetailSModel>>(items);
                var corderDetailIds = items.Select(x => x.COrderDetailID).Distinct().ToList();
                var corderDatails = CustomOrderBusiness.GetInstance.GetCustomOrderDetails(corderDetailIds);
                var deliveryIds = items.Select(x => x.ID).ToList();
                var customizeList = CustomDeliveryBusiness.GetInstance.GetCustomizeList(deliveryIds, CustomizeDetailTypeEnum.CellarDelivery);
                var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(mallID, deliveryIds, new List<CustomPhotoType> { CustomPhotoType.Delivery_WishTitle, CustomPhotoType.Delivery_WishContent });
                var customOrders = CustomOrderBusiness.GetInstance.GetCustomOrders(corderDatails.Select(x => x.COrderID).Distinct().ToList());
                foreach (var item in response.Data)
                {
                    var cDeliveryStatus = (CDeliveryStatus)item.DeliveryStatus;
                    item.DeliveryStatusDesc = GetcDeliveryStatusName(cDeliveryStatus);
                    item.CanCancel = cDeliveryStatus == CDeliveryStatus.ToBeDelivered;
                    item.CanUpdCustomize = wineCellar.ActType == ActTypeEnum.Normal && cDeliveryStatus == CDeliveryStatus.ToBeDelivered;
                    item.CanUpdAddress = !deliveryTaskRep.ExistsNotFailByOrderAndMail(item.ID, 2);
                    GetCustomiz(item, customizeList.Where(x => x.RID == item.ID).ToList(), corderDatails, customOrders, customPhotos.Where(x => x.RID == item.ID).ToList());
                    if (cDeliveryStatus == CDeliveryStatus.SendingGoods || cDeliveryStatus == CDeliveryStatus.SendSuccess)
                    {
                        item.DeliveryStatus = 3;
                    }
                }
            }

            return response;
        }

        /// <summary>
        /// 获取定制信息
        /// </summary>
        /// <param name="item"></param>
        /// <param name="customizeList"></param>
        /// <param name="corderDatails"></param>
        /// <param name="customOrders"></param>
        /// <param name="customPhotos"></param>
        private void GetCustomiz(CellarDeliveryDetailSModel item, List<CellarCustomizeDetail> customizeList, List<CustomOrderDetail> corderDatails, List<CustomOrder> customOrders, List<CustomPhoto> customPhotos)
        {
            var orderDetail = corderDatails.FirstOrDefault(x => x.ID == item.COrderDetailID);
            item.WineBody = orderDetail?.PropertyValueNames.Split(',')[0] ?? "";
            item.Relish = orderDetail?.PropertyValueNames.Split(',')[1] ?? "";
            item.WinesLabelName = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
            var wishs = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            item.WinesTitle = wishs.Property1;
            item.WinesContent = wishs.Property2;
            item.WineTitlePreImg = wishs.Photo1;
            item.WinesContentPreImg = wishs.Photo2;
            var order = customOrders.FirstOrDefault(x => x.ID == orderDetail.COrderID);
            if (order.ActType == ActTypeEnum.Normal)
            {
                item.WineTitlePreImg = customPhotos.FirstOrDefault(x => x.RID == item.ID && x.Type == CustomPhotoType.Delivery_WishTitle)?.Url ?? "";
                item.WinesContentPreImg = customPhotos.FirstOrDefault(x => x.RID == item.ID && x.Type == CustomPhotoType.Delivery_WishContent)?.Url ?? "";
            }
        }

        /// <summary>
        /// 状态描述
        /// </summary>
        /// <param name="cDeliveryStatus"></param>
        /// <returns></returns>
        private string GetcDeliveryStatusName(CDeliveryStatus cDeliveryStatus)
        {
            var statusName = "定制中";
            switch (cDeliveryStatus)
            {
                case CDeliveryStatus.ToBeDelivered:
                    statusName = "待定制";
                    break;
                case CDeliveryStatus.InDelivery:
                case CDeliveryStatus.MakeTag:
                case CDeliveryStatus.MakingTag:
                case CDeliveryStatus.PasteTag:
                case CDeliveryStatus.ToBeShipped:
                case CDeliveryStatus.SendGoods:
                    statusName = "待发货";
                    break;
                case CDeliveryStatus.SendingGoods:
                case CDeliveryStatus.SendFail:
                    break;
                case CDeliveryStatus.SendSuccess:
                case CDeliveryStatus.Complete:
                    statusName = "已完成";
                    break;
                default:
                    break;
            }
            return statusName;
        }


        /// <summary>
        /// 酒窖续费
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<CellarRenewModel> CellarRenew(CellarRenewRequest request, long mallID, long uid, string customCompletePay_Url)
        {
            var result = new ResponseModel<CellarRenewModel>();
            var user = UserBusiness.GetInstance.GetByUID(uid, mallID);
            if (request.CellarID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var wineCellar = WineCellarRep.Get(x => x.ID == request.CellarID && x.MallID == mallID);
            if (wineCellar == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "选择的窖藏方式不存在，请进行转库";
                return result;
            }

            var nowTime = DateTime.Now;
            if (wineCellar.LastPayTime > nowTime)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未到续费时间，不可以续费";
                return result;
            }
            if (wineCellar.RecycleTime <= nowTime)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前已经过了回收时间无法续费";
                return result;
            }
            var giftRecords = GiftBusiness.GetInstance.GetByCellarID(wineCellar.MallID, wineCellar.ID, wineCellar.UID);
            var giftingQuantity = giftRecords.Sum(x => x.Quantity);
            if (giftingQuantity + wineCellar.Quantity == 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前无储存数量，无需续费";
                return result;
            }
           
            var renewOrders = WineCellarBusiness.GetInstance.GetRenewOrders(wineCellar.ID, wineCellar.MallID, wineCellar.UID);

            var transfers = WineCellarBusiness.GetInstance.GetTransfers(renewOrders.Select(x => x.NewCellarID).ToList());
            if (transfers.Count() > 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前正在转库中，无法续费";
                return result;
            }

            ///转赠中 是可以续费的
            if (wineCellar.CellarStatus != CellarStatus.Depositing && wineCellar.CellarStatus != CellarStatus.Gifting)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "处理中，请稍后再试";
                return result;
            }
            if (request.RenewType == 0) { request.RenewType = CellarRenewTypeEnum.OneYear; }
            var res = WineCellarBusiness.GetInstance.CellarRenew(wineCellar, giftingQuantity, request.RenewType,user, customCompletePay_Url);
           
            result.Code = res.Code;
            result.Message = res.Message;
            result.Data = res.Data;
            return result;
        }

        /// <summary>
        /// 转库
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ResponseModel<CellarRenewModel>> CellarChange(CellarChangeRequest request, long mallID, long uid, string customCompletePay_Url)
        {
            var result = new ResponseModel<CellarRenewModel>();
            if (request.CellarID <= 0 || string.IsNullOrWhiteSpace(request.DepositUniqueID) || request.Quantity <= 0 || mallID <= 1000)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var wineCellar = WineCellarRep.Get(x => x.ID == request.CellarID && x.MallID == mallID);
            if (wineCellar == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "酒窖数据不存在";
                return result;
            }
            if (wineCellar.Quantity == 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前无储存数量，无需转库";
                return result;
            }
            var nowTime = DateTime.Now;
            if (wineCellar.RecycleTime <= nowTime)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前已经过了回收时间无法转库";
                return result;
            }
            if (wineCellar.ExpireTime <= DateTime.Now)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前酒窖单已过期，无法转库";
                return result;
            }
            if (wineCellar.DUniqueID == request.DepositUniqueID)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "与当前已有储存方式相同";
                return result;
            }
            if (wineCellar.CellarStatus != CellarStatus.Depositing)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "处理中，请稍后再试";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, mallID);
            var res = await WineCellarBusiness.GetInstance.CellarChange(request, wineCellar, user, customCompletePay_Url);
            result.Code = res.Code;
            result.Message = res.Message;
            result.Data = res.Data;
            return result;
        }

        #region 酒窖寄送时修改酒标 获取酒标相关信息

        /// <summary>
        /// 酒窖寄送修改酒标时 获取酒标信息
        /// </summary>
        /// <param name="requset"></param>
        /// <returns></returns>
        public ResponseModel<GetWineLabelResponse> GetWineLabel(WineCellarInfoRequest request, long uid)
        {
            var res = new ResponseModel<GetWineLabelResponse>();
            var actRes = GetActByCellarID(request, uid);
            if (actRes.Code != Code.CodeEnum.Success)
            {
                res.Code = actRes.Code;
                res.Message = actRes.Message;
                return res;
            }
            var act = actRes.Data;
            var wineLabelConfigs = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.WineLabel, CustomConfigType.WineLabelBack });

            GetWineLabelResponse data = new GetWineLabelResponse()
            {
                ID = act.ID,
                ProductID = act.ProductID,
                WineLabelList = new List<WineLabelAndBackSModel>(),
                WineLabelBackList = new List<WineLabelAndBackSModel>()
            };

            foreach (CustomConfig item in wineLabelConfigs)
            {
                WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
                _item.ID = item.ID;
                _item.Code = item.Property1;
                _item.Name = item.Property2;
                _item.Photo = item.Photo1;
                _item.Sort = item.Sort;

                if (item.Type == CustomConfigType.WineLabel)
                {
                    data.WineLabelList.Add(_item);
                }
                else if (item.Type == CustomConfigType.WineLabelBack)
                {
                    data.WineLabelBackList.Add(_item);
                }
            }

            res.Data = data;
            return res;
        }

        /// <summary>
        /// 根据酒窖ID获取定制配置活动
        /// </summary>
        /// <param name="requset"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private ResponseModel<CustomActivity> GetActByCellarID(WineCellarInfoRequest request, long uid)
        {
            var res = new ResponseModel<CustomActivity>();
            if (request.MallID <= 1000 || request.CellarID <= 0)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var wineCellar = WineCellarBusiness.GetInstance.getByID(request.CellarID, request.MallID, uid);
            if (wineCellar == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "参数错误";
                return res;
            }
            var cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(wineCellar.COrderDetailID);

            var act = CustomBusiness.GetInstance.GetActivityByProductID(request.MallID, cOrderDetail.ProductID);
            if (act == null)
            {
                res.Code = Code.CodeEnum.ParameterError;
                res.Message = "当前不可以调整";
                return res;
            }
            res.Data = act;
            return res;
        }

        /// <summary>
        /// 酒窖寄送修改寄语时 获取寄语信息
        /// </summary>
        /// <param name="requset"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<GetWishesResponse> GetWishes(WineCellarInfoRequest request, long uid)
        {

            var res = new ResponseModel<GetWishesResponse>();

            var actRes = GetActByCellarID(request, uid);
            if (actRes.Code != Code.CodeEnum.Success)
            {
                res.Code = actRes.Code;
                res.Message = actRes.Message;
                return res;
            }
            var act = actRes.Data;
            var wishesConfig = CustomBusiness.GetInstance.getConfigByType(act.ID, new List<CustomConfigType>() { CustomConfigType.Wishes }).FirstOrDefault();

            GetWishesResponse data = new GetWishesResponse()
            {
                ID = act.ID,
                ProductID = act.ProductID,
                Wishes = new WishesSModel()
                {
                    ID = wishesConfig.ID,
                    MainTitleExample = wishesConfig.Property1,
                    SubTitleExample = wishesConfig.Property2,
                    FrontEffectPhoto = wishesConfig.Photo1,
                    BackEffectPhoto = wishesConfig.Photo2,
                    SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wishesConfig.SizeAttr),
                    ColorAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<ColorAttributeSModel>>(wishesConfig.ColorAttr)
                }
            };

            res.Data = data;
            return res;
        }

        #endregion


        /// <summary>
        /// 取消转库接口
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel CancelCellarChange(CancelCellarChangeRequest request, long uid)
        {
            var result = new ResponseModel();
            if (request.MallID <= 1000 || string.IsNullOrWhiteSpace(request.ReOrderNo))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "用户token错误";
                return result;
            }
            var res = WineCellarBusiness.GetInstance.CancelCellarChange(request, user);
            result.Code = res.Code;
            result.Message = res.Message;
            return result;
        }

        /// <summary>
        /// 获取续费 弹框数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<CellarRenewDetailModel> CellarRenewDetail(CellarRenewRequest request, long mallID, long uid)
        {
            var result = new ResponseModel<CellarRenewDetailModel>();
            var user = UserBusiness.GetInstance.GetByUID(uid, mallID);
            if (request.CellarID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var wineCellar = WineCellarRep.Get(x => x.ID == request.CellarID && x.MallID == mallID);
            if (wineCellar == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "选择的窖藏方式不存在，请进行转库";
                return result;
            }

            var nowTime = DateTime.Now;
            if (wineCellar.LastPayTime > nowTime)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未到续费时间，不可以续费";
                return result;
            }
            if (wineCellar.RecycleTime <= nowTime)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前已经过了回收时间无法续费";
                return result;
            }

            var giftRecords = GiftBusiness.GetInstance.GetByCellarID(wineCellar.MallID, wineCellar.ID, wineCellar.UID);
            var giftingQuantity = giftRecords.Sum(x => x.Quantity);
            if (giftingQuantity + wineCellar.Quantity == 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前无储存数量，无需续费";
                return result;
            }

            var renewOrders = WineCellarBusiness.GetInstance.GetRenewOrders(wineCellar.ID, wineCellar.MallID, wineCellar.UID);

            var transfers = WineCellarBusiness.GetInstance.GetTransfers(renewOrders.Select(x => x.NewCellarID).ToList());
            if (transfers.Count() > 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前正在转库中，无法续费";
                return result;
            }

            ///转赠中 是可以续费的
            if (wineCellar.CellarStatus != CellarStatus.Depositing && wineCellar.CellarStatus != CellarStatus.Gifting)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "处理中，请稍后再试";
                return result;
            }

            var res = WineCellarBusiness.GetInstance.CellarRenewDetail(wineCellar, giftingQuantity);
            result.Code = res.Code;
            result.Message = res.Message;
            result.Data = res.Data;
            return result;
        }


        /// <summary>
        /// 获取酒窖单预览数据
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel<GetCellarPreDataModel> GetCellarPreData(GetCellarPreDataRequest request, long uid)
        {
            var result = new ResponseModel<GetCellarPreDataModel>();
            if (request.MallID <= 0 || request.CellarID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            var info = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (info == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "登录信息有误";
                return result;
            }
            var cellar = WineCellarBusiness.GetInstance.getByID(request.CellarID, request.MallID, uid);
            if (cellar == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误，未查询到相关记录";
                return result;
            }
            if (cellar.ActType == ActTypeEnum.Creation)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前不可修改";
                return result;
            }
            var model = CustomService.GetInstance.GetArguments(request.UniqueCode).Data;
            result = WineCellarBusiness.GetInstance.GetCellarPreData(cellar);
            if (model == null)
            {
                GetPreDataService.GetInstance.SaveCookie(result.Data);
                return result;
            }

            result.Data = UpdateCustomizeByRedis(request.MallID, result.Data, model);
            result.Data.UniqueCode = request.UniqueCode;
            return result;
        }

        private GetCellarPreDataModel UpdateCustomizeByRedis(long mallID, GetCellarPreDataModel data, GetArgumentsModel model)
        {
            data.TitleImg = model.TitleImg;
            data.ContentImg = model.ContentImg;
            data.WCFont = model.WCFont;
            data.WTFont = model.WTFont;
            data.WCFontSize = model.WCFontSize;
            data.Wishes.MainTitleExample = model.WishTitle;
            data.Wishes.SubTitleExample = model.WishContent;

            if (data?.CustomTitleConfigBody.ID != model.TitleID)
            {
                data.CustomTitleConfigBody = data?.CustomTitleConfigBody ?? new CustomConfigTitleModel();
                data.CustomTitleConfigBody.ID = model.TitleID;
                var title = CustomTitleBusiness.GetInstance.GetTitleConfigById(model.TitleID);
                data.CustomTitleConfigBody.Name = title?.Name ?? "";
                data.CustomTitleConfigBody.IsValid = title != null;
                data.CustomTitleTemplateBody = data?.CustomTitleTemplateBody ?? new CustomTitleTemplateModel();
                data.CustomTitleTemplateBody.ID = model.TitleTemplateID;
                var titleTemp = CustomTitleBusiness.GetInstance.GetTitleTemplateById(model.TitleTemplateID, mallID);
                data.CustomTitleTemplateBody.Name = titleTemp?.Name ?? "";
                data.CustomTitleTemplateBody.IsValid = titleTemp != null;
                var configIds = new List<long> { model.WineLabelId, model.WineLabelBackId };
                var configs = CustomBusiness.GetInstance.GetConfigByIds(configIds);
                data.WineLabel = CustomBusiness.GetInstance.GetWineLabel(configs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel));
                data.WinLabelBack = CustomBusiness.GetInstance.GetWineLabel(configs.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack));
            }
            return data;
        }



        /// <summary>
        /// 更新酒窖单定制配置
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public ResponseModel UpdateCustomize(UpdCellarCustomizeRequest request, long uid)
        {
            ResponseModel result = new ResponseModel();
            //因有H5的页面需要校验一下
            var user = UserBusiness.GetInstance.GetByUID(uid, request.MallID);
            if (user == null)
            {
                result.Code = Code.CodeEnum.UserTokenError;
                result.Message = "登录信息有误";
                return result;
            }

            result = CheckData(request);
            if (result.Code != Code.CodeEnum.Success)
            {
                return result;
            }
            var cellar = WineCellarBusiness.GetInstance.getByID(request.ID, request.MallID, uid);
            if (cellar == null)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误，未查询到相关记录";
                return result;
            }
            if (cellar.ActType != ActTypeEnum.Normal)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前不可修改";
                return result;
            }
            if (cellar.Quantity <= 0)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "当前无储存中的酒，不可修改";
                return result;
            }
            var act = CustomBusiness.GetInstance.getDefaultActivity(cellar.MallID, ActTypeEnum.Normal, request.ProductId);
            if (act == null)
            {
                result.Code = Code.CodeEnum.Error;
                result.Message = "未找到商品配置";
                return result;
            }

            return WineCellarBusiness.GetInstance.UpdateCustomize(cellar, request, act, user);
        }

        /// <summary>
        /// 数据验证
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private ResponseModel CheckData(UpdCellarCustomizeRequest request)
        {
            ResponseModel result = new ResponseModel();
            if (request.MallID <= 0 || request.ID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误";
                return result;
            }
            if (request.ProductId <= 0 || string.IsNullOrWhiteSpace(request.PropertyValueIds))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:商品信息必填";
                return result;
            }

            if (request.WineLabelID <= 0 || request.WineLabelBackID <= 0)
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:酒标或酒标背景必填";
                return result;
            }
            if (string.IsNullOrWhiteSpace(request.WCFont) || string.IsNullOrWhiteSpace(request.WTFont))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:酒标或酒标背景字体必填";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.WishTitle) || string.IsNullOrWhiteSpace(request.WishContent))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:私定人姓名或寄语内容必填";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.WCFontSize))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:寄语内容字体必填";
                return result;
            }

            if (string.IsNullOrWhiteSpace(request.TitleImg) || string.IsNullOrWhiteSpace(request.ContentImg))
            {
                result.Code = Code.CodeEnum.ParameterError;
                result.Message = "参数错误:私定人姓名或寄语内容合成图必填";
                return result;
            }

            return result;
        }

    }
}
