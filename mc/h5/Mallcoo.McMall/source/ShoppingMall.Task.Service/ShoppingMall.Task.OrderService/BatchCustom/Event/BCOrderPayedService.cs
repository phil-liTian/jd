using ShoppingMall.Enum;
using ShoppingMall.Task.OrderService.BatchCustom.Event.Model;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom.Event
{
    /// <summary>
    /// 团单支付成功
    /// </summary>
    public class BCOrderPayedService : BCOrderEventBasicService
    {
        #region GetInstance
        private static Lazy<BCOrderPayedService> _instance = new Lazy<BCOrderPayedService>(() => new BCOrderPayedService());
        public static BCOrderPayedService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public override string RouteKey { get => "shoppingMall.YOSBatchOrderPayed"; set => throw new NotImplementedException(); }

        public override object GetModel(long mallId, string bCOrderNo)
        {
            var model = new BCOrderPayedEventModel();
            using (UnitOfWork work = new UnitOfWork())
            {
                var bcOrder = work.BatchCustomOrderRep.Get(x => x.MallID == mallId && x.BCOrderNo == bCOrderNo) ?? new Entity.BatchCustom.BatchCustomOrder();
                model.OrderNo = bcOrder.BCOrderNo;
                model.UserName = bcOrder.UserName;
                model.OrderTime = bcOrder.CreateTime.ToString("yyyy-MM-dd HH:mm:ss");
                model.OrderAmount = bcOrder.TotalPrice;
                model.MallID = mallId;
                model.UserID = bcOrder.UID;
                model.Mobile = bcOrder.Mobile;
                model.PayType = bcOrder.PayType.GetDescription();
                model.PayedTime = bcOrder.PayTime.ToString("yyyy-MM-dd HH:mm:ss");
            }
            return model;
        }
    }
}
