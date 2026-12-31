using Mallcoo.Lib.Enum;
using MongoDB.Driver;
using ShoppingMall.General.GeneralRepository.Custom.ERP;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService.Custom
{
    /// <summary>
    /// 网格 占用与解除任务
    /// </summary>
    public class GridTaskService
    {
        #region GetInstance
        private static Lazy<GridTaskService> _instance = new Lazy<GridTaskService>(() => new GridTaskService());
        public static GridTaskService GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        #region 仓储
        private GridTaskCommonRepository gridTaskCommonRep => MongoDB.Repository.RepositoryContainer.Resolve<GridTaskCommonRepository>();
        #endregion

        /// <summary>
        /// 网格 占用与解除任务
        /// </summary>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Job() {
            var tasks=gridTaskCommonRep.GetList(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ExecuteCount < 3, sortExp: x => x.CreateTime, sortType: MongoDB.Repository.SortType.Ascending, limit: 5);
            foreach (var task in tasks)
            {
                var request = new UseGridRequest();
                request.TransferID = task.TransferID;
                request.UserId = task.UID;
                if (task.Type == 1)
                {
                    var res = await UseGridService.GetInstance.Execute(request, task.MallID, task.UID.ToString());
                    if (res.BizCode != 1)
                    {
                        TaskUpdate(task.ID, Status.Normal, res.Msg);
                        continue;
                    }
                    TaskUpdate(task.ID, Status.Deleted, "执行成功");
                }
                else if (task.Type == 2)
                {

                    var res = await ResetGridService.GetInstance.Execute(request, task.MallID, task.UID.ToString());
                    if (res.BizCode != 1)
                    {
                        TaskUpdate(task.ID, Status.Normal, res.Msg);
                        continue;
                    }
                    TaskUpdate(task.ID, Status.Deleted, "执行成功");
                }
                else {
                    TaskUpdate(task.ID, Status.Deleted, "数据Type类型有误");
                }
            }

        }

        /// <summary>
        /// 任务更新
        /// </summary>
        /// <param name="taskID"></param>
        /// <param name="status"></param>
        /// <param name="msg"></param>
        public void TaskUpdate(long taskID,Status status,string msg) {
            gridTaskCommonRep.UpdateOne(x => x.ID == taskID, x => x.Set(t => t.Status, status).Inc(t=>t.ExecuteCount,1).Set(t=>t.Msg,msg)
            .Set(t=>t.UpdateTime,DateTime.Now).Set(t=>t.UpdatorID,0).Set(t=>t.Updator,"task任务"));
        }

    }
}
