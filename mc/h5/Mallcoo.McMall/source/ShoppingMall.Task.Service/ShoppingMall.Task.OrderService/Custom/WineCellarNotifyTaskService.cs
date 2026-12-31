using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Code;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Entity.Custom.CustomTask;
using ShoppingMall.Enum.Custom;
using ShoppingMall.General.Custom;
using ShoppingMall.Task.OrderService.ClientMessage.SDK;
using ShoppingMall.Task.OrderService.ClientMessage.SDK.Request.Custom;
using ShoppingMall.Task.Repository.Custom;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 酒窖单到期提醒
    /// </summary>
    public class WineCellarNotifyTaskService
    {
        #region GetInstance
        private static Lazy<WineCellarNotifyTaskService> _instance = new Lazy<WineCellarNotifyTaskService>(() => new WineCellarNotifyTaskService());
        public static WineCellarNotifyTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        /// <summary>
        /// 酒窖单 到期任务
        /// </summary>
        private CellarNotifyTaskRepository cellarNotifyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<CellarNotifyTaskRepository>();

        /// <summary>
        /// 酒窖单
        /// </summary>
        private WineCellarRepository wineCellarRep => MongoDB.Repository.RepositoryContainer.Resolve<WineCellarRepository>();

        /// <summary>
        /// 定制单
        /// </summary>
        private CustomOrderRepository customOrderRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderRepository>();

        /// <summary>
        /// 定制单明细
        /// </summary>
        private CustomOrderDetailRepository customOrderDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CustomOrderDetailRepository>();

        /// <summary>
        /// 转赠记录
        /// </summary>
        private GiftRecordRepository giftRecordRep => MongoDB.Repository.RepositoryContainer.Resolve<GiftRecordRepository>();

        /// <summary>
        /// 寄送记录
        /// </summary>
        private CellarDeliveryDetailRepository cellarDeliveryDetailRep => MongoDB.Repository.RepositoryContainer.Resolve<CellarDeliveryDetailRepository>();
        #endregion

        /// <summary>
        /// 每次获取数量
        /// </summary>
        private int COUNT = 20;

        /// <summary>
        /// 储存到期短信提醒
        /// </summary>
        /// <returns></returns>
        public JobResponse<string> Job()
        {

            List<WineCellarNotifyTask> tasks = cellarNotifyTaskRep.GetList(COUNT);
            if (tasks.Count == 0)
            {
                return JobResponse.Ok("暂无可执行任务");
            }
            var cellarIds = tasks.Select(x => x.CellarID).ToList();
            List<WineCellar> cellars = wineCellarRep.GetList(cellarIds);
            var corderIds = cellars.Select(x => x.COrderID).Distinct().ToList();
            var corders = customOrderRep.GetList(corderIds);
            var corderDetailIds = cellars.Select(x => x.COrderDetailID).Distinct().ToList();
            var corderDetails = customOrderDetailRep.GetList(corderDetailIds);
            var gifts = giftRecordRep.GetList(cellarIds);
            //var cellarDeliveryList= cellarDeliveryDetailRep.GetList(cellarIds);
            foreach (var item in tasks)
            {
                var cellar = cellars.FirstOrDefault(t => t.ID == item.CellarID);
                if (cellar == null)
                {
                }
                if (cellar.CellarStatus == CellarStatus.Gifted || cellar.CellarStatus == CellarStatus.Transfered || cellar.CellarStatus == CellarStatus.Send || cellar.CellarStatus == CellarStatus.Invalid)
                {
                    UpdateTask(item.ID, ExecuteStatusEnum.ExecuteSuccess, $"酒窖单已完成:{cellar.CellarStatus.GetDesc()}");
                    continue;
                }
                if (!cellar.ExpireTime.HasValue)
                {
                    UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, $"酒窖单无过期时间:{cellar.CellarStatus.GetDesc()}");
                    continue;
                }
                if (cellar.ExpireTime.Value < DateTime.Now)
                {
                    UpdateTask(item.ID, ExecuteStatusEnum.ExecuteFail, $"酒窖单已过期时间:{cellar.CellarStatus.GetDesc()}");
                    continue;
                };
                string traceId = Loger.GetInstance.GetTraceId();
                //如在过期之前 续费了
                if (cellar.ExpireTime.Value > DateTime.Now.AddDays(30)) {
                    var tup = CellarNotifyTaskService.GetInstance.GetCellarNotifyNode(cellar.ExpireTime.Value);
                    UpdateTask(item.ID, ExecuteStatusEnum.WaitExecute, $"已续费,待下次执行:{traceId}", tup.Item1, tup.Item2);
                    continue;
                }
                int quanity = cellar.Quantity;
                quanity += gifts.Where(x => x.CellarID == cellar.ID).Sum(t => t.Quantity);
                if (quanity > 0)
                {
                    var request = new CellarExpireNotifyRequest();
                    request.mallid = request.MallId = cellar.MallID;
                    request.orderno = corders.FirstOrDefault(x => x.ID == cellar.COrderID)?.OrderNo ?? "";
                    request.productname = corderDetails.FirstOrDefault(x => x.ID == cellar.COrderDetailID)?.ProductName ?? "";
                    request.quantity = quanity;
                    request.UserId = cellar.UID;
                    request.expiretime = cellar.ExpireTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                    request.depositname = cellar.DepositName;
                    SendMessageHelper<CellarExpireNotifyRequest>.SendV2(request, "");
                }
                //var deliveryCount= cellarDeliveryList.Count(x => x.CellarID == item.CellarID);
                //可能正在发货中
                if (item.NotifyNode == CellarNotifyNodeEnum.OneDayAgo)
                {
                    UpdateTask(item.ID, ExecuteStatusEnum.ExecuteSuccess, $"执行完成");
                }
                else
                {
                 
                    var tup = CellarNotifyTaskService.GetInstance.GetCellarNotifyNode(cellar.ExpireTime.Value);
                    UpdateTask(item.ID, ExecuteStatusEnum.WaitExecute, $"待下次执行:{traceId}", tup.Item1, tup.Item2);
                }
            }
            return JobResponse.Ok("全部执行成功");
        }

        /// <summary>
        /// 更新任务状态
        /// </summary>
        /// <param name="taskid"></param>
        /// <param name="executeStatus"></param>
        /// <param name="msg"></param>
        /// <param name="node"></param>
        /// <param name="executeTime"></param>
        private void UpdateTask(long taskid, ExecuteStatusEnum executeStatus, string msg, CellarNotifyNodeEnum? node=null, DateTime? executeTime = null)
        {
            var filter = CellarNotifyTaskRepository.Filter.Where(x => x.ID == taskid);
            var update = CellarNotifyTaskRepository.Update.Set(t => t.ExecuteStatus, executeStatus).Set(t => t.Msg, msg)
                .Inc(t => t.ExecuteCount, 1);
            if (node.HasValue) {
                update = update.Set(t => t.NotifyNode, node.Value);
            }
            if (executeTime.HasValue) {
                update = update.Set(t => t.ExecuteTime, executeTime.Value);
            }
            cellarNotifyTaskRep.UpdateOne(filter: filter, update: update);
        }
    }
}
