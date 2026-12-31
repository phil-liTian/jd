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
    /// 订单生成
    /// </summary>
    public class BCOrderCreatedService: BCOrderEventBasicService
    {
        #region GetInstance
        private static Lazy<BCOrderCreatedService> _instance = new Lazy<BCOrderCreatedService>(() => new BCOrderCreatedService());
        public static BCOrderCreatedService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }

        #endregion

        public override string RouteKey { get => "shoppingMall.YOSBatchOrderCreated"; set => throw new NotImplementedException(); }

        /// <summary>
        /// 获取推送实体
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="bCOrderID"></param>
        /// <returns></returns>
        public override  object GetModel(long mallId, string bCOrderNo)
        {
            var model = new BCOrderCreatedEventModel();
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
            }
            return model;
        }
    }
}
