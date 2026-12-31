using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.Custom;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMallService.Business.Custom
{
    /// <summary>
    /// 续费单相关
    /// </summary>
    public class RenewOrderBussiness
    {
        #region GetInstance
        private static Lazy<RenewOrderBussiness> _instance = new Lazy<RenewOrderBussiness>(() => new RenewOrderBussiness());

        public static RenewOrderBussiness GetInstance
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
        RenewOrderRepository renewOrderRep => RepositoryContainer.Resolve<RenewOrderRepository>();

        /// <summary>
        /// 酒窖
        /// </summary>
        WineCellarRepository wineCellarRep => RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        ///酒窖寄历史
        /// </summary>
        CellarDepositHositoryRepository cellarDepositHositoryRep => RepositoryContainer.Resolve<CellarDepositHositoryRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        GiftRecordRepository giftRecordRep => RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 寄送记录
        /// </summary>
        CellarDeliveryDetailRepository cellarDeliveryDetailRep => RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();
        #endregion

        /// <summary>
        /// 获取续费单
        /// </summary>
        /// <param name="renewOrderNo"></param>
        /// <returns></returns>
        public RenewOrder GetRenewOrder(string renewOrderNo)
        {
            return renewOrderRep.Get(x => x.ReOrderNo == renewOrderNo);
        }

        /// <summary>
        /// 续费回调
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="renewOrder"></param>
        /// <param name="paymentTime1"></param>
        /// <param name="payType"></param>
        /// <param name="transactionId"></param>
        /// <param name="paymentTime2"></param>
        /// <param name="amount"></param>
        public void RenewCallBack(RenewOrder renewOrder)
        {
            WineCellar wineCellar = wineCellarRep.Get(x => x.ID == renewOrder.CellarID);
            DateTime startChargeTime = GetTime(wineCellar.ExpireTime.Value, renewOrder.ReOrderDeposit.BillTime, renewOrder.ReOrderDeposit.BillType);
            DateTime LastPayTime = GetTime(renewOrder.ExpireTime.Value, -renewOrder.ReOrderDeposit.RenewTime, renewOrder.ReOrderDeposit.RenewType);
            wineCellarRep.UpdateOne(x => x.ID == wineCellar.ID, x => x.Set(t => t.DepositID, renewOrder.DepositID).Set(t => t.DepositName, renewOrder.DepositName)
            .Set(t => t.DUniqueID, renewOrder.DUniqueID).Set(t => t.ExpireTime, renewOrder.ExpireTime).Set(t => t.RecycleTime, renewOrder.RecycleDate)
            .Set(t => t.StartTime, renewOrder.StartTime)
            .Set(t => t.StartChargeTime, startChargeTime).Set(t => t.LastPayTime, LastPayTime)
            .Set(t=>t.DepositFee,renewOrder.ReOrderDeposit.DepositFee)
            .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "支付回调").Set(t => t.UpdatorID, 0));
            AddCellarDepositHository(wineCellar, renewOrder);

        }

        /// <summary>
        /// 酒窖历史
        /// </summary>
        /// <param name="wineCellar"></param>
        /// <param name="renewOrder"></param>
        private void AddCellarDepositHository(WineCellar wineCellar, RenewOrder renewOrder)
        {
            var history = new CellarDepositHository(0, "支付回调");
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
        /// 更新续费单
        /// </summary>
        /// <param name="renewOrder"></param>
        /// <param name="paymentTime"></param>
        /// <param name="payType"></param>
        /// <param name="transactionId"></param>
        /// <param name="amount"></param>
        public void UpdateRenewOrder(RenewOrder renewOrder, DateTime paymentTime, PayType payType, string transactionId, decimal amount)
        {

            renewOrderRep.UpdateOne(x => x.ID == renewOrder.ID, x => x.Set(t => t.ReOrderStatus, ReOrderStatus.Paid)
                 .Set(t => t.PayType, payType).Set(t => t.TransactionId, transactionId).Set(t => t.PayTime, paymentTime).Set(t => t.PayPrice, amount)
                 .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "支付回调").Set(t => t.UpdatorID, 0));
        }

        /// <summary>
        /// 更新新得酒窖单
        /// </summary>
        /// <param name="renewOrder"></param>
        public void UpdateNewCellar(RenewOrder renewOrder)
        {
            //wineCellarRep.UpdateOne(x => x.ID == renewOrder.NewCellarID, x => x.Set(t => t.Status, Status.Normal)
            //  .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "支付回调").Set(t => t.UpdatorID, 0));

            var wineCellar = wineCellarRep.Get(x => x.ID == renewOrder.CellarID);

            if (wineCellar.Quantity > 0)
            {
                UpdateOldWineCellarStatus(wineCellar,CellarStatus.Depositing);
                return;
            }

            if (cellarDeliveryDetailRep.Count(x => x.CellarID == renewOrder.CellarID) != 0)
            {
                UpdateOldWineCellarStatus(wineCellar,CellarStatus.Send);
                return;
            }

            //如酒窖无转赠无寄送 全部转库时 需要修改酒窖状态为 已转库
            if (giftRecordRep.Count(x => x.CellarID == renewOrder.CellarID && x.GiftStatus != GiftStatus.Canceled) != 0)
            {
                UpdateOldWineCellarStatus(wineCellar, CellarStatus.Gifted);
                return;
            }
           
            wineCellarRep.UpdateOne(x => x.ID == renewOrder.CellarID, x => x.Set(t => t.CellarStatus, CellarStatus.Transfered)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "支付回调").Set(t => t.UpdatorID, 0));
        }

        /// <summary>
        /// 支付成功后修改 原酒窖单状态
        /// </summary>
        /// <param name="wineCellar"></param>
        private void UpdateOldWineCellarStatus(WineCellar wineCellar, CellarStatus cellarStatus)
        {
            wineCellarRep.UpdateOne(x => x.ID == wineCellar.ID, x => x.Set(t => t.CellarStatus, cellarStatus)
             .Set(t => t.UpdateTime, DateTime.Now).Set(t => t.Updator, "支付回调").Set(t => t.UpdatorID, 0));
        }
    }
}
