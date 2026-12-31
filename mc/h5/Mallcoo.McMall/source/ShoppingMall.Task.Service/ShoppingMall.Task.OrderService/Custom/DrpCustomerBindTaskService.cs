using Mc.HF.ContractModels;
using ShoppingMall.Task.Repository.Custom.YOD;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 用户绑定关系任务
    /// </summary>
    public class DrpCustomerBindTaskService
    {
        #region GetInstance
        private static Lazy<DrpCustomerBindTaskService> _instance = new Lazy<DrpCustomerBindTaskService>(() => new DrpCustomerBindTaskService());
        public static DrpCustomerBindTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储

        private DrpCustomerBindTaskRepository drpCustomerBindTaskRep => MongoDB.Repository.RepositoryContainer.Resolve<DrpCustomerBindTaskRepository>();

        #endregion

        /// <summary>
        /// 分销用户绑定任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> BindJob()
        {
            var result = new JobResponse();
            var tasks = drpCustomerBindTaskRep.GetTasks(50);
           
            if (tasks.Count==0)
            {
                return result;
            }
            var taskIds = tasks.Select(x => x.ID).ToList();
            drpCustomerBindTaskRep.UpdateMany(x => taskIds.Contains(x.ID),x=>x.Set(t=>t.ExecuteStatus,Enum.Custom.ExecuteStatusEnum.Executing));
            foreach (var task in tasks)
            {
                var res = await CustomerBindService.GetInstance.Execute(new ThirdParty.Service.Impl.ShoppingDistribute.Request.CustomerBindRequest
                {
                    ProjectID = task.MallID,
                    CustomerID = task.UID,
                    UserId = task.SharerUID,
                    BindParent = task.BindParent,
                }, task.MallID, $"{task.SharerUID}_{task.UID}");
                if (res.BizCode == 1001 || res.BizCode == 1002)
                {
                    drpCustomerBindTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"绑定失败：{res.Msg}", DateTime.Now);
                    continue;
                }
                if (res.BizCode != 1)
                {
                    drpCustomerBindTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteFail, $"绑定失败：{res.Msg}", DateTime.Now.AddMinutes(2));
                    continue;
                }
                drpCustomerBindTaskRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, $"绑定成功：{res.Msg}", DateTime.Now);
            }
           
            return result;
        }
    }
}
