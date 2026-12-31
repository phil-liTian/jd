using Mc.HF.ContractModels;
using MongoDB.Driver;
using ShoppingMall.Entity.Custom.YOD.TaskEntity;
using ShoppingMall.Enum.Custom;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    public class DrpPickUpNotifyTaskService
    {
        #region GetInstance
        private static Lazy<DrpPickUpNotifyTaskService> _instance = new Lazy<DrpPickUpNotifyTaskService>(() => new DrpPickUpNotifyTaskService());
        public static DrpPickUpNotifyTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion
        #region 仓储
        private static DrpPickUpNotifyTaskRepository drpPickUpNotifyTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpPickUpNotifyTaskRepository>();
        #endregion

        /// <summary>
        /// 经销商订单补货通知
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> DrpPickUpNotify()
        {
            var result = new JobResponse();
            var tasks = drpPickUpNotifyTaskRep.GetList(x => x.ExecuteStatus == ExecuteStatusEnum.WaitExecute && x.ExecuteTime <= DateTime.Now && x.ExecuteCount < 6, sortExp: x => x.ExecuteTime, sortType: MongoDB.Repository.SortType.Ascending, limit: 5);
            if (tasks.Count == 0)
            {
                result.Message = "无任务";
                return result;
            }

            foreach (var item in tasks)
            {
                var res = await PickUpNotifyService.GetInstance.Execute(new PickUpNotifyRequest
                {
                    ProjectID = item.MallID,
                    RefOrderId = item.OrderID
                }, item.MallID, item.OrderID.ToString());
                if (res.BizCode == 444)
                {
                    UpdateTask(item, ExecuteStatusEnum.WaitExecute, res.Msg, DateTime.Now.AddMinutes(1));
                }
                else
                {
                    UpdateTask(item, res.BizCode == 1 ? ExecuteStatusEnum.ExecuteSuccess : ExecuteStatusEnum.WaitExecute, res.Msg, DateTime.Now);
                }
            }
            return result;
        }

        private void UpdateTask(DrpPickUpNotifyTask item, ExecuteStatusEnum executeStatus, string msg, DateTime executeTime)
        {
            drpPickUpNotifyTaskRep.UpdateOne(x => x.ID == item.ID, t => t.Set(x => x.ExecuteStatus, executeStatus)
                                .Set(x => x.ExecuteTime, executeTime).Set(x => x.Msg, msg).Inc(x => x.ExecuteCount, 1));
        }


    }
}
