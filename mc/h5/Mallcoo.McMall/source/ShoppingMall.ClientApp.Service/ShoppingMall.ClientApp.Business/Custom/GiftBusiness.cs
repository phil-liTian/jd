using Mc.UniqueCode.Client;
using MongoDB.Driver;
using ShoppingMall.ClientApp.Repository.Mongo.Custom;
using ShoppingMall.ClientApp.Repository.Redis;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using ShoppingMall.ClientApp.ServiceModel;
using System.Linq;
using Mallcoo.Lib.Enum;
using ShoppingMall.Entity;
using ShoppingMall.ClientApp.Repository.Mongo.Custom.ERP;
using ShoppingMall.Entity.Custom.ERP;

namespace ShoppingMall.ClientApp.Business.Custom
{
    /// <summary>
    /// 酒鬼酒定制业务
    /// </summary>
    public class GiftBusiness
    {
        #region GetInstance
        private static Lazy<GiftBusiness> _instance = new Lazy<GiftBusiness>(() => new GiftBusiness());

        public static GiftBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private GiftBusiness()
        { }

        #region 仓储

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        CustomOrderRepository customOrderRep => RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        CustomOrderDetailRepository customOrderDetailRep => RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 锁
        /// </summary>
        OrderRepository_Redis OrderRep_Redis => RepositoryContainer.Resolve<OrderRepository_Redis>();
        CustomOrderStatusTaskRepository customOrderStatusTaskRep => RepositoryContainer.Resolve<CustomOrderStatusTaskRepository>();
        #endregion


        /// <summary>
        /// 获取转赠记录
        /// </summary>
        /// <param name="cellarId"></param>
        /// <returns></returns>
        public List<GiftRecord> GetGiftRecord(long cellarId)
        {
            return giftRecordRep.GetList(x => x.CellarID == cellarId && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.GiftStatus != GiftStatus.Canceled,sortExp:x=>x.CreateTime,sortType:MongoDB.Repository.SortType.Ascending);
        }

        /// <summary>
        /// 获取转赠记录
        /// </summary>
        /// <param name="cellarIds"></param>
        /// <returns></returns>

        public List<GiftRecord> GetGiftRecord(List<long> cellarIds)
        {
            return giftRecordRep.GetList(x => cellarIds.Contains(x.CellarID) && x.Status == Mallcoo.Lib.Enum.Status.Normal && x.GiftStatus != GiftStatus.Canceled);
        }

        /// <summary>
        /// 插入转赠记录
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="title"></param>
        /// <param name="subTitle"></param>
        /// <param name="quantity"></param>
        public ResponseModel<GiftRecord> InsertGiftRecord(WineCellar wineCellar,long uid, string userName,string avatar,
            string title,string subTitle, int quantity)
        {
            ResponseModel<GiftRecord> res = new ResponseModel<GiftRecord>();

            var orderDetail= customOrderDetailRep.Get(x => x.ID == wineCellar.COrderDetailID);

            GiftRecord giftRecord = new GiftRecord();
            giftRecord.CellarID = wineCellar.ID;
            giftRecord.MallID = wineCellar.MallID;
            giftRecord.ShopID = wineCellar.ShopID;
            giftRecord.UID = uid;
            giftRecord.UserName = userName;
            giftRecord.SenderAvatar = avatar;
            giftRecord.COrderID = wineCellar.COrderID;
            giftRecord.COrderDetailID = wineCellar.COrderDetailID;
            giftRecord.GiftStatus = GiftStatus.Request;
            giftRecord.Title = title;
            giftRecord.SubTitle = subTitle;
            giftRecord.Quantity = quantity;
            giftRecord.TotalPrice = orderDetail.TotalPrice == 0 ? 0M : Convert.ToDecimal(Math.Floor(orderDetail.TotalPrice * 100 * quantity / orderDetail.Quantity) / 100);
            giftRecord.Status = Mallcoo.Lib.Enum.Status.Normal;

            giftRecord.Creator = userName;
            giftRecord.CreatorID = uid;

            giftRecordRep.CreateIncID(giftRecord);

            var codeResult = UniqueCodeAPIClient.GetInstance.GetWord8ByID(UCodeType.ShoppingMall_CusGiftCode, giftRecord.ID);
            if (codeResult.Code != Mc.UniqueCode.Code.CodeEnum.Success)
            {
                res.Code = Code.CodeEnum.Error;
                res.Message = "获取转赠唯一码错误";
                return res;
            }
            giftRecord.GiftCode = codeResult.Data;
            giftRecordRep.Insert(giftRecord);

            res.Data = giftRecord;

           
           
            return res;
        }


        /// <summary>
        /// 取消转赠
        /// </summary>
        /// <param name="id"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public void Cancel(long id, long uid, string userName)
        {
            var res= giftRecordRep.UpdateOne(x => x.ID == id && x.GiftStatus==GiftStatus.Request, u => u.Set(x => x.GiftStatus, GiftStatus.Canceled)
                         .Set(x=>x.Updator,userName).Set(x=>x.UpdatorID,uid).Set(x=>x.UpdateTime,DateTime.Now)
                         );
        }

        /// <summary>
        /// 接收转赠
        /// </summary>
        /// <param name="id"></param>
        /// <param name="recId"></param>
        /// <param name="recUName"></param>
        public void Receive(long id, long recId, string recUName,string avatar)
        {
            var res= giftRecordRep.FindOneAndUpdate(x => x.ID == id && x.GiftStatus == GiftStatus.Request, u => u.Set(x => x.GiftStatus, GiftStatus.Received)
                          .Set(x => x.GiftUID, recId).Set(x => x.GiftUserName, recUName).Set(x => x.GiftUserAvatar, avatar)
                          .Set(x => x.UpdateTime, DateTime.Now).Set(x=>x.ReceiveTime,DateTime.Now)
                        );
        }

        /// <summary>
        /// 获取转赠中记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cellarID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public List<GiftRecord> GetByCellarID(long mallID, long cellarID, long uid)
        {
            return giftRecordRep.GetList(x => x.MallID == mallID && x.CellarID == cellarID && x.UID==uid && x.GiftStatus==GiftStatus.Request);
        }

        /// <summary>
        /// 通过转赠码获取转赠记录
        /// </summary>
        /// <param name="giftCode"></param>
        /// <returns></returns>
        public GiftRecord GetByCode(long mallID, string giftCode)
        {
            return giftRecordRep.Get(x =>x.MallID==mallID && x.GiftCode == giftCode);
        }

        /// <summary>
        /// 通过ID获取转赠记录
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public GiftRecord GetByID(long id)
        {
            return giftRecordRep.Get(id);
        }

        /// <summary>
        /// 添加锁
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public bool Lock(long uid)
        {
            return OrderRep_Redis.LockeTake_CustomGift(uid);
        }

        /// <summary>
        /// 释放转赠锁
        /// </summary>
        /// <param name="uid"></param>
        public void ReleaseLock(long uid)
        {
            OrderRep_Redis.LockRelease_CustomGift(uid);
        }


        /// <summary>
        /// 获取订单明细转赠数量
        /// </summary>
        /// <param name="order"></param>
        /// <param name="orderDetail"></param>
        /// <returns></returns>
        public int GetGiftQuantity(Order order, OrderDetail orderDetail)
        {
            if (order.OrderType != Enum.OrderType.Custom && order.OrderType != Enum.OrderType.CustomCreation) { return 0; }
            var customOrder = customOrderRep.Get(x => x.OrderID == order.ID && x.OrderNo == order.OrderNo);
            var customOrderDeatil = customOrderDetailRep.Get(x => x.OrderDetailID == orderDetail.ID);
            var giftRecords = giftRecordRep.GetList(x => x.UID == order.UID && x.COrderID == customOrder.ID && x.COrderDetailID == customOrderDeatil.ID && x.GiftStatus != GiftStatus.Canceled && x.Status == Status.Normal);
            return giftRecords.Sum(x => x.Quantity);
        }


        /// <summary>
        /// 添加状态变更任务
        /// </summary>
        /// <param name="orderSkuList"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="beforeChangeStatus"></param>
        /// <param name="changeStatus"></param>
        /// <param name="executeContent"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public void InsertTask(List<CustomOrderSku> orderSkuList, long mallID, long shopID, int beforeChangeStatus, int changeStatus, string executeContent, long uid, string userName)
        {
            var tasks = new List<CustomOrderStatusTask>();
            foreach (var item in orderSkuList)
            {
                var task = new CustomOrderStatusTask();
                task.MallID = mallID;
                task.ShopID = shopID;
                task.UserID = uid;
                task.UserName = userName;
                task.BillType = 5;
                task.BeforeChangeStatus = beforeChangeStatus;
                task.ChangeStatus = changeStatus;
                task.COrderID = item.ID;
                task.ExecuteContent = executeContent;
                task.Desc = executeContent;
                tasks.Add(task);
                
            }
            if (tasks.Count > 0) {
                customOrderStatusTaskRep.InsertBatch(tasks);
            }
        }

        /// <summary>
        /// 更新转赠信息
        /// </summary>
        /// <param name="iD"></param>
        /// <param name="mallID"></param>
        /// <param name="title"></param>
        /// <param name="subTitle"></param>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public GiftRecord UpdateGiftRecord(long id, long mallID, string title, string subTitle, long uid, string userName)
        {
            return giftRecordRep.FindOneAndUpdate(x => x.ID == id && x.UID == uid && x.GiftStatus == GiftStatus.Request, x => x.Set(t => t.Title, title).Set(t => t.SubTitle, subTitle)
            .Set(t=>t.UpdateTime,DateTime.Now).Set(t=>t.Updator,userName).Set(t=>t.UpdatorID,uid));
        }
    }
}
