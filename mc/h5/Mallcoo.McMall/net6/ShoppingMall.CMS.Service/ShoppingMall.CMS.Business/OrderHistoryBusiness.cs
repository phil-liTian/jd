//using CMS.Auth.ServiceModel;
using Mall.Entity;
using Mc.MPUserIdentity.ContractModel;
using ShoppingMall.CMS.Business.Utils;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.CMS.Repository.MongoDB;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business
{
    public class OrderHistoryBusiness
    {
        OrderHistoryRepository orderHistoryRep
        {
            get { return RepositoryContainer.Resolve<OrderHistoryRepository>(); }
        }

        private OrderHistory orderHistory;

        public void AddOld(long orderID, CMSUserSModel user)
        {
            if (orderHistory == null)
            {
                orderHistory = new OrderHistory();
            }
            orderHistory.Creator = user.Name;
            orderHistory.CreatorID = user.ID;
            using (var work = new OrderUnitOfWork())
            {
                orderHistory.OldOrder = work.OrderRep.Get(orderID);
                orderHistory.OldOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
            }
        }

        public void AddOld(long orderID, long updateID, string updateName)
        {
            CMSUserSModel user = new CMSUserSModel() { ID = updateID, Name = updateName };
            this.AddOld(orderID, user);
        }

        public void AddNew()
        {
            if (orderHistory != null)
            {
                using (var work = new OrderUnitOfWork())
                {
                    var orderID = orderHistory.OldOrder.ID;
                    orderHistory.NewOrder = work.OrderRep.Get(orderID);
                    orderHistory.NewOrderDetailList.AddRange(work.OrderDetailRep.GetList(r => r.OrderID == orderID).ToList());
                }
                this.orderHistoryRep.Insert(orderHistory);
                orderHistory = null;
            }
            else
            {
                throw new Exception("订单历史记录不存在");
            }
        }

        /// <summary>
        /// 新增一条订单历史，不包含oldOrder,newOlder信息
        /// </summary>
        /// <param name="orderID"></param>
        /// <param name="uid"></param>
        /// <param name="uName"></param>
        /// <param name="logContent"></param>
        /// <param name="orderOperateType"></param>
        public void AddOneOrderHistory(long orderID, long uid, string uName, string logContent, OrderOperateType orderOperateType)
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.Creator = uName;
            orderHistory.CreatorID = uid;
            orderHistory.OrderID = orderID;
            orderHistory.OrderLogContent = logContent;
            orderHistory.OrderOperateType = orderOperateType;

            orderHistoryRep.Insert(orderHistory);
        }

        public Result History(long mallID, long orderID, CMSUserSModel currentCMSUser, long groupID = 0)
        {
            var result = new Result<List<OrderHistory>>();
            try
            {
                using (UnitOfWork work = new UnitOfWork())
                {
                    var order = work.OrderRep.Get(x => x.ID == orderID && x.MallID == mallID);
                    if (order == null)
                    {
                        return Result.Error(CodeEnum.Error, "参数错误");
                    }
                    if (groupID > 0 && order.GroupID != groupID)
                    {
                        result.SetErrorMsg("当前无操作权限");
                        return result;
                    }
                }
                List<OrderHistory> historys = new List<OrderHistory>();
                historys = this.orderHistoryRep.GetList(r => r.OldOrder.ID == orderID || r.OrderID == orderID);
                foreach (var history in historys)
                {
                    if (history.OldOrder != null)
                    {
                        history.OldOrder.DesensitizeFilter(currentCMSUser, false);
                    }
                    if (history.NewOrder != null)
                    {
                        history.NewOrder.DesensitizeFilter(currentCMSUser, false);
                    }
                }
                result.Data = historys.OrderBy(r => r.CreateTime).ToList();
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }


        public Result HistoryDetail(string historyID, long mallId, CMSUserSModel currentCMSUser, long groupID = 0)
        {
            var result = new Result<OrderHistory>();
            try
            {
                var history = this.orderHistoryRep.Get(historyID);
                result.Data = history;
                if (history != null)
                {
                    var orderId = history.OrderID;
                    if (history.OldOrder != null)
                    {
                        orderId = history.OldOrder.ID;
                        history.OldOrder.DesensitizeFilter(currentCMSUser, false);
                    }

                    if (history.NewOrder != null)
                    {
                        history.NewOrder.DesensitizeFilter(currentCMSUser, false);
                    }
                    if (history.OldOrder != null)
                    {
                        orderId = history.OldOrder.ID;
                    }
                    using (UnitOfWork work = new UnitOfWork())
                    {
                        var order = work.OrderRep.Get(x => (x.ID == orderId) && x.MallID == mallId);
                        if (order == null)
                        {
                            return Result.Error(CodeEnum.Error, "参数错误");
                        }
                        if (groupID > 0 && order.GroupID != groupID)
                        {
                            result.SetErrorMsg("当前无操作权限");
                            return result;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                result.SetException(ex);
            }
            return result;
        }
    }
}
