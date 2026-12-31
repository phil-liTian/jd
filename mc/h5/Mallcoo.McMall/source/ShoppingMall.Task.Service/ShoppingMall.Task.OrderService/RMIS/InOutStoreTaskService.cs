using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using ShoppingMall.ThirdParty.Service.Impl.RMIS;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Request.RMIS_Return;
using ShoppingMall.ThirdParty.Service.Model.RMIS.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.RMIS
{
    /// <summary>
    /// 昂捷订单出库任务
    /// </summary>
    public class InOutStoreTaskService
    {

        #region GetInstance

        private static Lazy<InOutStoreTaskService> _instance = new Lazy<InOutStoreTaskService>(() => new InOutStoreTaskService());
        public static InOutStoreTaskService GetInstance => _instance.Value;
        private InOutStoreTaskService()
        { }
        #endregion
        RMISInOutStoreTaskRepository rmisInOutStoreTaskRep => RepositoryContainer.Resolve<RMISInOutStoreTaskRepository>();

        /// <summary>
        /// 最多执行次数
        /// </summary>
        private int executeTimes = 3;

        /// <summary>
        /// 任务执行  昂捷订单 不能创建销售单后立即出库
        /// </summary>
        public void Execute()
        {
            var now= DateTime.Now.AddMinutes(2).AddSeconds(-5);
            var task = rmisInOutStoreTaskRep.Get(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.Execute < executeTimes && x.ExecuteTime <= now);
            if (task == null)
            {
                return;
            }
            Order order = null;
            using (UnitOfWork work = new UnitOfWork())
            {
                order = work.OrderRep.Get(x => x.ID == task.OrderID && x.OrderNo == task.OrderNo);
                if (order == null)
                {
                    UpdateTask(task, false, "未找到订单数据");
                    return;
                }
                if (order.IsAllRefund)
                {
                    UpdateTask(task, true, "订单已全部退款");
                    return;
                }
                if (order.ProductSource3TP != ProductSource3TP.RMIS) {
                    UpdateTask(task, true, "非昂捷订单");
                    return;
                }
                var result = RMIS_SalesOrderOut(order);

                //若 出库成功 修改订单中的 第三方状态 ThirdPartyOrderStatus 为已发货状态
                if (result.Item1)
                {
                    work.OrderRep.UpdateOrderForThirdStatus(order.ID, 0, "后台出库任务", Enum.ThirdPartyOrderStatus.Send, "");
                }
                UpdateTask(task, result.Item1, result.Item2);
            }



        }

        /// <summary>
        /// 修改任务
        /// </summary>
        /// <param name="task"></param>
        /// <param name="isSuccess"></param>
        /// <param name="msg"></param>
        private void UpdateTask(Entity.RMIS.RMISInOutStoreTask task, bool isSuccess, string msg)
        {
            var status = isSuccess ? Status.Deleted : Status.Normal;
            rmisInOutStoreTaskRep.UpdateOne(x => x.ID == task.ID, x => x.Set(t => t.Msg, msg)
            .Set(t => t.Status, status).Inc(t => t.Execute, 1).Set(t => t.ExecuteTime, DateTime.Now)
            .Set(t => t.Updator, "后台任务").Set(t => t.UpdatorID, 0).Set(t => t.UpdateTime, DateTime.Now));
        }

        /// <summary>
        /// 订单出库
        /// </summary>
        /// <param name="order"></param>
        /// <returns></returns>
        private Tuple<bool, string> RMIS_SalesOrderOut(Order order)
        {
            // 检验 昂捷那边是否已经发货
            var res = RMIS_OrderService.GetInstance.RMIS_GetSalesOrderStatus<List<RMIS_GetOrderStatusModel>>(order.MallID, new List<string>
            {
                RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            });
            if (!res.IsSuccess)
            {
                return new Tuple<bool, string>(false, $"获取订单状态失败:{res.Message}");
            }
            //判断昂捷侧是否已经发货
            var statusList = new List<string>() { "2", "3", "5", "7" };
            if (statusList.Contains(res.ObjectData.FirstOrDefault().cStatus))
            {
                return new Tuple<bool, string>(true, "");
            }

            RMIS_INOUT_STORERequest request = new RMIS_INOUT_STORERequest()
            {
                sid = RMIS_APIUtil.GetInstance.ConvertOrderNoToRMIS(order.OrderNo)
            };

            var response = RMIS_OrderService.GetInstance.InvokeRMISAPI<object>(order.MallID, request, RMISApiUrl.PRODUCT_STORE_ENTRY_OR_OUT);

            if (!response.IsSuccess)
            {
                return new Tuple<bool, string>(false, $"获取订单出库失败:{response.Message}");
            }

            return new Tuple<bool, string>(true, "");
        }


    }
}
