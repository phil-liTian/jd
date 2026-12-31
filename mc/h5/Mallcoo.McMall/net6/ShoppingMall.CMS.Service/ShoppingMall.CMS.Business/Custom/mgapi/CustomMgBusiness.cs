using Mc.Mall.Enum;
using Mc.MPUserIdentity.ContractModel;
using MongoDB.Driver;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.BusinessModel.Api.Request;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.CMS.BusinessModel.Custom.Request;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.CMS.Repository.MongoDB.Custom;
using ShoppingMall.CMS.Repository.Redis;
using ShoppingMall.ContractModel.IMS;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Enum.Express;
using ShoppingMall.General;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ShoppingMall.Entity.Custom.ERP;
using Raven.Rpc.IContractModel;

namespace ShoppingMall.CMS.Business.Custom
{
    /// <summary>
    /// 定制猫管家api
    /// </summary>
    public class CustomMgBusiness
    {
        #region GetInstance

        private static Lazy<CustomMgBusiness> _instance = new Lazy<CustomMgBusiness>(() => new CustomMgBusiness());
        public static CustomMgBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        #region repo

        /// <summary>
        /// 定制商品活动仓储
        /// </summary>
        CustomActivityRepository customActivityRep => RepositoryContainer.Resolve<CustomActivityRepository>();

        /// <summary>
        /// 定制商品活动配置仓储
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();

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
        /// 酒窖
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// redis
        /// </summary>
        ShoppingCMSRepository_Redis rep_Redis => RepositoryContainer.Resolve<ShoppingCMSRepository_Redis>();

        /// <summary>
        /// 物流
        /// </summary>
        ExpressRepository expressRep => RepositoryContainer.Resolve<ExpressRepository>();

        /// <summary>
        /// 物流公司
        /// </summary>
        ExpressCompanyRepository expressCompanyRep => RepositoryContainer.Resolve<ExpressCompanyRepository>();

        ExpressRepository ExpressRep => RepositoryContainer.Resolve<ExpressRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 商户展示配置 仓储
        /// </summary>
        ShopShowConfigRepository ShopShowConfigRep
        {
            get { return RepositoryContainer.Resolve<ShopShowConfigRepository>(); }
        }


        /// <summary>
        /// 消费积分任务表
        /// </summary>
        ConsumeTaskRepository ConsumeTaskRep
        {
            get { return RepositoryContainer.Resolve<ConsumeTaskRepository>(); }
        }

        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// ims 消息 任务
        /// </summary>
        private static ImsPickUpMessageTaskRepository imsPickUpMessageTaskRep => RepositoryContainer.Resolve<ImsPickUpMessageTaskRepository>();

        /// <summary>
        /// 邀请记录
        /// </summary>
        InviteRecordRepository inviteRecordRep => RepositoryContainer.Resolve<InviteRecordRepository>();

        CustomOrderStatusTaskRepository customOrderStatusTaskRep => RepositoryContainer.Resolve<CustomOrderStatusTaskRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        ProductSaleTaskRepository productSaleTaskRep => RepositoryContainer.Resolve<ProductSaleTaskRepository>();


        ExpressSubscribeTaskRepository expressSubscribeTaskRep => RepositoryContainer.Resolve<ExpressSubscribeTaskRepository>();

        #endregion

        /// <summary>
        /// 猫管家- 定制单列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>

        public Result<CustomOrderListResponse> GetCustomOrderList(CustomOrderListRequest request)
        {
            var result = new Result<CustomOrderListResponse>() { Data = new CustomOrderListResponse() };
            long cOrderId = 0;
            List<long> searchCOrderIds = new List<long>();
            if (!string.IsNullOrWhiteSpace(request.SearchKey))
            {
                cOrderId = customOrderSkuRep.GetOrderSku(request.MallID, request.ShopID, request.SearchKey)?.COrderID ?? 0;
                //根据批量单号查询
                if (cOrderId <= 0)
                {
                    searchCOrderIds = customOrderRep.GetList(x => x.MallID == request.MallID && x.BCOrderNo == request.SearchKey).Select(x => x.ID).ToList();
                }
            }
            var cOrderList = customOrderRep.GetList(request.MallID, request.ShopID, request.SearchKey, cOrderId, searchCOrderIds, request.OrderStatus, request.CompleteTime, request.PageIndex, request.PageSize, request.DeliverType);
            var totalCount = customOrderRep.GetCount(request.MallID, request.ShopID, request.SearchKey, request.CompleteTime, request.DeliverType, cOrderId, searchCOrderIds, request.OrderStatus);

            var cOrderIds = cOrderList.Select(x => x.ID).ToList();
            var cOrderDetailList = customOrderDetailRep.GetList(x => x.MallID == request.MallID && cOrderIds.Contains(x.COrderID) && x.Status == Mc.Mall.Enum.Status.Normal);

            var productIds = cOrderDetailList.Select(x => x.ProductID).Distinct().ToList();
            var photos = PhotoBusiness.GetInstance.GetListByDefaultAndIDs(productIds, ShoppingMall.Enum.PhotoType.ProductPhoto);
            List<OrderCustomizeDetail> customizeDetailList = orderCustomizeDetailRep.GetListByOrderIds(cOrderIds);
            Dictionary<string, Tuple<string, string>> prePhotos = CustomPrePhotoBusiness.GetInstance.GetPhotos(request.MallID, customizeDetailList);
            CustomOrderListResponse responseData = new CustomOrderListResponse()
            {
                CustomOrderList = new List<CustomOrderModel>(),
                TotalCount = totalCount,
                ServerTime = DateTime.Now
            };
            foreach (var cOrder in cOrderList)
            {
                var cOrderDetails = cOrderDetailList.Where(x => x.COrderID == cOrder.ID).ToList();

                CustomOrderModel customOrderModel = ModelConverter.ConvertObject<CustomOrder, CustomOrderModel>(cOrder);
                var skuList = GetSkuList(cOrderDetails, photos);
                if (cOrder.COrderStatus == COrderStatus.Refunded || cOrder.COrderStatus == COrderStatus.SaleAftered || cOrder.COrderStatus == COrderStatus.SaleAftering || cOrder.COrderStatus == COrderStatus.Refunding)
                {
                    skuList = GetSkuList(cOrderDetails);
                }
                foreach (var sku in skuList)
                {
                    var photo = photos.FirstOrDefault(x => x.RID == sku.ProductID);

                    var photoFullUrl = "";
                    if (photo != null)
                    {
                        photoFullUrl = photo.Url;
                        //photoFullUrl = ImageUtility.GetPhotoByUrl(photo.Url, photo.Width, photo.Height, PhotoResizeTypeEnum.Scaling);
                    }
                    sku.Photo = photoFullUrl;
                    List<OrderCustomizeDetail> customizeList = customizeDetailList.Where(x => x.COrderDetailID == sku.COrderDetailID).ToList();
                    var key = $"{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0}_{customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0}";
                    if (prePhotos.ContainsKey(key))
                    {
                        string bottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody)?.Property4 ?? "";
                        sku.Photo = CustomOrderBusiness.GetInstance.GetPrePhoto(prePhotos[key], bottleType);
                    }

                    sku.WineLabel = customizeDetailList.FirstOrDefault(x => x.COrderDetailID == sku.COrderDetailID && x.Type == CustomConfigType.WineLabelBack)?.Property2 ?? "";
                }
                customOrderModel.SkuList = skuList;
                customOrderModel.Quantity = skuList.Sum(x => x.Quantity);
                customOrderModel.OrderStatus = cOrder.DeliverType == CDeliverTypeEnum.Logistics ? (int)cOrder.OrderPostStatus : (int)cOrder.OrderDepositStatus;
                customOrderModel.OrderStatusDesc = GetOrderStatusDesc(cOrder);
                customOrderModel.OrderID = cOrder.OrderID;
                customOrderModel.DeliverType = cOrder.DeliverType;
                customOrderModel.OrderTime = cOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                customOrderModel.CompleteTime = cOrder.EndTime.HasValue ? cOrder.EndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                if (cOrder.DeliverType == CDeliverTypeEnum.Logistics)
                {
                    customOrderModel.CompleteTime = cOrder.ShipTime.HasValue ? cOrder.ShipTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                }

                if (cOrder.COrderStatus == COrderStatus.Refunded || cOrder.COrderStatus == COrderStatus.SaleAftered)
                {
                    customOrderModel.OrderStatusDesc = "已退款";
                    customOrderModel.OrderStatus = cOrder.DeliverType == CDeliverTypeEnum.Logistics ? (int)OrderPostStatusEnum.Complete : (int)OrderDepositStatusEnum.Complete;
                    customOrderModel.ShowRefund = true;
                    customOrderModel.Quantity = cOrderDetails.Sum(x => x.Quantity);

                }
                else if (cOrder.COrderStatus == COrderStatus.SaleAftering || cOrder.COrderStatus == COrderStatus.Refunding)
                {
                    customOrderModel.OrderStatusDesc = "退款中";
                    customOrderModel.OrderStatus = cOrder.DeliverType == CDeliverTypeEnum.Logistics ? (int)OrderPostStatusEnum.Complete : (int)OrderDepositStatusEnum.Complete;
                    customOrderModel.ShowRefund = true;
                    customOrderModel.Quantity = cOrderDetails.Sum(x => x.Quantity);
                }
                //批量定制单号
                customOrderModel.BatchOrderNo = cOrder.BCOrderNo;

                //todo 是否索要发票
                responseData.CustomOrderList.Add(customOrderModel);
            }

            result.Data = responseData;
            return result;
        }

        /// <summary>
        /// 获取订单状态
        /// </summary>
        /// <param name="cOrder"></param>
        /// <returns></returns>
        private string GetOrderStatusDesc(CustomOrder cOrder)
        {
            if (cOrder.DeliverType == CDeliverTypeEnum.Logistics)
            {
                switch (cOrder.OrderPostStatus)
                {
                    case OrderPostStatusEnum.MakeTag:
                    case OrderPostStatusEnum.MakingTag:
                        return OrderPostStatusEnum.MakeTag.GetDescription();
                    case OrderPostStatusEnum.PasteTag:
                        return OrderPostStatusEnum.PasteTag.GetDescription();
                    case OrderPostStatusEnum.ToBeShipped:
                        return OrderPostStatusEnum.ToBeShipped.GetDescription();
                    case OrderPostStatusEnum.SendGoods:
                        return OrderPostStatusEnum.SendGoods.GetDescription();
                    case OrderPostStatusEnum.SendingGoods:
                    case OrderPostStatusEnum.Complete:
                        return OrderPostStatusEnum.Complete.GetDescription();
                    default:
                        break;
                }
            }
            else if (cOrder.DeliverType == CDeliverTypeEnum.Deposit)
            {
                switch (cOrder.OrderDepositStatus)
                {
                    case OrderDepositStatusEnum.MakeTag:
                    case OrderDepositStatusEnum.MakingTag:
                        return OrderDepositStatusEnum.MakeTag.GetDescription();
                    case OrderDepositStatusEnum.ToBeWarehoused:
                        return OrderDepositStatusEnum.ToBeWarehoused.GetDescription();
                    case OrderDepositStatusEnum.Complete:
                        return OrderDepositStatusEnum.Complete.GetDescription();
                    default:
                        break;
                }

            }

            return "";
        }

        /// <summary>
        /// 猫管家- 开始拣货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result StartPickUp(CustomOrderPickupRequest request, CMSUserSModel user)
        {
            var res = new Result();
            bool locked = rep_Redis.LockeTake(request.CustomOrderId + "", "StartPickUp");
            if (!locked)
            {
                res.Code = CodeEnum.Error;
                res.SetException(new Exception("订单正在处理，请稍后"));
                return res;
            }
            var cOrder = customOrderRep.Get(request.CustomOrderId);
            if (cOrder == null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "未找到定制单";
                rep_Redis.LockRelease(request.CustomOrderId + "", "StartPickUp");
                return res;
            }
            if (cOrder.COrderStatus != COrderStatus.UnCustom)
            {
                res.Code = CodeEnum.Error;
                res.Message = $"当前订单状态已变更，状态为：{cOrder.COrderStatus.GetDescription()}";
                rep_Redis.LockRelease(request.CustomOrderId + "", "StartPickUp");
                return res;
            }

            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == cOrder.OrderID);
                if (order == null)
                {
                    res.Code = CodeEnum.Error;
                    res.Message = "未找到订单信息";
                    rep_Redis.LockRelease(request.CustomOrderId + "", "StartPickUp");
                    return res;
                }
                order.OrderStatus = OrderStatus.Accepted;

                order.UpdateTime = DateTime.Now;
                order.UpdatorID = user.ID;
                order.Updator = user.Name;
                work.OrderRep.Update(order);

                work.Save();
            }

            //更新定制单状态和开始时间
            customOrderRep.FindOneAndUpdate(x => x.ID == cOrder.ID, u => u.Set(x => x.COrderStatus, COrderStatus.PickUp)
                .Set(x => x.StartTime, DateTime.Now).Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));

            wineCellarRep.UpdateMany(x => x.COrderID == cOrder.ID, x => x.Set(t => t.CellarStatus, CellarStatus.Customing)
           .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            //添加IMS消息推送任务
            AddIMSTask(cOrder, user);

            rep_Redis.LockRelease(request.CustomOrderId + "", "StartPickUp");
            return res;
        }

        /// <summary>
        /// 添加IMS消息推送记录
        /// </summary>
        /// <param name="cOrder"></param>
        private void AddIMSTask(CustomOrder cOrder, CMSUserSModel user)
        {
            var invite = inviteRecordRep.Get(x => x.InviteeUID == cOrder.UID);
            //没有邀请记录 不做处理
            if (invite == null) { return; }
            var customOrderDetails = customOrderDetailRep.GetList(x => x.COrderID == cOrder.ID);
            var task = new ImsPickUpMessageTask();
            var model = new OrderAcceptMv();
            model.MallID = cOrder.MallID;
            model.ShopID = cOrder.ShopID;
            model.OrderNo = cOrder.OrderNo;
            model.OrderID = cOrder.OrderID;
            model.AcceptTime = DateTime.Now;
            model.InviterID = invite.UID;
            model.UserID = cOrder.UID;
            model.OrderAmount = cOrder.SubTotalPrice;

            model.ShopName = ShopShowConfigBusiness.GetInstance.GetShopShowConfigByShopID(model.MallID, model.ShopID)?.Data?.ShopName ?? "";
            if (string.IsNullOrEmpty(model.ShopName))
            {
                model.ShopName = ShopShowConfigBusiness.GetInstance.GetVirtulShopName(model.MallID);
            }
            task.MallID = cOrder.MallID;
            task.IMSMessageType = IMSMessageType.OrderAccept;

            task.JsonStr = JsonConvert.SerializeObject(model);
            imsPickUpMessageTaskRep.Insert(task);
            invite.TotalAmount = Convert.ToDouble(Convert.ToDecimal(invite.TotalAmount) + Convert.ToDecimal(cOrder.SubTotalPrice));
            inviteRecordRep.UpdateOne(x => x.ID == invite.ID, x => x.Set(t => t.TotalAmount, invite.TotalAmount).Inc(t => t.OrderNum, 1)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, user.ID).Set(t => t.Updator, user.NickName));
        }

        /// <summary>
        /// 猫管家- 完成拣货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result FinishPickUp(CustomOrderPickupRequest request, CMSUserSModel user)
        {
            var res = new Result();
            bool locked = rep_Redis.LockeTake(request.CustomOrderId + "", "FinishPickUp");
            if (!locked)
            {
                res.Code = CodeEnum.Error;
                res.SetException(new Exception("订单正在处理，请稍后"));
                return res;
            }
            var cOrder = customOrderRep.Get(request.CustomOrderId);
            if (cOrder == null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "未找到定制单";
                rep_Redis.LockRelease(request.CustomOrderId + "", "FinishPickUp");
                return res;
            }
            if (cOrder.COrderStatus != COrderStatus.PickUp)
            {
                res.Code = CodeEnum.Error;
                res.Message = $"当前订单状态已变更，状态为：{cOrder.COrderStatus.GetDescription()}";
                rep_Redis.LockRelease(request.CustomOrderId + "", "FinishPickUp");
                return res;
            }
            //更新定制单状态和开始时间
            customOrderRep.FindOneAndUpdate(x => x.ID == cOrder.ID, u => u.Set(x => x.COrderStatus, COrderStatus.Customing)
                .Set(x => x.UpdateTime, DateTime.Now)
                .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));

            //修改OrderCustomizeDetail中类型是酒体和风味的数据，状态修改为已定制
            orderCustomizeDetailRep.UpdateMany(x => x.COrderID == cOrder.ID && x.Status == Status.Normal && (x.Type == CustomConfigType.WineBody || x.Type == CustomConfigType.Relish),
                u => u.Set(x => x.CustomStatus, CustomStatus.Customed).Set(x => x.UpdateTime, DateTime.Now)
                    .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));

            rep_Redis.LockRelease(request.CustomOrderId + "", "FinishPickUp");
            return res;
        }

        /// <summary>
        /// 猫管家- 商品定制 - (酒标、寄语) - 已完成
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result FinishSingleCustom(FinishCustomRequest request, CMSUserSModel user)
        {
            var res = new Result();
            bool locked = rep_Redis.LockeTake(request.CustomOrderDetailId + "", "FinishSingleCustom");
            if (!locked)
            {
                res.Code = CodeEnum.Error;
                res.SetException(new Exception("订单正在处理，请稍后"));
                return res;
            }
            var cOrderDetail = customOrderDetailRep.Get(request.CustomOrderDetailId);
            if (cOrderDetail == null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "未找到定制单明细";
                rep_Redis.LockRelease(request.CustomOrderDetailId + "", "FinishSingleCustom");
                return res;
            }

            var cOrder = customOrderRep.Get(cOrderDetail.COrderID);
            if (cOrder == null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "未找到定制单";
                rep_Redis.LockRelease(request.CustomOrderDetailId + "", "FinishSingleCustom");
                return res;
            }

            if (cOrder.COrderStatus != COrderStatus.Customing)
            {
                res.Code = CodeEnum.Error;
                res.Message = $"当前订单状态已变更，状态为：{cOrder.COrderStatus.GetDescription()}";
                rep_Redis.LockRelease(request.CustomOrderDetailId + "", "FinishSingleCustom");
                return res;
            }

            if (request.type == 1)
            {
                var detail = orderCustomizeDetailRep.Get(x => x.COrderDetailID == cOrderDetail.ID && (x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack));
                var customStatus = detail.CustomStatus == CustomStatus.Customed ? CustomStatus.UnCustom : CustomStatus.Customed;
                //修改OrderCustomizeDetail中类型是酒标和酒标背景的数据，状态修改为已定制
                orderCustomizeDetailRep.UpdateMany(x => x.COrderDetailID == cOrderDetail.ID && x.Status == Status.Normal && (x.Type == CustomConfigType.WineLabel || x.Type == CustomConfigType.WineLabelBack),
                    u => u.Set(x => x.CustomStatus, customStatus).Set(x => x.UpdateTime, DateTime.Now)
                        .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));
            }
            else if (request.type == 2)
            {
                var detail = orderCustomizeDetailRep.Get(x => x.COrderDetailID == cOrderDetail.ID && x.Type == CustomConfigType.Wishes);
                var customStatus = detail.CustomStatus == CustomStatus.Customed ? CustomStatus.UnCustom : CustomStatus.Customed;
                //修改OrderCustomizeDetail中类型是寄语的数据，状态修改为已定制
                orderCustomizeDetailRep.UpdateMany(x => x.COrderDetailID == cOrderDetail.ID && x.Status == Status.Normal && (x.Type == CustomConfigType.Wishes), u => u
                      .Set(x => x.CustomStatus, customStatus).Set(x => x.UpdateTime, DateTime.Now)
                      .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));
            }
            else
            {
                res.Code = CodeEnum.Error;
                res.Message = "不支持的定制类型";
                rep_Redis.LockRelease(request.CustomOrderDetailId + "", "FinishSingleCustom");
                return res;
            }
            rep_Redis.LockRelease(request.CustomOrderDetailId + "", "FinishSingleCustom");
            return res;
        }

        /// <summary>
        /// 猫管家- 完成定制
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result FinishAllCustom(FinishAllCustomRequest request, CMSUserSModel user)
        {
            var res = new Result();
            bool locked = rep_Redis.LockeTake(request.CustomOrderId + "", "FinishAllCustom");
            if (!locked)
            {
                res.Code = CodeEnum.Error;
                res.SetException(new Exception("订单正在处理，请稍后"));
                return res;
            }
            var cOrder = customOrderRep.Get(request.CustomOrderId);
            if (cOrder == null)
            {
                res.Code = CodeEnum.Error;
                res.Message = "未找到定制单";
                return res;
            }

            if (cOrder.COrderStatus != COrderStatus.Customing)
            {
                res.Code = CodeEnum.Error;
                res.Message = $"当前订单状态已变更，状态为：{cOrder.COrderStatus.GetDescription()}";
                rep_Redis.LockRelease(request.CustomOrderId + "", "FinishAllCustom");
                return res;
            }
            var orderDetailIds = customOrderDetailRep.GetList(x => x.COrderID == request.CustomOrderId && x.COrderDetailStatus != COrderDetailStatus.Refunded).Select(x => x.ID).ToList();
            var exsitUnCustom = orderCustomizeDetailRep.Exists(x => x.COrderID == request.CustomOrderId && orderDetailIds.Contains(x.COrderDetailID) && x.Status == Status.Normal && x.CustomStatus == CustomStatus.UnCustom);
            if (exsitUnCustom)
            {
                res.Code = CodeEnum.Error;
                res.Message = "存在未定制完成项目，请先完成定制";
                return res;
            }

            // 看订单时物流还是寄存  如果时物流就是待发货 如果是寄存 就是待寄存
            COrderStatus toStatus = cOrder.DeliverType == CDeliverTypeEnum.Deposit ? COrderStatus.UnDeposit : COrderStatus.UnSend;
            customOrderRep.FindOneAndUpdate(x => x.ID == cOrder.ID, u => u
                   .Set(x => x.COrderStatus, toStatus).Set(x => x.UpdateTime, DateTime.Now)
                   .Set(x => x.EndTime, DateTime.Now)
                   .Set(x => x.Updator, user.Name).Set(x => x.UpdatorID, user.ID));

            wineCellarRep.UpdateMany(x => x.COrderID == cOrder.ID, x => x.Set(t => t.CellarStatus, CellarStatus.UnDeposit)
           .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            rep_Redis.LockRelease(request.CustomOrderId + "", "FinishAllCustom");
            return res;
        }

        #region Private Methods

        private List<CSkuModel> GetSkuList(List<CustomOrderDetail> cOrderDetails, List<Photo> photos)
        {
            return (from a in cOrderDetails
                    group a by a.ID into gp
                    select new CSkuModel
                    {
                        COrderDetailID = gp.Key,
                        SkuCode = gp.FirstOrDefault().ProductSpecCode,
                        Quantity = gp.Sum(x => x.Quantity - x.BackQuantity),
                        Property1ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[0],
                        Property2ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[1],
                        ProductID = gp.FirstOrDefault().ProductID,
                        ProductName = gp.FirstOrDefault().ProductName
                    }).ToList();
        }
        private List<CSkuModel> GetSkuList(List<CustomOrderDetail> cOrderDetails)
        {
            return (from a in cOrderDetails
                    group a by a.ID into gp
                    select new CSkuModel
                    {
                        COrderDetailID = gp.Key,
                        SkuCode = gp.FirstOrDefault().ProductSpecCode,
                        Quantity = gp.Sum(x => x.Quantity),
                        Property1ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[0],
                        Property2ValueName = gp.FirstOrDefault().PropertyValueNames.Split(',')[1],
                        ProductID = gp.FirstOrDefault().ProductID,
                        ProductName = gp.FirstOrDefault().ProductName
                    }).ToList();
        }




        #endregion

        /// <summary>
        /// 开始寄存
        /// </summary>
        /// <returns></returns>
        public Result StartDeposit(StatrDepositRequest request, CMSUserSModel user)
        {
            var result = new Result();

            if (request.MallID < 1000 || request.COrderID <= 0)
            {
                result.SetError("参数错误");
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }
            bool locked = rep_Redis.LockeTake(request.COrderID + "", "StartDeposit");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("订单正在处理，请稍后"));
                return result;
            }

            var cOrder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == request.MallID && x.Status == Mc.Mall.Enum.Status.Normal);
            if (cOrder == null)
            {
                result.SetError("参数错误");
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }
            if (cOrder.COrderStatus != COrderStatus.UnDeposit)
            {
                result.Code = CodeEnum.Error;
                result.Message = $"当前订单状态已变更，状态为：{cOrder.COrderStatus.GetDescription()}";
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }

            if (cOrder.DeliverType == CDeliverTypeEnum.Logistics)
            {
                result.SetError("当前为物流订单，不可寄存");
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }
            if (cOrder.COrderStatus != COrderStatus.UnDeposit)
            {
                result.SetError("当前订单不处于待定制状态，请刷新后重试");
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }
            var cOrderDetails = customOrderDetailRep.GetList(x => x.COrderID == request.COrderID && x.Status == Status.Normal);
            var orderDeposits = orderDepositRep.GetList(x => x.COrderID == cOrder.ID);
            var nowTime = DateTime.Now;
            if (cOrderDetails.Count == 0)
            {
                result.SetError("订单数据有误");
                rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                return result;
            }
            using (UnitOfWork work = new UnitOfWork())
            {
                var isUpdated = work.OrderRep.UpdateOrderAccept(cOrder.OrderID, user.ID, user.NickName);
                if (!isUpdated)
                {
                    result.SetError("订单更新失败");
                    rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
                    return result;
                }
            }
            customOrderRep.UpdateOne(x => x.ID == cOrder.ID, x => x.Set(t => t.COrderStatus, COrderStatus.Deposit)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            wineCellarRep.UpdateMany(x => x.COrderID == cOrder.ID, x => x.Set(t => t.CellarStatus, CellarStatus.Depositing)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            rep_Redis.LockRelease(request.COrderID + "", "StartDeposit");
            return result;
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
        /// 订单发货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result COrderSend(GetSendDetailRequest request, CMSUserSModel user)
        {
            var result = new Result();
            if (request.MallID < 1000 || request.COrderID <= 0 || request.WaybillNoList == null || request.WaybillNoList.Count == 0 || request.WaybillNoList.Any(x => x.ExpressCompanyID == 0) || request.WaybillNoList.Any(x => string.IsNullOrEmpty(x.ExpressNo)))
            {
                result.SetError("参数错误");
                return result;
            }
            bool locked = rep_Redis.LockeTake(request.COrderID + "", "COrderSend");
            if (!locked)
            {
                result.Code = CodeEnum.Error;
                result.SetException(new Exception("订单正在处理，请稍后"));
                return result;
            }
            var cOrder = customOrderRep.Get(x => x.ID == request.COrderID && x.MallID == request.MallID);

            bool isDeposit = cOrder.DeliverType == CDeliverTypeEnum.Deposit;
            if (cOrder.DeliverType == CDeliverTypeEnum.Deposit && !request.CellarDeliveryDetailID.HasValue)
            {
                result.SetError("当前为寄存订单不可直接发货");
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }
            var expressCompany = expressCompanyRep.Get(x => x.ID == request.WaybillNoList[0].ExpressCompanyID);
            if (expressCompany == null)
            {
                result.SetError("发货公司不存在");
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }
            if (expressCompany.Status != Mc.Mall.Enum.Status.Normal)
            {
                result.SetError("当前快递公司未被启用");
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }

            if (!isDeposit)
            {
                //整笔订单发货
                result = COrderWholeSend(request, cOrder, expressCompany, user);
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }
            CellarDeliveryDetail cellarDelivery = null;
            if (request.CellarDeliveryDetailID.HasValue)
            {
                cellarDelivery = cellarDeliveryDetailRep.Get(x => x.ID == request.CellarDeliveryDetailID.Value);
            }
            if (cellarDelivery == null)
            {
                result.SetError("参数错误，未找到发货记录");
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }
            if (cellarDelivery.DeliveryStatus == CDeliveryStatus.SendSuccess)
            {
                result.SetError("当前已发货");
                rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
                return result;
            }

            //酒窖发货
            result = COrderCellarSend(request, cOrder, cellarDelivery, expressCompany, user);
            rep_Redis.LockRelease(request.COrderID + "", "COrderSend");
            return result;
        }

        /// <summary>
        /// 酒窖发货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="expressCompany"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result COrderCellarSend(GetSendDetailRequest request, CustomOrder cOrder, CellarDeliveryDetail cellarDelivery, ExpressCompany company, CMSUserSModel user)
        {
            var result = new Result();
            var expressList = expressRep.GetList(x => x.OrderID == cellarDelivery.ID && x.SourceType == Enum.Express.SourceType.WineCellar);
            var expressNoList = request.WaybillNoList.Select(x => x.ExpressNo).ToList();
            var exsitExpress = expressList.Where(x => expressNoList.Contains(x.ExpressNumber) && x.CompanyCode == company.CompanyCode).FirstOrDefault();
            if (exsitExpress != null)
            {
                result.SetError("存在相同物流公司的相同物流单号");
                return result;
            }
            Express lastExpress = new Express();
            foreach (var item in request.WaybillNoList)
            {
                Express express = new Express();
                express = AddExpress(cOrder.MallID, cellarDelivery.ID, cOrder.OrderNo, cOrder.ShopID, company, cellarDelivery.Address(), item.ExpressNo, user.ID, user.Name, SourceType.WineCellar);
                express.Updator = user.Name;
                express.UpdatorID = user.ID;
                var service = new ExpressService();
                try
                {
                    //ShoppingMall.General.Helper.SubscribeKuaidi100(express, cellarDelivery.ReceiverPhone);
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(cellarDelivery.MallID, express.ID, cellarDelivery.ReceiverPhone));
                    service.Success(express);
                }
                catch (Exception ex)
                {
                    //快递100有可能会失败，故需要先删除已存在的记录，等待重试
                    service.DeleteOldExpress(cellarDelivery.ID, express.ID);
                    result.SetError($"订阅失败，请重试!!!");
                    result.Exception = ex;
                    return result;
                }
                lastExpress = express;
            }

            var wineCellars = wineCellarRep.GetList(x => x.COrderID == cellarDelivery.COrderID);
            var isGifting = giftRecordRep.Count(x => x.COrderID == cellarDelivery.COrderID && x.GiftStatus == GiftStatus.Request) > 0;
            if (wineCellars.Sum(x => x.Quantity) == 0 && !isGifting)
            {
                UpdateOrder(lastExpress, cOrder, user);
            }
            cellarDeliveryDetailRep.UpdateOne(x => x.ID == cellarDelivery.ID, x => x.Set(t => t.DeliveryStatus, CDeliveryStatus.SendSuccess)
              .Set(t => t.ExpressComCode, lastExpress.CompanyCode)
              .Set(t => t.ReceiptTime, DateTime.Now)
              .Set(t => t.ExpressComName, lastExpress.CompanyName).Set(t => t.ExpressNumber, lastExpress.ExpressNumber)
             .Set(t => t.ShipTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));

            InsertTask(cellarDelivery.ID, cellarDelivery.MallID, cellarDelivery.ShopID, (int)cellarDelivery.DeliveryStatus, (int)CDeliveryStatus.SendSuccess, "发货成功", user.ID, user.NickName, 4);
            SaveBatchSaleTask(cellarDelivery);
            var wineCellar = wineCellars.FirstOrDefault(x => x.ID == cellarDelivery.CellarID);
            return result;
        }

        private void SaveBatchSaleTask(CellarDeliveryDetail cellarDelivery)
        {
            var cOrderDetail = customOrderDetailRep.Get(x => x.ID == cellarDelivery.COrderDetailID);

            for (int i = 0; i < cellarDelivery.Quantity; i++)
            {
                productSaleTaskRep.Insert(new Entity.Custom.Curve.ProductSaleTask(cellarDelivery.MallID, cellarDelivery.ShopID, cOrderDetail.ProductID, SaleType.Send, cellarDelivery.ID, cOrderDetail.PropertyValueIds, ""));
            }
        }



        /// <summary>
        /// 物流单发货
        /// </summary>
        /// <param name="request"></param>
        /// <param name="cOrder"></param>
        /// <param name="company"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private Result COrderWholeSend(GetSendDetailRequest request, CustomOrder cOrder, ExpressCompany company, CMSUserSModel user)
        {
            var result = new Result();
            List<WaybillNoInfo> waybillNos = CustomBusiness.GetInstance.GetWaybillNoList(cOrder, null);
            if (waybillNos == null || waybillNos.Count == 0)
            {
                result.SetError("当前无运单号信息，请稍后");
                return result;
            }
            request.WaybillNoList = request.WaybillNoList.Distinct().ToList();
            foreach (var item in request.WaybillNoList)
            {
                if (waybillNos.FirstOrDefault(x => x.ExpressNo == item.ExpressNo) == null)
                {
                    result.SetError("运单单号信息有误");
                    return result;
                }
            }

            var service = new ExpressService();
            var expressList = expressRep.GetList(x => x.OrderID == cOrder.OrderID && x.SourceType == SourceType.Shopping);
            var expressNoList = request.WaybillNoList.Select(x => x.ExpressNo).ToList();
            var exsitExpress = expressList.Where(x => expressNoList.Contains(x.ExpressNumber) && x.CompanyCode == company.CompanyCode).FirstOrDefault();
            if (exsitExpress != null)
            {
                result.SetError("存在相同物流公司的相同物流单号");
                return result;
            }

            Express lastExpress = new Express();
            foreach (var item in request.WaybillNoList)
            {
                Express express = new Express();
                express = AddExpress(cOrder.MallID, cOrder.OrderID, cOrder.OrderNo, cOrder.ShopID, company, cOrder.Address(), item.ExpressNo, user.ID, user.Name, SourceType.Shopping);
                express.Updator = user.Name;
                express.UpdatorID = user.ID;
                try
                {
                    //ShoppingMall.General.Helper.SubscribeKuaidi100(express);
                    expressSubscribeTaskRep.Insert(new ExpressSubscribeTask(cOrder.MallID, express.ID, cOrder.ReceiverPhone));
                    service.Success(express);
                }
                catch (Exception ex)
                {
                    //快递100有可能会失败，故需要先删除已存在的记录，等待重试
                    service.DeleteOldExpress(cOrder.OrderID, express.ID);
                    result.SetError($"订阅失败，请重试!!!");
                    result.Exception = ex;
                    return result;
                }
                lastExpress = express;
            }

            int cOrderStatus = (int)cOrder.COrderStatus;
            UpdateOrder(lastExpress, cOrder, user);
            InsertTask(cOrder.ID, cOrder.MallID, cOrder.ShopID, (int)cOrder.OrderPostStatus, (int)OrderPostStatusEnum.SendingGoods, "发货成功", user.ID, user.NickName, 1);
            ClientMessageTaskBusiness.GetInstance.AddTaskForOrderDelivery(new Order
            {
                ID = cOrder.OrderID,
                MallID = cOrder.MallID
            });
            return result;
        }

        /// <summary>
        /// 更新订单状态
        /// </summary>
        /// <param name="express"></param>
        /// <param name="cOrder"></param>
        /// <param name="user"></param>
        private void UpdateOrder(Express express, CustomOrder cOrder, CMSUserSModel user)
        {
            var historyBusiness = new OrderHistoryBusiness();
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
                order.Updator = user.Name;
                order.UpdatorID = user.ID;
                order.ExpressComCode = express.CompanyCode;
                order.ExpressComName = express.CompanyName;
                order.ExpressNumber = express.ExpressNumber;
                work.OrderRep.Update(order);
                work.Save();
                historyBusiness.AddOneOrderHistory(order.ID, order.UID, order.UserName, "猫酷订单后台发货", OrderOperateType.Order_Send);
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
            .Set(t => t.ShipTime, DateTime.Now).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.Name).Set(t => t.UpdatorID, user.ID));
            if (cOrderStatus == COrderStatus.Accomplished)
            {
                AddConsume(order);
            }
        }

        /// <summary>
        /// 添加消费积分任务
        /// </summary>
        /// <param name="orderHistory"></param>
        /// <param name="orderId"></param>
        public void AddConsume(Order order)
        {
            if (order.PayType != PayType.NoSelect && order.TotalPrice2 > 0)
            {
                //如何该商户开启了消费积分，则新增一条消费积分的任务表，并标识该订单为已经消费积分过(任务中标识)
                var shopConfig = ShopShowConfigRep.GetShopConfigByShopID(order.MallID, order.ShopID);
                if (shopConfig != null && shopConfig.IsConsume)
                {
                    //创建一条消费积分任务
                    ConsumeTask consumeTask = new ConsumeTask()
                    {
                        OrderID = order.ID
                    };

                    ConsumeTaskRep.Insert(consumeTask);
                }
            }
        }


        /// <summary>
        /// 添加express 信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="orderID"></param>
        /// <param name="orderNo"></param>
        /// <param name="shopID"></param>
        /// <param name="company"></param>
        /// <param name="address"></param>
        /// <param name="expressNo"></param>
        /// <param name="userID"></param>
        /// <param name="uName"></param>
        /// <param name="sourceType"></param>
        /// <returns></returns>
        public Express AddExpress(long mallID, long orderID, string orderNo, long shopID, ExpressCompany company, string address, string expressNo, long userID, string uName, SourceType sourceType)
        {
            var express = new Express()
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

            this.ExpressRep.Insert(express);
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


        #region 刷数据

        public void FlushSkuDaily()
        {
            using (var context = new EFContext())
            {
                var skuPriceDailyList = context.SkuPriceDaily.OrderBy(x => x.CreateTime).ToList();
                var productSaleDailyList = context.ProductSaleDaily.ToList();
                foreach (var item in skuPriceDailyList)
                {
                    var dateStr = item.CreateTime.ToString("yyyyMMdd");
                    var dateStr1 = item.CreateTime.AddDays(-1).ToString("yyyyMMdd");
                    //前天得销量
                    var lastSkuPriceDaily = skuPriceDailyList.FirstOrDefault(x => x.DateStr == dateStr1 && x.ProductID == item.ProductID && x.SkuID == item.SkuID && x.Batch == item.Batch) ?? new Entity.Custom.Curve.SkuPriceDaily();
                    var lastProductSaleDaily = productSaleDailyList.FirstOrDefault(x => x.DateStr == dateStr && x.ProductID == item.ProductID && x.SkuID == item.SkuID && x.Batch == item.Batch) ?? new Entity.Custom.Curve.ProductSaleDaily();

                    item.SaleQty = lastProductSaleDaily.SaleQty + lastSkuPriceDaily.SaleQty;
                    item.DepositQty = lastProductSaleDaily.DepositQty + lastSkuPriceDaily.DepositQty;
                    //item.DepositRate = item.SaleQty <= 0 ? 0 : Math.Floor(Convert.ToDecimal(item.DepositQty * 10000 / item.SaleQty)) / 100;
                    //item.GuidePrice = item.SalePrice * (1M + 1.5M * (1M - item.DepositRate / 100M));
                    context.Update(item);
                    context.SaveChanges();
                }
            }
        }


        public void FlushCustomOrder(long corderId, long expressId)
        {
            CustomOrder cOrder = customOrderRep.Get(x => x.ID == corderId);
            Express express = expressRep.Get(x => x.ID == expressId);
            var service = new ExpressService();
            ShoppingMall.General.Helper.SubscribeKuaidi100(express);
            service.Success(express);
            var user = new CMSUserSModel { ID = 0, Name = "数据修复" };
            UpdateOrder(express, cOrder, user);
            InsertTask(cOrder.ID, cOrder.MallID, cOrder.ShopID, (int)cOrder.OrderPostStatus, (int)OrderPostStatusEnum.SendingGoods, "发货成功", user.ID, user.NickName, 1);
            ClientMessageTaskBusiness.GetInstance.AddTaskForOrderDelivery(new Order
            {
                ID = cOrder.OrderID,
                MallID = cOrder.MallID
            });
        }
        #endregion

    }
}
