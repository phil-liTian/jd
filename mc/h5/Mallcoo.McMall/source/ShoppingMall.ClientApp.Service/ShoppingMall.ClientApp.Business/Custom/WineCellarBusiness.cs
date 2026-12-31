using Mall.Entity;
using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.ClientApp.BusinessModel;
using ShoppingMall.ClientApp.BusinessModel.Custom;
using ShoppingMall.ClientApp.Code;
using ShoppingMall.ClientApp.Repository;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using ShoppingMall.ClientApp.ServiceModel.Custom.WineCellar.Response;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Custom;
using ShoppingMall.General.Kuaidi100.SDK.Request;
using ShoppingMall.Repository;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 酒鬼酒定制业务 - 酒窖
    /// </summary>
    public class WineCellarBusiness
    {
        #region GetInstance
        private static Lazy<WineCellarBusiness> _instance = new Lazy<WineCellarBusiness>(() => new WineCellarBusiness());

        public static WineCellarBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private WineCellarBusiness()
        { }

        #region 仓储

        /// <summary>
        /// 酒窖-  仓储
        /// </summary>

        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 续费订单
        /// </summary>
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// 酒窖发货明细
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();



        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 寄存配置
        /// </summary>
        DepositConfigRepository depositConfigRep => RepositoryContainer.Resolve<DepositConfigRepository>();


        /// <summary>
        /// 酒窖寄存历史记录
        /// </summary>
        CellarDepositHositoryRepository cellarDepositHositoryRep => RepositoryContainer.Resolve<CellarDepositHositoryRepository>();

        /// <summary>
        /// 订单 寄存配置
        /// </summary>
        OrderDepositRepository orderDepositRep => RepositoryContainer.Resolve<OrderDepositRepository>();

        /// <summary>
        /// redis 仓储
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 移库单
        /// </summary>
        CustomOrderTransferRepository customOrderTransferRep => RepositoryContainer.Resolve<CustomOrderTransferRepository>();

        /// <summary>
        /// 移库单明细
        /// </summary>
        CustomOrderTransferDetailRepository customOrderTransferDetailRep => RepositoryContainer.Resolve<CustomOrderTransferDetailRepository>();

        /// <summary>
        /// 订单商品明细
        /// </summary>
        CustomOrderSkuRepository customOrderSkuRep => RepositoryContainer.Resolve<CustomOrderSkuRepository>();

        /// <summary>
        /// 定制明细
        /// </summary>
        OrderCustomizeDetailRepository orderCustomizeDetailRep => RepositoryContainer.Resolve<OrderCustomizeDetailRepository>();

        /// <summary>
        /// 订阅消息
        /// </summary>
        MsgAuthApplyRecordRepository msgAuthApplyRecordRep => RepositoryContainer.Resolve<MsgAuthApplyRecordRepository>();

        /// <summary>
        /// 酒窖定制信息保存
        /// </summary>
        CellarCustomizeDetailRepository cellarCustomizeDetailRep => RepositoryContainer.Resolve<CellarCustomizeDetailRepository>();

        /// <summary>
        /// 定制商品配置
        /// </summary>
        CustomConfigRepository customConfigRep => RepositoryContainer.Resolve<CustomConfigRepository>();


        #endregion


        /// <summary>
        /// 通过ID获取
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public WineCellar getByID(long id, long mallID, long uid)
        {
            return wineCellarRep.Get(x => x.MallID == mallID && x.UID == uid && x.ID == id);
        }



        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="actId"></param>
        /// <returns></returns>
        public List<WineCellar> getList(long mid, long uid, int pi = 1, int ps = 10)
        {
            return wineCellarRep.GetList(mid, uid, pi, ps);
        }


        /// <summary>
        /// 获取寄送发货记录
        /// </summary>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<CellarDeliveryDetail> GetCellarDeliveryDetails(long cellarId, long mallID)
        {
            return cellarDeliveryDetailRep.GetList(x => x.CellarID == cellarId && x.MallID == mallID && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.DeliveryStatus != CDeliveryStatus.SendFail, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending, readPreference: ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 获取寄送发货记录
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>
        public List<CellarDeliveryDetail> GetCellarDeliveryDetails(List<long> cellarIds)
        {
            return cellarDeliveryDetailRep.GetList(x => cellarIds.Contains(x.CellarID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.DeliveryStatus != CDeliveryStatus.SendFail);
        }

        /// <summary>
        /// 获取续费订单记录
        /// </summary>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<RenewOrder> GetRenewOrders(long cellarId, long mallID, long uid)
        {
            return renewOrderRep.GetList(x => x.CellarID == cellarId
            && x.OrderType != RenewOrderType.Order
            && x.MallID == mallID && x.UID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.ReOrderStatus != ReOrderStatus.Canceled && x.ReOrderStatus != ReOrderStatus.UnPay
            , sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);
        }


        /// <summary>
        /// 获取续费订单记录
        /// </summary>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<RenewOrder> GetRenewOrders(long cellarId, long mallID, long uid, List<RenewOrderType> renewOrderTypes)
        {
            return renewOrderRep.GetList(x => x.CellarID == cellarId
            && renewOrderTypes.Contains(x.OrderType)
            && x.MallID == mallID && x.UID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.ReOrderStatus != ReOrderStatus.Canceled && x.ReOrderStatus != ReOrderStatus.UnPay
            , sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取续费订单记录
        /// </summary>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<RenewOrder> GetRenewOrderList(long cellarId, long mallID, long uid, List<RenewOrderType> renewOrderTypes)
        {
            return renewOrderRep.GetList(x => (x.CellarID == cellarId || x.NewCellarID == cellarId)
            && renewOrderTypes.Contains(x.OrderType)
            && x.MallID == mallID && x.UID == uid && x.Status == Mallcoo.Lib.Enum.Status.Normal
            && x.ReOrderStatus != ReOrderStatus.Canceled && x.ReOrderStatus != ReOrderStatus.UnPay
            , sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取续费订单记录
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>
        public List<RenewOrder> GetRenewOrders(List<long> cellarIds)
        {
            return renewOrderRep.GetList(x => cellarIds.Contains(x.CellarID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ReOrderStatus != ReOrderStatus.Canceled);
        }

        /// <summary>
        /// 获取待处理得 移库单
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>
        public List<CustomOrderTransfer> GetTransfers(List<long> cellarIds)
        {
            return customOrderTransferRep.GetList(x => cellarIds.Contains(x.CellarID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.TransferStatus != TransferStatusEnum.Complete);
        }

        /// <summary>
        /// 操作酒窖的Quantity，需要原子性操作
        /// </summary>
        /// <param name="id"></param>
        /// <param name="num"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public WineCellar OperatingQuantity(long id, long num, long? max, CellarStatus? cellarStatus = CellarStatus.Depositing)
        {
            return wineCellarRep.OperatingQuantity(id, num, max, cellarStatus);
        }


        /// <summary>
        /// 获取酒窖最早寄存时间
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public DateTime? GetEarliestDate(long mallID, long uid)
        {
            if (uid == 0) { return null; }
            var wineCellar = wineCellarRep.Get(x => x.MallID == mallID && x.UID == uid && x.StartTime.HasValue && x.Status == Status.Normal
            && (x.CellarStatus == CellarStatus.Depositing || x.CellarStatus == CellarStatus.Gifting || x.CellarStatus == CellarStatus.Transfer)
            , sortExp: x => x.StartTime, sortType: MongoDB.Repository.SortType.Ascending);
            return wineCellar?.StartTime;
        }

        /// <summary>
        /// 插入酒窖记录
        /// </summary>
        /// <param name="wineCellar"></param>
        public void InsertNewCellar(WineCellar wineCellar)
        {
            wineCellarRep.Insert(wineCellar);

            CellarNotifyTaskService.GetInstance.SaveCellarExpireTask(wineCellar.MallID, wineCellar.ID, wineCellar.ExpireTime);
        }

        /// <summary>
        /// 酒窖已完成
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <returns></returns>
        public Result WineCelarCompleted(WineCellar wineCellar, CellarStatus cellarStatus)
        {
            var result = new Result();


            wineCellarRep.UpdateOne(x => x.ID == wineCellar.ID, x => x.Set(t => t.CellarStatus, cellarStatus)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "转赠确认-订单确认完成").Set(t => t.UpdatorID, 0));
            return result;
        }

        /// <summary>
        /// 酒窖续费
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<CellarRenewModel> CellarRenew(WineCellar wineCellar, int giftingQuantity, CellarRenewTypeEnum renewType, User user, string customCompletePay_Url)
        {
            var result = new Result<CellarRenewModel>();
            //1秒钟 同一个用户只能下一笔订单 强制锁
            bool lockedForce = OrderRep_Redis.LockeTake(user.ID, "OS_FORCE", 1);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "下单中，请勿重复提交";
                return result;
            }
            result.Data = new CellarRenewModel();
            var depositConfig = GetOrderDeposit(wineCellar);
            if (depositConfig == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存相关配置";
                return result;
            }
            var depositItem = GetDepositItem(depositConfig, wineCellar);
            if (depositItem == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存相关配置";
                return result;
            }
            bool locked = OrderRep_Redis.LockeTake(user.ID, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            var nowTime = DateTime.Now;
            int expMonth = 12;//按照1年12月来算
            //保留两位小数
            decimal costPrice = depositItem.UnitFee * (wineCellar.Quantity + giftingQuantity);
            if (renewType == CellarRenewTypeEnum.OneMonth)
            {
                expMonth = 1;
                costPrice = (Math.Ceiling(depositItem.UnitFee * 100 / 12) / 100) * (wineCellar.Quantity + giftingQuantity);
            }
            RenewOrder entity = GetRenewOrder(wineCellar, wineCellar.Quantity + giftingQuantity, depositConfig, depositItem, user, expMonth, costPrice, nowTime, RenewOrderType.Renew);
            //生成支付单
            var res = CashPay(entity, wineCellar, customCompletePay_Url);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                renewOrderRep.UpdateOne(x => x.ID == entity.ID && x.Status == Status.Freezed, x =>
               x.Set(t => t.Remark, "创建支付单失败").Set(t => t.Status, Status.Deleted)
               .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
                //解除并发锁
                OrderRep_Redis.LockRelease(user.ID, "OS");
                return result;
            }
            //如是免费 则直接成功
            if (entity.Amount == 0)
            {
                entity.ReOrderStatus = ReOrderStatus.Complete;
            }
            renewOrderRep.UpdateOne(x => x.ID == entity.ID && x.Status == Status.Freezed, x =>
            x.Set(t => t.ReOrderStatus, entity.ReOrderStatus).Set(t => t.Status, Status.Normal)
            .Set(t => t.PayOrderNo, entity.PayOrderNo)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            //无需支付则 调整私人酒窖 相关时间 
            if (entity.Amount == 0)
            {
                UpdateWineCellar(wineCellar, entity, user);
            }
            result.Data.PayOrderId = entity.PayOrderNo;
            result.Data.ReOrderNo = entity.ReOrderNo;
            result.Data.Price = entity.Amount;
            //解除并发锁
            OrderRep_Redis.LockRelease(user.ID, "OS");
            return result;
        }

        /// <summary>
        /// 获取寄存方式
        /// </summary>
        /// <param name="depositConfig"></param>
        /// <param name="wineCellar"></param>
        /// <returns></returns>
        private DepositItem GetDepositItem(DepositConfig depositConfig, WineCellar wineCellar)
        {
            //若数据不存在 则获取下单时 保存得配置
            var depositItem = depositConfig.Items.FirstOrDefault(x => x.UniqueID == wineCellar.DUniqueID);
            if (depositItem != null) { return depositItem; }
            var orderDeposit = orderDepositRep.Get(x => x.COrderID == wineCellar.COrderID && x.COrderDetailID == wineCellar.COrderDetailID);
            if (orderDeposit == null) { return null; }
            depositItem = new DepositItem
            {
                UniqueID = orderDeposit.DUniqueID,
                Desc = orderDeposit.Desc,
                UnitFee = wineCellar.DepositFee,
                Name = orderDeposit.Name,
                Photo = orderDeposit.Photo

            };
            return depositItem;
        }

        /// <summary>
        /// 获取寄存配置
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <returns></returns>
        private DepositConfig GetOrderDeposit(WineCellar wineCellar)
        {
            return depositConfigRep.Get(x => x.ID == wineCellar.DepositID && x.Status == Status.Normal);
        }

        /// <summary>
        /// 续费单完成  更新酒窖相关信息
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="entity"></param>
        /// <param name="user"></param>
        private void UpdateWineCellar(WineCellar wineCellar, RenewOrder entity, User user)
        {
            DateTime startChargeTime = GetTime(wineCellar.ExpireTime.Value, entity.ReOrderDeposit.BillTime, entity.ReOrderDeposit.BillType);
            DateTime LastPayTime = GetTime(entity.ExpireTime.Value, -entity.ReOrderDeposit.RenewTime, entity.ReOrderDeposit.RenewType);
            var update = WineCellarRepository.Update.Set(t => t.DepositID, entity.DepositID).Set(t => t.DepositName, entity.DepositName)
             .Set(t => t.DUniqueID, entity.DUniqueID).Set(t => t.ExpireTime, entity.ExpireTime).Set(t => t.RecycleTime, entity.RecycleDate).Set(t => t.StartTime, entity.StartTime)
             .Set(t => t.StartChargeTime, startChargeTime).Set(t => t.LastPayTime, LastPayTime)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID);
            update = update.Set(t => t.DepositFee, entity.ReOrderDeposit.DepositFee);
            wineCellarRep.UpdateOne(x => x.ID == wineCellar.ID, update);
            CellarNotifyTaskService.GetInstance.SaveCellarExpireTask(wineCellar.MallID, wineCellar.ID, entity.ExpireTime);
            AddCellarDepositHository(wineCellar, entity, user);
        }

        /// <summary>
        /// 生成酒窖寄存方式历史记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="entity"></param>
        /// <param name="user"></param>
        private void AddCellarDepositHository(WineCellar wineCellar, RenewOrder entity, User user)
        {
            var history = new CellarDepositHository(user.ID, user.Name);
            history.MallID = wineCellar.MallID;
            history.COrderID = wineCellar.COrderID;
            history.COrderDetailID = wineCellar.COrderDetailID;
            history.CellarID = wineCellar.ID;
            history.ShopID = wineCellar.ShopID;
            history.UID = wineCellar.UID;
            history.Quantity = entity.Quantity;
            history.Name = entity.DepositName;
            history.Photo = entity.Photo;
            history.Amount = Convert.ToDouble(entity.Amount);
            history.DepositID = entity.DepositID;
            history.DUniqueID = entity.DUniqueID;
            history.Desc = entity.Desc;
            history.BillTime = entity.ReOrderDeposit.BillTime;
            history.BillType = entity.ReOrderDeposit.BillType;
            history.EffectTime = entity.ReOrderDeposit.EffectTime;
            history.RecycleTime = entity.ReOrderDeposit.RecycleTime;
            history.RecycleType = entity.ReOrderDeposit.RecycleType;
            history.RenewTime = entity.ReOrderDeposit.RenewTime;
            history.RenewType = entity.ReOrderDeposit.RenewType;
            cellarDepositHositoryRep.Insert(history);
        }

        /// <summary>
        /// 创建支付单
        /// </summary>
        /// <param name="renewOrder"></param>
        /// <param name="wineCellar"></param>
        /// <returns></returns>
        private Result CashPay(RenewOrder renewOrder, WineCellar wineCellar, string customCompletePay_Url)
        {
            var result = new Result();
            if (renewOrder.Amount == 0) { return result; }
            string completePay_Url = string.Format(customCompletePay_Url, renewOrder.MallID);
            var payOrderRequest = new Mc.PayCenter.Protocol.PayOrderRequest()
            {
                OrderNo = renewOrder.ReOrderNo,
                Amount = renewOrder.Amount,
                MallId = renewOrder.MallID,
                OrderDes = "积分商城",
                UserId = renewOrder.UID,
                ExpireMintues = 15,
                PayTarget = 29,
                ReturnUrl = completePay_Url,
                CreateTime = DateTime.Now,
                OrderType = "电商酒转库"
            };
            StringBuilder sb_ExtendStr = new StringBuilder();
            var key = string.Format("{0}[{1}]", "酒窖", wineCellar.CellarNo);
            var value = string.Format("数量 x {0}", renewOrder.Quantity);
            sb_ExtendStr.Append(string.Format("\"{0}\":\"{1}\",", key, value));
            payOrderRequest.ExtendStr = sb_ExtendStr.ToString();
            if (!string.IsNullOrEmpty(payOrderRequest.ExtendStr))
            {
                payOrderRequest.ExtendStr = "{" + payOrderRequest.ExtendStr.TrimEnd(',') + "}";
            }
            try
            {
                var payOrderResponse = Mc.PayCenter.Client.PayService.Instance.CreatePayOrder(payOrderRequest);
                if (payOrderResponse.Code != (int)CodeEnum.Success)
                {

                    result.Code = (CodeEnum)payOrderResponse.Code;
                    result.Message = payOrderResponse.Message;
                    return result;
                }
                renewOrder.PayOrderNo = payOrderResponse.Data.PayOrderId;

            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error;
                result.Message = "创建支付单失败";
                return result;
            }


            return result;
        }

        /// <summary>
        /// 生成RenewOrder实体
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="depositConfig"></param>
        /// <param name="depositItem"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private RenewOrder GetRenewOrder(WineCellar wineCellar, int quantity, DepositConfig depositConfig, DepositItem depositItem, User user, int expMonth, decimal costPrice, DateTime nowTime, RenewOrderType renewOrderType = RenewOrderType.Renew)
        {
            DateTime expireTime = wineCellar.ExpireTime.Value.AddMonths(expMonth);
            //续费一个月按照 31天来算
            if (expMonth == 1)
            {
                expireTime = wineCellar.ExpireTime.Value.AddDays(31);
            }
            if (renewOrderType == RenewOrderType.Change || renewOrderType == RenewOrderType.PartChange)
            {
                expireTime = wineCellar.ExpireTime.Value;
                //表示是免费期间,转库 按照当前时间往后推算1年（12月）
                if (wineCellar.FreeDuration > 0)
                {
                    expireTime = DateTime.Now.AddMonths(12);
                }
            }
            var entity = new RenewOrder(user.ID, user.NickName);
            entity.MallID = wineCellar.MallID;
            entity.Quantity = quantity;
            entity.OrderType = renewOrderType;
            entity.ReOrderNo = AutoIncrementedBusiness.GetInstance.GetRenewNo(wineCellar.MallID);
            entity.ReOrderStatus = ReOrderStatus.UnPay;
            entity.ShopID = wineCellar.ShopID;
            entity.UID = wineCellar.UID;
            entity.COrderID = wineCellar.COrderID;
            entity.COrderDetailID = wineCellar.COrderDetailID;
            entity.CellarID = wineCellar.ID;
            entity.Days = expMonth;
            entity.DepositID = depositConfig.ID;
            entity.OverDays = (int)Math.Ceiling((DateTime.Now - wineCellar.ExpireTime.Value).TotalDays);
            if (entity.OverDays < 0) { entity.OverDays = 0; }
            entity.RecycleDate = GetTime(expireTime, depositConfig.RecycleTime, depositConfig.RecycleType);
            entity.ExpireTime = expireTime;
            entity.Amount = costPrice;
            entity.StartTime = wineCellar.StartTime;
            entity.PayOrderNo = "";
            entity.DepositName = depositItem.Name;
            entity.DUniqueID = depositItem.UniqueID;
            entity.Photo = depositItem.Photo;
            entity.Desc = depositItem.Desc;
            entity.PayType = PayType.NoSelect;
            entity.ReOrderDeposit.RecycleTime = depositConfig.RecycleTime;
            entity.ReOrderDeposit.RecycleType = depositConfig.RecycleType;
            entity.ReOrderDeposit.RenewTime = depositConfig.RenewTime;
            entity.ReOrderDeposit.RenewType = depositConfig.RenewType;
            entity.ReOrderDeposit.DepositFee = depositItem.UnitFee;
            entity.ReOrderDeposit.EffectTime = depositConfig.EffectTime;
            entity.ReOrderDeposit.BillTime = depositConfig.BillTime;
            entity.ReOrderDeposit.BillType = depositConfig.BillType;
            entity.Status = Status.Freezed;
            renewOrderRep.Insert(entity);
            return entity;
        }

        /// <summary>
        /// 根据类型获取时间
        /// </summary>
        /// <param name="now"></param>
        /// <param name="time"></param>
        /// <param name="recycleType"></param>
        /// <returns></returns>
        public DateTime GetTime(DateTime now, int time, DateTimePeriodType recycleType)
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
        /// 转库
        /// </summary>
        /// <returns></returns>
        public async Task<Result<CellarRenewModel>> CellarChange(CellarChangeRequest request, WineCellar wineCellar, User user, string customCompletePay_Url)
        {
            var result = new Result<CellarRenewModel>();

            //1秒钟 同一个用户只能下一笔订单 强制锁
            bool lockedForce = OrderRep_Redis.LockeTake(user.ID, "OS_FORCE", 1);
            if (!lockedForce)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "下单中，请勿重复提交";
                return result;
            }

            result.Data = new CellarRenewModel();
            var depositConfig = depositConfigRep.Get(x => x.MallID == wineCellar.MallID && x.ShopID == wineCellar.ShopID);
            if (depositConfig == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存相关配置";
                return result;
            }
            var depositItem = depositConfig.Items.FirstOrDefault(x => x.UniqueID == request.DepositUniqueID);
            if (depositItem == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存方式";
                return result;
            }
            bool locked = OrderRep_Redis.LockeTake(user.ID, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "订单正在处理中，请勿重复操作";
                return result;
            }
            bool isAll = request.Quantity == wineCellar.Quantity;
            var nowTime = DateTime.Now;
            int expMonth = 12;
            //保留两位小数
            decimal costPrice = (depositItem.UnitFee - wineCellar.DepositFee) * request.Quantity;
            if (costPrice < 0) { costPrice = 0; }
            RenewOrder entity = GetRenewOrder(wineCellar, request.Quantity, depositConfig, depositItem, user, expMonth, costPrice, nowTime, isAll ? RenewOrderType.Change : RenewOrderType.PartChange);
            //创建移库单
            Result<Tuple<CustomOrderTransfer, List<CustomOrderTransferDetail>>> transferRes = await GetOrderTransfer(entity, wineCellar, user);
            if (transferRes.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = transferRes.Message;
                //解除并发锁
                OrderRep_Redis.LockRelease(user.ID, "OS");
                return result;
            }
            UpdateCellarQuantity(wineCellar.ID, -request.Quantity, user.ID, user.NickName, CellarStatus.Transfer);
            var res = CashPay(entity, wineCellar, customCompletePay_Url);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
                UpdateCellarQuantity(wineCellar.ID, request.Quantity, user.ID, user.NickName, CellarStatus.Depositing);
                renewOrderRep.UpdateOne(x => x.ID == entity.ID && x.Status == Status.Freezed, x =>
                x.Set(t => t.Remark, "创建支付单失败").Set(t => t.Status, Status.Deleted)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
                //解除 订单商品明细的状态
                CustomOrderTransferService.GetInstance.RollBack(entity.ID, user.ID, "创建支付单失败");
                //解除并发锁
                OrderRep_Redis.LockRelease(user.ID, "OS");
                return result;
            }
            WineCellar newWineCellar = SaveNewWineCellar(wineCellar, entity, user);
            //如是免费 则直接成功
            if (entity.Amount == 0) { entity.ReOrderStatus = ReOrderStatus.Paid; }
            renewOrderRep.UpdateOne(x => x.ID == entity.ID, x =>
            x.Set(t => t.ReOrderStatus, entity.ReOrderStatus).Set(t => t.Status, Status.Normal).Set(t => t.NewCellarID, newWineCellar.ID)
            .Set(t => t.PayOrderNo, entity.PayOrderNo)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            result.Data.PayOrderId = entity.PayOrderNo;
            result.Data.ReOrderNo = entity.ReOrderNo;
            result.Data.Price = entity.Amount;

            UpdateOrderTransferNewWineCellar(transferRes.Data.Item1.ID, newWineCellar);
            if (isAll)
            {
                UpdateOldWineCellar(entity, wineCellar);
            }
            else if (entity.Amount == 0)
            {
                UpdateOldWineCellarStatus(wineCellar);
            }

            if (entity.Amount == 0)
            {
                //支付成功修改移库单的数据状态
                UpdateOrderTransfer(transferRes.Data.Item1.ID);
                CustomOrderTransferService.GetInstance.ComfirmPosition(transferRes.Data.Item1, entity.MallID, user.ID, user.NickName);
                //添加酒窖单过期任务
                CellarNotifyTaskService.GetInstance.SaveCellarExpireTask(newWineCellar.MallID, newWineCellar.ID, newWineCellar.ExpireTime);
            }

            //添加订阅消息授权记录
            msgAuthApplyRecordRep.InsertRecord(wineCellar.MallID, user.ID, transferRes.Data.Item1.ID, SubscribeMsgNodeType.Warehouser_Transfer, request.MsgAuthApplyId);

            //解除并发锁
            OrderRep_Redis.LockRelease(user.ID, "OS");
            return result;
        }



        /// <summary>
        /// 更新转库单的新酒窖ID
        /// </summary>
        /// <param name="transferId"></param>
        /// <param name="newWineCellar"></param>
        private void UpdateOrderTransferNewWineCellar(long transferId, WineCellar newWineCellar)
        {
            customOrderTransferRep.UpdateOne(x => x.ID == transferId, x =>
              x.Set(t => t.CellarID, newWineCellar.ID));
        }



        /// <summary>
        /// 更新移库单Status的状态
        /// </summary>
        /// <param name="transferId"></param>
        private void UpdateOrderTransfer(long transferId)
        {
            customOrderTransferRep.UpdateOne(x => x.ID == transferId, x =>
                x.Set(t => t.Status, Status.Normal));
            customOrderTransferDetailRep.UpdateMany(x => x.OrderTransferID == transferId,
                x => x.Set(t => t.Status, Status.Normal));
        }

        /// <summary>
        /// 创建移库单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private async Task<Result<Tuple<CustomOrderTransfer, List<CustomOrderTransferDetail>>>> GetOrderTransfer(RenewOrder entity, WineCellar wineCellar, User user)
        {
            var result = new Result<Tuple<CustomOrderTransfer, List<CustomOrderTransferDetail>>>();
            var cOrder = customOrderRep.Get(x => x.ID == entity.COrderID);
            var cOrderDetail = customOrderDetailRep.Get(x => x.ID == entity.COrderDetailID && x.COrderID == entity.COrderID);
            Result<List<Tuple<string, string, string>>> res = await GetProductNewPosition(entity, user.ID);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = "转库失败:" + res.Message;
                return result;
            }
            CustomOrderTransfer transfer = new CustomOrderTransfer();
            //订单支付成功后再修改成正常的状态
            transfer.Status = Status.Freezed;
            transfer.MallID = entity.MallID;
            transfer.ShopID = entity.ShopID;
            transfer.RenewOrderID = entity.ID;
            transfer.OperateID = user.ID;
            transfer.Operator = user.NickName;
            transfer.OrderNo = cOrder.OrderNo;
            transfer.OriginalCellarID = entity.CellarID;
            transfer.OriginalDepositName = wineCellar.DepositName;
            transfer.COrderDetailID = entity.COrderDetailID;
            transfer.COrderID = entity.COrderID;
            transfer.CellarID = entity.NewCellarID;
            transfer.DepositID = entity.DepositID;
            transfer.DepositName = entity.DepositName;
            transfer.DUniqueID = entity.DUniqueID;
            transfer.ProductID = cOrderDetail.ProductID;
            transfer.ProductName = cOrderDetail.ProductName;
            transfer.ProductSpecCode = cOrderDetail.ProductSpecCode;
            transfer.PropertyValuIds = cOrderDetail.PropertyValueIds;
            transfer.Quantity = entity.Quantity;
            transfer.TransferNo = AutoIncrementedBusiness.GetInstance.GetTransferNo(wineCellar.MallID);
            transfer.TransferStatus = TransferStatusEnum.ToBeDelivered;
            transfer.WorkShopType = cOrder.WorkShopType;
            transfer.ProductPhoto = GetProductPhoto(cOrderDetail);
            customOrderTransferRep.Insert(transfer);
            List<CustomOrderTransferDetail> transferDatails = GetTransferDatail(transfer, res.Data, user);
            result.Data = new Tuple<CustomOrderTransfer, List<CustomOrderTransferDetail>>(transfer, transferDatails);
            return result;
        }

        /// <summary>
        /// 获取酒标与酒标背景 组合图
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        private string GetProductPhoto(CustomOrderDetail entity)
        {
            List<OrderCustomizeDetail> customizeList = orderCustomizeDetailRep.GetListByOrderId(entity.COrderID);
            long wineLabelID = customizeList.FirstOrDefault(x => x.COrderDetailID == entity.ID && x.Type == CustomConfigType.WineLabel)?.CustomConfigID ?? 0;
            long wineLabelBackID = customizeList.FirstOrDefault(x => x.COrderDetailID == entity.ID && x.Type == CustomConfigType.WineLabelBack)?.CustomConfigID ?? 0;
            var wineBody = customizeList.FirstOrDefault(x => x.COrderDetailID == entity.ID && x.Type == CustomConfigType.WineBody) ?? new OrderCustomizeDetail();
            string photoUrl = CustomPrePhotoBusiness.GetInstance.GetPhoto(entity.MallID, wineLabelID, wineLabelBackID, wineBody.Property4);
            if (string.IsNullOrEmpty(photoUrl))
            {
                photoUrl = PhotoBusiness.GetInstance.GetDefaultPhoto(entity.ProductID, PhotoType.ProductPhoto)?.Url ?? "";
            }
            return photoUrl;
        }

        /// <summary>
        /// 创建移库单明细
        /// </summary>
        /// <param name="transfer"></param>
        /// <param name="data"></param>
        /// <param name="user"></param>
        private List<CustomOrderTransferDetail> GetTransferDatail(CustomOrderTransfer transfer, List<Tuple<string, string, string>> data, User user)
        {
            // 需要筛选可用的商品
            var orderSkuList = customOrderSkuRep.GetList(x => x.COrderID == transfer.COrderID && x.CellarID == transfer.OriginalCellarID
            && x.OrderSkuStatus == CustomOrderSkuStatus.Completed);
            List<CustomOrderTransferDetail> list = new List<CustomOrderTransferDetail>();
            int index = 0;
            List<long> orderSkuIds = new List<long>();
            foreach (var item in data)
            {
                var orderSku = orderSkuList[index];
                var detail = new CustomOrderTransferDetail();
                detail.COrderID = transfer.COrderID;
                detail.COrderDetailID = transfer.COrderDetailID;
                detail.CustomOrderSkuID = orderSku.ID;
                detail.OrderTransferID = transfer.ID;
                detail.MallID = transfer.MallID;
                detail.ShopID = transfer.ShopID;
                detail.TransferNo = transfer.TransferNo;
                detail.WareHouseNum = item.Item1;
                detail.ShelfNum = item.Item2;
                detail.GridNum = item.Item3;
                detail.ProductID = transfer.ProductID;
                detail.ProductSpecCode = transfer.ProductSpecCode;
                detail.PropertyValuIds = transfer.PropertyValuIds;

                detail.OriginalWareHouseNum = orderSku.WareHouseNum;
                detail.OriginalShelfNum = orderSku.ShelfNum;
                detail.OriginalGridNum = orderSku.GridNum;
                detail.TransferDetailStatus = 0;//todo

                //订单支付成功后再修改成正常的状态
                detail.Status = Status.Freezed;

                detail.Creator = user.NickName;
                detail.CreatorID = user.ID;
                detail.Updator = user.NickName;
                detail.UpdatorID = user.ID;
                index++;
                list.Add(detail);
                orderSkuIds.Add(orderSku.ID);
            }
            if (list.Count > 0)
            {
                customOrderTransferDetailRep.InsertBatch(list);

                // 修改订单商品明细状态
                customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.OrderSkuStatus, CustomOrderSkuStatus.Transferred));
            }

            return list;
        }

        /// <summary>
        /// 预定商品存储位置
        /// </summary>
        /// <param name="newCellarID"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        private async Task<Result<List<Tuple<string, string, string>>>> GetProductNewPosition(RenewOrder entity, long uid)
        {
            var result = new Result<List<Tuple<string, string, string>>>();
            var request = new ReserveGridRequest();
            request.DUniqueID = entity.DUniqueID;
            request.Quantity = entity.Quantity;
            request.UserID = uid;
            request.WineCellarID = entity.CellarID;
            var res = await ReserveGridService.GetInstance.Execute(request, entity.MallID, entity.DUniqueID);
            if (res.BizCode != 1)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Msg;
                return result;
            }
            result.Data = res.Data.ReserveGridModelList.Select(x => new Tuple<string, string, string>(x.WareHouseNum, x.ShelfNum, x.GridNum)).ToList();
            return result;
        }



        /// <summary>
        /// 如果无需支付 则原酒窖单变成 寄存中
        /// </summary>
        /// <param name="wineCellar"></param>
        private void UpdateOldWineCellarStatus(WineCellar wineCellar)
        {
            wineCellarRep.UpdateOne(x => x.ID == wineCellar.ID, x => x.Set(t => t.CellarStatus, CellarStatus.Depositing)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "").Set(t => t.UpdatorID, 0));
        }

        /// <summary>
        /// 生成新的酒窖记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="renewOrder"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private WineCellar SaveNewWineCellar(WineCellar wineCellar, RenewOrder renewOrder, User user)
        {
            WineCellar newWineCellar = ModelConverter.ConvertObject<WineCellar, WineCellar>(wineCellar);
            DateTime startChargeTime = GetTime(wineCellar.ExpireTime.Value, renewOrder.ReOrderDeposit.BillTime, renewOrder.ReOrderDeposit.BillType);
            DateTime lastPayTime = GetTime(renewOrder.ExpireTime.Value, -renewOrder.ReOrderDeposit.RenewTime, renewOrder.ReOrderDeposit.RenewType);
            newWineCellar.Status = Status.Normal;
            newWineCellar.CreateTime = DateTime.Now;
            newWineCellar.UpdateTime = DateTime.Now;
            newWineCellar.Creator = user.NickName;
            newWineCellar.CreatorID = user.ID;
            newWineCellar.Updator = user.NickName;
            newWineCellar.UpdatorID = user.ID;
            newWineCellar.LastPayTime = lastPayTime;
            newWineCellar.StartChargeTime = startChargeTime;
            newWineCellar.DepositID = renewOrder.DepositID;
            newWineCellar.DUniqueID = renewOrder.DUniqueID;
            newWineCellar.FreeDuration = 0;
            newWineCellar.DepositName = renewOrder.DepositName;
            newWineCellar.ExpireTime = renewOrder.ExpireTime;
            newWineCellar.RecycleTime = renewOrder.RecycleDate;
            newWineCellar.StartTime = wineCellar.StartTime;
            newWineCellar.Quantity = renewOrder.Quantity;
            newWineCellar.DepositFee = renewOrder.ReOrderDeposit.DepositFee;
            newWineCellar.CellarStatus = CellarStatus.UnDeposit;
            newWineCellar.Status = Status.Normal;
            newWineCellar.UserName = user.NickName;
            newWineCellar.UID = user.ID;
            newWineCellar.Mobile = user.Mobile;
            if (wineCellar.ParentCellars != null && wineCellar.ParentCellars.Count == 0)
            {
                newWineCellar.ParentCellars.AddRange(wineCellar.ParentCellars);
            }
            if (newWineCellar.ParentCellars == null) { newWineCellar.ParentCellars = new List<ParentCellar>(); }
            newWineCellar.ParentCellars.Add(new ParentCellar()
            {
                CellarID = wineCellar.ID,
                DepositID = wineCellar.DepositID,
                DepositName = wineCellar.DepositName,
                DUniqueID = wineCellar.DUniqueID,
                SourceType = 2,
                CreateTime = DateTime.Now
            });
            wineCellarRep.Insert(newWineCellar);
            AddCellarDepositHository(newWineCellar, renewOrder, user);
            AddCellarCustomize(wineCellar, newWineCellar, user);
            return newWineCellar;
        }

        private void AddCellarCustomize(WineCellar wineCellar, WineCellar newWineCellar, User user)
        {
            //若未调整过定制信息，则先不保存新的定制详情，即按照订单的定制信息来
            var cellarCustomizeList = CustomBusiness.GetInstance.GetCellarCustomizeList(wineCellar.MallID, wineCellar.ID);
            if (cellarCustomizeList.Count == 0)
            {
                return;
            }
            var newCellarCustomizeList = new List<CellarCustomizeDetail>();
            foreach (var item in cellarCustomizeList)
            {
                item.ID = 0;
                item.CellarID = newWineCellar.ID;
                item.CreateTime = DateTime.Now;
                item.UpdateTime = DateTime.Now;
                item.Updator = user.NickName;
                item.UpdatorID = user.ID;
                item.Creator = user.NickName;
                item.CreatorID = user.ID;
                newCellarCustomizeList.Add(item);
            }
            SaveCellarCustomizeDetail(newCellarCustomizeList);

            var photos = CustomPhotoBusiness.GetInstance.GetPhotos(wineCellar.MallID, wineCellar.ID, new List<CustomPhotoType> { CustomPhotoType.Cellar_WishTitle, CustomPhotoType.Cellar_WishContent });
            var customPhotos = new List<CustomPhoto>();
            foreach (var item in photos)
            {
                item.ID = 0;
                item.RID = newWineCellar.ID;
                item.CreateTime = DateTime.Now;
                customPhotos.Add(item);
            }
            CustomPhotoBusiness.GetInstance.InsertBatch(customPhotos);
        }

        /// <summary>
        /// 更细老酒窖状态
        /// </summary>
        /// <param name="renewOrder"></param>
        private void UpdateOldWineCellar(RenewOrder renewOrder, WineCellar wineCellar)
        {
            //如酒窖无 转赠 无寄送 全部转库时 需要修改酒窖状态为 已转库
            if (giftRecordRep.Count(x => x.CellarID == renewOrder.CellarID && x.GiftStatus != GiftStatus.Canceled) != 0)
            {
                UpdateOldWineCellarStatus(wineCellar);
                return;
            }
            if (cellarDeliveryDetailRep.Count(x => x.CellarID == renewOrder.CellarID) != 0)
            {
                UpdateOldWineCellarStatus(wineCellar);
                return;
            }
            CellarStatus cellarStatus = CellarStatus.Transfered;
            if (renewOrder.Amount > 0) { cellarStatus = CellarStatus.Transfer; }
            wineCellarRep.UpdateOne(x => x.ID == renewOrder.CellarID, x => x.Set(t => t.CellarStatus, cellarStatus)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "").Set(t => t.UpdatorID, 0));
        }


        /// <summary>
        /// 更新酒窖数量
        /// </summary>
        /// <param name="wineCellarID"></param>
        /// <param name="quantity"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        private void UpdateCellarQuantity(long wineCellarID, int quantity, long uid, string uName, CellarStatus cellarStatus = CellarStatus.Transfer)
        {
            wineCellarRep.UpdateOne(x => x.ID == wineCellarID, x => x.Inc(t => t.Quantity, quantity)
            .Set(t => t.CellarStatus, cellarStatus)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, uName).Set(t => t.UpdatorID, uid));
        }

        /// <summary>
        /// 取消转库
        /// </summary>
        /// <param name="request"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result CancelCellarChange(CancelCellarChangeRequest request, User user)
        {
            var result = new Result();
            bool locked = OrderRep_Redis.LockeTake(user.ID, "OS");
            if (!locked)
            {
                result.Code = CodeEnum.RepeatSubmit;
                result.Message = "正在处理中，请勿重复操作";
                return result;
            }
            var renewOrder = renewOrderRep.Get(x => x.MallID == request.MallID && x.ReOrderNo == request.ReOrderNo && x.UID == user.ID);
            if (renewOrder == null)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "参数错误";
                //解除并发锁
                OrderRep_Redis.LockRelease(user.ID, "OS");
                return result;
            }
            if (renewOrder.ReOrderStatus != ReOrderStatus.UnPay)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "订单状态已变更，不能取消";
                //解除并发锁
                OrderRep_Redis.LockRelease(user.ID, "OS");
                return result;
            }
            wineCellarRep.UpdateOne(x => x.ID == renewOrder.CellarID, x => x.Inc(t => t.Quantity, renewOrder.Quantity)
                    .Set(t => t.CellarStatus, CellarStatus.Depositing)
                    .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            wineCellarRep.UpdateOne(x => x.ID == renewOrder.NewCellarID, x => x
                    .Set(t => t.Status, Mallcoo.Lib.Enum.Status.Deleted)
                    .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));
            renewOrderRep.UpdateOne(x => x.ID == renewOrder.ID, x => x.Set(t => t.ReOrderStatus, ReOrderStatus.Canceled)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, user.NickName).Set(t => t.UpdatorID, user.ID));

            //取消移库单相关
            CancelOrderTransfer(renewOrder, user);


            //解除并发锁
            OrderRep_Redis.LockRelease(user.ID, "OS");
            return result;
        }

        /// <summary>
        /// 移库单取消
        /// </summary>
        /// <param name="renewOrder"></param>
        /// <param name="user"></param>
        private void CancelOrderTransfer(RenewOrder renewOrder, User user)
        {
            CustomOrderTransferService.GetInstance.RollBack(renewOrder.ID, user.ID, "用户取消");
        }

        /// <summary>
        /// 批量获取
        /// </summary>
        /// <returns></returns>
        public List<WineCellar> GetListByIds(long mid, List<long> ids)
        {
            return wineCellarRep.GetListByIds(mid, ids);
        }


        /// <summary>
        /// 获取指定数量可用的订单商品明细
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="corderId"></param>
        /// <param name="corderDetailId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public List<CustomOrderSku> GetUsableOrderSku(long mid, long wineCellarId, long corderId, long corderDetailId, int quantity, CustomOrderSkuStatus customOrderSkuStatus = CustomOrderSkuStatus.Completed)
        {
            return customOrderSkuRep.GetList(x => x.MallID == mid && x.CellarID == wineCellarId && x.COrderID == corderId && x.COrderDetailID == corderDetailId
            && x.OrderSkuStatus == customOrderSkuStatus, limit: quantity);
        }

        /// <summary>
        /// 获取指定数量可用的订单商品明细
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="corderId"></param>
        /// <param name="corderDetailId"></param>
        /// <param name="quantity"></param>
        /// <returns></returns>
        public List<CustomOrderSku> GetUsableOrderSkus(long mid, long wineCellarId, long corderId, long corderDetailId, int quantity)
        {
            var deliveryOrderSkuIdList = cellarDeliveryDetailRep.GetList(x => x.CellarID == wineCellarId && x.Status == Status.Normal).SelectMany(x => x.CustomOrderSkuList).Select(x => x.CustomOrderSkuID).ToList();
            var transferOrderIdList = customOrderTransferRep.GetList(x => x.OriginalCellarID == wineCellarId && x.Status == Status.Normal && x.TransferStatus != TransferStatusEnum.Complete).Select(x=>x.ID).ToList();
            var transferOrderSkuIdList = customOrderTransferDetailRep.GetList(x => transferOrderIdList.Contains(x.OrderTransferID) && x.Status == Status.Normal).Select(x => x.CustomOrderSkuID).ToList();
            var orderSkuIdList = deliveryOrderSkuIdList;
            orderSkuIdList.AddRange(transferOrderSkuIdList);
            return customOrderSkuRep.GetList(x => x.MallID == mid && !orderSkuIdList.Contains(x.ID)&& x.CellarID == wineCellarId && x.COrderID == corderId && x.COrderDetailID == corderDetailId && x.OrderSkuStatus != CustomOrderSkuStatus.Grant
            , limit: quantity);
        }

        /// <summary>
        /// 更新订单商品明细状态
        /// </summary>
        /// <param name="orderSkuIds"></param>
        /// <param name="orderSkuStatus"></param>
        public void UpdateOrderSkuStatus(List<long> orderSkuIds, CustomOrderSkuStatus orderSkuStatus, long uid, string uname)
        {
            customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.OrderSkuStatus, orderSkuStatus)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid).Set(t => t.Updator, uname));
        }

        /// <summary>
        /// 更新订单商品明细状态
        /// </summary>
        /// <param name="orderSkuIds"></param>
        /// <param name="orderSkuStatus"></param>
        public void UpdateOrderSkuStatus(List<long> orderSkuIds, long newCellarId, long uid, string uname)
        {
            customOrderSkuRep.UpdateMany(x => orderSkuIds.Contains(x.ID), x => x.Set(t => t.CellarID, newCellarId)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, uid).Set(t => t.Updator, uname));
        }


        /// <summary>
        /// 酒窖续费 详情
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallID"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        public Result<CellarRenewDetailModel> CellarRenewDetail(WineCellar wineCellar, int giftingQuantity)
        {
            var result = new Result<CellarRenewDetailModel>();
            result.Data = new CellarRenewDetailModel();
            result.Data.CellarID = wineCellar.ID;
            var depositConfig = GetOrderDeposit(wineCellar);
            if (depositConfig == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存相关配置";
                return result;
            }
            var depositItem = GetDepositItem(depositConfig, wineCellar);
            if (depositItem == null)
            {
                result.Code = CodeEnum.Error;
                result.Message = "当前未找到储存相关配置";
                return result;
            }

            //保留两位小数 续费金额
            result.Data.PayPrice = depositItem.UnitFee * (wineCellar.Quantity + giftingQuantity);
            //过期时间
            result.Data.ExpireTime = wineCellar.ExpireTime.Value.AddMonths(12).ToString("yyyy-MM-dd HH:mm:ss");
            result.Data.MonthExpireTime = wineCellar.ExpireTime.Value.AddDays(31).ToString("yyyy-MM-dd HH:mm:ss");
            //存储方式 
            result.Data.DepositName = wineCellar.DepositName;
            //商品
            CustomOrderDetail cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(wineCellar.COrderDetailID);
            result.Data.ProductName = cOrderDetail?.ProductName;
            //一个月的价格（1年12个月），按照单价的向上取整保留两位小数
            result.Data.MonthlyPrice = (Math.Ceiling(depositItem.UnitFee * 100 / 12) / 100) * (wineCellar.Quantity + giftingQuantity);
            return result;
        }


        /// <summary>
        /// 获取用户寄存酒数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public int GetDepositTotal(long mallId, long uid)
        {
            var filter = WineCellarRepository.Filter.Where(x => x.MallID == mallId && x.UID == uid && x.Status == Status.Normal
            && (x.CellarStatus == CellarStatus.Depositing || x.CellarStatus == CellarStatus.Transfer));
            var project = WineCellarRepository.Projection.Include(x => x.Quantity);
            var list = wineCellarRep.GetList(filter: filter, projection: project);
            return list.Count();
        }

        #region 修改酒窖定制信息相关

        /// <summary>
        /// 获取酒窖单定制详情
        /// </summary>
        /// <param name="cellar"></param>
        /// <returns></returns>
        public ResponseModel<GetCellarPreDataModel> GetCellarPreData(WineCellar cellar)
        {
            var res = new ResponseModel<GetCellarPreDataModel>();
            var data = new GetCellarPreDataModel();
            var cOrderDetail = CustomOrderBusiness.GetInstance.GetCustomOrderDetail(cellar.COrderDetailID);
            var act = CustomBusiness.GetInstance.getDefaultActivity(cellar.MallID, ActTypeEnum.Normal, cOrderDetail.ProductID);
            if (act == null)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "未找到商品配置";
                return res;
            }
            List<CellarCustomizeDetail> customizeDetails = GetCellarCustomizeDetail(cellar.MallID, cellar.ID);

            if (customizeDetails.Count == 0)
            {
                List<OrderCustomizeDetail> customizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(cOrderDetail.COrderID, cOrderDetail.ID);
                data = GetPreDataByDefault(cellar, customizeList, cOrderDetail);
                var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(cellar.MallID, cOrderDetail.ID, new List<CustomPhotoType> {
                    CustomPhotoType.Order_WishContent,
                    CustomPhotoType.Order_WishTitle
                    });
                data.TitleImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishTitle)?.Url ?? "";
                data.ContentImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Order_WishContent)?.Url ?? "";
            }
            else
            {
                data = GetPreData(cellar, customizeDetails, cOrderDetail);
                var customPhotos = CustomPhotoBusiness.GetInstance.GetPhotos(cellar.MallID, cellar.ID, new List<CustomPhotoType> {
                    CustomPhotoType.Cellar_WishContent,
                    CustomPhotoType.Cellar_WishTitle
                    });
                data.TitleImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishTitle)?.Url ?? "";
                data.ContentImg = customPhotos.FirstOrDefault(x => x.Type == CustomPhotoType.Cellar_WishContent)?.Url ?? "";
            }
            data.Tips = act.Tips;
            data.WTFont = data.Wishes?.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle)?.Font ?? "";
            var wish = data.Wishes?.ColorAttr?.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            data.WCFont = wish?.Font ?? "";
            data.WCFontSize = wish?.Size ?? "";
            data.WCTextAlign = wish?.TextAlign ?? "";
            data.WCVerticalAlign = wish?.VerticalAlign ?? "";
            data.ActID = act.ID;
            data.ShopID = act.ShopID;
            res.Data = data;
            return res;


        }

        public List<CellarCustomizeDetail> GetCellarCustomizeDetail(long mallID, long cellarId)
        {
            return cellarCustomizeDetailRep.GetList(x => x.MallID == mallID && x.CellarID == cellarId && x.DetailType == CustomizeDetailTypeEnum.Cellar);
        }

        public List<CellarCustomizeDetail> GetCellarCustomizeDetails(long mallID, List<long> cellarIds)
        {
            return cellarCustomizeDetailRep.GetList(x => x.MallID == mallID && cellarIds.Contains(x.CellarID) && x.DetailType == CustomizeDetailTypeEnum.Cellar);
        }

        public List<CellarCustomizeDetail> GetCellarCustomizeDetail(long mallID, long rid, CustomizeDetailTypeEnum type)
        {
            return cellarCustomizeDetailRep.GetList(x => x.MallID == mallID && x.RID == rid && x.DetailType == type);
        }

        /// <summary>
        /// 保存定制信息
        /// </summary>
        /// <param name="details"></param>
        public void SaveCellarCustomizeDetail(List<CellarCustomizeDetail> details)
        {
            if (details.Count == 0) { return; }
            cellarCustomizeDetailRep.InsertBatch(details);
        }
        #region 获取更新后的定制配置
        private GetCellarPreDataModel GetPreData(WineCellar cellar, List<CellarCustomizeDetail> customizeList, CustomOrderDetail cOrderDetail)
        {
            var data = new GetCellarPreDataModel();
            var wineLabel = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            var wineLabelBack = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            var wish = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            data.WineLabel = GetWineLabel(wineLabel);
            data.WinLabelBack = GetWineLabel(wineLabelBack);
            data.Wishes = GetWishs(wish);
            data.WineBody = GetWineBody(customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody), cOrderDetail);
            data.Relish = GetRelish(customizeList.FirstOrDefault(x => x.Type == CustomConfigType.Relish), cOrderDetail);
            data.ProductID = cOrderDetail.ProductID;

            //主题相关信息
            var customTitleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(wineLabel.TitleConfigID) ?? new CustomTitleConfig();
            data.CustomTitleConfigBody = new CustomConfigTitleModel()
            {
                ID = wineLabel.TitleConfigID,
                Name = customTitleConfig.Name,
                IsValid = customTitleConfig?.ConfigStatus == CustomTitleConfigStatus.OnLine && customTitleConfig?.Status == Status.Normal
            };
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(wineLabel.TitleTemplateID, cellar.MallID) ?? new CustomTitleTemplate();
            data.CustomTitleTemplateBody = new CustomTitleTemplateModel()
            {
                ID = wineLabel.TitleTemplateID,
                Name = template.Name,
                IsValid = template.Status == Status.Normal
            };
            data.BottleType = customizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == data.WineBody.PropertyValueID)?.Property4 ?? BottleType.liquor.ToString();
            return data;
        }

        private RelishSModel GetRelish(CellarCustomizeDetail relish, CustomOrderDetail cOrderDetail)
        {
            RelishSModel relishSModel = new RelishSModel();
            relishSModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[1];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[1], out long propertyValueID);
            relishSModel.PropertyValueID = propertyValueID;
            relishSModel.Flavor = relish.Property1;
            relishSModel.Desc = relish.Property2;
            relishSModel.Photo = relish.Photo1;
            return relishSModel;
        }

        private WineBodyModel GetWineBody(CellarCustomizeDetail wineBody, CustomOrderDetail cOrderDetail)
        {
            WineBodyModel wineBodySModel = new WineBodyModel();
            wineBodySModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[0];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[0], out long propertyValueID);
            wineBodySModel.PropertyValueID = propertyValueID;
            wineBodySModel.Desc = wineBody.Property1;
            wineBodySModel.Year = wineBody.Property2;
            wineBodySModel.Photo = wineBody.Photo1;
            return wineBodySModel;
        }

        private WishesSModel GetWishs(CellarCustomizeDetail wish)
        {
            var model = new WishesSModel()
            {
                ID = wish.CustomConfigID,
                MainTitleExample = wish.Property1,
                SubTitleExample = wish.Property2,
                FrontEffectPhoto = wish.Photo1,
                BackEffectPhoto = wish.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wish.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wish.FontAttr)
            };
            GetFont(wish, model, ColorTypeEnum.MainTitle);
            GetFont(wish, model, ColorTypeEnum.Wishes);
            return model;
        }

        private void GetFont(CellarCustomizeDetail wish, WishesSModel model, ColorTypeEnum mainTitle)
        {
            var wt = model.ColorAttr.FirstOrDefault(x => x.Type == mainTitle);
            var _wt = wish.FontAttr.FirstOrDefault(x => x.Type == mainTitle);
            wt.Size = _wt.Size;
            wt.Font = _wt.Typeface;
            wt.TextAlign = _wt.TextAlign;
            wt.VerticalAlign = _wt.VerticalAlign;
        }

        private WineLabelAndBackSModel GetWineLabel(CellarCustomizeDetail wineLabel)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = wineLabel.CustomConfigID;
            _item.Code = wineLabel.Property1;
            _item.Name = wineLabel.Property2;
            _item.Photo = wineLabel.Photo1;
            return _item;
        }


        #endregion


        #region 获取下单时定制配置
        private GetCellarPreDataModel GetPreDataByDefault(WineCellar cellar, List<OrderCustomizeDetail> customizeDetails, CustomOrderDetail cOrderDetail)
        {
            var data = new GetCellarPreDataModel();
            var wineLabel = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            var wineLabelBack = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            var wish = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            data.WineLabel = GetWineLabel(wineLabel);
            data.WinLabelBack = GetWineLabel(wineLabelBack);
            data.Wishes = GetWishs(wish);
            data.WineBody = GetWineBody(customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody), cOrderDetail);
            data.Relish = GetRelish(customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.Relish), cOrderDetail);
            data.ProductID = cOrderDetail.ProductID;

            //主题相关信息
            var customTitleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(wineLabel.TitleConfigID) ?? new CustomTitleConfig();
            data.CustomTitleConfigBody = new CustomConfigTitleModel()
            {
                ID = wineLabel.TitleConfigID,
                Name = customTitleConfig.Name,
                IsValid = customTitleConfig?.ConfigStatus == CustomTitleConfigStatus.OnLine && customTitleConfig?.Status == Status.Normal
            };
            var template = CustomTitleBusiness.GetInstance.GetTitleTemplateById(wineLabel.TitleTemplateID, cellar.MallID) ?? new CustomTitleTemplate();
            data.CustomTitleTemplateBody = new CustomTitleTemplateModel()
            {
                ID = wineLabel.TitleTemplateID,
                Name = template.Name,
                IsValid = template.Status == Status.Normal
            };
            data.BottleType = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineBody && x.PropertyValueID == data.WineBody.PropertyValueID)?.Property4 ?? BottleType.liquor.ToString();
            return data;
        }

        private RelishSModel GetRelish(OrderCustomizeDetail relish, CustomOrderDetail cOrderDetail)
        {
            RelishSModel relishSModel = new RelishSModel();
            relishSModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[1];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[1], out long propertyValueID);
            relishSModel.PropertyValueID = propertyValueID;
            relishSModel.Flavor = relish.Property1;
            relishSModel.Desc = relish.Property2;
            relishSModel.Photo = relish.Photo1;
            return relishSModel;
        }

        private WineBodyModel GetWineBody(OrderCustomizeDetail wineBody, CustomOrderDetail cOrderDetail)
        {
            WineBodyModel wineBodySModel = new WineBodyModel();
            wineBodySModel.PropertyValueName = cOrderDetail.PropertyValueNames.Split(',')[0];
            long.TryParse(cOrderDetail.PropertyValueIds.Split(',')[0], out long propertyValueID);
            wineBodySModel.PropertyValueID = propertyValueID;
            wineBodySModel.Desc = wineBody.Property1;
            wineBodySModel.Year = wineBody.Property2;
            wineBodySModel.Photo = wineBody.Photo1;
            return wineBodySModel;
        }

        private WishesSModel GetWishs(OrderCustomizeDetail wish)
        {
            var model = new WishesSModel()
            {
                ID = wish.CustomConfigID,
                MainTitleExample = wish.Property1,
                SubTitleExample = wish.Property2,
                FrontEffectPhoto = wish.Photo1,
                BackEffectPhoto = wish.Photo2,
                SizeAttr = ModelConverter.ConvertObject<List<SizeAttribute>, List<SizeAttributeSModel>>(wish.SizeAttr),
                ColorAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<ColorAttributeSModel>>(wish.FontAttr)
            };
            GetFont(wish, model, ColorTypeEnum.MainTitle);
            GetFont(wish, model, ColorTypeEnum.Wishes);
            return model;
        }

        private void GetFont(OrderCustomizeDetail wish, WishesSModel model, ColorTypeEnum mainTitle)
        {
            var wt = model.ColorAttr.FirstOrDefault(x => x.Type == mainTitle);
            var _wt = wish.FontAttr.FirstOrDefault(x => x.Type == mainTitle);
            wt.Size = _wt.Size;
            wt.Font = _wt.Typeface;
            wt.TextAlign = _wt.TextAlign;
            wt.VerticalAlign = _wt.VerticalAlign;
        }

        private WineLabelAndBackSModel GetWineLabel(OrderCustomizeDetail wineLabel)
        {
            WineLabelAndBackSModel _item = new WineLabelAndBackSModel();
            _item.ID = wineLabel.CustomConfigID;
            _item.Code = wineLabel.Property1;
            _item.Name = wineLabel.Property2;
            _item.Photo = wineLabel.Photo1;
            return _item;
        }
        #endregion

        /// <summary>
        /// 更新酒窖单配置
        /// </summary>
        /// <param name="cellar"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateCustomize(WineCellar cellar, UpdCellarCustomizeRequest request, CustomActivity act, User user)
        {
            var res = new ResponseModel();
            var locked = OrderRep_Redis.LockeTake(user.ID, "UpdateCustomize");
            if (!locked)
            {
                res.Code = CodeEnum.RepeatSubmit;
                res.Message = "下单中，请勿重复提交";
                return res;
            }
            var customizeDetails = cellarCustomizeDetailRep.GetList(x => x.MallID == cellar.MallID && x.CellarID == cellar.ID && x.DetailType == CustomizeDetailTypeEnum.Cellar && x.Status == Status.Normal);
            var customConfigs = CustomBusiness.GetInstance.GetConfigByIds(new List<long> { request.WineLabelID, request.WineLabelBackID, request.WineWishID }, true);
            var label = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            var labelBack = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            if (request.TitleConfigID > 0 && label != null && (label.TitleConfigID != request.TitleConfigID || label.CustomConfigID != request.WineLabelID || labelBack.CustomConfigID != request.WineLabelBackID))
            {
                res = CustomTitleBusiness.GetInstance.CheckTitleData(cellar.MallID, new List<long> { request.TitleConfigID }, new List<long> { request.WineLabelID }, new List<long> { request.WineLabelBackID });
                if (res.Code != CodeEnum.Success)
                {
                    return res;
                }
            }
            if (customizeDetails.Count == 0)
            {
                var orderCustomizeList = CustomOrderBusiness.GetInstance.GetListByOrderIds(cellar.COrderID, cellar.COrderDetailID);
                var labelInfo = orderCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
                var labelBackInfo = orderCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
                if (request.TitleConfigID > 0 && labelInfo != null && (labelInfo.TitleConfigID != request.TitleConfigID || labelInfo.CustomConfigID != request.WineLabelID || labelBackInfo.CustomConfigID != request.WineLabelBackID))
                {
                    res = CustomTitleBusiness.GetInstance.CheckTitleData(cellar.MallID, new List<long> { request.TitleConfigID }, new List<long> { request.WineLabelID }, new List<long> { request.WineLabelBackID });
                    if (res.Code != CodeEnum.Success)
                    {
                        return res;
                    }
                }
                res = AddNewCustomize(orderCustomizeList, customConfigs, request, cellar, user);
            }
            else
            {
                res = UpdCustomize(customizeDetails, request, customConfigs, cellar, user);
            }
            OrderRep_Redis.LockRelease(user.ID, "UpdateCustomize");
            return res;
        }

        /// <summary>
        /// 校验主题上下架、酒标/徽标与主题的绑定关系
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="titleConfigID"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="wineLabelBackID"></param>
        /// <returns></returns>
        private ResponseModel CheckTitleConfig(long mid, long titleConfigID, long wineLabelID, long wineLabelBackID)
        {
            ResponseModel response = new ResponseModel();
            if (titleConfigID == 0)
            {
                //为兼容老数据，主题配置ID未传入的不做校验
                return response;
            }

            var titleConfig = CustomTitleBusiness.GetInstance.GetTitleConfigById(titleConfigID);
            if (titleConfig == null)
            {
                response.Code = Code.CodeEnum.ConfigOrDataError;
                response.Message = "主题不存在或已经删除";
                return response;
            }
            if (titleConfig.ConfigStatus != CustomTitleConfigStatus.OnLine)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题已下架";
                return response;
            }

            var titleLabels = CustomTitleBusiness.GetInstance.GetTitleLableConfigs(mid, titleConfigID);

            if (wineLabelID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelID)) == false)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题未包括该徽标";
                return response;
            }
            if (wineLabelBackID > 0 && titleLabels.Exists(x => x.LabelID.Equals(wineLabelBackID)) == false)
            {
                response.Code = Code.CodeEnum.ItemNotExist;
                response.Message = "主题未包括该酒标";
                return response;
            }

            return response;
        }

        #region 第一修改定制信息，保存新的配置

        /// <summary>
        /// 酒窖单保存新的定制信息
        /// </summary>
        /// <param name="orderCustomizeList"></param>
        /// <param name="customConfigs"></param>
        /// <param name="request"></param>
        /// <param name="cellar"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private ResponseModel AddNewCustomize(List<OrderCustomizeDetail> orderCustomizeList, List<CustomConfig> customConfigs, UpdCellarCustomizeRequest request, WineCellar cellar, User user)
        {
            var result = new ResponseModel();
            var list = new List<CellarCustomizeDetail>();
            var typeList = new List<CustomConfigType>() {
            CustomConfigType.WineBody,
            CustomConfigType.Relish
            };
            foreach (var type in typeList)
            {
                var model = new CellarCustomizeDetail();
                var orderWineBody = orderCustomizeList.FirstOrDefault(x => x.Type == type);
                model.UpdatorID = user.ID;
                model.DetailType = CustomizeDetailTypeEnum.Cellar;
                model.Updator = user.NickName;
                model.Creator = user.NickName;
                model.CreatorID = user.ID;
                model.CustomStatus = CustomStatus.UnCustom;
                model.ProductID = orderWineBody.ProductID;
                model.PropertyValueID = orderWineBody.PropertyValueID;
                model.Property1 = orderWineBody.Property1;
                model.Property2 = orderWineBody.Property2;
                model.Property3 = orderWineBody.Property3;
                model.Property4 = orderWineBody.Property4;
                model.Photo1 = orderWineBody.Photo1;
                model.CellarID = cellar.ID;
                model.MallID = cellar.MallID;
                model.ShopID = cellar.ShopID;
                model.COrderID = cellar.COrderID;
                model.COrderDetailID = cellar.COrderDetailID;
                model.CustomConfigID = orderWineBody.CustomConfigID;
                model.TitleConfigID = request.TitleConfigID;
                model.TitleTemplateID = request.TitleTemplateID;
                model.Type = type;
                list.Add(model);
            }
            var res = GetWineLabel(cellar, orderCustomizeList, request.WineLabelID, customConfigs, CustomConfigType.WineLabel, request.TitleConfigID, request.TitleTemplateID, user);
            if (res.Code != CodeEnum.Success)
            {
                return ResponseModel.Error(res.Code, res.Message);
            }
            list.Add(res.Data);
            var ress = GetWineLabel(cellar, orderCustomizeList, request.WineLabelBackID, customConfigs, CustomConfigType.WineLabelBack, request.TitleConfigID, request.TitleTemplateID, user);
            if (ress.Code != CodeEnum.Success)
            {
                return ResponseModel.Error(ress.Code, ress.Message);
            }
            list.Add(ress.Data);
            list.Add(GetWish(cellar, orderCustomizeList, customConfigs, request, user));
            cellarCustomizeDetailRep.InsertBatch(list);
            SaveImg(request.TitleImg, request.ContentImg, cellar);
            return result;
        }

        /// <summary>
        /// 保存合成图信息
        /// </summary>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        /// <param name="cellar"></param>
        private void SaveImg(string titleImg, string contentImg, WineCellar cellar)
        {
            var title_photo = new CustomPhoto(cellar.MallID, cellar.ID, CustomPhotoType.Cellar_WishTitle, titleImg);
            var content_photo = new CustomPhoto(cellar.MallID, cellar.ID, CustomPhotoType.Cellar_WishContent, contentImg);
            CustomPhotoBusiness.GetInstance.InsertBatch(new List<CustomPhoto> {
            title_photo,
            content_photo
            });
        }

        /// <summary>
        /// 获取寄语相关信息
        /// </summary>
        /// <param name="cellar"></param>
        /// <param name="orderCustomizeList"></param>
        /// <param name="customConfigs"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        private CellarCustomizeDetail GetWish(WineCellar cellar, List<OrderCustomizeDetail> orderCustomizeList, List<CustomConfig> customConfigs, UpdCellarCustomizeRequest request, User user)
        {
            CellarCustomizeDetail model = new CellarCustomizeDetail();
            var costomize = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);

            model.UpdatorID = user.ID;
            model.Updator = user.NickName;
            model.Creator = user.NickName;
            model.CreatorID = user.ID;
            model.DetailType = CustomizeDetailTypeEnum.Cellar;
            model.CustomStatus = CustomStatus.UnCustom;
            model.Property1 = cellar.ActType == ActTypeEnum.Normal ? request.WishTitle : (costomize?.Property1 ?? "");
            model.Property2 = cellar.ActType == ActTypeEnum.Normal ? request.WishContent : (costomize?.Property2 ?? "");
            model.CellarID = cellar.ID;
            model.MallID = cellar.MallID;
            model.ShopID = cellar.ShopID;
            model.COrderID = cellar.COrderID;
            model.COrderDetailID = cellar.COrderDetailID;
            model.CustomConfigID = costomize?.ID ?? 0;
            model.TitleConfigID = request.TitleConfigID;
            model.TitleTemplateID = request.TitleTemplateID;

            model.PropertyValueID = costomize?.PropertyValueID ?? 0;
            model.ProductID = costomize?.ProductID ?? 0;
            model.Photo1 = costomize?.Photo1 ?? "";
            model.Photo2 = costomize?.Photo2 ?? "";


            model.FontAttr = ModelConverter.ConvertObject<List<ColorAttribute>, List<FontAttribute>>(costomize?.ColorAttr ?? new List<ColorAttribute>());
            model.SizeAttr = costomize?.SizeAttr ?? null;
            if (costomize == null)
            {
                var config = orderCustomizeList.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
                model.PropertyValueID = config?.PropertyValueID ?? 0;
                model.ProductID = config?.ProductID ?? 0;
                model.Photo1 = config?.Photo1 ?? "";
                model.Photo2 = config?.Photo2 ?? "";

                model.CustomConfigID = config?.CustomConfigID ?? 0;
                model.FontAttr = ModelConverter.ConvertObject<List<FontAttribute>, List<FontAttribute>>(config?.FontAttr ?? new List<FontAttribute>());
                model.SizeAttr = config?.SizeAttr ?? null;
            }
            var title = model.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            if (title == null)
            {
                model.FontAttr.Add(new FontAttribute()
                {
                    Type = ColorTypeEnum.MainTitle,
                    Typeface = request.WTFont
                });
            }
            else
            {
                title.Typeface = request.WTFont;
            }
            var content = model.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            if (content == null)
            {
                model.FontAttr.Add(new FontAttribute()
                {
                    Type = ColorTypeEnum.Wishes,
                    Typeface = request.WCFont,
                    Size = request.WCFontSize,
                    TextAlign = request.WCTextAlign,
                    VerticalAlign = request.WCVerticalAlign
                });
            }
            else
            {
                content.Typeface = request.WCFont;
                content.Size = request.WCFontSize;
                content.TextAlign = request.WCTextAlign;
                content.VerticalAlign = request.WCVerticalAlign;
            }

            model.Type = CustomConfigType.Wishes;
            return model;
        }

        /// <summary>
        /// 获取酒/酒标背景信息
        /// </summary>
        /// <param name="cellar"></param>
        /// <param name="orderCustomizeList"></param>
        /// <param name="wineLabelID"></param>
        /// <param name="customConfigs"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private ResponseModel<CellarCustomizeDetail> GetWineLabel(WineCellar cellar, List<OrderCustomizeDetail> orderCustomizeList, long wineLabelID, List<CustomConfig> customConfigs, CustomConfigType type, long titleConfigID, long titleTemplateID, User user = null)
        {
            CellarCustomizeDetail model = new CellarCustomizeDetail();

            model.UpdatorID = user.ID;
            model.Updator = user.NickName;
            model.Creator = user.NickName;
            model.CreatorID = user.ID;
            model.CustomStatus = CustomStatus.UnCustom;
            model.CellarID = cellar.ID;
            model.MallID = cellar.MallID;
            model.ShopID = cellar.ShopID;
            model.COrderID = cellar.COrderID;
            model.COrderDetailID = cellar.COrderDetailID;
            model.Type = type;
            model.DetailType = CustomizeDetailTypeEnum.Cellar;
            model.CustomConfigID = wineLabelID;
            model.TitleConfigID = titleConfigID;
            model.TitleTemplateID = titleTemplateID;

            var config = orderCustomizeList.FirstOrDefault(x => x.Type == type);
            if (config.CustomConfigID == wineLabelID)
            {
                model.ProductID = config?.ProductID ?? 0;
                model.PropertyValueID = config?.PropertyValueID ?? 0;
                model.Property1 = config?.Property1 ?? "";
                model.Property2 = config?.Property2 ?? "";
                model.Photo1 = config?.Photo1 ?? "";
            }
            else
            {
                CustomConfig customize = customConfigs.FirstOrDefault(x => x.Type == type && x.ID == wineLabelID);
                if (customize == null)
                {
                    return ResponseModel<CellarCustomizeDetail>.Error(CodeEnum.ParameterError, "参数错误，未查询到酒标信息");
                }
                model.ProductID = customize?.ProductID ?? 0;
                model.PropertyValueID = customize?.PropertyValueID ?? 0;
                model.Property1 = customize?.Property1 ?? "";
                model.Property2 = customize?.Property2 ?? "";
                model.Photo1 = customize?.Photo1 ?? "";
            }

            return ResponseModel<CellarCustomizeDetail>.Success(model);
        }
        #endregion

        #region 已有配置信息更新

        /// <summary>
        /// 更新配置信息
        /// </summary>
        /// <param name="customizeDetails"></param>
        /// <param name="request"></param>
        /// <param name="customConfigs"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        private ResponseModel UpdCustomize(List<CellarCustomizeDetail> customizeDetails, UpdCellarCustomizeRequest request, List<CustomConfig> customConfigs, WineCellar cellar, User user)
        {
            var res = new ResponseModel();
            var wineLabel = customConfigs.FirstOrDefault(x => x.ID == request.WineLabelID);
            var _wineLabel = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabel);
            if (request.WineLabelID != _wineLabel.CustomConfigID && wineLabel == null)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到酒标配置";
                return res;

            }
            var wineBackLabel = customConfigs.FirstOrDefault(x => x.ID == request.WineLabelBackID);
            var _wineBackLabel = customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.WineLabelBack);
            if (_wineBackLabel.CustomConfigID != request.WineLabelBackID && wineBackLabel == null)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到酒标背景配置";
                return res;
            }
            var wish = customConfigs.FirstOrDefault(x => x.Type == CustomConfigType.Wishes);
            if (wish == null)
            {
                res.Code = CodeEnum.ParameterError;
                res.Message = "参数错误，未查询到寄语配置";
                return res;
            }

            //校验主题上下架、酒标/徽标与主题的绑定关系
            if (request.TitleConfigID > 0 && (request.WineLabelID != _wineLabel.CustomConfigID || _wineBackLabel.CustomConfigID != request.WineLabelBackID))
            {
                var checkTitleRes = CheckTitleConfig(request.MallID, request.TitleConfigID, request.WineLabelID, request.WineLabelBackID);
                if (checkTitleRes.Code != Code.CodeEnum.Success)
                {
                    return checkTitleRes;
                }
            }

            UpdateLabel(_wineLabel, wineLabel, user, request.WineLabelID != _wineLabel.CustomConfigID);
            UpdateLabel(_wineBackLabel, wineBackLabel, user, _wineBackLabel.CustomConfigID != request.WineLabelBackID);
            UpdateWish(customizeDetails.FirstOrDefault(x => x.Type == CustomConfigType.Wishes), wish, request, user);
            UpdImg(request.TitleImg, request.ContentImg, cellar);

            //更改主题和模板
            UpdateTitelAndTemplate(cellar.ID, request.TitleConfigID, request.TitleTemplateID, user, true);

            return res;
        }

        /// <summary>
        /// 更新合成图
        /// </summary>
        /// <param name="titleImg"></param>
        /// <param name="contentImg"></param>
        /// <param name="cellar"></param>
        private void UpdImg(string titleImg, string contentImg, WineCellar cellar)
        {
            CustomPhotoBusiness.GetInstance.UpdatePhoto(cellar.ID, titleImg, CustomPhotoType.Cellar_WishTitle);
            CustomPhotoBusiness.GetInstance.UpdatePhoto(cellar.ID, contentImg, CustomPhotoType.Cellar_WishContent);

        }
        /// <summary>
        /// 更新寄语信息
        /// </summary>
        /// <param name="cellarCustomizeDetail"></param>
        /// <param name="config"></param>
        /// <param name="request"></param>
        /// <param name="user"></param>
        private void UpdateWish(CellarCustomizeDetail cellarCustomizeDetail, CustomConfig config, UpdCellarCustomizeRequest request, User user)
        {
            var wtFont = cellarCustomizeDetail.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.MainTitle);
            wtFont.Typeface = request.WTFont;
            var wcFont = cellarCustomizeDetail.FontAttr.FirstOrDefault(x => x.Type == ColorTypeEnum.Wishes);
            wcFont.Typeface = request.WCFont;
            wcFont.Size = request.WCFontSize;
            wcFont.TextAlign = request.WCTextAlign;
            wcFont.VerticalAlign = request.WCVerticalAlign;
            cellarCustomizeDetail.Property1 = request.WishTitle;
            cellarCustomizeDetail.Property2 = request.WishContent;
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == cellarCustomizeDetail.ID, x => x.Set(t => t.CustomConfigID, config.ID)
                .Set(t => t.Photo1, config.Photo1).Set(t => t.Photo2, config.Photo2)
                .Set(t => t.Property1, cellarCustomizeDetail.Property1).Set(t => t.Property2, cellarCustomizeDetail.Property2).Set(t => t.Property3, config.Property3)
                .Set(t => t.FontAttr, cellarCustomizeDetail.FontAttr)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, user.ID).Set(t => t.Updator, user.NickName));
        }

        /// <summary>
        /// 更新酒标或背景信息
        /// </summary>
        /// <param name="cellarCustomizeDetail"></param>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <param name="needUpd">是否需要更新</param>
        private void UpdateLabel(CellarCustomizeDetail cellarCustomizeDetail, CustomConfig config, User user, bool needUpd)
        {
            if (!needUpd) { return; }
            cellarCustomizeDetailRep.UpdateOne(x => x.ID == cellarCustomizeDetail.ID, x => x.Set(t => t.CustomConfigID, config.ID)
                .Set(t => t.Photo1, config.Photo1).Set(t => t.Photo2, config.Photo2)
                .Set(t => t.Property1, config.Property1).Set(t => t.Property2, config.Property2).Set(t => t.Property3, config.Property3)
                .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, user.ID).Set(t => t.Updator, user.NickName));
        }

        /// <summary>
        /// 更新主题和模板
        /// </summary>
        /// <param name="cellarCustomizeDetail"></param>
        /// <param name="config"></param>
        /// <param name="user"></param>
        /// <param name="needUpd">是否需要更新</param>
        private void UpdateTitelAndTemplate(long cellarId, long titleConfigId, long titleTemplateId, User user, bool needUpd)
        {
            if (!needUpd) { return; }
            cellarCustomizeDetailRep.UpdateMany(x => x.CellarID == cellarId, x => x.Set(t => t.TitleConfigID, titleConfigId)
                .Set(t => t.TitleTemplateID, titleTemplateId).Set(t => t.UpdateTime, DateTime.Now).Set(t => t.UpdatorID, user.ID).Set(t => t.Updator, user.NickName));
        }
        #endregion

        #endregion


        /// <summary>
        /// 根据订单获取酒窖单
        /// </summary>
        /// <param name="cOrderId"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<WineCellar> GetCellarByCOrderId(long cOrderId, long uid) {
            return wineCellarRep.GetList(x => x.COrderID == cOrderId && x.UID == uid && x.Status == Status.Normal);
        }
    }
}
