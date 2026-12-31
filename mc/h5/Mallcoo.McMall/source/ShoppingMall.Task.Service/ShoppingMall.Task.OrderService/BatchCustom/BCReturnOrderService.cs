using Mc.HF.ContractModels;
using MongoDB.Driver;
using MySql.Data.MySqlClient;
using ShoppingMall.ContractModel.Custom.request;
using ShoppingMall.Enum;
using ShoppingMall.Enum.BatchCustom;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Repository;
using ShoppingMall.Task.Repository.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.BatchCustom
{
    /// <summary>
    /// 批量定制退款任务
    /// </summary>
    public class BCReturnOrderService
    {
        #region GetInstance
        private static Lazy<BCReturnOrderService> _instance = new Lazy<BCReturnOrderService>(() => new BCReturnOrderService());
        public static BCReturnOrderService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        /// <summary>
        /// 批量下单自动退款任务
        /// </summary>
        BCOrderRefundTaskRepository bCOrderRefundTaskRep => RepositoryContainer.Resolve<BCOrderRefundTaskRepository>();

        #endregion

        /// <summary>
        /// 每次处理的任务条数
        /// </summary>
        static int _pageSize = 10;

        /// <summary>
        /// 自动退款任务
        /// </summary>
        /// <returns></returns>
        public JobResponse Job()
        {
            var result = new JobResponse();
            var startTime = DateTime.Now.AddDays(-1);
            var tasks = bCOrderRefundTaskRep.GetList(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteTime < DateTime.Now && x.ExecuteTime > startTime, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: _pageSize);
            if (tasks.Count == 0)
            {
                result.Message = "暂无可执行任务";
                return result;
            }
            StringBuilder strBUilder = new StringBuilder();
            using (EFContext context = new EFContext())
            {
                foreach (var task in tasks)
                {
                    var returnOrder = context.BatchCustomReturnOrder.FirstOrDefault(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ID == task.RefundOrderID && x.MallID == task.MallID);
                    if (returnOrder == null)
                    {
                        strBUilder.Append($"未查到对应退款单信息：{task.RefundOrderID}");
                        UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, "未查到对应退款单信息");
                        continue;
                    }
                    if (returnOrder.ReturnStatus != BCReturnStatus.Apply && returnOrder.ReturnStatus != BCReturnStatus.Approved)
                    {
                        UpdateTask(task.ID, ExecuteStatusEnum.ExecuteFail, $"退款单状态变更：{task.RefundOrderID}-{returnOrder.ReturnStatus.GetDescription()}");
                        continue;
                    }
                    if (returnOrder.ReturnStatus == BCReturnStatus.Apply)
                    {
                        returnOrder.UpdateTime = DateTime.Now;
                        returnOrder.ReturnStatus = BCReturnStatus.Approved;
                        returnOrder.CheckTime = DateTime.Now;
                        returnOrder.Updator = "";
                        returnOrder.UpdatorID = 0;
                        var row = ReturnOrderApproved(context, returnOrder);
                        if (row < 1)
                        {
                            strBUilder.Append($"更新退款单状态失败：{task.RefundOrderID}-{returnOrder.ReturnStatus.GetDescription()}");
                            UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "更新退款单状态失败");
                            continue;
                        }
                    }
                    var res = ShoppingMall.Service.Client.APIClient.GetInstance.BCustomDelivered(new BCustomDeliveredRequest
                    {
                        BCReturnOrderID = returnOrder.ID,
                        MallID = returnOrder.MallID,
                        Operator = "",
                        OperatorID = 0,
                    });
                    if (res.Code != 1)
                    {
                        strBUilder.Append($"确认打款失败：{task.RefundOrderID}");
                        UpdateTask(task.ID, ExecuteStatusEnum.WaitExecute, "确认打款失败");
                        continue;
                    }
                }
            }
            if (strBUilder.Length > 0) {
                result.Code = -1;
                result.Message = strBUilder.ToString();
            }
            return result;
        }

        private void UpdateTask(long id, ExecuteStatusEnum status, string msg)
        {
            bCOrderRefundTaskRep.UpdateOne(x => x.ID == id, x => x.Set(t => t.ExecuteStatus, status)
            .Set(t => t.Msg, msg).Set(t => t.ExecuteTime, DateTime.Now).Inc(t => t.ExecuteCount, 1));
        }

        private int ReturnOrderApproved(EFContext context, Entity.BatchCustom.BatchCustomReturnOrder returnOrder)
        {
            string sqlUpdate = "update `batch_custom_return_order` set return_status = @returnStatus,check_time=@checkTime," +
                "updator_id = @uid,updator = @updator,update_time = @updateTime where id = @id and return_status=@condition";
            MySqlParameter[] parms = new MySqlParameter[] {
                new MySqlParameter("@returnStatus",(int)returnOrder.ReturnStatus),
                new MySqlParameter("@uid",returnOrder.UpdatorID),
                new MySqlParameter("@checkTime",returnOrder.CheckTime),
                new MySqlParameter("@updator",returnOrder.Updator),
                new MySqlParameter("@updateTime",DateTime.Now),
                new MySqlParameter("@id",returnOrder.ID),
                new MySqlParameter("@condition",(int)BCReturnStatus.Apply),
           };
            return context.Database.ExecuteSqlCommand(sqlUpdate, parms);
        }
    }
}
