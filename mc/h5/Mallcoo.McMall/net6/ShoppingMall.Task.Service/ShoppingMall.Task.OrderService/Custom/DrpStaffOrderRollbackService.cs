using Mc.HF.ContractModels;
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
    /// <summary>
    /// 员工代下单 回滚任务
    /// </summary>
    public class DrpStaffOrderRollbackService
    {
        #region GetInstance
        private static Lazy<DrpStaffOrderRollbackService> _instance = new Lazy<DrpStaffOrderRollbackService>(() => new DrpStaffOrderRollbackService());
        public static DrpStaffOrderRollbackService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private StaffSubmitRollbackTaskRepository staffSubmitRollbackRep => ShoppingMall.Repository.RepositoryContainer.Resolve<StaffSubmitRollbackTaskRepository>();

        #endregion

        /// <summary>
        /// 员工代下单回滚
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> Job()
        {
            var tasks = staffSubmitRollbackRep.GetList(10);
            if (tasks.Count == 0)
            {
                return JobResponse<string>.Ok("暂无可执行任务");
            }
            foreach (var task in tasks)
            {
                var res = await StaffSubmitRollbackService.GetInstance.Execute(new StaffSubmitRollbackRequest
                {
                    CustomNbr = task.CustomNbr,
                    ProjectID = task.MallID,
                    TradeID = task.TradeID
                }, task.MallID, task.CustomNbr);
                if (res.BizCode != 1)
                {
                    staffSubmitRollbackRep.UpdateTask(task.ID, task.ExecuteCount < 3 ? ExecuteStatusEnum.WaitExecute : ExecuteStatusEnum.ExecuteFail, res.Msg);
                }
                else
                {
                    staffSubmitRollbackRep.UpdateTask(task.ID, Enum.Custom.ExecuteStatusEnum.ExecuteSuccess, "执行成功");
                }
            }

            return JobResponse<string>.Ok("本次全部执行成功");
        }


    }
}
