using Mc.HF.ContractModels;
using ShoppingMall.ContractModel.ReturnOrder.Request;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    public class OrderRefundTaskService
    {

        #region GetInstance
        private static Lazy<OrderRefundTaskService> _instance = new Lazy<OrderRefundTaskService>(() => new OrderRefundTaskService());
        public static OrderRefundTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion


        #region 仓储
        OrderRefundTaskRepository orderRefundTaskRep => RepositoryContainer.Resolve<OrderRefundTaskRepository>();
        #endregion

        private List<long> SupportAutfundMall = new List<long> { 10365, 12317, 12450 };

        public JobResponse AutoReturn()
        {
            var result = new JobResponse();
            var task = orderRefundTaskRep.Get(x => x.ExecuteStatus == Enum.Custom.ExecuteStatusEnum.WaitExecute && x.ExecuteTime < DateTime.Now && x.ExecuteCount < 3, sortExp: x => x.ID, sortType: MongoDB.Repository.SortType.Ascending);
            if (task == null)
            {
                result.Message = "无任务";
                return result;
            }
            //if (!SupportAutfundMall.Contains(task.MallID))
            //{
            //    orderRefundTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "该商场不支持自动退");
            //    result.Message = "该商场不支持自动退";
            //    return result;
            //}

            var req = new AutoApproveAndDeliveredRequest();
            req.OrderReturnID = task.RefundOrderID;
            using (UnitOfWork work=new UnitOfWork())
            {
                var returnOrder= work.ReturnOrderRep.Get(x => x.ID == task.RefundOrderID);
                if (returnOrder == null) {
                    orderRefundTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, "未查询到退款单信息");
                    result.Message = $"执行失败:未查询到退款单信息";
                    result.Code = -1;
                    return result;
                }
                var order= work.OrderRep.Get(x => x.ID == returnOrder.OrderID);
                bool locked = RedisService.GetInstance.LockTake(order.OrderTradeID.ToString(), "return_lock", 60);
                if (!locked) {
                    orderRefundTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.WaitExecute, DateTime.Now.AddSeconds(30), "同步交易单需要延迟执行",0);
                    result.Message = $"同步交易单需要延迟执行";
                    result.Code = 1;
                    return result;
                }
            }
            var res = ShoppingMall.Service.Client.APIClient.GetInstance.AutoApproveAndDelivered(req);
            if (res.Code != 1)
            {
                orderRefundTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, DateTime.Now, res.Message);
                result.Message = $"执行失败:{res.Message}";
                result.Code = -1;
                return result;
            }
            orderRefundTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, DateTime.Now, "成功");
            return result;
        }
    }
}
