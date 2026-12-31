using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.HaiGuan;
using ShoppingMall.Entity.HaiGuan;
using ShoppingMall.Repository;
using ShoppingMall.Service.Repository.Mongo.HaiGuan;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;

namespace ShoppingMall.Service.HaiGuan
{
    /// <summary>
    /// 上报海关任务
    /// </summary>
    public class ReportCustomsTaskService
    {
        #region GetInstance
        private static Lazy<ReportCustomsTaskService> _lazy = new Lazy<ReportCustomsTaskService>(() => { return new ReportCustomsTaskService(); });
        public static ReportCustomsTaskService GetInstance
        {
            get { return _lazy.Value; }
        }
        private ReportCustomsTaskService() { }

        #endregion

        #region 仓储

        private ReportCustomsTaskRepository reportCustomsTaskRep=> RepositoryContainer.Resolve<ReportCustomsTaskRepository>();
        #endregion

        /// <summary>
        /// 获取上报海关任务
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public ResponseModel<List<ReportCustomsTaskDTO>> GetList(int count) {
            if (count == 0) { count = 5; }
            var res = new ResponseModel<List<ReportCustomsTaskDTO>>();
            var list = reportCustomsTaskRep.GetTasks(count);
            if (list.Count == 0) {
                res.Data = new List<ReportCustomsTaskDTO>();
                return res;
            }
            res.Data = ModelConverter.ConvertObject<List<ReportCustomsTask>, List<ReportCustomsTaskDTO>>(list);
            return res;
        }

        /// <summary>
        /// 更修任务数
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel UpdateRepoetTask(UpdateRepoetTaskRequest request) {
            reportCustomsTaskRep.UpdateStatus(request.TaskId, request.ExecuteStatus, request.Msg);
            return new ResponseModel();
        }
    }
}
