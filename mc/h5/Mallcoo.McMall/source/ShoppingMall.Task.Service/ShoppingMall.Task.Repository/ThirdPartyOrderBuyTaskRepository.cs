using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Record;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 第三方订单自主购买任务表
    /// </summary>
    public class ThirdPartyOrderBuyTaskRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyOrderBuyTask, string>
    {
        private static List<ProductSource3TP> productSource3TPList = new List<ProductSource3TP> {
            ProductSource3TP.JDCPT,
            ProductSource3TP.JD,
            ProductSource3TP.JDVOP,
            ProductSource3TP.JDInternational,
            ProductSource3TP.JDWorldwide,
            ProductSource3TP.RMIS,
            ProductSource3TP.XKCUN
            };
        /// <summary>
        /// 获取一条第三方订单任务去执行
        /// </summary>
        /// <returns></returns>
        public ThirdPartyOrderBuyTask GetOneTaskToExcute()
        {
            var task = base.Get(filterExp: x => productSource3TPList.Contains(x.ProductSource3TPP)
            && (x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Created || ((x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Failed || x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.PayFailed)
            && x.ExcuteCount < 3))
            && (x.ExplainTime == null || x.ExplainTime <= DateTime.Now));

            if (task != null)
            {
                base.UpdateOne(x => x.ID == task.ID, u => u.Set(x => x.OrderBuyTaskStatus, Enum.OrderBuyTaskStatus.Processing));
            }

            return task;
        }

        /// <summary>
        /// 设置任务状态
        /// </summary>
        /// <param name="id"></param>
        public void SetTaskStatus(string id, Enum.OrderBuyTaskStatus orderBuyTaskStatus, string msg = "")
        {
            base.FindOneAndUpdate(x => x.ID == id, u => u.Set(x => x.OrderBuyTaskStatus, orderBuyTaskStatus).Inc(x => x.ExcuteCount, 1).Set(x => x.Msg, msg));
        }

        /// <summary>
        /// 生成任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderNo"></param>
        /// <param name="orderType"></param>
        /// <param name="productSource3TPP"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>

        public void CreateTask(long orderId, string orderNo, OrderType orderType, ProductSource3TP productSource3TPP, long mallID, long shopID)
        {
            //拼团订单 由拼团成功后处理
            if (orderType == Enum.OrderType.Group)
            {
                return;
            }
            var task = new ThirdPartyOrderBuyTask();
            task.MallID = mallID;
            task.OrderID = orderId;
            task.ShopID = shopID;
            task.OrderNo = orderNo;
            task.ProductSource3TPP = productSource3TPP;
            this.Insert(task);
        }


        /// <summary>
        /// 生成任务
        /// </summary>
        /// <param name="orderId"></param>
        /// <param name="orderNo"></param>
        /// <param name="orderType"></param>
        /// <param name="productSource3TPP"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>

        public void AddTask(long orderId, string orderNo, OrderType orderType, ProductSource3TP productSource3TPP, long mallID, long shopID)
        {

            var task = new ThirdPartyOrderBuyTask();
            task.MallID = mallID;
            task.OrderID = orderId;
            task.ShopID = shopID;
            task.OrderNo = orderNo;
            task.ProductSource3TPP = productSource3TPP;
            this.Insert(task);
        }

        public ThirdPartyOrderBuyTask GetOneTask(ProductSource3TP productSource3TP)
        {
            var task = base.Get(filterExp: x => productSource3TP == x.ProductSource3TPP && (x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Created || ((x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.Failed || x.OrderBuyTaskStatus == Enum.OrderBuyTaskStatus.PayFailed) && x.ExcuteCount < 3))
            , sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending);

            if (task != null)
            {
                base.UpdateOne(x => x.ID == task.ID, u => u.Set(x => x.OrderBuyTaskStatus, Enum.OrderBuyTaskStatus.Processing));
            }

            return task;
        }
    }
}
