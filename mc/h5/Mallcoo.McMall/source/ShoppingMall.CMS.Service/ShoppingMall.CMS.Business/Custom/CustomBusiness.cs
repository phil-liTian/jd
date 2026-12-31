using MongoDB.Driver;
using MongoDB.Repository;
using NPOI.XSSF.UserModel.Helpers;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 定制订单相关
    /// </summary>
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
        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 订单定制明细
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 订单寄存信息
        /// </summary>
        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        /// <summary>
        /// 酒窖发货明细
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();

        /// <summary>
        /// 酒窖定制明细
        /// </summary>
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        /// <summary>
        /// 发货任务
        /// </summary>
        DeliveryTaskRepository deliveryTaskRep => RepositoryContainer.Resolve<DeliveryTaskRepository>();

        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();


        RenewOrderRepository renewOrderRep=> RepositoryContainer.Resolve<RenewOrderRepository>();

        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();
        #endregion


        private static List<COrderStatus> OrderStatusList = new List<COrderStatus> {
                COrderStatus.Accomplished,
                COrderStatus.Deposit,
                COrderStatus.Gifted,
                COrderStatus.SaleAftered,
                COrderStatus.Send,
            };
        /// <summary>
        /// 获取订单详情
        /// </summary>
        /// <param name="request"></param>
        public Result<GetCOrderDetailDto> GetOrderDetail(GetCOrderDetailRequest request)
        {
            var result = new Result<GetCOrderDetailDto>();
            result.Data = new GetCOrderDetailDto();
            if (request.MallID < 1000 || request.COrderID <= 0)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "参数错误";
                return result;
            }
            var cOrder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && (x.COrderStatus != COrderStatus.UnPay && x.COrderStatus != COrderStatus.UserClose && x.COrderStatus != COrderStatus.SystemClose));
            if (cOrder == null)
            {
                result.Code = CodeEnum.ParamError;
                result.Message = "订单信息不存在，请刷新后重试";
                return result;
            }

            var cOrderDetails = customOrderDetailRep.GetList(x => x.MallID == request.MallID && x.COrderID == request.COrderID && x.Status == Mallcoo.Lib.Enum.Status.Normal && (x.COrderDetailStatus == COrderDetailStatus.UnCustom || x.COrderDetailStatus == COrderDetailStatus.Customing || x.COrderDetailStatus == COrderDetailStatus.Customed));
            result.Data.COrderID = cOrder.ID;
            result.Data.DeliverType = cOrder.DeliverType;
            result.Data.COrderStatus = cOrder.COrderStatus;
            result.Data.ProductName = cOrderDetails.FirstOrDefault().ProductName;
            result.Data.TotalPrice = cOrder.SubTotalPrice;
            result.Data.TotalPoints = cOrder.SubTotalPoints;
            result.Data.SkuList = GetSkuList(cOrderDetails);
            result.Data.CustomList = GetCostomList(cOrder, cOrderDetails);
            result.Data.CustomInfo = GetCustomInfo(cOrder);
            result.Data.Quantity = result.Data.SkuList.Sum(x => x.Quantity);
            result.Data.IsPickUp = !(cOrder.COrderStatus == COrderStatus.UnCustom);
            result.Data.ShowSendBtn = cOrder.DeliverType == CDeliverTypeEnum.Deposit && OrderStatusList.Contains(cOrder.COrderStatus);
            return result;
        }

        /// <summary>
        /// 获取收货人信息或寄存信息
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        private COrderDetailOther GetCustomInfo(CustomOrder cOrder)
        {
            var info = new COrderDetailOther();
            if (cOrder.DeliverType == CDeliverTypeEnum.Logistics)
            {
                info.UserName = cOrder.Receiver;
                info.Mobile = cOrder.Mobile;
                info.Address = $"{cOrder.Province}{cOrder.City}{cOrder.District}{cOrder.Town}{cOrder.ReceiveAddress}";
            }
            else
            {
                var orderDeposit = orderDepositRep.Get(x => x.MallID == cOrder.MallID && x.COrderID == cOrder.ID);
                info.UserName = cOrder.UserName;
                info.Mobile = cOrder.Mobile;
                info.DepositValidity = 1;
                info.Deposit = orderDeposit.Name;
            }
            return info;
        }

        /// <summary>
        /// 获取商品定制列表
        /// </summary>
        /// <param name="cOrder"></param>
        /// <param name="cOrderDetails"></param>
        /// <returns></returns>
        private List<CustomeizeModel> GetCostomList(CustomOrder cOrder, List<CustomOrderDetail> cOrderDetails)
        {
            var list = new List<CustomeizeModel>();
            var orderCustomizes = orderCustomizeDetailRep.GetList(x => x.COrderID == cOrder.ID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            foreach (var item in cOrderDetails)
            {
                var wishs = orderCustomizes.FirstOrDefault(x => x.COrderDetailID == item.ID && x.Type == CustomConfigType.Wishes && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                var label = orderCustomizes.FirstOrDefault(x => x.COrderDetailID == item.ID && x.Type == CustomConfigType.WineLabel && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                list.Add(new CustomeizeModel
                {
                    COrderID = cOrder.ID,
                    COrderDetailID = item.ID,
                    SkuCode = item.ProductSpecCode,
                    Quantity = item.Quantity - item.BackQuantity,
                    Property1ValueName = item.PropertyValueNames.Split(',')[0],
                    Property2ValueName = item.PropertyValueNames.Split(',')[1],
                    WishsTitle = wishs.Property1,
                    WishsContent = wishs.Property2,
                    WTTypeface = wishs.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle).Typeface,
                    WCTypeface = wishs.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes).Typeface,
                    IsWineLabelOver = label.CustomStatus == CustomStatus.Customed,
                    IsWishsOver = wishs.CustomStatus == CustomStatus.Customed,
                    WineLabel = orderCustomizes.FirstOrDefault(x => x.COrderDetailID == item.ID && x.Type == CustomConfigType.WineLabelBack && x.Status == Mallcoo.Lib.Enum.Status.Normal)?.Property2 ?? ""
                });
            }
            return list;
        }

        /// <summary>
        /// 获取商品拣货列表
        /// </summary>
        /// <param name="cOrderDetails"></param>
        /// <returns></returns>
        private List<CSkuModel> GetSkuList(List<CustomOrderDetail> cOrderDetails)
        {
            return (from a in cOrderDetails
                    group a by a.PropertyValueIds into gp
                    select new CSkuModel
                    {
                        SkuCode = gp.FirstOrDefault().ProductSpecCode,
                        Quantity = gp.Sum(x => x.Quantity - x.BackQuantity),
                        Property1ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[0],
                        Property2ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[1],
                        ProductID = gp.FirstOrDefault().ProductID,
                        ProductName = gp.FirstOrDefault().ProductName
                    }).ToList();
        }

        /// <summary>
        /// 获取发货信息
        /// </summary>
        public Result<GetSendModel> GetSendDetail(GetSendDetailRequest request)
        {
            var result = new Result<GetSendModel>();
            if (request.MallID < 1000 || request.COrderID <= 0)
            {
                result.SetError("参数错误");
                return result;
            }
            var customOrder = customOrderRep.Get(x => x.MallID == request.MallID && x.ID == request.COrderID);
            if (customOrder == null)
            {
                result.SetError("参数错误");
                return result;
            }
            var cOrderDetailIds = new List<long>();
            CellarDeliveryDetail deliveryDetail = null;
            List<CellarCustomizeDetail> cellarCustomizeList = null;
            if (request.CellarDeliveryDetailID.HasValue)
            {
                deliveryDetail = cellarDeliveryDetailRep.Get(x => x.ID == request.CellarDeliveryDetailID && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (deliveryDetail == null || deliveryDetail.DeliveryStatus != CDeliveryStatus.SendGoods)
                {
                    result.SetError("当前发货记录不存在或已发货，请刷新页面后重试");
                    return result;
                }
                cOrderDetailIds.Add(deliveryDetail.COrderDetailID);
                cellarCustomizeList = cellarCustomizeDetailRep.GetList(x => x.RID == request.CellarDeliveryDetailID && x.DetailType == CustomizeDetailTypeEnum.CellarDelivery && x.Status == Mallcoo.Lib.Enum.Status.Normal);
                if (customOrder.ID != deliveryDetail.COrderID)
                {
                    result.SetError("参数错误");
                    return result;
                }
            }

            var cOrderDetails = customOrderDetailRep.GetDetailByOrderId(request.MallID, request.COrderID, cOrderDetailIds);
            var list = new List<GetSendDetailDto>();
            //获取订单对应商品默认图片
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(cOrderDetails.Select(x => x.ProductID), PhotoType.ProductPhoto);
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderIds(cOrderDetails.Select(x => x.COrderID).Distinct().ToList());
            var winesLabels = customizeDetailList.Where(x => x.COrderID == request.COrderID && x.Type == CustomConfigType.WineLabelBack && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            List<long> wineLabelIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            wineLabelIds.AddRange(cellarCustomizeList?.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).ToList() ?? new List<long>());
            wineLabelBackIds.AddRange(cellarCustomizeList?.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).ToList() ?? new List<long>());
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(request.MallID, wineLabelIds, wineLabelBackIds);
            foreach (var item in cOrderDetails)
            {
                var quantity = request.CellarDeliveryDetailID.HasValue ? deliveryDetail.Quantity : (item.Quantity - item.BackQuantity);
                var model = new GetSendDetailDto
                {
                    COrderID = item.COrderID,
                    Quantity = quantity,
                    Property1ValueName = item.PropertyValueNames.Split(',')[0],
                    Property2ValueName = item.PropertyValueNames.Split(',')[1],
                    Photo = photoList.FirstOrDefault(x => x.RID == item.ProductID)?.Url,
                    ProductName = item.ProductName,
                    SalePoints = item.SalePoints,
                    SalePrice = item.SalePrice,
                    WineLabel = winesLabels.FirstOrDefault(x => x.COrderDetailID == item.ID)?.Property2 ?? "",
                };
                List<OrderCustomizeDetail> customizeList = customizeDetailList.Where(x => x.COrderDetailID == item.ID).ToList();
                var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (cellarCustomizeList != null && cellarCustomizeList.Count > 0)
                {
                    key = $"{cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                    model.WineLabel = cellarCustomizeList.FirstOrDefault(x => x.COrderDetailID == item.ID && x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                }
                if (prePhotos.ContainsKey(key))
                {
                    string bottleType = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                    model.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key],bottleType);
                }
                list.Add(model);
            }
            result.Data = new GetSendModel();
            result.Data.List = list;
            result.Data.Receiver = customOrder.Receiver;
            result.Data.ReceiverPhone = customOrder.ReceiverPhone;
            result.Data.ReceiveAddress = $"{customOrder.Province}{customOrder.City}{customOrder.District}{customOrder.Town}{customOrder.ReceiveAddress}";
            if (deliveryDetail != null)
            {
                result.Data.Receiver = deliveryDetail.Receiver;
                result.Data.ReceiverPhone = deliveryDetail.ReceiverPhone;
                result.Data.ReceiveAddress = $"{deliveryDetail.Province}{deliveryDetail.City}{deliveryDetail.District}{deliveryDetail.Town}{deliveryDetail.ReceiveAddress}";
            }
            result.Data.WaybillNoList = GetWaybillNoList(customOrder, deliveryDetail);
            return result;
        }

        /// <summary>
        /// 获取订单相关信息
        /// </summary>
        /// <param name="customOrder"></param>
        /// <param name="deliveryDetail"></param>
        /// <returns></returns>
        public List<WaybillNoInfo> GetWaybillNoList(CustomOrder customOrder, CellarDeliveryDetail deliveryDetail)
        {
            var data = new List<WaybillNoInfo>();
            DeliveryTask task = new DeliveryTask();
            if (deliveryDetail != null)
            {
                task = deliveryTaskRep.Get(x => x.OrderID == deliveryDetail.ID, sortExp: x => x.ID, sortType: SortType.Descending);
            }
            else
            {
                task = deliveryTaskRep.Get(x => x.OrderID == customOrder.ID,sortExp:x=>x.ID,sortType:SortType.Descending);
            }
            if (task == null || task.WaybillNoList == null || task.WaybillNoList.Count == 0)
            {
                return new List<WaybillNoInfo>();
            }
            ExpressCompany expressCompany = new ExpressCompany();
            if (task.ExpressType == 0)
            {
                expressCompany = this.expressCompanyRep.Get(x => x.CompanyCode == "shunfeng");
            }
            else {
                expressCompany = this.expressCompanyRep.Get(x => x.CompanyCode == "jd");
            }
            foreach (var item in task.WaybillNoList)
            {
                data.Add(new WaybillNoInfo
                {
                    ExpressCompanyID = expressCompany.ID,
                    ExpressCompanyName = expressCompany.CompanyName,
                    ExpressNo = item
                });
            }
            return data;
        }

        /// <summary>
        /// 获取发货单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public Result<List<GetDispatchListDto>> GetDispatchList(GetDispatchListRequest request)
        {
            var result = new Result<List<GetDispatchListDto>>();
            result.Data = new List<GetDispatchListDto>();
            var cellarDliveryList = cellarDeliveryDetailRep.GetList(x => x.COrderID == request.COrderID && x.MallID == request.MallID && x.Status == Mallcoo.Lib.Enum.Status.Normal, sortExp: x => x.ID, sortType: SortType.Ascending);
            if (cellarDliveryList.Count == 0) { return result; }
            var cOrderDetails = customOrderDetailRep.GetDetailByOrderId(request.MallID, request.COrderID, null);
            List<Photo> photoList = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(cOrderDetails.Select(x => x.ProductID), PhotoType.ProductPhoto);
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderIds(cOrderDetails.Select(x => x.COrderID).Distinct().ToList());
            var winesLabels = customizeDetailList.Where(x => x.COrderID == request.COrderID && x.Type == CustomConfigType.WineLabelBack && x.Status == Mallcoo.Lib.Enum.Status.Normal).ToList();
            var rids = cellarDliveryList.Select(x => x.ID).ToList();
            var cellarCustomizeList = cellarCustomizeDetailRep.GetList(x => rids.Contains(x.RID) && x.DetailType == CustomizeDetailTypeEnum.CellarDelivery && x.Status == Mallcoo.Lib.Enum.Status.Normal);
            List<long> wineLabelIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).Distinct().ToList();
            List<long> wineLabelBackIds = customizeDetailList.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).Distinct().ToList();
            wineLabelIds.AddRange(cellarCustomizeList?.Where(x => x.Type == CustomConfigType.WineLabel).Select(x => x.CustomConfigID).ToList() ?? new List<long>());
            wineLabelBackIds.AddRange(cellarCustomizeList?.Where(x => x.Type == CustomConfigType.WineLabelBack).Select(x => x.CustomConfigID).ToList() ?? new List<long>());
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(request.MallID, wineLabelIds, wineLabelBackIds);
            foreach (var item in cellarDliveryList)
            {
                var cOrderDetail = cOrderDetails.FirstOrDefault(x => x.ID == item.COrderDetailID);
                var model = new GetDispatchListDto
                {
                    ID = item.ID,
                    COrderID = item.COrderID,
                    Photo = photoList.FirstOrDefault(x => x.RID == cOrderDetail.ProductID)?.Url,
                    ProductName = cOrderDetail.ProductName,
                    Property1ValueName = cOrderDetail.PropertyValueNames.Split(',')[0],
                    Property2ValueName = cOrderDetail.PropertyValueNames.Split(',')[1],
                    SalePoints = cOrderDetail.SalePoints,
                    SalePrice = cOrderDetail.SalePrice,
                    WineLabel = winesLabels.FirstOrDefault(x => x.COrderDetailID == item.COrderDetailID)?.Property2 ?? "",
                    Quantity = item.Quantity,
                    Receiver = item.Receiver,
                    ReceiverPhone = item.ReceiverPhone,
                    ReceiveAddress = $"{item.Province}{item.City}{item.District}{item.Town}{item.ReceiveAddress}",
                    DeliveryStatus = item.DeliveryStatus
                };
                List<OrderCustomizeDetail> customizeList = customizeDetailList.Where(x => x.COrderDetailID == item.COrderDetailID).ToList();
                var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                if (prePhotos.ContainsKey(key))
                {
                    string bottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                    model.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key],bottleType);
                }
                if (cellarCustomizeList != null && cellarCustomizeList.Count > 0)
                {
                    key = $"{cellarCustomizeList.FirstOrDefault(x => x.RID == item.ID && x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{cellarCustomizeList.FirstOrDefault(x => x.RID == item.ID && x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                    if (prePhotos.ContainsKey(key))
                    {
                        string bottleType = cellarCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                        model.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key], bottleType);
                    }
                    model.WineLabel = cellarCustomizeList.FirstOrDefault(x => x.RID == item.ID && x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                }

                result.Data.Add(model);
            }
            return result;
        }


        #region 刷数据

        public void UpdateConfigId(long configId, long oldConfigId, CustomConfigType type) {

            cellarCustomizeDetailRep.UpdateMany(x => x.CustomConfigID == oldConfigId&&x.MallID==12317 && x.Type == type
            ,x=>x.Set(t=>t.CustomConfigID, configId));
        }


        /// <summary>
        /// 更新续费后的酒窖单回收时间
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public int UpdateRecycleTime(long mallID) {
            var list = renewOrderRep.GetList(x => x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.OrderType == RenewOrderType.Renew && x.ReOrderStatus == ReOrderStatus.Paid);
            foreach (var item in list)
            {
                var wineCellar = wineCellarRep.Get(x => x.ID == item.CellarID);
                var recycleTime = wineCellar.ExpireTime.Value.AddMonths(12);
                var remark = $"RecycleTime:从{wineCellar.RecycleTime.Value.ToString("yyyy-MM-dd HH:mm:ss")}改成{recycleTime.ToString("yyyy-MM-dd HH:mm:ss")}";
                wineCellarRep.UpdateOne(x => x.ID == item.CellarID, x => x.Set(t => t.RecycleTime, recycleTime).Set(t=>t.Remark, remark));
            }
            return list.Count;
        }
        #endregion
    }
}
