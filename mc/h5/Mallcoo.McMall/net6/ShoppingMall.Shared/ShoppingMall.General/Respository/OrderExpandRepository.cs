using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.General.Respository
{
    /// <summary>
    /// 订单拓展表
    /// </summary>
    public class OrderExpandRepository : ShoppingMallBaseRepository_Mongo<OrderExpand, long>
    {
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        public void AddBatch(List<OrderExpand> entityList)
        {
            InsertBatch(entityList);
        }

        /// <summary>
        /// 获取订单对应的扩展信息实体
        /// </summary>
        /// <param name="orderID">订单ID</param>
        /// <returns></returns>
        public OrderExpand GetByOrderID(long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);

            return Get(filter,readPreference:ReadPreference.PrimaryPreferred);
        }

        public OrderExpand GetOrderExpand(long orderID)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            var project = Projection.Exclude(x => x.CreateTime).Exclude(x => x.UpdateTime);
            return Get(filter: filter, projection: project,readPreference:ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 修改开票数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderID"></param>
        /// <param name="invoiceStatus"></param>
        public OrderExpand UpdateInvoice(long mallID, long shopID, long orderID, InvoiceStatusEnum invoiceStatus, OrderExpand orderExpand = null)
        {
            OrderExpand expand = orderExpand ?? GetOrderExpand(orderID);
            //没有就新增，有就修改（兼容老数据）
            if (expand == null)
            {
                expand = new OrderExpand()
                {
                    OrderID = orderID,
                    InvoiceStatus = InvoiceStatusEnum.Apply,
                    MallID = mallID,
                    ShopID = shopID,
                };
                Insert(expand);
                return expand;
            }

            var filter = Filter.Where(x => x.OrderID == orderID);
            expand.InvoiceStatus = invoiceStatus;
            var update = Update.Set(x => x.InvoiceStatus, invoiceStatus).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
            return expand;
        }


        /// <summary>
        /// 修改解冻数据
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="orderID"></param>
        /// <param name="thawType"></param>
        /// <param name="thawDelayDays"></param>
        public void UpdateThaw(long mallID, long shopID, long orderID, ThawTypeEnum thawType, int thawDelayDays)
        {
            OrderExpand expand = GetOrderExpand(orderID);
            //没有就新增，有就修改（兼容老数据）
            if (expand == null)
            {
                Insert(new OrderExpand()
                {
                    OrderID = orderID,
                    ThawType = thawType,
                    ThawDelayDays = thawDelayDays,
                    MallID = mallID,
                    ShopID = shopID,
                });
                return;
            }

            var filter = Filter.Where(x => x.OrderID == orderID);
            var update = Update.Set(x => x.ThawType, thawType).Set(x => x.ThawDelayDays, thawDelayDays).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
        }

        /// <summary>
        /// 记录预算控制相关信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="openBudgetControl"></param>
        /// <param name="budgetAmount"></param>
        public void UpdateBudgetControl(long orderID, bool openBudgetControl, double budgetAmount)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            var update = Update.Set(x => x.OpenBudgetControl, openBudgetControl).Set(x => x.BudgetAmount, budgetAmount).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
        }

        /// <summary>
        /// 记录预算控制的退还占用金额（Inc）
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="returnBudgetAmount"></param>
        public void UpdateBudgetReturnAmount(long orderID, double returnBudgetAmount)
        {
            var filter = Filter.Where(x => x.OrderID == orderID);
            var update = Update.Inc(x => x.ReturnBudgetAmount, returnBudgetAmount).Set(x => x.UpdateTime, DateTime.Now);
            UpdateOne(filter, update);
        }
    }
}
