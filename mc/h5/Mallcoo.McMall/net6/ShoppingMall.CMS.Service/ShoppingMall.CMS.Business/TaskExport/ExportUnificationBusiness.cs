using Mc.HF.ContractModels;
using ShoppingMall.CMS.BusinessModel;
using ShoppingMall.CMS.Repository;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.TaskExport
{
    /// <summary>
    /// 统一导出服务
    /// </summary>
    public class ExportUnificationBusiness
    {
        #region GetInstance
        private static Lazy<ExportUnificationBusiness> lazy = new Lazy<ExportUnificationBusiness>(() => { return new ExportUnificationBusiness(); });
        private ExportUnificationBusiness() { }
        public static ExportUnificationBusiness GetInstance => lazy.Value;
        #endregion

        #region Init
        /// <summary>
        /// 导出任务仓储
        /// </summary>
        private DownLoadTaskRepositoryAsync downLoadTaskRepAsync => RepositoryContainer.Resolve<DownLoadTaskRepositoryAsync>();
        #endregion


        /// <summary>
        /// 通用导出处理任务
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse<string>> HandleTask(DownLoadType exportTaskType)
        {
            //获取一条排队中的记录导出任务，并将其置为导出中
            var task = await downLoadTaskRepAsync.FindWait(exportTaskType);
            if (task == null)
            {
                return JobResponse<string>.Ok(null, "未找到任何需要处理的任务");
            }

            //导出
            return await TaskExportFactory.Call(task);
        }
    }
}
